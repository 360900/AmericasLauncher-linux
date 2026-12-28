// SPDX-License-Identifier: GPL-2.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading.Tasks;
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

/// <summary>
/// Leonida Exchange (VISE 0.6.0 based): downloads the newest stable release, checks its SHA-256 digest, runs the
/// release's own Install.ps1 for one runner, and keeps a manifest of what was written so Delete removes only those files.
/// Saves and LeonidaExchange.history are never in the manifest, so Delete leaves them alone.
/// </summary>
internal sealed class LeonidaService(LeonidaManifestStore manifestStore)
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

    public LeonidaManifest? LoadManifest(string runnerId) => manifestStore.Load(runnerId);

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
    public async Task<(bool Ok, string Detail)> InstallAsync(string packageDir, string runnerId, string runnerDir, string exePath, string tag, Action<string> log)
    {
        manifestStore.CheckWritable(runnerId);
        var existing = manifestStore.Load(runnerId);
        if (existing == null && manifestStore.Exists(runnerId))
            return (false, "The existing Leonida Exchange installation record could not be read.");

        var candidates = FixedFiles.Concat(LibFiles(packageDir)).ToList();
        var before = candidates.ToDictionary(c => c, c => File.Exists(Path.Combine(runnerDir, c)), StringComparer.OrdinalIgnoreCase);
        var backupsRoot = Path.Combine(runnerDir, "Leonida-backups");
        var backupsBefore = Directory.Exists(backupsRoot) ? Directory.GetDirectories(backupsRoot).ToHashSet(StringComparer.OrdinalIgnoreCase) : new HashSet<string>();

        var backupDir = Directory.Exists(backupsRoot)
            ? Directory.GetDirectories(backupsRoot).Where(d => !backupsBefore.Contains(d)).FirstOrDefault()
            : null;
#if AVALONIA
        int code = 0;
        var backupStamp = DateTime.Now.ToString("yyyyMMdd-HHmmss");
        var linuxBackup = Path.Combine(backupsRoot, backupStamp);
        foreach (var rel in candidates)
        {
            var src = Path.Combine(packageDir, rel.Replace('\\', Path.DirectorySeparatorChar));
            if (!File.Exists(src)) continue;
            var dst = Path.Combine(runnerDir, rel.Replace('\\', Path.DirectorySeparatorChar));
            if (File.Exists(dst))
            {
                var bak = Path.Combine(linuxBackup, rel.Replace('\\', Path.DirectorySeparatorChar));
                Directory.CreateDirectory(Path.GetDirectoryName(bak)!);
                File.Copy(dst, bak, overwrite: true);
            }
            Directory.CreateDirectory(Path.GetDirectoryName(dst)!);
            File.Copy(src, dst, overwrite: true);
            log($"Installed {rel}");
        }
        backupDir = Directory.Exists(linuxBackup) ? linuxBackup : null;
#else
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
            log($"ERROR: Leonida Exchange installation failed (exit {code}).");
            string last;
            lock (output) last = string.Join(Environment.NewLine, output.Where(l => l.Trim().Length > 0).TakeLast(12));
            return (false, string.IsNullOrWhiteSpace(last) ? $"The installer stopped with exit code {code}." : last);
        }

        backupDir = Directory.Exists(backupsRoot)
            ? Directory.GetDirectories(backupsRoot).Where(d => !backupsBefore.Contains(d)).FirstOrDefault()
            : null;
#endif

        var manifest = existing ?? new LeonidaManifest { RunnerId = runnerId };
        manifest.ExeDir = runnerDir;
        manifest.Tag = tag;
        foreach (var rel in candidates)
        {
            if (manifest.Files.Any(f => string.Equals(f.Path, rel, StringComparison.OrdinalIgnoreCase))) continue;
            var backup = backupDir == null ? null : Path.Combine(backupDir, rel);
            manifest.Files.Add(new LeonidaManifest.FileEntry
            {
                Path = rel,
                Existed = before[rel],
                Backup = before[rel] && backup != null && File.Exists(backup) ? backup : null,
            });
        }
        manifestStore.Save(manifest);
        log($"Leonida Exchange {tag} installed.");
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
    public string Delete(string runnerId)
    {
        manifestStore.CheckWritable(runnerId);
        var manifest = manifestStore.Load(runnerId);
        if (manifest == null) return "Nothing installed by the launcher.";

        var removed = 0;
        foreach (var file in manifest.Files)
        {
            var destination = Path.Combine(manifest.ExeDir, file.Path);
            if (!file.Existed)
            {
                if (!File.Exists(destination)) continue;
                File.Delete(destination);
                removed++;
            }
            else if (file.Backup != null && File.Exists(file.Backup))
            {
                File.Copy(file.Backup, destination, overwrite: true);
            }
        }
        manifestStore.Delete(runnerId);
        return $"Removed {removed} file(s). Replaced files were restored.";
    }
}
