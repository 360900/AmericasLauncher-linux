// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// Skip Player Inputs (github.com/Geofferey/larp-skip-player-inputs): a native mod for the Xbox Series build 1.0.2.1 that
/// skips the ACCOUNT PICKER / PLAYER start screen and the "Controller Disconnected" message after it, through the game's
/// own code. The release has larp_skip_player_inputs.dll and SHA256SUMS.txt; the DLL goes into the runner's mods folder.
/// </summary>
public static class SkipPlayerInputsService
{
    public const string RepoUrl = "https://github.com/Geofferey/larp-skip-player-inputs";
    private const string ApiList = "https://api.github.com/repos/Geofferey/larp-skip-player-inputs/releases?per_page=10";

    public const string DllName = "larp_skip_player_inputs.dll";
    /// <summary>The log the mod writes beside its DLL on each run.</summary>
    public const string LogName = "larp-skip-player-inputs.log";

    private static readonly Regex SumsAsset = new(@"^SHA256SUMS\.txt$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    private static readonly Regex HashLine = new(@"^\s*([0-9a-fA-F]{64})\s+\*?(.+?)\s*$", RegexOptions.CultureInvariant);

    private static readonly HttpClient Http = CreateClient();

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromMinutes(10) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("AmericasLauncher");
        client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        return client;
    }

    private static string LocalApp => Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

    /// <summary>Where the downloads are kept while they are checked and copied.</summary>
    public static string Root => Path.Combine(LocalApp, "AmericasLauncher", "skip-player-inputs");

    /// <summary>The newest non-draft, non-prerelease release with its DLL and, when the release has one, its SHA-256 list.</summary>
    public sealed record Release(string Tag, string DllUrl, string? SumsUrl);

    /// <summary>The release has no SHA-256 list, so the download cannot be checked. The caller asks first.</summary>
    public sealed class UnverifiedReleaseException : Exception
    {
        public UnverifiedReleaseException() : base("This release has no SHA-256 list, so the download cannot be checked.") { }
    }

    public static async Task<Release> FetchLatestAsync(CancellationToken ct = default)
    {
        var json = await Http.GetStringAsync(ApiList, ct);
        using var doc = JsonDocument.Parse(json);
        foreach (var rel in doc.RootElement.EnumerateArray())
        {
            if (rel.TryGetProperty("draft", out var draft) && draft.ValueKind == JsonValueKind.True) continue;
            if (rel.TryGetProperty("prerelease", out var pre) && pre.ValueKind == JsonValueKind.True) continue;
            var tag = rel.GetProperty("tag_name").GetString() ?? "";
            string? dll = null, sums = null;
            foreach (var asset in rel.GetProperty("assets").EnumerateArray())
            {
                var name = asset.GetProperty("name").GetString() ?? "";
                var url = asset.GetProperty("browser_download_url").GetString() ?? "";
                if (!url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) continue;
                if (string.Equals(name, DllName, StringComparison.OrdinalIgnoreCase)) dll = url;
                else if (SumsAsset.IsMatch(name)) sums = url;
            }
            if (dll != null) return new Release(tag, dll, sums);
        }
        throw new InvalidOperationException("No Skip Player Inputs release with larp_skip_player_inputs.dll was found.");
    }

    /// <summary>
    /// Downloads the release's DLL, checks it against the release's SHA-256 list, and returns its path. Throws
    /// <see cref="UnverifiedReleaseException"/> when there is no list and <paramref name="allowUnverified"/> is false.
    /// </summary>
    public static async Task<string> PrepareAsync(Release release, bool allowUnverified, CancellationToken ct = default)
    {
        var dir = Path.Combine(Root, Sanitize(release.Tag));
        var dll = Path.Combine(dir, DllName);
        if (File.Exists(dll)) return dll;

        Directory.CreateDirectory(dir);
        var download = dll + ".download";
        using (var resp = await Http.GetAsync(release.DllUrl, HttpCompletionOption.ResponseHeadersRead, ct))
        {
            resp.EnsureSuccessStatusCode();
            await using var fs = File.Create(download);
            await resp.Content.CopyToAsync(fs, ct);
        }

        if (release.SumsUrl != null)
        {
            var sums = await Http.GetStringAsync(release.SumsUrl, ct);
            var expected = ExpectedHash(sums, DllName);
            string actual;
            using (var fs = File.OpenRead(download)) actual = Convert.ToHexString(SHA256.HashData(fs));
            if (expected == null || !string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase))
            {
                File.Delete(download);
                throw new InvalidOperationException($"{DllName} does not match the release's SHA-256 list. The download was not used.");
            }
        }
        else if (!allowUnverified)
        {
            File.Delete(download);
            throw new UnverifiedReleaseException();
        }

        File.Move(download, dll, true);
        return dll;
    }

    private static string? ExpectedHash(string sums, string fileName)
    {
        foreach (var line in sums.Split('\n'))
        {
            var m = HashLine.Match(line.TrimEnd('\r'));
            if (!m.Success) continue;
            var name = Path.GetFileName(m.Groups[2].Value.Trim());
            if (string.Equals(name, fileName, StringComparison.OrdinalIgnoreCase)) return m.Groups[1].Value;
        }
        return null;
    }

    private static string Sanitize(string tag)
    {
        foreach (var c in Path.GetInvalidFileNameChars()) tag = tag.Replace(c, '_');
        return tag;
    }

    // ---- files in a runner's mods folder -------------------------------------------------------------------------------

    public static bool DllInstalled(string modsFolder) => File.Exists(Path.Combine(modsFolder, DllName));

    public static void CopyDll(string dllSource, string modsFolder)
    {
        Directory.CreateDirectory(modsFolder);
        File.Copy(dllSource, Path.Combine(modsFolder, DllName), true);
    }

    /// <summary>Removes the DLL. The mod's log stays.</summary>
    public static void DeleteDll(string modsFolder)
    {
        var path = Path.Combine(modsFolder, DllName);
        if (File.Exists(path)) File.Delete(path);
    }
}
