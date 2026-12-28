// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// JF PC Native Controls (git.gtahub.st/jfmmm/jf-pc-native-controls, a Forgejo host): native keyboard and mouse for the
/// Xbox Series build 1.0.2.1. The release zip holds mods\native_input.dll, which goes into the runner's mods folder.
/// Some runners read an env.ini beside their mods folder; the launcher keeps that file as env-old.ini while the mod is
/// installed and puts it back when the mod is removed.
/// </summary>
public static class JfPcNativeControlsService
{
    public const string RepoUrl = "https://git.gtahub.st/jfmmm/jf-pc-native-controls";
    private const string ApiList = "https://git.gtahub.st/api/v1/repos/jfmmm/jf-pc-native-controls/releases?limit=10";

    /// <summary>The first line of an env.ini the launcher wrote. A file without it is the player's own.</summary>
    public const string EnvMarker = "# jf-pc-native-controls: written by AmericasLauncher. Your own file is kept as env-old.ini.";

    /// <summary>The env.ini lines the mod needs (LARP-style runners). They are written only where the runner uses env.ini.</summary>
    public static readonly string[] EnvLines =
    [
        "LARP_CONTROLS = pad",
        "LARP_MAP_MOUSE = 0",
        "LARP_PROMPTS = xbox",
        "LARP_VEHICLE_AUTO_CENTER = on",
    ];

    private static readonly Regex ZipAsset = new(@"^jf-pc-native-controls-.+\.zip$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    private static readonly Regex SumsAsset = new(@"^SHA256SUMS\.txt$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    private static readonly Regex HashLine = new(@"^\s*([0-9a-fA-F]{64})\s+\*?(.+?)\s*$", RegexOptions.CultureInvariant);

    private static readonly HttpClient Http = CreateClient();

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromMinutes(10) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("AmericasLauncher");
        return client;
    }

    private static string LocalApp => Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

    /// <summary>Where the downloads are kept while they are checked and copied.</summary>
    public static string Root => Path.Combine(LocalApp, "AmericasLauncher", "jf-pc-native-controls");

