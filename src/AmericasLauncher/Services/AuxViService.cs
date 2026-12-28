// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// AuxVI (github.com/MenfaMAN/auxvi): Spotify and YouTube Music in the game's radio. It is a VISE plugin: the
/// release zip holds plugins\spotify_radio.asi and three text files, and is unpacked beside the runner's engine exe.
/// The set-up program on the release page is never downloaded or run.
/// </summary>
internal static class AuxViService
{
    public const string RepoUrl = "https://github.com/MenfaMAN/auxvi";
    private const string LatestApi = "https://api.github.com/repos/MenfaMAN/auxvi/releases/latest";
    private const string DownloadPrefix = RepoUrl + "/releases/download/";
    private const string Name = "spotify_radio";
    private static readonly Regex ZipName = new(@"^auxvi-[\d.]+\.zip$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    private static readonly byte[] Mark = Encoding.ASCII.GetBytes("AuxVI plugin version ");

    public sealed record Release(string Tag, string ZipUrl);

    private static string Asi(string runnerDir) => Path.Combine(runnerDir, "plugins", Name + ".asi");

    public static bool InstalledIn(string runnerDir) => File.Exists(Asi(runnerDir));

    /// <summary>
    /// The version written inside the plugin itself. AuxVI updates its own file while the game runs, so a tag the
    /// launcher recorded at install time would go stale. Null when it cannot be read.
    /// </summary>
    public static string? InstalledVersion(string runnerDir)
    {
        try
        {
            var bytes = File.ReadAllBytes(Asi(runnerDir)).AsSpan();
            var at = bytes.IndexOf(Mark);
            if (at < 0) return null;
            var rest = bytes[(at + Mark.Length)..];
            var end = rest.IndexOf((byte)';');
            return end is > 0 and < 32 ? Encoding.ASCII.GetString(rest[..end]) : null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return null; }
    }

    /// <summary>True when the installed plugin is older than the release, or does not say its version.</summary>
    public static bool Outdated(string runnerDir, string latestTag) =>
        !Version.TryParse(latestTag.TrimStart('v', 'V'), out var latest)
            ? !string.Equals(InstalledVersion(runnerDir), latestTag.TrimStart('v', 'V'), StringComparison.OrdinalIgnoreCase)
            : !Version.TryParse(InstalledVersion(runnerDir), out var installed) || installed < latest;

    public static async Task<Release> FetchLatestAsync(HttpClient http)
    {
        using var doc = JsonDocument.Parse(await http.GetStringAsync(LatestApi));
        var tag = doc.RootElement.GetProperty("tag_name").GetString() ?? "";
        foreach (var asset in doc.RootElement.GetProperty("assets").EnumerateArray())
        {
            var name = asset.GetProperty("name").GetString() ?? "";
            var url = asset.GetProperty("browser_download_url").GetString() ?? "";
            if (ZipName.IsMatch(name) && url.StartsWith(DownloadPrefix, StringComparison.OrdinalIgnoreCase))
                return new Release(tag, url);
        }
        throw new InvalidOperationException("The newest AuxVI release has no auxvi zip.");
    }

    /// <summary>Downloads the release zip, checks it against its published SHA-256 and returns its path.</summary>
    public static async Task<string> DownloadAsync(HttpClient http, Release release)
    {
        var dir = Path.Combine(ModInstallRecords.Root, "auxvi", Regex.Replace(release.Tag, @"[^\w.\-]", "_"));
        Directory.CreateDirectory(dir);
        var zip = Path.Combine(dir, "auxvi.zip");
        using (var response = await http.GetAsync(release.ZipUrl, HttpCompletionOption.ResponseHeadersRead))
        {
            response.EnsureSuccessStatusCode();
            await using var file = File.Create(zip);
            await response.Content.CopyToAsync(file);
        }
        await DownloadCheck.EnsureFileAsync(http, release.ZipUrl, zip);
        return zip;
    }

    /// <summary>Unpacks the zip's plugins folder into the runner's folder. Settings and logins are not in the zip, so they stay.</summary>
    public static void Install(string zipPath, string runnerDir)
    {
        using var zip = ZipFile.OpenRead(zipPath);
        var files = zip.Entries.Where(e => e.Name.Length > 0 && e.FullName.StartsWith("plugins/", StringComparison.Ordinal)).ToList();
        if (files.All(e => e.FullName != $"plugins/{Name}.asi"))
            throw new InvalidDataException($"The zip has no plugins/{Name}.asi.");
        var root = Path.GetFullPath(Path.Combine(runnerDir, "plugins")) + Path.DirectorySeparatorChar;
        foreach (var entry in files)
        {
            var target = Path.GetFullPath(Path.Combine(runnerDir, entry.FullName));
            if (!target.StartsWith(root, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("The zip has a file outside its plugins folder.");
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            entry.ExtractToFile(target, overwrite: true);
        }
    }

    /// <summary>Removes the plugin and the files its zip shipped. spotify_radio.ini, settings and logins are kept.</summary>
    public static void Delete(string runnerDir)
    {
        File.Delete(Asi(runnerDir));
        var data = Path.Combine(runnerDir, "plugins", Name);
        if (!Directory.Exists(data)) return;
        foreach (var file in new[] { "LICENSE.txt", "DISCLAIMER.txt", "INSTALL.txt" }) File.Delete(Path.Combine(data, file));
        if (!Directory.EnumerateFileSystemEntries(data).Any()) Directory.Delete(data);
    }
}
