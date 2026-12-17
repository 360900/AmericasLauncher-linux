// SPDX-License-Identifier: GPL-2.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading.Tasks;

namespace AmericasLauncher.Services;

/// <summary>
/// Leonida Exchange (VISE 0.6.0 based): downloads the newest stable release, checks its SHA-256 digest, runs the
/// release's own Install.ps1 for one runner, and keeps a manifest of what was written so Delete removes only those files.
/// Saves and LeonidaExchange.history are never in the manifest, so Delete leaves them alone.
/// </summary>
public static class LeonidaService
{
    public const string Repo = "Geovannisz/leonida-exchange";
    public const string PageUrl = "https://github.com/Geovannisz/leonida-exchange";
    private const string LatestApi = "https://api.github.com/repos/Geovannisz/leonida-exchange/releases/latest";

    /// <summary>The files the 1.1.0 installer can write, relative to the runner folder (its own list, see Install.ps1).</summary>
    private static readonly string[] FixedFiles =
    [
        "xinput1_4.dll", "vise_core.dll", "vise.ini", "vise-bundle.json",
        @"profiles\1.0.2.1.json", @"profiles\natives.1.0.2.1.json",
        @"plugins\LeonidaExchange.asi", @"plugins\vise-luau.asi", @"plugins\vise-mnk.asi", @"plugins\vise-vfs.asi",
        @"LeonidaExchange\leonida_exchange.luau", @"scripts\leonida_exchange\icon.png",
    ];

    public sealed record Release(string Tag, string ZipUrl, string Sha256);

    public sealed class FileEntry
    {
        public string Path { get; set; } = "";
        /// <summary>Whether the file was there before the first install. Those are restored, the others are deleted.</summary>
        public bool Existed { get; set; }
        /// <summary>The backup of the replaced file (the installer's Leonida-backups copy), or null when nothing was replaced.</summary>
        public string? Backup { get; set; }
    }

    public sealed class Manifest
    {
        public string Runner { get; set; } = "";
        public string ExeDir { get; set; } = "";
        public string Tag { get; set; } = "";
        public List<FileEntry> Files { get; set; } = new();
    }

    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static string StateDir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AmericasLauncher", "leonida");

    private static string ManifestPath(string runner) =>
        Path.Combine(StateDir, string.Concat(runner.Select(c => char.IsLetterOrDigit(c) ? c : '_')) + ".json");

    public static Manifest? LoadManifest(string runner)
    {
        try
        {
            var path = ManifestPath(runner);
            return File.Exists(path) ? JsonSerializer.Deserialize<Manifest>(File.ReadAllText(path)) : null;
        }
        catch (Exception)
        {
            return null;   // an unreadable manifest counts as not installed; nothing is deleted from it
        }
    }

    private static void SaveManifest(Manifest m)
    {
        Directory.CreateDirectory(StateDir);
        File.WriteAllText(ManifestPath(m.Runner), JsonSerializer.Serialize(m, JsonOptions));
    }

