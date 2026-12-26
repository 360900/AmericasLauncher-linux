// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// VIctory - Bogdy as a ready-made package, the way Darner is installed: the newest release tag that starts with "v"
/// (launcher-* tags are the launcher, not the game) is downloaded as its zip parts, joined, unpacked into
/// %LOCALAPPDATA%\VIctoryBogdy and played with that folder's PLAY.cmd. Nothing is built.
/// </summary>
internal static class BogdyPackage
{
    public const string ApiUrl = "https://git.victorybogdy.com/api/v1/repos/victory-bogdy/victory-bogdy/releases?limit=50";
    public const string Exe = "victory-amd.exe";
    public const string Play = "PLAY.cmd";
    public const string GameFolderFile = "game-folder.txt";
    public const string VersionFile = "installed-version.txt";

    /// <summary>The installed package's folder: the only thing that stays after an install.</summary>
    public static string Root => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VIctoryBogdy");

    public static string ExePath => Path.Combine(Root, Exe);

    /// <summary>The F10 menu's settings file (the Game Settings window reads and writes it).</summary>
    public static string SettingsIni => Path.Combine(Root, "data", "7952987A", "settings.ini");

    /// <summary>The tag of the installed package, or null when none is installed.</summary>
    public static string? InstalledTag
    {
        get
        {
            try
            {
                var path = Path.Combine(Root, VersionFile);
                if (!File.Exists(path)) return null;
                var tag = File.ReadAllText(path).Trim();
                return tag.Length == 0 ? null : tag;
            }
            catch (IOException) { return null; }
            catch (UnauthorizedAccessException) { return null; }
        }
    }

    public sealed record Asset(string Name, string Url, long Size);

    /// <summary>One release: its tag, the zip's file name and the zip's parts in order (one part for a single zip).</summary>
    public sealed record Release(string Tag, string ZipName, IReadOnlyList<Asset> Parts);

    /// <summary>Every release with a package, newest first. Launcher and other tags, drafts and releases without a zip are left out.</summary>
    public static async Task<IReadOnlyList<Release>> ListAsync(CancellationToken ct = default)
    {
        var json = await VodkaSource.Http.GetStringAsync(ApiUrl, ct);
        using var doc = JsonDocument.Parse(json);
        var list = new List<Release>();
        if (doc.RootElement.ValueKind != JsonValueKind.Array) return list;
        foreach (var r in doc.RootElement.EnumerateArray())
        {
            if (r.TryGetProperty("draft", out var draft) && draft.ValueKind == JsonValueKind.True) continue;
            var tag = Text(r, "tag_name");
            if (tag.Length < 2 || tag[0] != 'v' || !char.IsDigit(tag[1])) continue;
            var assets = new List<Asset>();
            if (r.TryGetProperty("assets", out var a) && a.ValueKind == JsonValueKind.Array)
                foreach (var asset in a.EnumerateArray())
                {
                    var size = asset.TryGetProperty("size", out var s) && s.TryGetInt64(out var n) ? n : 0;
                    assets.Add(new Asset(Text(asset, "name"), Text(asset, "browser_download_url"), size));
                }
            if (PartsOf(assets) is { } parts) list.Add(new Release(tag, parts.zip, parts.files));
        }
        return list;
    }

