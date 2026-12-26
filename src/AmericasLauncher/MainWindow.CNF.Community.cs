// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Text.Json;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// The community runners. Community CNF-Larp (larpcity/larp) installs the FULL builds:
/// Windows NVIDIA builds use -windows-nvidia-FULL.zip or, since v1.2.0, -windows-FULL.zip.
/// Install of the newest release over an installed folder downloads the matching -UPDATE.zip instead.
/// Larp-AMD (github/iceboerg00--larp-amd on git.gtahub.st) downloads its release zip, skipping update zips.
/// </summary>
public partial class MainWindow
{
    private static async Task<JsonElement> GetCommunityApiAsync(CnfRunner runner, string path)
    {
        var api = CnfApiUrl(runner);
        using var resp = await ApiHttp.GetAsync($"{api}/{path}");
        resp.EnsureSuccessStatusCode();
        using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
        return doc.RootElement.Clone();
    }

    /// <summary>Prefer the explicit Windows NVIDIA name. Only a manual AMD selection may use a Radeon build.</summary>
    private string SelectedCommunityPlatform => string.IsNullOrWhiteSpace(_config.CnfCommunityPlatform) ? "Windows-Nvidia" : _config.CnfCommunityPlatform;

    private static string CommunityFullUrl(JsonElement release, string platform = "Windows-Nvidia")
    {
        if (string.Equals(platform, "Linux", StringComparison.OrdinalIgnoreCase))
            return CommunityLinuxUrl(release);

        bool amd = string.Equals(platform, "Windows-AMD", StringComparison.OrdinalIgnoreCase);
        bool arc = string.Equals(platform, "Windows-Arc", StringComparison.OrdinalIgnoreCase);
        if (!release.TryGetProperty("assets", out var assets) || assets.ValueKind != JsonValueKind.Array) return "";
        string? windowsFull = null;
        foreach (var asset in assets.EnumerateArray())
        {
            if (asset.ValueKind != JsonValueKind.Object) continue;
            var name = JsonText(asset, "name");
            var url = JsonText(asset, "browser_download_url");
            if (string.IsNullOrWhiteSpace(url)) continue;
            if (amd)
            {
                if (name.EndsWith("-windows-amd-FULL.zip", StringComparison.OrdinalIgnoreCase))
                    return url;
                continue;
            }
            if (arc)
            {
                if (name.EndsWith("-windows-arc-FULL.zip", StringComparison.OrdinalIgnoreCase))
                    return url;
                continue;
            }
            if (name.EndsWith("-windows-nvidia-FULL.zip", StringComparison.OrdinalIgnoreCase))
                return url;
            if (name.EndsWith("-windows-FULL.zip", StringComparison.OrdinalIgnoreCase))
                windowsFull ??= url;
        }
        return windowsFull ?? "";
    }

