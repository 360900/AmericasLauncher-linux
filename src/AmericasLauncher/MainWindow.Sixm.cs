// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.Json;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Auto Mod Installer (Mods page): FasterMP, multiplayer for Larp. The release zip holds sixm.dll and sixm_host.dll,
/// which go into the runner's mods folder. Press F8 in the game to open the FasterMP menu. Host server opens the hosting guide.
/// </summary>
public partial class MainWindow
{
    private const string SixmPage = "https://github.com/traidy2222/sixm";
    private const string SixmHostingGuide = "https://github.com/traidy2222/sixm/blob/main/apps/sixm-server/HOSTING.md";
    private const string SixmLatestApi = "https://api.github.com/repos/traidy2222/sixm/releases/latest";
    private const string SixmReleasesApi = "https://api.github.com/repos/traidy2222/sixm/releases?per_page=20";
    private static readonly string[] SixmFiles = ["sixm.dll", "sixm_host.dll"];

    private bool _sixmBusy;

    private static bool IsSixmIn(string modsDir) => SixmFiles.All(f => File.Exists(Path.Combine(modsDir, f)));

    private static bool IsSixmZip(string name) => name.StartsWith("sixm-mod-", StringComparison.OrdinalIgnoreCase)
        && name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase);

    // Both the status and Delete need the mods folder, which can be separate from the runner's exe folder.
    private List<(MenyooTarget Target, string Dir)> SixmInstalledRunners()
    {
        var installed = new List<(MenyooTarget, string)>();
        foreach (var target in MenyooTargets())
            if (ModsDirFor(target.Runner.Id) is { } dir && IsSixmIn(dir))
                installed.Add((target, dir));
        return installed;
    }

    private void RefreshSixmState()
    {
        if (SixmRunnersText == null) return;
        var installed = SixmInstalledRunners();
        SixmRunnersText.Text = installed.Count == 0
            ? "Not installed for any runner."
            : "Installed for: " + string.Join(", ", installed.Select(row => row.Target.Runner.Title));
    }

    private void SixmGitHub_Click(object sender, RoutedEventArgs e) =>
        Process.Start(new ProcessStartInfo(SixmPage) { UseShellExecute = true });

    private void SixmHost_Click(object sender, RoutedEventArgs e) =>
        Process.Start(new ProcessStartInfo(SixmHostingGuide) { UseShellExecute = true });

    private void SixmInstallMenu_Click(object sender, RoutedEventArgs e)
    {
        if (_sixmBusy) return;
        SixmInstallMenu.IsOpen = !SixmInstallMenu.IsOpen;
    }

    private async void SixmCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_sixmBusy) return;
        _sixmBusy = true;
        SixmStatusText.Text = "Checking for updates...";
        try
        {
            using var client = ModHttpClient();
            using var doc = JsonDocument.Parse(await client.GetStringAsync(SixmLatestApi));
            var tag = TagOfRelease(doc.RootElement);
            SixmStatusText.Text = string.IsNullOrWhiteSpace(tag) ? "Could not read latest version." : $"Latest release: {tag}";
        }
        catch (Exception ex)
        {
            SixmStatusText.Text = "Check failed: " + ex.Message;
        }
        finally
        {
            _sixmBusy = false;
        }
    }

    private async void SixmInstallLatest_Click(object sender, RoutedEventArgs e)
    {
        SixmInstallMenu.IsOpen = false;
        if (_sixmBusy || ModBusy()) return;
        var target = PickModRunner("Install FasterMP", (r, dir) => File.Exists(Path.Combine(dir, r.ExeName)),
            "No runner with its game exe was found. Install a runner first.");
        if (target is not { } picked) return;

        _sixmBusy = true;
        SixmStatusText.Text = "Fetching latest release...";
        try
        {
            using var client = ModHttpClient();
            using var doc = JsonDocument.Parse(await client.GetStringAsync(SixmLatestApi));
            await InstallSixmAsync(doc.RootElement, ModsDirFor(picked.Target.Runner.Id)!);
        }
        catch (Exception ex)
        {
            SixmStatusText.Text = "Install failed: " + ex.Message;
        }
        finally
        {
            _sixmBusy = false;
            RefreshSixmState();
        }
    }

    private async void SixmInstallOld_Click(object sender, RoutedEventArgs e)
    {
        SixmInstallMenu.IsOpen = false;
        if (_sixmBusy || ModBusy()) return;
        var target = PickModRunner("Install FasterMP (Old)", (r, dir) => File.Exists(Path.Combine(dir, r.ExeName)),
            "No runner with its game exe was found. Install a runner first.");
        if (target is not { } picked) return;

        _sixmBusy = true;
        SixmStatusText.Text = "Fetching releases...";
        try
        {
            using var client = ModHttpClient();
            using var doc = JsonDocument.Parse(await client.GetStringAsync(SixmReleasesApi));
            var releases = doc.RootElement.EnumerateArray()
                .Where(r => FindAssetUrl(r, IsSixmZip) != null)
                .ToList();
            if (releases.Count == 0) { SixmStatusText.Text = "No releases found."; return; }
            if (PickRelease("Select FasterMP Version", releases, "SixmVer") is { } sel)
                await InstallSixmAsync(sel.Release, ModsDirFor(picked.Target.Runner.Id)!);
        }
        catch (Exception ex)
        {
            SixmStatusText.Text = "Install failed: " + ex.Message;
        }
        finally
        {
            _sixmBusy = false;
            RefreshSixmState();
        }
    }

    /// <summary>Downloads the release zip and copies sixm.dll and sixm_host.dll (found anywhere in it) into the mods folder.</summary>
    private async Task InstallSixmAsync(JsonElement release, string modsDir)
    {
        var tag = TagOfRelease(release);
        var zipUrl = FindAssetUrl(release, IsSixmZip);
        if (zipUrl == null) { SixmStatusText.Text = $"No sixm-mod zip in {tag}."; return; }

        var tempZip = Path.Combine(Path.GetTempPath(), "sixm-mod.zip");
        var tempDir = Path.Combine(Path.GetTempPath(), "sixm-mod-extract");
        try
        {
            if (File.Exists(tempZip)) File.Delete(tempZip);
            if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true);

            SixmStatusText.Text = $"Downloading {tag}...";
            using var client = ModHttpClient();
            await File.WriteAllBytesAsync(tempZip, await client.GetByteArrayAsync(zipUrl));

            SixmStatusText.Text = "Installing...";
            ZipFile.ExtractToDirectory(tempZip, tempDir, overwriteFiles: true);
            Directory.CreateDirectory(modsDir);
            foreach (var file in SixmFiles)
            {
                var src = Directory.GetFiles(tempDir, file, SearchOption.AllDirectories).FirstOrDefault();
                if (src == null) { SixmStatusText.Text = $"{file} is missing from {tag}."; return; }
                File.Copy(src, Path.Combine(modsDir, file), overwrite: true);
            }
            SixmStatusText.Text = $"Installed {tag} to {modsDir}.";
        }
        finally
        {
            try { if (File.Exists(tempZip)) File.Delete(tempZip); } catch { }
            try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true); } catch { }
        }
    }

    private void SixmDelete_Click(object sender, RoutedEventArgs e)
    {
        if (_sixmBusy) return;
        var target = AskRunnerFromRows("Delete FasterMP", "Choose a runner", SixmInstalledRunners(),
            "FasterMP is not installed for any runner.");
        if (target is not { } picked) return;

        if (LocBox.Show($"Delete FasterMP from {picked.Target.Runner.Title}?", "Delete FasterMP",
                MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;
        try
        {
            foreach (var file in SixmFiles)
            {
                var path = Path.Combine(picked.Dir, file);
                if (File.Exists(path)) File.Delete(path);
            }
            SixmStatusText.Text = $"Removed from {picked.Target.Runner.Title}.";
        }
        catch (Exception ex)
        {
            SixmStatusText.Text = "Delete failed: " + ex.Message;
        }
        RefreshSixmState();
    }
}