    /// <summary>The zip's parts (name.zip.001 ... .NNN, in order), or one single .zip file.</summary>
    internal static (string zip, IReadOnlyList<Asset> files)? PartsOf(IReadOnlyList<Asset> assets)
    {
        var numbered = new List<(Asset Asset, string Zip, int Index)>();
        foreach (var asset in assets)
        {
            var m = Regex.Match(asset.Name, @"^(.+\.zip)\.(\d{3})$", RegexOptions.IgnoreCase);
            if (m.Success) numbered.Add((asset, m.Groups[1].Value, int.Parse(m.Groups[2].Value)));
        }
        foreach (var group in numbered.GroupBy(x => x.Zip, StringComparer.OrdinalIgnoreCase))
        {
            var ordered = group.OrderBy(x => x.Index).ToList();
            if (ordered.Select((x, i) => x.Index == i + 1).All(ok => ok))
                return (group.Key, ordered.Select(x => x.Asset).ToList());
        }
        if (assets.FirstOrDefault(a => a.Name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)) is { } single)
            return (single.Name, new[] { single });
        return null;
    }

    /// <summary>
    /// Downloads the release's parts into a temporary folder under the launcher's runner folder, joins them into the zip,
    /// unpacks it and copies it into <see cref="Root"/>. Then writes the game folder and the installed tag, and deletes the
    /// temporary files. Files the player made (data, mods, game-folder.txt) are never overwritten or deleted.
    /// </summary>
    public static async Task InstallAsync(Release release, string gameFolder, Action<string> log, CancellationToken ct = default)
    {
        var work = Path.Combine(RunnerService.EffectiveRunnersRoot, "downloads", "victory-bogdy");
        try
        {
            if (Directory.Exists(work)) Directory.Delete(work, recursive: true);
            Directory.CreateDirectory(work);
            var zip = Path.Combine(work, release.ZipName);
            using (var output = new FileStream(zip, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                foreach (var part in release.Parts)
                {
                    var file = Path.Combine(work, part.Name);
                    log($"Downloading {part.Name} ({part.Size / (1024 * 1024)} MB)...");
                    await ReleaseDownload.DownloadAsync(VodkaSource.Http, part.Url, file, null, ct);
                    using (var input = File.OpenRead(file)) await input.CopyToAsync(output, ct);
                    File.Delete(file);
                }
            }

            log("Unpacking...");
            var staging = Path.Combine(work, "package");
            ZipFile.ExtractToDirectory(zip, staging);
            File.Delete(zip);
            var source = FindPackageRoot(staging) ?? throw new InvalidDataException($"{Exe} is not in the package.");

            log($"Copying into {Root}...");
            Directory.CreateDirectory(Root);
            var copied = Merge(source, Root, log);
            File.WriteAllText(Path.Combine(Root, GameFolderFile), gameFolder);
            File.WriteAllText(Path.Combine(Root, VersionFile), release.Tag);
            log($"{copied} file(s) copied; the player's data and mods are kept.");
            if (!File.Exists(Path.Combine(Root, Play))) log($"[!!] {Play} is not in this package.");
        }
        finally
        {
            try { if (Directory.Exists(work)) Directory.Delete(work, recursive: true); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { log("Temporary files kept: " + work); }
        }
    }

    /// <summary>The folder of the unpacked package: the one that holds victory-amd.exe (the zip's root or one folder below it).</summary>
    private static string? FindPackageRoot(string staging)
    {
        if (File.Exists(Path.Combine(staging, Exe))) return staging;
        return Directory.GetDirectories(staging).FirstOrDefault(d => File.Exists(Path.Combine(d, Exe)));
    }

    /// <summary>
    /// Copies every file of the package that is new or different. data and mods only get files they do not have yet.
    /// Nothing in the target is deleted. Returns the number of files copied.
    /// </summary>
    private static int Merge(string source, string target, Action<string> log)
    {
        var copied = 0;
        foreach (var file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
        {
            var rel = Path.GetRelativePath(source, file);
            if (rel.Equals(GameFolderFile, StringComparison.OrdinalIgnoreCase) || rel.Equals(VersionFile, StringComparison.OrdinalIgnoreCase)) continue;
            var top = rel.Split(Path.DirectorySeparatorChar)[0];
            var keepExisting = top.Equals("data", StringComparison.OrdinalIgnoreCase) || top.Equals("mods", StringComparison.OrdinalIgnoreCase);
            var dest = Path.Combine(target, rel);
            if (File.Exists(dest) && (keepExisting || SameContent(file, dest))) continue;
            Directory.CreateDirectory(Path.GetDirectoryName(dest)!);
            File.Copy(file, dest, overwrite: true);
            copied++;
        }
        return copied;
    }

    private static bool SameContent(string a, string b)
    {
        if (new FileInfo(a).Length != new FileInfo(b).Length) return false;
        using var fa = File.OpenRead(a);
        using var fb = File.OpenRead(b);
        return SHA256.HashData(fa).AsSpan().SequenceEqual(SHA256.HashData(fb));
    }

    /// <summary>The picture mode the game reads (picture_mode in settings.ini and the launcher's VICTORY_PICTURE_MODE).</summary>
    public static string PictureMode(bool seriesS) => seriesS ? "series-s" : "series-x";

    /// <summary>
    /// Writes the launcher's console into settings.ini, where the game keeps it. A settings file that does not exist yet is
    /// created by the game's first start: the launch passes the mode through VICTORY_PICTURE_MODE until then.
    /// </summary>
    public static void SaveConsole(string mode)
    {
        try
        {
            if (!File.Exists(SettingsIni)) return;
            var text = File.ReadAllText(SettingsIni);
            var updated = Regex.Replace(text, @"(?m)^([ \t]*picture_mode[ \t]*=[ \t]*)[^\r\n;#]*", "${1}" + mode);
            if (updated != text) File.WriteAllText(SettingsIni, updated, new UTF8Encoding(false));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* the launch still passes the mode */ }
    }

    private static string Text(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";
}
