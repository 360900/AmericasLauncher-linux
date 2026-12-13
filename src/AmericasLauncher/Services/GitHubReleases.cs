// SPDX-License-Identifier: GPL-2.0-only
using System.Text.Json;

namespace AmericasLauncher.Services;

/// <summary>
/// The releases of a runner's GitHub repository, and which file of a release the launcher can install: a Windows
/// zip or exe. Used for Custom Runners, so a repository that publishes ready-made builds needs no build.
/// </summary>
public static class GitHubReleases
{
    public sealed record Asset(string Name, string Url, long Size);

    /// <summary>One published release. <see cref="Usable"/> is its file the launcher would install, or null.</summary>
    public sealed record Release(string Tag, bool Prerelease, Asset? Usable);

    /// <summary>
    /// Every published release (pre-releases included, drafts left out), newest first. Empty for a URL that is not a
    /// GitHub repository. Throws on network errors.
    /// </summary>
    public static async Task<IReadOnlyList<Release>> ListAsync(string gitUrl, CancellationToken ct = default)
    {
        var repo = VodkaSource.RepoPath(gitUrl);
        if (repo == null) return Array.Empty<Release>();
        var repoName = repo[(repo.IndexOf('/') + 1)..];
        var json = await VodkaSource.Http.GetStringAsync($"https://api.github.com/repos/{repo}/releases?per_page=50", ct);
        using var doc = JsonDocument.Parse(json);
        var list = new List<Release>();
        if (doc.RootElement.ValueKind != JsonValueKind.Array) return list;
        foreach (var r in doc.RootElement.EnumerateArray())
        {
            if (r.TryGetProperty("draft", out var draft) && draft.ValueKind == JsonValueKind.True) continue;
            var tag = Text(r, "tag_name");
            if (tag.Length == 0) continue;
            var pre = r.TryGetProperty("prerelease", out var p) && p.ValueKind == JsonValueKind.True;
            var assets = new List<Asset>();
            if (r.TryGetProperty("assets", out var a) && a.ValueKind == JsonValueKind.Array)
                foreach (var asset in a.EnumerateArray())
                {
                    var size = asset.TryGetProperty("size", out var s) && s.TryGetInt64(out var n) ? n : 0;
                    assets.Add(new Asset(Text(asset, "name"), Text(asset, "browser_download_url"), size));
                }
            list.Add(new Release(tag, pre, PickAsset(assets, repoName)));
        }
        return list;
    }

    /// <summary>
    /// The release "Install latest release" installs: the newest stable release with a usable file. With
    /// <paramref name="includePrerelease"/> (or when the repository has only pre-releases) the newest of any kind.
    /// </summary>
    public static Release? Latest(IReadOnlyList<Release> releases, bool includePrerelease = false)
    {
        var usable = releases.Where(r => r.Usable != null).ToList();
        return includePrerelease
            ? usable.FirstOrDefault()
            : usable.FirstOrDefault(r => !r.Prerelease) ?? usable.FirstOrDefault();
    }

    /// <summary>Words in a file name that mean it is not the Windows program.</summary>
    private static readonly string[] Unusable =
    {
        "linux", "macos", "darwin", "osx", "-mac", "_mac", "arm64", "aarch64", "android", "ios",
        "source", "-src", "_src", "symbols", "pdb", "debug", "dsym", "sha256", "checksum"
    };

    /// <summary>
    /// The release file to install: a .zip or .exe for Windows. A full package wins over an update / patch zip, a
    /// Windows / x64 one over others, a zip over a bare exe; the largest of equals. Null when none fits.
    /// </summary>
    public static Asset? PickAsset(IEnumerable<Asset> assets, string repoName = "")
    {
        Asset? best = null;
        var bestScore = int.MinValue;
        foreach (var a in assets)
        {
            if (a.Url.Length == 0) continue;
            var name = a.Name.ToLowerInvariant();
            var zip = name.EndsWith(".zip");
            if (!zip && !name.EndsWith(".exe")) continue;
            if (Unusable.Any(name.Contains)) continue;
            if (name.Contains("setup") || name.Contains("installer") || name.StartsWith("vc_redist")) continue;

            var score = 0;
            if (name.Contains("full")) score += 4;
            if (name.Contains("update") || name.Contains("patch") || name.Contains("delta")) score -= 6;
            if (name.Contains("win")) score += 2;
            if (name.Contains("x64") || name.Contains("x86_64") || name.Contains("amd64") || name.Contains("win64")) score += 1;
            if (repoName.Length > 0 && name.StartsWith(repoName.ToLowerInvariant())) score += 1;
            if (zip) score += 1;
            if (score > bestScore || (score == bestScore && a.Size > best!.Size))
            {
                best = a;
                bestScore = score;
            }
        }
        return best;
    }

    private static string Text(JsonElement el, string name) =>
        el.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";
}
