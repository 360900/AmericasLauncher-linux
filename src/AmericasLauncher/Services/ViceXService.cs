// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// ViceX (DracoZs/ViceX) on the Mods page. Only releases tagged vX.Y.Z are used (not launcher-vX.Y.Z tags). The release
/// zip ViceX-X.Y.Z.zip has a mods folder; its files are copied into the mods folder of the runner the user picks. The
/// launcher remembers which files it copied, so Remove deletes only those and nothing else in the runner's mods folder.
/// </summary>
internal sealed class ViceXService(string modRoot)
{
    public const string Repo = "DracoZs/ViceX";
    private static readonly Regex TagPattern = new(@"^v\d+\.\d+\.\d+$", RegexOptions.CultureInvariant);

    public sealed record Release(string Tag, string Version, string Url, string AssetName);

    /// <summary>The releases with a vX.Y.Z tag that have their ViceX-X.Y.Z.zip, newest first as GitHub lists them.</summary>
    public static async Task<List<Release>> ListAsync(HttpClient http, CancellationToken ct = default)
    {
        using var resp = await http.GetAsync($"https://api.github.com/repos/{Repo}/releases?per_page=30", ct);
        resp.EnsureSuccessStatusCode();
        using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync(ct));
        var releases = new List<Release>();
        foreach (var rel in doc.RootElement.EnumerateArray())
        {
            if (rel.GetProperty("draft").GetBoolean()) continue;
            var tag = rel.GetProperty("tag_name").GetString() ?? "";
            if (!TagPattern.IsMatch(tag)) continue;
            var version = tag[1..];
            var asset = $"ViceX-{version}.zip";
            foreach (var a in rel.GetProperty("assets").EnumerateArray())
            {
                if (a.GetProperty("name").GetString() != asset) continue;
                releases.Add(new Release(tag, version, a.GetProperty("browser_download_url").GetString()!, asset));
                break;
            }
        }
        return releases;
    }

    /// <summary>Downloads the release zip, unpacks it and returns its mods folder.</summary>
    public static async Task<string> DownloadModsAsync(HttpClient http, Release release, Action<string> log, CancellationToken ct)
    {
        var work = Path.Combine(RunnerService.EffectiveRunnersRoot, "downloads", "vicex", release.Tag);
        if (Directory.Exists(work)) Directory.Delete(work, true);
        Directory.CreateDirectory(work);
        var zip = Path.Combine(work, release.AssetName);
        log($"[..] Downloading {release.AssetName}...");
        using (var resp = await http.GetAsync(release.Url, HttpCompletionOption.ResponseHeadersRead, ct))
        {
            resp.EnsureSuccessStatusCode();
            await using var source = await resp.Content.ReadAsStreamAsync(ct);
            await using var target = File.Create(zip);
            await source.CopyToAsync(target, ct);
        }
        var extract = Path.Combine(work, "unpacked");
        ZipFile.ExtractToDirectory(zip, extract);
        var mods = FindMods(extract) ?? throw new InvalidOperationException("The ViceX zip has no mods folder.");
        log($"[ok] ViceX {release.Version}: found the mods folder.");
        return mods;
    }

    /// <summary>The mods folder at the top of the unpacked zip, or one folder down (when the zip wraps everything).</summary>
    private static string? FindMods(string root)
    {
        var direct = Path.Combine(root, "mods");
        if (Directory.Exists(direct)) return direct;
        foreach (var folder in Directory.GetDirectories(root))
        {
            var nested = Path.Combine(folder, "mods");
            if (Directory.Exists(nested)) return nested;
        }
        return null;
    }

    private string StatePath => Path.Combine(modRoot, ModInstallRecords.ViceXTags);
    private string FilesStatePath => Path.Combine(modRoot, ModInstallRecords.ViceXFiles);

    public Dictionary<string, string> Installed() => ModInstallRecords.ReadTags(StatePath);

    private void CheckRecordsWritable()
    {
        ModInstallRecords.CheckWritable(StatePath);
        ModInstallRecords.CheckWritable(FilesStatePath);
    }

    /// <summary>Copies the mod and records the files Remove will be allowed to delete.</summary>
    public List<string> InstallFor(string runnerId, string modsTarget, string modsSource, string tag, Action<string> log)
    {
        CheckRecordsWritable();
        var copied = new List<string>();
        foreach (var file in Directory.EnumerateFiles(modsSource, "*", SearchOption.AllDirectories))
        {
            var relative = Path.GetRelativePath(modsSource, file);
            var destination = Path.Combine(modsTarget, relative);
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            File.Copy(file, destination, overwrite: true);
            log($"[ok] {relative}");
            copied.Add(relative);
        }

        // The version entry makes Remove available, so the file list is written first.
        ModInstallRecords.ReplaceEntries(FilesStatePath, runnerId, copied);
        ModInstallRecords.ReplaceEntries(StatePath, runnerId, [tag]);
        return copied;
    }

    /// <summary>Deletes exactly the files ViceX copied into this runner's mods folder (and the folders that become empty because of them).</summary>
    public int RemoveFrom(string runnerId, string modsFolder, Action<string> log)
    {
        CheckRecordsWritable();
        var files = ModInstallRecords.ViceXFilesFor(StatePath, FilesStatePath, runnerId);
        if (files.Count == 0)
            throw new IOException("The list of installed ViceX files is missing. The installation record was kept.");

        var removed = 0;
        var folders = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var relative in files)
        {
            var path = Path.Combine(modsFolder, relative);
            if (File.Exists(path))
            {
                File.Delete(path);
                log($"[ok] removed {relative}");
                removed++;
            }
            if (Path.GetDirectoryName(path) is { } folder) folders.Add(folder);
        }
        // Deepest folders first; only folders inside the mods folder, and only when they are empty now.
        foreach (var folder in folders.OrderByDescending(f => f.Length))
        {
            if (folder.Length <= modsFolder.TrimEnd('\\').Length || !Directory.Exists(folder)) continue;
            if (!Directory.EnumerateFileSystemEntries(folder).Any()) Directory.Delete(folder);
        }
        ModInstallRecords.ReplaceEntries(StatePath, runnerId, []);
        ModInstallRecords.ReplaceEntries(FilesStatePath, runnerId, []);
        return removed;
    }
}
