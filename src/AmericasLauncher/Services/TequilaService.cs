using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading.Tasks;

namespace AmericasLauncher.Services;

/// <summary>
/// Tequila (github.com/recompdev/tequila): the portable release zip is unpacked into %LocalAppData%\tequila.
/// Its root holds launch.exe; the runner's own files live in runner\ (bin, cache, data, logs).
/// The game folder is written to runner\game_dir.txt, and launch.exe reads it at each start.
/// </summary>
public static class TequilaService
{
    public const string Repo = "recompdev/tequila";

    // The handler answers from GitHub's release pages when the API's request limit is used up.
    private static readonly HttpClient Http = new(new GitHubRateLimitHandler()) { Timeout = TimeSpan.FromMinutes(15) };

    /// <summary>Set from Settings. Empty = %LocalAppData%\tequila.</summary>
    public static string BaseFolder { get; set; } = "";

    public static string Dir => string.IsNullOrWhiteSpace(BaseFolder)
        ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "tequila")
        : BaseFolder;

    public static string RunnerDir => Path.Combine(Dir, "runner");
    public static string BinDir => Path.Combine(RunnerDir, "bin");
    /// <summary>Tequila's mods folder. The Universal MFG-Unlocker DLL lives here, directly, with no sub-folder.</summary>
    public static string ModsDir => Path.Combine(RunnerDir, "mods");
    public static string MfgDll => Path.Combine(ModsDir, "MFGUnlocker.dll");
    public static string LauncherExe => Path.Combine(Dir, "launch.exe");
    public static string GameDirFile => Path.Combine(RunnerDir, "game_dir.txt");
    private static string StatePath => Path.Combine(Dir, "tequila.json");

    public static bool IsInstalled => File.Exists(LauncherExe);

    /// <summary>The runtime files Tequila uses. Their paths are under runner\bin, as Tequila reads them.</summary>
    public static readonly (string Key, string Label)[] Runtimes = MiniXsService.Runtimes;

    public sealed record Release(string Tag, bool PreRelease, string? AssetUrl, string? AssetDigest);

    public sealed class State
    {
        public string? Tag { get; set; }
        /// <summary>"stable": Install Stable, checks stable releases only. "select": a version picked in Select Version.</summary>
        public string Channel { get; set; } = "stable";
        public bool SeriesS { get; set; } = true;
    }

    public static State LoadState()
    {
        try
        {
            if (File.Exists(StatePath)) return JsonSerializer.Deserialize<State>(File.ReadAllText(StatePath)) ?? new State();
        }
        catch (JsonException) { }
        catch (IOException) { }
        return new State();
    }

    public static void SaveState(State state)
    {
        Directory.CreateDirectory(Dir);
        File.WriteAllText(StatePath, JsonSerializer.Serialize(state));
    }

    /// <summary>Lists the releases with their portable zip. Releases without that zip are left out.</summary>
    public static async Task<List<Release>> GetReleasesAsync()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"https://api.github.com/repos/{Repo}/releases?per_page=50");
        request.Headers.UserAgent.ParseAdd("AmericasLauncher");
        request.Headers.Accept.ParseAdd("application/vnd.github+json");
        using var response = await Http.SendAsync(request);
        response.EnsureSuccessStatusCode();
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var list = new List<Release>();
        foreach (var r in doc.RootElement.EnumerateArray())
        {
            if (r.GetProperty("draft").GetBoolean()) continue;
            var tag = r.GetProperty("tag_name").GetString() ?? "";
            string? url = null, digest = null;
            foreach (var asset in r.GetProperty("assets").EnumerateArray())
            {
                var name = asset.GetProperty("name").GetString() ?? "";
                if (!name.StartsWith("TEQUILA-", StringComparison.OrdinalIgnoreCase) || !name.EndsWith("-portable-windows-x64.zip", StringComparison.OrdinalIgnoreCase)) continue;
                url = asset.GetProperty("browser_download_url").GetString();
                digest = asset.TryGetProperty("digest", out var d) ? d.GetString() : null;
                break;
            }
            if (url == null) continue;
            list.Add(new Release(tag, r.GetProperty("prerelease").GetBoolean(), url, digest));
        }
        return list;
    }

    /// <summary>
    /// Unpacks one release into the Tequila folder. The zip's SHA-256 must match the digest GitHub reports for the asset;
    /// a release without that digest is refused. The runner's own runner\game_dir.txt is kept when it exists.
    /// </summary>
    public static async Task InstallAsync(Release release, string gameFolder, Action<string> status)
    {
        if (string.IsNullOrEmpty(release.AssetUrl)) throw new IOException($"Tequila {release.Tag} has no portable zip.");
        if (string.IsNullOrEmpty(release.AssetDigest) || !release.AssetDigest.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase))
            throw new IOException($"Tequila {release.Tag} has no SHA-256 digest on GitHub, so it was not installed.");
        var expected = release.AssetDigest["sha256:".Length..];

        Directory.CreateDirectory(Dir);
        var zipPath = Path.Combine(Path.GetTempPath(), $"tequila-{Guid.NewGuid():N}.zip");
        try
        {
            status($"Downloading Tequila {release.Tag}...");
            await using (var stream = await Http.GetStreamAsync(release.AssetUrl))
            await using (var file = File.Create(zipPath))
                await stream.CopyToAsync(file);

            using (var check = File.OpenRead(zipPath))
            {
                var actual = Convert.ToHexString(SHA256.HashData(check));
                if (!actual.Equals(expected, StringComparison.OrdinalIgnoreCase))
                    throw new IOException($"Tequila {release.Tag} failed its SHA-256 check.");
            }

            status($"Unpacking Tequila {release.Tag}...");
            ExtractKeepingGameDir(zipPath, Dir);
        }
        finally
        {
            try { File.Delete(zipPath); } catch (IOException) { }
        }

        // Every install or update tells launch.exe where the game is. The folder comes from Settings.
        if (!string.IsNullOrWhiteSpace(gameFolder)) WriteGameDir(gameFolder);

        var state = LoadState();
        state.Tag = release.Tag;
        SaveState(state);
        status($"Tequila {release.Tag} is in {Dir}.");
    }

    /// <summary>
    /// Zip entries are extracted only inside the target folder; an entry that would leave it is refused.
    /// The release zip does not contain game_dir.txt, so an existing one is left as it is.
    /// </summary>
    private static void ExtractKeepingGameDir(string zipPath, string target)
    {
        var root = Path.GetFullPath(target) + Path.DirectorySeparatorChar;
        using var archive = ZipFile.OpenRead(zipPath);
        foreach (var entry in archive.Entries)
        {
            var dest = Path.GetFullPath(Path.Combine(target, entry.FullName));
            if (!dest.StartsWith(root, StringComparison.OrdinalIgnoreCase))
                throw new IOException($"Tequila zip entry leaves its folder: {entry.FullName}");
            if (string.IsNullOrEmpty(entry.Name))
            {
                Directory.CreateDirectory(dest);
                continue;
            }
            Directory.CreateDirectory(Path.GetDirectoryName(dest)!);
            entry.ExtractToFile(dest, overwrite: true);
        }
    }

    /// <summary>Writes the game folder launch.exe reads. An empty folder removes the file.</summary>
    public static void WriteGameDir(string gameFolder)
    {
        var folder = gameFolder.Trim().Trim('"');
        if (folder.Length == 0)
        {
            if (File.Exists(GameDirFile)) File.Delete(GameDirFile);
            return;
        }
        Directory.CreateDirectory(RunnerDir);
        File.WriteAllText(GameDirFile, folder + "\r\n");
    }

    /// <summary>The newest release to offer. Stable installs look at stable releases only; any other install looks at all of them.</summary>
    public static Release? FindUpdate(IEnumerable<Release> releases, string? installedTag, string channel)
    {
        if (string.IsNullOrEmpty(installedTag)) return null;
        var best = releases
            .Where(r => channel != "stable" || !r.PreRelease)
            .OrderByDescending(r => r.Tag, Comparer<string>.Create(CompareVersions))
            .FirstOrDefault();
        return best != null && CompareVersions(best.Tag, installedTag) > 0 ? best : null;
    }

    public static Release? LatestStable(IEnumerable<Release> releases) =>
        releases.Where(r => !r.PreRelease).OrderByDescending(r => r.Tag, Comparer<string>.Create(CompareVersions)).FirstOrDefault();

    /// <summary>Semantic version order: v3.2.1 is newer than v3.2.1-rc.5, and rc.5 is newer than rc.1.</summary>
    public static int CompareVersions(string a, string b)
    {
        var (coreA, preA) = SplitVersion(a);
        var (coreB, preB) = SplitVersion(b);
        for (int i = 0; i < Math.Max(coreA.Length, coreB.Length); i++)
        {
            int x = i < coreA.Length ? coreA[i] : 0;
            int y = i < coreB.Length ? coreB[i] : 0;
            if (x != y) return x.CompareTo(y);
        }
        if (preA.Length == 0 && preB.Length == 0) return 0;
        if (preA.Length == 0) return 1;
        if (preB.Length == 0) return -1;
        for (int i = 0; i < Math.Min(preA.Length, preB.Length); i++)
        {
            int c = ComparePreReleaseId(preA[i], preB[i]);
            if (c != 0) return c;
        }
        return preA.Length.CompareTo(preB.Length);
    }

    private static (int[] Core, string[] Pre) SplitVersion(string tag)
    {
        var t = tag.TrimStart('v', 'V');
        int dash = t.IndexOf('-');
        var corePart = dash < 0 ? t : t[..dash];
        var prePart = dash < 0 ? "" : t[(dash + 1)..];
        var core = corePart.Split('.').Select(p => int.TryParse(p, out var n) ? n : 0).ToArray();
        var pre = prePart.Length == 0 ? Array.Empty<string>() : prePart.Split('.');
        return (core, pre);
    }

    private static int ComparePreReleaseId(string x, string y)
    {
        bool nx = int.TryParse(x, out var ix), ny = int.TryParse(y, out var iy);
        if (nx && ny) return ix.CompareTo(iy);
        if (nx) return -1;
        if (ny) return 1;
        return string.CompareOrdinal(x, y);
    }

    /// <summary>Starts the game through launch.exe. The console flag follows the Series S / Series X switch.</summary>
    public static ProcessStartInfo PlayStartInfo(bool seriesS)
    {
        return new ProcessStartInfo(LauncherExe, seriesS ? "--series-s" : "--series-x")
        {
            UseShellExecute = false,
            WorkingDirectory = Dir,
        };
    }
}
