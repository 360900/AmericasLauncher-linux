// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// Kerosene (ACDevkit/Kerosene). A release has two zips and a SHA-256 list: the VIctory/darner zip and the larp zip.
/// The zip's install.bat does the install (with a folder argument, /y and /nopause), and its update.bat updates every
/// copy it knows about. The zip is verified against the SHA-256 list before anything runs.
/// </summary>
public static class KeroseneService
{
    public const string RepoUrl = "https://github.com/ACDevkit/Kerosene";
    public const string ReleasesUrl = "https://github.com/ACDevkit/Kerosene/releases";
    private const string ApiList = "https://api.github.com/repos/ACDevkit/Kerosene/releases?per_page=20";
    private const string FallbackApiList = "https://git.kerosene.gg/api/v1/repos/ACDevKit/Kerosene/releases?limit=20";

    private static readonly Regex VictoryZip = new(@"^Kerosene-.+-victory-darner\.zip$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    private static readonly Regex LarpZip = new(@"^Kerosene-.+-larp\.zip$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    private static readonly Regex SumsFile = new(@"^Kerosene-.+-SHA256SUMS\.txt$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private static readonly HttpClient Http = CreateClient();

    private static HttpClient CreateClient()
    {
        // The handler answers from GitHub's release pages when the API's request limit is used up.
        var client = new HttpClient(new GitHubRateLimitHandler()) { Timeout = TimeSpan.FromMinutes(10) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("AmericasLauncher");
        return client;
    }

    private static string LocalApp => Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

    /// <summary>Where the downloaded packages are kept, one folder per release tag and zip.</summary>
    public static string Root => Path.Combine(LocalApp, "AmericasLauncher", "kerosene");

    /// <summary>Kerosene's own list of every folder it is installed in (written by its installer).</summary>
    public static string InstallsFile => Path.Combine(LocalApp, "Kerosene", "installs.txt");

    public enum Kind { Victory, Larp }

    public sealed record Release(string Tag, string VictoryUrl, string LarpUrl, string SumsUrl);

    /// <summary>
    /// The newest non-draft release that has both zips and the SHA-256 list. Prereleases are included, because the
    /// current Kerosene releases are alphas (the "latest" API endpoint skips those).
    /// </summary>
    public static async Task<Release> FetchLatestAsync(CancellationToken ct = default)
    {
        string json;
        try { json = await Http.GetStringAsync(ApiList, ct); }
        catch (HttpRequestException) { json = await Http.GetStringAsync(FallbackApiList, ct); }

        using var doc = JsonDocument.Parse(json);
        foreach (var rel in doc.RootElement.EnumerateArray())
        {
            if (rel.TryGetProperty("draft", out var draft) && draft.ValueKind == JsonValueKind.True) continue;
            var tag = rel.GetProperty("tag_name").GetString() ?? "";
            string? victory = null, larp = null, sums = null;
            foreach (var asset in rel.GetProperty("assets").EnumerateArray())
            {
                var name = asset.GetProperty("name").GetString() ?? "";
                var url = asset.GetProperty("browser_download_url").GetString() ?? "";
                if (!url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) continue;
                if (VictoryZip.IsMatch(name)) victory = url;
                else if (LarpZip.IsMatch(name)) larp = url;
                else if (SumsFile.IsMatch(name)) sums = url;
            }
            if (victory != null && larp != null && sums != null)
                return new Release(tag, victory, larp, sums);
        }
        throw new InvalidOperationException("No Kerosene release with both zips and a SHA256SUMS file was found.");
    }

    /// <summary>
    /// Makes sure the zip is downloaded, checked against the SHA-256 list and extracted, and returns the folder that
    /// holds install.bat and update.bat.
    /// </summary>
    public static async Task<string> PrepareAsync(Release release, Kind kind, CancellationToken ct = default)
    {
        var zipUrl = kind == Kind.Victory ? release.VictoryUrl : release.LarpUrl;
        var dir = Path.Combine(Root, Sanitize(release.Tag), kind == Kind.Victory ? "victory-darner" : "larp");
        var pkg = Path.Combine(dir, "package");
        var ready = FindInstallerFolder(pkg);
        if (ready != null) return ready;

        Directory.CreateDirectory(dir);
        var zipName = Uri.UnescapeDataString(new Uri(zipUrl).Segments[^1]);
        var sums = await Http.GetStringAsync(release.SumsUrl, ct);
        var zip = Path.Combine(dir, "kerosene.zip");
        using (var resp = await Http.GetAsync(zipUrl, HttpCompletionOption.ResponseHeadersRead, ct))
        {
            resp.EnsureSuccessStatusCode();
            await using var fs = File.Create(zip);
            await resp.Content.CopyToAsync(fs, ct);
        }

        var expected = ExpectedHash(sums, zipName)
            ?? throw new InvalidOperationException($"{zipName} is not in the SHA256SUMS file.");
        string actual;
        using (var fs = File.OpenRead(zip)) actual = Convert.ToHexString(SHA256.HashData(fs));
        if (!string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase))
        {
            File.Delete(zip);
            throw new InvalidOperationException($"{zipName} does not match its SHA-256. The download was not used.");
        }

        if (Directory.Exists(pkg)) Directory.Delete(pkg, true);
        ZipFile.ExtractToDirectory(zip, pkg);
        File.Delete(zip);

        return FindInstallerFolder(pkg)
            ?? throw new InvalidOperationException("install.bat was not found in the Kerosene zip.");
    }

    /// <summary>The copies Kerosene's installer has recorded (one line each). Empty when there are none.</summary>
    public static List<string> InstalledEntries()
    {
        try
        {
            return File.Exists(InstallsFile)
                ? File.ReadAllLines(InstallsFile).Select(l => l.Trim()).Where(l => l.Length > 0).ToList()
                : new List<string>();
        }
        catch (IOException) { return new List<string>(); }
    }

    /// <summary>The line in a sha256sum-style list ("hash  name" or "hash *name") for the given file name.</summary>
    private static string? ExpectedHash(string sums, string fileName)
    {
        foreach (var line in sums.Split('\n'))
        {
            var parts = line.Trim().Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2) continue;
            if (string.Equals(parts[^1].TrimStart('*'), fileName, StringComparison.OrdinalIgnoreCase))
                return parts[0];
        }
        return null;
    }

    /// <summary>The folder with install.bat: the package root, or the shallowest folder below it that has one.</summary>
    private static string? FindInstallerFolder(string root)
    {
        if (!Directory.Exists(root)) return null;
        if (File.Exists(Path.Combine(root, "install.bat"))) return root;
        var found = Directory.EnumerateFiles(root, "install.bat", SearchOption.AllDirectories)
            .OrderBy(p => p.Count(c => c == Path.DirectorySeparatorChar))
            .FirstOrDefault();
        return found == null ? null : Path.GetDirectoryName(found);
    }

    private static string Sanitize(string tag) => Regex.Replace(tag, @"[^\w.\-]", "_");
}
