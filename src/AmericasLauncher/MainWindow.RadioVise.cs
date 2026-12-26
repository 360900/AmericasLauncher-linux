// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Linq;
using System.Text.RegularExpressions;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Removing the radio also removes VISE (letilav0/VISE, the loader the radio runs on) from a runner, but only when no
/// other mod in that runner uses it. VISE's own Install-VISE.cmd does the removal, from its latest Windows runner bundle.
/// </summary>
public partial class MainWindow
{
    private const string ViseApi = "https://api.github.com/repos/letilav0/VISE/releases/latest";
    private static readonly Regex ViseBundle = new(@"^VISE-Runner-Bundle-.*-windows-x64\.zip$");
    private const string ViseInstaller = "Install-VISE.cmd";

    /// <summary>One runner from which the radio is being removed: whether VISE goes too, and the mods that keep it.</summary>
    private sealed record ViseRemoval(KeroseneTarget T, string Folder, string ExeDir, bool Remove, List<string> Others);

    /// <summary>
    /// For each runner the radio is removed from that has VISE: VISE is removed when nothing else in the runner's plugins
    /// or mods folder belongs to someone other than VISE or the radio. Otherwise it is kept, and the mods that keep it are listed.
    /// </summary>
    private List<ViseRemoval> ViseRemovalPlan(List<(KeroseneTarget T, string Folder)> rows, bool forceVise = false)
    {
        var plan = new List<ViseRemoval>();
        foreach (var r in rows)
        {
            var exeDir = RadioExeDir(r.T);
            if (exeDir == null || !File.Exists(Path.Combine(exeDir, "vise_core.dll"))) continue;
            var others = ViseOtherMods(exeDir);
            plan.Add(new ViseRemoval(r.T, r.Folder, exeDir, forceVise || others.Count == 0, others));
        }
        return plan;
    }

    /// <summary>Entries in the runner's plugins and mods folders that are neither VISE's nor the radio's.</summary>
    private static List<string> ViseOtherMods(string exeDir)
    {
        var names = new List<string>();
        foreach (var sub in new[] { "plugins", "mods" })
        {
            var dir = Path.Combine(exeDir, sub);
            if (!Directory.Exists(dir)) continue;
            foreach (var entry in Directory.EnumerateFileSystemEntries(dir))
            {
                var name = Path.GetFileName(entry);
                if (name.StartsWith("vise", StringComparison.OrdinalIgnoreCase)) continue;
                if (name.StartsWith("gta6-custom-radio", StringComparison.OrdinalIgnoreCase)) continue;
                names.Add(sub + "\\" + name);
            }
        }
        return names;
    }

    /// <summary>Gets VISE's Install-VISE.cmd from its latest Windows runner bundle (downloaded and checked like the radio's own zip).</summary>
    private async Task<string> ViseUninstallerAsync()
    {
        using var resp = await ApiHttp.GetAsync(ViseApi);
        resp.EnsureSuccessStatusCode();
        using var doc = System.Text.Json.JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
        var tag = doc.RootElement.TryGetProperty("tag_name", out var t) ? t.GetString() ?? "" : "";
        string? name = null, url = null;
        if (doc.RootElement.TryGetProperty("assets", out var assets))
            foreach (var a in assets.EnumerateArray())
            {
                var n = a.TryGetProperty("name", out var nn) ? nn.GetString() ?? "" : "";
                if (!ViseBundle.IsMatch(n)) continue;
                name = n;
                url = a.TryGetProperty("browser_download_url", out var u) ? u.GetString() : null;
                break;
            }
        if (tag.Length == 0 || name == null || string.IsNullOrEmpty(url))
            throw new InvalidOperationException("the newest VISE release has no Windows runner bundle.");

        var root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AmericasLauncher", "vise",
            Regex.Replace(tag, @"[^\w.\-]", "_"));
        var pkg = Path.Combine(root, "package");
        var found = FindViseInstaller(pkg);
        if (found != null) return found;

        if (Directory.Exists(root)) Directory.Delete(root, true);
        Directory.CreateDirectory(root);
        var zip = Path.Combine(root, name);
        using (var dl = await DownloadHttp.GetAsync(url, HttpCompletionOption.ResponseHeadersRead))
        {
            dl.EnsureSuccessStatusCode();
            await using var fs = File.Create(zip);
            await dl.Content.CopyToAsync(fs);
        }
        await DownloadCheck.EnsureFileAsync(DownloadHttp, url, zip);
        ZipFile.ExtractToDirectory(zip, pkg);
        File.Delete(zip);
        return FindViseInstaller(pkg) ?? throw new InvalidDataException("The VISE bundle has no " + ViseInstaller + ".");
    }

    private static string? FindViseInstaller(string folder) =>
        !Directory.Exists(folder) ? null
        : Directory.EnumerateFiles(folder, ViseInstaller, SearchOption.AllDirectories)
            .OrderBy(f => f.Count(c => c == Path.DirectorySeparatorChar)).FirstOrDefault();
}
