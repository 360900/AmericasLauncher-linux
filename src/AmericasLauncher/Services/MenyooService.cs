// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// Menyoo DX12 (joeplenty/menyoo-dx12). The newest release's Windows x64 zip is downloaded and extracted; the
/// Install-Menyoo.cmd in it does the install (and Update, Delete and Allow Co-Op run the cmd files it leaves behind).
/// The version in the file name changes each release, so the zip is found by its pattern, not by a fixed name.
/// </summary>
public static class MenyooService
{
    public const string RepoUrl = "https://github.com/joeplenty/menyoo-dx12";
    public const string ReleasesUrl = "https://github.com/joeplenty/menyoo-dx12/releases";
    private const string LatestApi = "https://api.github.com/repos/joeplenty/menyoo-dx12/releases/latest";
    private const string DownloadPrefix = "https://github.com/joeplenty/menyoo-dx12/releases/download/";
    private static readonly Regex ZipName = new(@"^Menyoo-DX12-v[\d.]+-Windows-x64\.zip$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private static readonly HttpClient Http = CreateClient();

    private static HttpClient CreateClient()
    {
        // The handler answers from GitHub's release pages when the API's request limit is used up.
        var client = new HttpClient(new GitHubRateLimitHandler()) { Timeout = TimeSpan.FromMinutes(10) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("AmericasLauncher");
        return client;
    }

    /// <summary>Where the downloaded packages are kept, one folder per release tag.</summary>
    public static string Root => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AmericasLauncher", "menyoo");

    /// <summary>The launcher's log folder; each Menyoo run writes a transcript here.</summary>
    public static string LogDir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AmericasLauncher", "logs");

    public sealed record Release(string Tag, string ZipUrl);

    /// <summary>The newest (non-draft, non-prerelease) release and its Windows x64 zip.</summary>
    public static async Task<Release> FetchLatestAsync(CancellationToken ct = default)
    {
        using var resp = await Http.GetAsync(LatestApi, ct);
        resp.EnsureSuccessStatusCode();
        using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync(ct));
        var root = doc.RootElement;
        var tag = root.GetProperty("tag_name").GetString() ?? "";
        foreach (var asset in root.GetProperty("assets").EnumerateArray())
        {
            var name = asset.GetProperty("name").GetString() ?? "";
            var url = asset.GetProperty("browser_download_url").GetString() ?? "";
            if (ZipName.IsMatch(name) && url.StartsWith(DownloadPrefix, StringComparison.OrdinalIgnoreCase))
                return new Release(tag, url);
        }
        throw new InvalidOperationException("The newest Menyoo DX12 release has no Windows x64 zip.");
    }

    /// <summary>
    /// Makes sure the release is downloaded and extracted, and returns the folder that holds Install-Menyoo.cmd
    /// (the package root: the cmd starts scripts\install.ps1 next to it).
    /// </summary>
    public static async Task<string> PrepareAsync(Release release, CancellationToken ct = default)
    {
        var dir = Path.Combine(Root, Regex.Replace(release.Tag, @"[^\w.\-]", "_"));
        var pkg = Path.Combine(dir, "package");
        var cmd = FindFile(pkg, "Install-Menyoo.cmd");
        if (cmd != null) return Path.GetDirectoryName(cmd)!;

        Directory.CreateDirectory(dir);
        var zip = Path.Combine(dir, "menyoo.zip");
        using (var resp = await Http.GetAsync(release.ZipUrl, HttpCompletionOption.ResponseHeadersRead, ct))
        {
            resp.EnsureSuccessStatusCode();
            await using var fs = File.Create(zip);
            await resp.Content.CopyToAsync(fs, ct);
        }
        await DownloadCheck.EnsureFileAsync(Http, release.ZipUrl, zip, ct);
        if (Directory.Exists(pkg)) Directory.Delete(pkg, true);
        ZipFile.ExtractToDirectory(zip, pkg);
        File.Delete(zip);

        cmd = FindFile(pkg, "Install-Menyoo.cmd")
            ?? throw new InvalidOperationException("Install-Menyoo.cmd was not found in the Menyoo zip.");
        return Path.GetDirectoryName(cmd)!;
    }

    private static string? FindFile(string root, string name) =>
        Directory.Exists(root) ? Directory.EnumerateFiles(root, name, SearchOption.AllDirectories).FirstOrDefault() : null;
}