    /// <summary>
    /// The download of a Larp-AMD release: its first zip that is not an update zip; "" when there is none.
    /// </summary>
    private static string AmdZipUrl(JsonElement release)
    {
        if (!release.TryGetProperty("assets", out var assets) || assets.ValueKind != JsonValueKind.Array) return "";
        foreach (var asset in assets.EnumerateArray())
        {
            var name = JsonText(asset, "name");
            if (!name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)) continue;
            if (name.Contains("update", StringComparison.OrdinalIgnoreCase)) continue;
            return JsonText(asset, "browser_download_url");
        }
        return "";
    }

    /// <summary>
    /// The UPDATE zip that belongs to a FULL zip of the same release: the same name ending in -UPDATE.zip.
    /// Null when the release has none.
    /// </summary>
    private static string? CommunityUpdateUrl(JsonElement release, string fullUrl)
    {
        const string full = "-FULL.zip";
        var fullName = CommunityFileName(fullUrl);
        if (!fullName.EndsWith(full, StringComparison.OrdinalIgnoreCase)) return null;
        var updateName = fullName[..^full.Length] + "-UPDATE.zip";
        if (!release.TryGetProperty("assets", out var assets) || assets.ValueKind != JsonValueKind.Array) return null;
        foreach (var asset in assets.EnumerateArray())
        {
            if (asset.ValueKind != JsonValueKind.Object) continue;
            var url = JsonText(asset, "browser_download_url");
            if (url.Length > 0 && string.Equals(JsonText(asset, "name"), updateName, StringComparison.OrdinalIgnoreCase))
                return url;
        }
        return null;
    }

    // Compare the installed platform as well as the version. In particular,
    // an AMD and an NVIDIA release can have the very same tag.
    private string? CommunityPlatformWarning()
    {
        if (CnfActive != CnfRunner.Community || !CnfInstalled) return null;
        var actual = LarpCityBuild.InstalledPlatform(CnfFolderPath);
        if (actual == null || actual.Equals(SelectedCommunityPlatform, StringComparison.OrdinalIgnoreCase)) return null;
        return $"Installed build: {actual}. Use Install to switch to {SelectedCommunityPlatform}.";
    }

    private static bool CommunityCanUpdate(string folder, string platform = "Windows-Nvidia") =>
        LarpCityBuild.CanUpdate(folder, platform);

    /// <summary>The download that Install uses for a release of the given community runner.</summary>
    private static string CommunityDownloadUrl(CnfRunner runner, JsonElement release, string platform = "Windows-Nvidia") =>
        runner switch
        {
            CnfRunner.Amd => AmdZipUrl(release),
            CnfRunner.Gimzzy => GimzzyZipUrl(release),
            _ => CommunityFullUrl(release, platform),
        };

    /// <summary>The download of a Gimzzy release: its GimzzyLarp*.zip asset; "" when there is none.</summary>
    private static string GimzzyZipUrl(JsonElement release)
    {
        if (!release.TryGetProperty("assets", out var assets) || assets.ValueKind != JsonValueKind.Array) return "";
        foreach (var asset in assets.EnumerateArray())
        {
            if (asset.ValueKind != JsonValueKind.Object) continue;
            var name = JsonText(asset, "name");
            var url = JsonText(asset, "browser_download_url");
            if (string.IsNullOrWhiteSpace(url)) continue;
            if (name.StartsWith("GimzzyLarp", StringComparison.OrdinalIgnoreCase) && name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                return url;
        }
        return "";
    }

    /// <summary>The Linux FULL zip of a Community CNF-Larp release, "" when there is none.</summary>
    private static string CommunityLinuxUrl(JsonElement release)
    {
        if (!release.TryGetProperty("assets", out var assets) || assets.ValueKind != JsonValueKind.Array) return "";
        foreach (var asset in assets.EnumerateArray())
        {
            if (asset.ValueKind != JsonValueKind.Object) continue;
            var name = JsonText(asset, "name");
            var url = JsonText(asset, "browser_download_url");
            if (string.IsNullOrWhiteSpace(url)) continue;
            if (name.Contains("linux", StringComparison.OrdinalIgnoreCase) && name.EndsWith("FULL.zip", StringComparison.OrdinalIgnoreCase))
                return url;
        }
        return "";
    }

    /// <summary>
    /// Install old for Community CNF-Larp: one entry per build and zip kind of a release, as on its release page:
    /// "Windows FULL", "Windows UPDATE", "Linux FULL", "Linux UPDATE", "Windows AMD FULL" and "Windows AMD UPDATE".
    /// An UPDATE entry is only listed when the release has that zip. Builds the release does not have are left out.
    /// </summary>
    private static List<(string Label, string Url)> CommunityBuilds(JsonElement release, string platform = "Windows-Nvidia")
    {
        var builds = new List<(string Label, string Url)>();
        void Add(string label, string fullUrl)
        {
            if (fullUrl.Length == 0) return;
            builds.Add((label + " FULL", fullUrl));
            var update = CommunityUpdateUrl(release, fullUrl);
            if (!string.IsNullOrEmpty(update)) builds.Add((label + " UPDATE", update));
        }
        if (string.Equals(platform, "Windows-AMD", StringComparison.OrdinalIgnoreCase))
            Add("Windows AMD", CommunityFullUrl(release, "Windows-AMD"));
        else if (string.Equals(platform, "Windows-Arc", StringComparison.OrdinalIgnoreCase))
            Add("Windows Arc", CommunityFullUrl(release, "Windows-Arc"));
        else if (string.Equals(platform, "Linux", StringComparison.OrdinalIgnoreCase))
            Add("Linux", CommunityFullUrl(release, "Linux"));
        else
            Add("Windows NVIDIA", CommunityFullUrl(release, "Windows-Nvidia"));
        return builds;
    }

    /// <summary>Finds a compatible release and pairs its full download with the matching update archive when available.</summary>
    private static async Task<CnfRelease> ReadCommunityReleaseAsync(CnfRunner runner, string platform)
    {
        var releases = await GetCommunityApiAsync(runner, "releases?per_page=30");
        var (release, url) = SelectCommunityRelease(releases, runner, platform);
        var tag = JsonText(release, "tag_name");
        if (tag.Length == 0) throw new InvalidOperationException("the latest release has no tag.");

        var updateUrl = runner == CnfRunner.Community ? CommunityUpdateUrl(release, url) : null;
        return new CnfRelease(tag, url, updateUrl);
    }

    /// <summary>Releases arrive newest first. Use a prerelease only if no stable build matches the platform.</summary>
    internal static (JsonElement Release, string Url) SelectCommunityRelease(JsonElement releases, CnfRunner runner, string platform)
    {
        if (releases.ValueKind != JsonValueKind.Array)
            throw new InvalidOperationException("no release has a downloadable zip.");

        (JsonElement Release, string Url)? fallback = null;
        foreach (var release in releases.EnumerateArray())
        {
            var url = CommunityDownloadUrl(runner, release, platform);
            if (url.Length == 0) continue;

            var prerelease = release.TryGetProperty("prerelease", out var flag) && flag.ValueKind == JsonValueKind.True;
            if (!prerelease) return (release, url);
            fallback ??= (release, url);
        }

        return fallback ?? throw new InvalidOperationException("no release has a downloadable zip.");
    }

    /// <summary>Use the release file name to match each FULL asset to its UPDATE asset.</summary>
    private static string CommunityFileName(string url) =>
        Uri.UnescapeDataString(Path.GetFileName(new Uri(url).LocalPath));
}
