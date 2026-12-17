// SPDX-License-Identifier: GPL-2.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AmericasLauncher.Services;

/// <summary>
/// Larp More Better (LMB): lists the GitHub releases, downloads a release zip (SHA-256 checked) and unpacks it
/// into %LOCALAPPDATA%\larp-more-better. The installed version is kept in installed-version.txt in that folder.
/// </summary>
public static class LmbService
{
    public const string Repo = "larp-more-better/larp-more-better";
    public const string PageUrl = "https://github.com/larp-more-better/larp-more-better";
    public const string ReleasesUrl = PageUrl + "/releases";

    private static readonly Regex ZipName = new(@"^larp-more-better-v(\d+\.\d+\.\d+)-universal\.zip$", RegexOptions.CultureInvariant);

    public static string Root => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "larp-more-better");
    public static string BinDir => Path.Combine(Root, "bin");
    public static string ConfigureScript => Path.Combine(Root, "configure.cmd");
    public static string SeriesSScript => Path.Combine(Root, "series-s.cmd");
    public static string SeriesXScript => Path.Combine(Root, "series-x.cmd");
    private static string VersionFile => Path.Combine(Root, "installed-version.txt");

    /// <summary>True when the files of a release are in place (the launcher and the game exe in bin).</summary>
    public static bool IsInstalled => File.Exists(SeriesSScript) && File.Exists(Path.Combine(BinDir, "larp.exe"));

    /// <summary>The newest release seen by the last <see cref="ListAsync"/>, or null before any check.</summary>
    public static string? LatestVersion { get; private set; }

    public static string? InstalledVersion()
    {
        try { return File.Exists(VersionFile) ? File.ReadAllText(VersionFile).Trim() : null; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return null; }
    }

    /// <summary>One release package: its version (vX.X.X without the v) and the zip download.</summary>
    public sealed record Release(string Version, string Url, string? Digest);

    /// <summary>Releases that have a universal zip, newest first. Drafts and pre-releases are left out.</summary>
    public static async Task<List<Release>> ListAsync(HttpClient http)
    {
        using var resp = await http.GetAsync($"https://api.github.com/repos/{Repo}/releases");
        resp.EnsureSuccessStatusCode();
        using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
        var list = new List<Release>();
        foreach (var rel in doc.RootElement.EnumerateArray())
        {
            if (rel.TryGetProperty("draft", out var draft) && draft.GetBoolean()) continue;
            if (rel.TryGetProperty("prerelease", out var pre) && pre.GetBoolean()) continue;
            if (!rel.TryGetProperty("assets", out var assets)) continue;
            foreach (var asset in assets.EnumerateArray())
            {
                var name = asset.GetProperty("name").GetString() ?? "";
                var match = ZipName.Match(name);
                if (!match.Success) continue;
                var digest = asset.TryGetProperty("digest", out var dg) && dg.ValueKind == JsonValueKind.String ? dg.GetString() : null;
                var url = asset.GetProperty("browser_download_url").GetString() ?? throw new InvalidOperationException("No download link.");
                list.Add(new Release(match.Groups[1].Value, url, digest));
                break;
            }
        }
        list = list.OrderByDescending(r => Version.Parse(r.Version)).ToList();
        LatestVersion = list.Count > 0 ? list[0].Version : null;
        return list;
    }

    /// <summary>
    /// Downloads the release zip, checks its SHA-256 against GitHub's digest (the install is refused without one),
    /// and copies its files into Root. Replaces files of the same name; other files are left alone.
    /// </summary>
    public static async Task InstallAsync(HttpClient http, Release release, Action<string> log)
    {
        if (release.Digest is not { } digest || !digest.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("GitHub gave no SHA-256 for this file, so the install was stopped.");
        var expected = digest["sha256:".Length..].ToLowerInvariant();

        var work = Path.Combine(Path.GetTempPath(), "lmb-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(work);
        try
        {
            var zip = Path.Combine(work, "package.zip");
            log($"Downloading v{release.Version}...");
            using (var resp = await http.GetAsync(release.Url, HttpCompletionOption.ResponseHeadersRead))
            {
                resp.EnsureSuccessStatusCode();
                await using var fs = File.Create(zip);
                await resp.Content.CopyToAsync(fs);
            }

            string actual;
            using (var sha = SHA256.Create())
            using (var read = File.OpenRead(zip))
                actual = Convert.ToHexString(sha.ComputeHash(read)).ToLowerInvariant();
            if (actual != expected) throw new InvalidOperationException("The download does not match its SHA-256. Nothing was installed.");

            var extract = Path.Combine(work, "files");
            ZipFile.ExtractToDirectory(zip, extract);
            Directory.CreateDirectory(Root);
            // The zip wraps everything in one folder (larp-more-better-vX-universal\): copy what is inside it, not the wrapper.
            var source = extract;
            while (Directory.GetFiles(source).Length == 0 && Directory.GetDirectories(source).Length == 1)
                source = Directory.GetDirectories(source)[0];
            log("Copying files...");
            CopyTree(source, Root);
            File.WriteAllText(VersionFile, release.Version);
        }
        finally
        {
            try { Directory.Delete(work, true); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
    }

    private static void CopyTree(string from, string to)
    {
        foreach (var dir in Directory.GetDirectories(from, "*", SearchOption.AllDirectories))
            Directory.CreateDirectory(Path.Combine(to, Path.GetRelativePath(from, dir)));
        foreach (var file in Directory.GetFiles(from, "*", SearchOption.AllDirectories))
            File.Copy(file, Path.Combine(to, Path.GetRelativePath(from, file)), overwrite: true);
    }
}
