// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// Exit Game (github.com/Geofferey/larp-exit-game): a native mod for the Xbox Series build 1.0.2.1 that shows the pause
/// menu's Exit Game item and makes it end the game. The release has larp_exit_game.dll and its SHA-256
/// (larp_exit_game.dll.sha256, or a SHA256SUMS.txt); the DLL goes into the runner's mods folder.
/// </summary>
public static class ExitGameService
{
    public const string RepoUrl = "https://github.com/Geofferey/larp-exit-game";
    private const string ApiList = "https://api.github.com/repos/Geofferey/larp-exit-game/releases?per_page=10";

    public const string DllName = "larp_exit_game.dll";

    private static readonly Regex SumsAsset = new(@"^(SHA256SUMS\.txt|larp_exit_game\.dll\.sha256)$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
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
    public static string Root => Path.Combine(LocalApp, "AmericasLauncher", "exit-game");

    /// <summary>The newest non-draft, non-prerelease release with its DLL and, when the release has one, its SHA-256 file.</summary>
    public sealed record Release(string Tag, string DllUrl, string? SumsUrl);

    /// <summary>The release has no SHA-256 file, so the download cannot be checked. The caller asks first.</summary>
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
                else if (SumsAsset.IsMatch(name)) sums ??= url;
            }
            if (dll != null) return new Release(tag, dll, sums);
        }
        throw new InvalidOperationException("No Exit Game release with larp_exit_game.dll was found.");
    }

    /// <summary>
    /// Downloads the release's DLL, checks it against the release's SHA-256 file, and returns its path. Throws
    /// <see cref="UnverifiedReleaseException"/> when there is none and <paramref name="allowUnverified"/> is false.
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

    public static void DeleteDll(string modsFolder)
    {
        var path = Path.Combine(modsFolder, DllName);
        if (File.Exists(path)) File.Delete(path);
    }
}