    /// <summary>Reads the newest stable release and its zip asset with the digest GitHub reports for it.</summary>
    public static async Task<Release> LatestAsync(HttpClient http)
    {
        using var response = await http.GetAsync(LatestApi);
        response.EnsureSuccessStatusCode();
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var root = doc.RootElement;
        var tag = root.GetProperty("tag_name").GetString() ?? throw new InvalidOperationException("The release has no tag.");
        foreach (var asset in root.GetProperty("assets").EnumerateArray())
        {
            var name = asset.GetProperty("name").GetString() ?? "";
            if (!name.EndsWith("win64.zip", StringComparison.OrdinalIgnoreCase)) continue;
            var digest = asset.TryGetProperty("digest", out var d) ? d.GetString() ?? "" : "";
            if (!digest.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("The release asset has no SHA-256 digest, so it will not be installed.");
            var url = asset.GetProperty("browser_download_url").GetString() ?? throw new InvalidOperationException("No download link.");
            return new Release(tag, url, digest["sha256:".Length..].ToLowerInvariant());
        }
        throw new InvalidOperationException("The release has no Windows zip.");
    }

    /// <summary>Downloads the zip, verifies its digest and extracts it into a fresh folder. Returns the folder with Install.ps1.</summary>
    public static async Task<string> DownloadAndExtractAsync(HttpClient http, Release release, string workRoot, Action<string> log)
    {
        Directory.CreateDirectory(workRoot);
        var zip = Path.Combine(workRoot, $"leonida-{release.Tag}.zip");
        log($"Leonida Exchange {release.Tag}: downloading...");
        using (var response = await http.GetAsync(release.ZipUrl, HttpCompletionOption.ResponseHeadersRead))
        {
            response.EnsureSuccessStatusCode();
            await using var file = File.Create(zip);
            await response.Content.CopyToAsync(file);
        }
        string actual;
        using (var stream = File.OpenRead(zip))
            actual = Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
        if (actual != release.Sha256)
        {
            File.Delete(zip);
            throw new InvalidOperationException("The download does not match the published SHA-256. Nothing was installed.");
        }
        var folder = Path.Combine(workRoot, "pkg-" + Guid.NewGuid().ToString("N"));
        System.IO.Compression.ZipFile.ExtractToDirectory(zip, folder);
        var script = Directory.GetFiles(folder, "Install.ps1", SearchOption.AllDirectories).FirstOrDefault()
            ?? throw new InvalidOperationException("The release has no Install.ps1.");
        log("Downloaded and checked the SHA-256 digest.");
        return Path.GetDirectoryName(script)!;
    }

    /// <summary>
    /// Runs the release's Install.ps1 for one runner exe, then records what it wrote. The installer itself refuses
    /// (and rolls back) when the game is open or the runner is not a supported VISE runner.
    /// </summary>
    public static async Task<(bool Ok, string Detail)> InstallAsync(string packageDir, string runner, string runnerDir, string exePath, string tag, Action<string> log)
    {
        var candidates = FixedFiles.Concat(LibFiles(packageDir)).ToList();
        var existing = LoadManifest(runner);
        var before = candidates.ToDictionary(c => c, c => File.Exists(Path.Combine(runnerDir, c)), StringComparer.OrdinalIgnoreCase);
        var backupsRoot = Path.Combine(runnerDir, "Leonida-backups");
        var backupsBefore = Directory.Exists(backupsRoot) ? Directory.GetDirectories(backupsRoot).ToHashSet(StringComparer.OrdinalIgnoreCase) : new HashSet<string>();

        var script = Path.Combine(packageDir, "Install.ps1");
        var output = new List<string>();
        int code = await ProcessRunner.RunAsync("powershell.exe",
            $"-NoProfile -ExecutionPolicy Bypass -File \"{script}\" -Runner \"{exePath}\"", packageDir, line =>
            {
                lock (output) output.Add(line);
                log(line);
            });
        if (code != 0)
        {
            log($"ERROR: Leonida Exchange install for {runner} failed (exit {code}).");
            string last;
            lock (output) last = string.Join(Environment.NewLine, output.Where(l => l.Trim().Length > 0).TakeLast(12));
            return (false, string.IsNullOrWhiteSpace(last) ? $"The installer stopped with exit code {code}." : last);
        }

        var backupDir = Directory.Exists(backupsRoot)
            ? Directory.GetDirectories(backupsRoot).Where(d => !backupsBefore.Contains(d)).FirstOrDefault()
            : null;

        var manifest = existing ?? new Manifest { Runner = runner, ExeDir = runnerDir };
        manifest.ExeDir = runnerDir;
        manifest.Tag = tag;
        foreach (var rel in candidates)
        {
            if (manifest.Files.Any(f => string.Equals(f.Path, rel, StringComparison.OrdinalIgnoreCase))) continue;
            var backup = backupDir == null ? null : Path.Combine(backupDir, rel);
            manifest.Files.Add(new FileEntry
            {
                Path = rel,
                Existed = before[rel],
                Backup = before[rel] && backup != null && File.Exists(backup) ? backup : null,
            });
        }
        SaveManifest(manifest);
        log($"Leonida Exchange {tag} installed for {runner}.");
        return (true, "");
    }

    private static IEnumerable<string> LibFiles(string packageDir)
    {
        var lib = Path.Combine(packageDir, "scripts", "lib");
        if (!Directory.Exists(lib)) yield break;
        foreach (var f in Directory.GetFiles(lib, "lx_*"))
        {
            var ext = Path.GetExtension(f).ToLowerInvariant();
            if (ext is ".luau" or ".wav") yield return @"LeonidaExchange\lib\" + Path.GetFileName(f);
        }
    }

    /// <summary>Removes the files this launcher installed and puts back the ones it replaced. Saves and history stay.</summary>
    public static string Delete(string runner)
    {
        var m = LoadManifest(runner);
        if (m == null) return $"{runner}: nothing installed by the launcher.";
        var removed = 0;
        foreach (var f in m.Files)
        {
            var dst = Path.Combine(m.ExeDir, f.Path);
            if (!f.Existed)
            {
                if (File.Exists(dst)) { File.Delete(dst); removed++; }
            }
            else if (f.Backup != null && File.Exists(f.Backup))
            {
                File.Copy(f.Backup, dst, true);
            }
        }
        File.Delete(ManifestPath(runner));
        return $"{runner}: removed {removed} file(s); replaced files were restored.";
    }

    /// <summary>The runners the launcher has installed Leonida into, with the installed tag.</summary>
    public static List<Manifest> InstalledRunners(IEnumerable<string> runners) =>
        runners.Select(LoadManifest).Where(m => m != null).Select(m => m!).ToList();
}
