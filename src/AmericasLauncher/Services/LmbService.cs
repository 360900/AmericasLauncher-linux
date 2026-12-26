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

    // LarpMoreBetter-0.8.0.zip (current) and larp-more-better-v0.6.3-universal.zip (older releases)
    private static readonly Regex ZipName = new(@"^(?:LarpMoreBetter-|larp-more-better-v)(\d+\.\d+\.\d+)(?:-universal)?\.zip$", RegexOptions.CultureInvariant);
    private static readonly Regex DropinName = new(@"^LarpMoreBetter-(\d+\.\d+\.\d+)-dropin-from-(\d+\.\d+\.\d+)\.zip$", RegexOptions.CultureInvariant);

    public static string Root => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "larp-more-better");
    public static string BinDir => Path.Combine(Root, "bin");

    /// <summary>LMB's mods folder. The Universal MFG-Unlocker's DLL goes here, not into bin.</summary>
    public static string ModsDir => Path.Combine(Root, "mods");

    /// <summary>Where LMB finds the Universal MFG-Unlocker: bin\mfg\MFGUnlocker.dll.</summary>
    public static string MfgPath => Path.Combine(BinDir, "mfg", "MFGUnlocker.dll");

    /// <summary>The preset the launcher applied last. Its --profile overwrites lmb.toml, so it is passed only when it changes.</summary>
    private static string AppliedProfileFile => Path.Combine(Root, "al-applied-profile.txt");

    /// <summary>
    /// Starts LMB like its own window does: the hardware is read first and passed as --hardware (the window passes its
    /// own reading, and without it frame generation is not offered), and --profile is passed only when the preset
    /// differs from the one applied last, so the settings changed in the game (F10) are kept.
    /// </summary>
    public static async Task<int> PlayAsync(string profile, Action<string> log, string pauseMessage)
    {
        var args = new List<string> { "--play" };
        if (await HardwareFactsAsync(log) is { } facts)
        {
            args.Add("--hardware");
            args.Add(facts);
        }
        if (!string.Equals(AppliedProfile(), profile, StringComparison.Ordinal))
        {
            args.Add("--profile");
            args.Add(profile);
        }
        var code = await LmbProcess.RunExeAsync(LauncherExe, args, Root, log, pauseMessage);
        if (code == 0) MarkProfileApplied(profile);
        return code;
    }

    /// <summary>The hardware reading of larp-launcher.exe --hardware-json, or null when it cannot be read.</summary>
    private static async Task<string?> HardwareFactsAsync(Action<string> log)
    {
        try
        {
            var psi = new System.Diagnostics.ProcessStartInfo(LauncherExe)
            {
                WorkingDirectory = Root,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
            };
            psi.ArgumentList.Add("--hardware-json");
            using var proc = System.Diagnostics.Process.Start(psi);
            if (proc == null) return null;
            var output = proc.StandardOutput.ReadToEndAsync();
            _ = proc.StandardError.ReadToEndAsync();
            if (!await Task.Run(() => proc.WaitForExit(60000)))
            {
                try { proc.Kill(true); } catch (InvalidOperationException) { }
                return null;
            }
            var text = (await output).Trim();
            return proc.ExitCode == 0 && text.StartsWith('{') ? text : null;
        }
        catch (Exception ex) when (ex is System.IO.IOException or InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            log("Hardware check skipped: " + ex.Message);
            return null;
        }
    }

    private static string? AppliedProfile()
    {
        try { return File.Exists(AppliedProfileFile) ? File.ReadAllText(AppliedProfileFile).Trim() : null; }
        catch (IOException) { return null; }
    }

    /// <summary>Remembers the preset after a launch that finished, so later starts keep the game's settings.</summary>
    public static void MarkProfileApplied(string profile)
    {
        try { File.WriteAllText(AppliedProfileFile, profile); }
        catch (IOException) { }
    }
    public static string LauncherExe => Path.Combine(Root, "larp-launcher.exe");
    private static string VersionFile => Path.Combine(Root, "installed-version.txt");

    /// <summary>True when the files of a release are in place: larp-launcher.exe and the game exe in bin.</summary>
    public static bool IsInstalled => File.Exists(LauncherExe) && File.Exists(Path.Combine(BinDir, "larp.exe"));

    /// <summary>The newest release seen by the last <see cref="ListAsync"/>, or null before any check.</summary>
    public static string? LatestVersion { get; private set; }

    public static string? InstalledVersion()
    {
        try { return File.Exists(VersionFile) ? File.ReadAllText(VersionFile).Trim() : null; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return null; }
    }

    /// <summary>One release: its version (vX.X.X without the v), its full zip, and the drop-in zips that update from older versions.</summary>
    public sealed record Release(string Version, string Url, string? Digest, IReadOnlyList<Dropin> Dropins);

    /// <summary>A drop-in zip: extracted over an installed <see cref="From"/> version it becomes <see cref="Version"/>.</summary>
    public sealed record Dropin(string Version, string From, string Url, string? Digest);

    /// <summary>What an install downloads: the full zip (From is null), or a drop-in over the version in From.</summary>
    public sealed record Package(string Version, string Url, string? Digest, string? From)
    {
        public static Package Full(Release release) => new(release.Version, release.Url, release.Digest, null);
        public static Package Of(Dropin drop) => new(drop.Version, drop.Url, drop.Digest, drop.From);
    }

    /// <summary>The drop-in that updates the installed version to this release, or null when there is none.</summary>
    public static Dropin? DropinFor(Release release, string? installed) =>
        installed == null ? null : release.Dropins.FirstOrDefault(d => string.Equals(d.From, installed, StringComparison.OrdinalIgnoreCase));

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
            (string Version, string Url, string? Digest)? full = null;
            var drops = new List<Dropin>();
            foreach (var asset in assets.EnumerateArray())
            {
                var name = asset.GetProperty("name").GetString() ?? "";
                var digest = asset.TryGetProperty("digest", out var dg) && dg.ValueKind == JsonValueKind.String ? dg.GetString() : null;
                var url = asset.GetProperty("browser_download_url").GetString() ?? throw new InvalidOperationException("No download link.");
                var match = ZipName.Match(name);
                if (match.Success && full == null)
                {
                    full = (match.Groups[1].Value, url, digest);
                    continue;
                }
                var drop = DropinName.Match(name);
                if (drop.Success) drops.Add(new Dropin(drop.Groups[1].Value, drop.Groups[2].Value, url, digest));
            }
            if (full is { } f) list.Add(new Release(f.Version, f.Url, f.Digest, drops));
        }
        list = list.OrderByDescending(r => Version.Parse(r.Version)).ToList();
        LatestVersion = list.Count > 0 ? list[0].Version : null;
        return list;
    }

    /// <summary>
    /// Downloads the release zip, checks its SHA-256 against GitHub's digest (the install is refused without one),
    /// and copies its files into Root. Replaces files of the same name; other files are left alone.
    /// </summary>
    public static async Task InstallAsync(HttpClient http, Package release, Action<string> log)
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
