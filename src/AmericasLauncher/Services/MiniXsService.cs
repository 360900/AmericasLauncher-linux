using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading.Tasks;

namespace AmericasLauncher.Services;

/// <summary>
/// MiniXS (github.com/Androtim/MiniXS): a standalone CLI, MiniXS.exe, kept in %LocalAppData%\minixs. Releases come from
/// GitHub; each one ships MiniXS.exe and MiniXS.exe.sha256, and the download is checked against that hash.
/// </summary>
public static class MiniXsService
{
    public const string Repo = "Androtim/MiniXS";

    /// <summary>The runtime components MiniXS uses, with the names of the user's list. They come from Vodka's runtime script.</summary>
    public static readonly (string Key, string Label)[] Runtimes =
    {
        ("D3D12", "Direct3D Agility SDK (Mandatory)"),
        ("DLSS", "Nvidia DLSS"),
        ("DLSSINT8", "DLSS INT8 Accelerator"),
        ("Streamline", "Nvidia Streamline"),
        ("MFG", "Universal MFG-Unlocker"),
        ("FSR", "AMD FidelityFX SDK"),
        ("XeSS", "Intel XeSS SDK"),
    };

    // The handler answers from GitHub's release pages when the API's request limit is used up.
    private static readonly HttpClient Http = new(new GitHubRateLimitHandler()) { Timeout = TimeSpan.FromMinutes(10) };

    /// <summary>The folder MiniXS is kept in (a minixs folder inside it). Empty = %LocalAppData%. Set from Settings and Folders' Move folder.</summary>
    public static string BaseFolder { get; set; } = "";

    /// <summary>A MiniXS folder the player already had; it wins over BaseFolder.</summary>
    public static string LinkedDir { get; set; } = "";

    public static string Dir => LinkedDir != "" ? LinkedDir : Path.Combine(
        string.IsNullOrWhiteSpace(BaseFolder) ? Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) : BaseFolder,
        "minixs");
    public static string Exe => Path.Combine(Dir, "MiniXS.exe");
    private static string StatePath => Path.Combine(Dir, "minixs.json");

    public static bool IsInstalled => File.Exists(Exe);

    public sealed record Release(string Tag, bool PreRelease);

    public sealed class State
    {
        public string? Tag { get; set; }
        /// <summary>"stable": Install Stable, checks stable releases only. "select": a version picked in Select Version, checks all releases.</summary>
        public string Channel { get; set; } = "stable";
        public string GameExe { get; set; } = "";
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
            list.Add(new Release(r.GetProperty("tag_name").GetString() ?? "", r.GetProperty("prerelease").GetBoolean()));
        }
        return list;
    }

    /// <summary>Downloads MiniXS.exe of one release into the MiniXS folder, after its SHA-256 matches the release's .sha256.</summary>
    public static async Task InstallAsync(string tag, Action<string> status)
    {
        Directory.CreateDirectory(Dir);
        var baseUrl = $"https://github.com/{Repo}/releases/download/{Uri.EscapeDataString(tag)}/";
        var expected = (await Http.GetStringAsync(baseUrl + "MiniXS.exe.sha256"))
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)[0];

        status($"Downloading MiniXS {tag}...");
        var part = Exe + ".part";
        await using (var stream = await Http.GetStreamAsync(baseUrl + "MiniXS.exe"))
        await using (var file = File.Create(part))
            await stream.CopyToAsync(file);

        using (var check = File.OpenRead(part))
        {
            var actual = Convert.ToHexString(SHA256.HashData(check));
            if (!actual.Equals(expected, StringComparison.OrdinalIgnoreCase))
            {
                File.Delete(part);
                throw new IOException($"MiniXS.exe {tag} failed its SHA-256 check.");
            }
        }
        File.Move(part, Exe, overwrite: true);
        status($"MiniXS {tag} is in {Dir}.");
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

    /// <summary>Semantic version order: v2.1.0 is newer than v2.1.0-rc.5, and rc.5 is newer than rc.1.</summary>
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

    /// <summary>The arguments of Play: Series S adds --series-s; Series X leaves it out.</summary>
    public static string PlayArguments(string gameExe, bool seriesS) =>
        $"play \"{gameExe}\"{(seriesS ? " --series-s" : "")} --dlss quality --fps 60";

    /// <summary>Creates the NVIDIA shader heap profile, in its own elevated console window (the shader heap is 2048 or 1024 MiB).</summary>
    public static void NvProfile(int megabytes)
    {
        var psi = new ProcessStartInfo("cmd.exe", $"/k \"\"{Exe}\" nv-profile --mb {megabytes} --exe MiniXS.exe\"")
        {
            UseShellExecute = true,
            WorkingDirectory = Dir,
            Verb = "runas",
        };
        Process.Start(psi);
    }
}
