using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading.Tasks;

namespace AmericasLauncher.Services;

/// <summary>
/// Tequila (github.com/recompdev/tequila): the release's tequila-win64.zip is unpacked into %LocalAppData%\tequila-n.
/// Play starts tequila.exe directly. Its data, shader cache, runtimes and mods all live in that folder, and
/// tequila-launcher.exe (the runner's own window) is kept in portable mode there, so both use the same files.
/// NVIDIA RTX only.
/// </summary>
public static class TequilaService
{
    public const string Repo = "recompdev/tequila";

    // The handler answers from GitHub's release pages when the API's request limit is used up.
    private static readonly HttpClient Http = new(new GitHubRateLimitHandler()) { Timeout = TimeSpan.FromMinutes(15) };

    /// <summary>Set from Settings. Empty = %LocalAppData%\tequila-n.</summary>
    public static string BaseFolder { get; set; } = "";

    public static string Dir => string.IsNullOrWhiteSpace(BaseFolder)
        ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "tequila-n")
        : BaseFolder;

    public const string AssetName = "tequila-win64.zip";
    private const string GameExeName = "game_scarlett_master.exe";

    public static string DataDir => Path.Combine(Dir, "data");
    public static string CacheDir => Path.Combine(Dir, "cache");
    /// <summary>Tequila loads mods from the mods folder beside tequila.exe.</summary>
    public static string ModsDir => Path.Combine(Dir, "mods");
    public static string EngineExe => Path.Combine(Dir, "tequila.exe");
    public static string OwnLauncherExe => Path.Combine(Dir, "tequila-launcher.exe");
    public static string RuntimeScriptPath => Path.Combine(Dir, "scripts", "get-runtimes.ps1");
    private static string PortableMarker => Path.Combine(Dir, "tequila-portable.txt");
    private static string StatePath => Path.Combine(Dir, "tequila.json");

    public static bool IsInstalled => File.Exists(EngineExe);

    /// <summary>One component of the release's scripts/get-runtimes.ps1, with a file that shows it is there.</summary>
    public sealed record Runtime(string Key, string Label, string Marker, bool Optional = false);

    public static readonly Runtime[] Runtimes =
    {
        new("D3D12", "Direct3D 12 Agility SDK", @"D3D12\D3D12Core.dll"),
        new("DLSS", "NVIDIA DLSS", @"dlss\nvngx_dlss.dll"),
        new("DLSSRR", "NVIDIA DLSS Ray Reconstruction", @"dlss\nvngx_dlssd.dll"),
        new("Streamline", "NVIDIA Streamline", @"streamline\sl.interposer.dll"),
        new("MFG", "Universal MFG-Unlocker", @"mfg\MFGUnlocker.dll"),
        new("FSR", "AMD FidelityFX", @"fsr\amd_fidelityfx_loader_dx12.dll"),
        new("XeSS", "Intel XeSS", @"xess\libxess.dll"),
        new("SDL3", "SDL3", "SDL3.dll"),
        new("DLSSINT8", "DLSS INT8 Accelerator (optional)", @"dlss-int8\dlssg_sm86.dll", Optional: true),
    };

    public static bool HasRuntime(Runtime runtime) => File.Exists(Path.Combine(Dir, runtime.Marker));

    public sealed record Release(string Tag, bool PreRelease, string? AssetUrl, string? AssetDigest);

    public sealed class State
    {
        public string? Tag { get; set; }
        /// <summary>"stable": Install Stable, checks stable releases only. "select": a version picked in Select Version.</summary>
        public string Channel { get; set; } = "stable";
        /// <summary>Series X from 12 GB-class cards, as Tequila's own launcher starts.</summary>
        public bool SeriesS { get; set; } = !(HardwareDetect.Current.Gpu.DedicatedMb >= 11_000);
        public bool Native { get; set; }
        public string Resolution { get; set; } = "default";
        public bool SkipIntro { get; set; } = true;
        public bool Vsync { get; set; }
        public bool PerfOverlay { get; set; }
        public bool Trophies { get; set; } = true;
        public bool WeatherFix { get; set; } = true;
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
                if (!name.Equals(AssetName, StringComparison.OrdinalIgnoreCase)) continue;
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
    /// a release without that digest is refused. The zip holds no data, cache, runtime or mod files, so those stay.
    /// </summary>
    public static async Task InstallAsync(Release release, Action<string> status)
    {
        if (string.IsNullOrEmpty(release.AssetUrl)) throw new IOException($"Tequila {release.Tag} has no {AssetName}.");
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
            Extract(zipPath, Dir);
        }
        finally
        {
            try { File.Delete(zipPath); } catch (IOException) { }
        }

        if (!IsInstalled) throw new IOException($"Tequila {release.Tag} did not contain tequila.exe.");
        PrepareFolder();

        var state = LoadState();
        state.Tag = release.Tag;
        SaveState(state);
        status($"Tequila {release.Tag} is in {Dir}.");
    }

    /// <summary>Zip entries are extracted only inside the target folder; an entry that would leave it is refused.</summary>
    private static void Extract(string zipPath, string target)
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

    /// <summary>
    /// The data, cache and mods folders, and the marker that keeps tequila-launcher.exe in this folder. The first
    /// time, the saves and settings of the old Tequila (%LocalAppData%\tequila\runner\data) are copied over; the
    /// originals stay where they are.
    /// </summary>
    public static void PrepareFolder()
    {
        var old = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "tequila", "runner", "data");
        if (string.IsNullOrWhiteSpace(BaseFolder) && !Directory.Exists(DataDir) && Directory.Exists(old))
        {
            // Copied beside first, so that a copy that stops half way is tried again.
            var part = DataDir + ".part";
            if (Directory.Exists(part)) Directory.Delete(part, recursive: true);
            foreach (var file in Directory.EnumerateFiles(old, "*", SearchOption.AllDirectories))
            {
                var dest = Path.Combine(part, Path.GetRelativePath(old, file));
                Directory.CreateDirectory(Path.GetDirectoryName(dest)!);
                File.Copy(file, dest);
            }
            if (Directory.Exists(part)) Directory.Move(part, DataDir);
        }
        Directory.CreateDirectory(DataDir);
        Directory.CreateDirectory(CacheDir);
        Directory.CreateDirectory(ModsDir);
        if (!File.Exists(PortableMarker)) File.WriteAllText(PortableMarker, "");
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

    /// <summary>
    /// Every folder tequila.exe and tequila-launcher.exe read from the environment, all inside the Tequila folder.
    /// A null value removes a variable inherited from AL's own environment.
    /// </summary>
    public static Dictionary<string, string?> PathEnvironment(string gameFolder)
    {
        string In(params string[] parts) => Path.Combine(parts.Prepend(Dir).ToArray());
        string? IfFile(string path) => File.Exists(path) ? path : null;
        return new Dictionary<string, string?>
        {
            ["LARP_GAME_DIR"] = string.IsNullOrWhiteSpace(gameFolder) ? null : CleanFolder(gameFolder),
            ["LARP_DATA_DIR"] = DataDir,
            ["LARP_CACHE_DIR"] = CacheDir,
            ["LARP_DLSS_PATH"] = In("dlss"),
            ["LARP_FSR_PATH"] = In("fsr"),
            ["LARP_XESS_PATH"] = In("xess"),
            ["LARP_STREAMLINE_DIR"] = IfFile(In("streamline", "sl.interposer.dll")) is null ? null : In("streamline"),
            ["LARP_DLSS_INT8_DIR"] = In("dlss-int8"),
            ["LARP_SHADER_REPLACE"] = Directory.Exists(In("shader-replace")) ? In("shader-replace") : null,
            ["LARP_MODS_DIR"] = ModsDir,
            ["LARP_MNK_BINDINGS"] = IfFile(In("bindings.ini")),
        };
    }

    private static string CleanFolder(string folder) => folder.Trim().Trim('"');

    /// <summary>The game executable in the Game Folder, or in its game sub-folder.</summary>
    public static string GameExe(string gameFolder)
    {
        var folder = CleanFolder(gameFolder);
        var direct = Path.Combine(folder, GameExeName);
        var nested = Path.Combine(folder, "game", GameExeName);
        return !File.Exists(direct) && File.Exists(nested) ? nested : direct;
    }

    /// <summary>The arguments and environment of one start, as Tequila's own launcher builds them.</summary>
    public static (string Arguments, Dictionary<string, string?> Environment) PlayStart(State state, string gameFolder)
    {
        var env = PathEnvironment(gameFolder);
        var settings = TequilaSettings.Load();
        var generator = settings.GetValueOrDefault("frame_generator", "default");
        var generation = settings.GetValueOrDefault("frame_generation", "default");
        var mfg = Path.Combine(Dir, "mfg", "MFGUnlocker.dll");
        var xessFg = generator == "xess" && generation is "2x" or "3x" or "4x";

        env["LARP_LOG"] = "info";
        env["NO_COLOR"] = "1";
        env["LARP_RT"] = "hardware";
        env["LARP_MIP_BIAS"] = "stable";
        env["LARP_ENGINE"] = state.Native ? "native" : "classic";
        env["LARP_RESOLUTION"] = state.Resolution == "default" ? null : state.Resolution;
        env["LARP_ULTRAWIDE"] = IsUltrawide(state.Resolution) ? "1" : null;
        env["LARP_XESS_FG"] = xessFg ? generation[..1] : null;
        env["LARP_MFG_UNLOCKER"] = !xessFg && env["LARP_STREAMLINE_DIR"] != null && File.Exists(mfg) ? mfg : null;
        env["LARP_SUBRENDER_WORKERS"] = "auto";
        env["LARP_LAZY_PIPELINES"] = "0";
        env["LARP_PERF_OVERLAY"] = state.PerfOverlay ? "1" : "0";
        env["LARP_VSYNC"] = state.Vsync ? "1" : null;
        env["LARP_ACHIEVEMENTS"] = state.Trophies ? "1" : null;
        env["LARP_WEATHER_FIX"] = state.WeatherFix ? "1" : "0";
        env["LARP_DS_SPEAKER"] = "0";

        var args = $"run \"{GameExe(gameFolder)}\" --execute --console {(state.SeriesS ? "series-s" : "series-x")} --"
            + (state.SkipIntro ? " -skipToIIS" : "");
        return (args, env);
    }

    private static bool IsUltrawide(string resolution)
    {
        var parts = resolution.Split('x');
        return parts.Length == 2 && int.TryParse(parts[0], out var w) && int.TryParse(parts[1], out var h)
            && h > 0 && (double)w / h > 2.0;
    }
}