    /// <summary>The newest non-draft, non-prerelease release with its zip and, when the release has one, its SHA-256 list.</summary>
    public sealed record Release(string Tag, string ZipName, string ZipUrl, string? SumsUrl);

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
            string? zipName = null, zipUrl = null, sums = null;
            foreach (var asset in rel.GetProperty("assets").EnumerateArray())
            {
                var name = asset.GetProperty("name").GetString() ?? "";
                var url = asset.GetProperty("browser_download_url").GetString() ?? "";
                if (!url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) continue;
                if (ZipAsset.IsMatch(name)) { zipName = name; zipUrl = url; }
                else if (SumsAsset.IsMatch(name)) sums = url;
            }
            if (zipName != null && zipUrl != null)
                return new Release(tag, zipName, zipUrl, sums);
        }
        throw new InvalidOperationException("No JF PC Native Controls release with a zip was found.");
    }

    /// <summary>
    /// Downloads the release zip, checks it against the release's SHA-256 list, and returns the path of its
    /// mods\native_input.dll. Throws <see cref="UnverifiedReleaseException"/> when there is no list and
    /// <paramref name="allowUnverified"/> is false.
    /// </summary>
    public static async Task<string> PrepareAsync(Release release, bool allowUnverified, CancellationToken ct = default)
    {
        var dir = Path.Combine(Root, Sanitize(release.Tag));
        var pkg = Path.Combine(dir, "package");
        var ready = FindDll(pkg);
        if (ready != null) return ready;

        Directory.CreateDirectory(dir);
        var zip = Path.Combine(dir, release.ZipName);
        using (var resp = await Http.GetAsync(release.ZipUrl, HttpCompletionOption.ResponseHeadersRead, ct))
        {
            resp.EnsureSuccessStatusCode();
            await using var fs = File.Create(zip);
            await resp.Content.CopyToAsync(fs, ct);
        }

        if (release.SumsUrl != null)
        {
            var sums = await Http.GetStringAsync(release.SumsUrl, ct);
            var expected = ExpectedHash(sums, release.ZipName);
            string actual;
            using (var fs = File.OpenRead(zip)) actual = Convert.ToHexString(SHA256.HashData(fs));
            if (expected == null || !string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase))
            {
                File.Delete(zip);
                throw new InvalidOperationException($"{release.ZipName} does not match the release's SHA-256 list. The download was not used.");
            }
        }
        else if (!allowUnverified)
        {
            File.Delete(zip);
            throw new UnverifiedReleaseException();
        }

        if (Directory.Exists(pkg)) Directory.Delete(pkg, true);
        ZipFile.ExtractToDirectory(zip, pkg);
        File.Delete(zip);

        return FindDll(pkg)
            ?? throw new InvalidOperationException("mods\\native_input.dll was not found in the zip.");
    }

    private static string? FindDll(string folder)
    {
        if (!Directory.Exists(folder)) return null;
        return Directory.EnumerateFiles(folder, "native_input.dll", SearchOption.AllDirectories)
            .FirstOrDefault(f => Path.GetFileName(Path.GetDirectoryName(f)) is { } parent
                                 && parent.Equals("mods", StringComparison.OrdinalIgnoreCase));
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

    // ---- files in a runner folder -------------------------------------------------------------------------------------

    /// <summary>The mod's DLL in a mods folder, when it is there.</summary>
    public static bool DllInstalled(string modsFolder) => File.Exists(Path.Combine(modsFolder, "native_input.dll"));

    /// <summary>Copies the DLL into the mods folder. The mod's own settings folder (native-input) is not touched.</summary>
    public static void CopyDll(string dllSource, string modsFolder)
    {
        Directory.CreateDirectory(modsFolder);
        File.Copy(dllSource, Path.Combine(modsFolder, "native_input.dll"), true);
    }

    public static bool IsOurEnv(string envPath)
    {
        if (!File.Exists(envPath)) return false;
        using var reader = new StreamReader(envPath, Encoding.UTF8, true);
        return reader.ReadLine()?.Trim() == EnvMarker;
    }

    /// <summary>
    /// Puts the mod's env.ini in the runner folder. The player's own env.ini is moved to env-old.ini first. If an
    /// env-old.ini is already there, the current env.ini is kept under a time-stamped name instead, so nothing is lost.
    /// Returns a line for the log.
    /// </summary>
    public static string ApplyEnv(string runnerFolder)
    {
        var env = Path.Combine(runnerFolder, "env.ini");
        var old = Path.Combine(runnerFolder, "env-old.ini");
        string note;
        if (IsOurEnv(env))
            note = "env.ini already has the mod's lines";
        else if (File.Exists(env))
        {
            if (!File.Exists(old))
            {
                File.Move(env, old);
                note = "your env.ini is kept as env-old.ini";
            }
            else
            {
                var stamped = Path.Combine(runnerFolder, $"env-old-{DateTime.Now:yyyyMMddHHmmss}.ini");
                File.Move(env, stamped);
                note = $"your env.ini is kept as {Path.GetFileName(stamped)} (env-old.ini already existed)";
            }
        }
        else note = "env.ini written";

        var lines = new List<string> { EnvMarker };
        lines.AddRange(EnvLines);
        File.WriteAllLines(env, lines, new UTF8Encoding(false));
        return note;
    }

    /// <summary>
    /// Undoes <see cref="ApplyEnv"/>: when env.ini is the mod's, it is replaced by env-old.ini if that exists, or removed.
    /// A file the player made since is left alone. Returns a line for the log, or null when nothing was done.
    /// </summary>
    public static string? RevertEnv(string runnerFolder)
    {
        var env = Path.Combine(runnerFolder, "env.ini");
        var old = Path.Combine(runnerFolder, "env-old.ini");
        if (!IsOurEnv(env)) return null;
        if (File.Exists(old))
        {
            File.Move(old, env, true);
            return "env-old.ini is back as env.ini";
        }
        File.Delete(env);
        return "env.ini removed (there was none before)";
    }

    /// <summary>Removes the DLL. The env.ini is reverted by the caller when the runner uses one.</summary>
    public static void DeleteDll(string modsFolder)
    {
        var dll = Path.Combine(modsFolder, "native_input.dll");
        if (File.Exists(dll)) File.Delete(dll);
    }
}
