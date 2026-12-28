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
/// ZBGC's VISE mods (Real Brands VI, Real iPhone). The release zip is unpacked into the launcher's data folder and its own
/// Install.ps1 runs in text mode, which does what the window's Install, Update and Uninstall buttons do:
/// -RunnerDir names the folder with vise_core.dll, so nothing has to be picked by hand, and -Uninstall removes.
/// </summary>
public partial class MainWindow
{
    /// <summary>A mod with ZBGC's installer. Id is its name in real-florida-setup.json.</summary>
    private sealed record ZbgcPack(string Caption, string Id, string Page, string Api, string ZipPrefix, string Folder, string Script)
    {
        public string Root => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AmericasLauncher", Folder);
    }

    private const string BrandsCaption = "Real Brands VI";
    private const string IPhoneCaption = "iPhone / iOS Phone";

    private static readonly ZbgcPack BrandsPack = new(BrandsCaption, "Real Brands VI", "https://github.com/ZBGC/Real-Brands-VI",
        "https://api.github.com/repos/ZBGC/Real-Brands-VI/releases/latest", "Real-Brands-VI-", "real-brands-vi", "real_brands_vi.luau");
    private static readonly ZbgcPack IPhonePack = new(IPhoneCaption, "Real iPhone", "https://github.com/ZBGC/Real-iPhone",
        "https://api.github.com/repos/ZBGC/Real-iPhone/releases/latest", "Real-iPhone-", "real-iphone", "");

    private string? _brandsLatestTag;
    private string? _iphoneLatestTag;
    // Both installers write the same record file in a runner folder, so only one runs at a time.
    private bool _zbgcBusy;

    private Task<(string Tag, string Url)> ZbgcLatestAsync(ZbgcPack p) => ReadAssetReleaseAsync(p.Api,
        n => n.StartsWith(p.ZipPrefix, StringComparison.OrdinalIgnoreCase) && n.EndsWith(".zip", StringComparison.OrdinalIgnoreCase),
        p.Caption + " zip");

    private void ZbgcBusy(bool busy)
    {
        _zbgcBusy = busy;
        RefreshZbgcPanels();
    }

    /// <summary>The version the mod's installer recorded in a runner folder; null when it recorded none.</summary>
    private static string? ZbgcVersion(ZbgcPack p, string dir)
    {
        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, "real-florida-setup.json")));
            return doc.RootElement.TryGetProperty(p.Id, out var version) ? version.GetString() : null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException)
        {
            return null;
        }
    }

    private static bool ZbgcIn(ZbgcPack p, string dir) =>
        ZbgcVersion(p, dir) != null || (p.Script.Length > 0 && File.Exists(Path.Combine(dir, "scripts", p.Script)));

    private List<(ViseTarget T, string Dir)> ViseRowsWhere(Func<string, bool> installed) => ViseTargets()
        .Select(t => (T: t, Dir: ViseRunnerDir(t)))
        .Where(r => r.Dir != null && installed(r.Dir))
        .Select(r => (r.T, r.Dir!))
        .ToList();

    private void RefreshZbgcPanels()
    {
        if (BrandsInstallButton == null) return;
        RefreshZbgcPanel(BrandsPack, _brandsLatestTag, BrandsInstallButton, BrandsCheckButton, BrandsDeleteButton, BrandsRunnersText, BrandsStatusText);
        RefreshZbgcPanel(IPhonePack, _iphoneLatestTag, IPhoneInstallButton, IPhoneCheckButton, IPhoneDeleteButton, IPhoneRunnersText, IPhoneStatusText);
    }

    private void RefreshZbgcPanel(ZbgcPack p, string? latest, Button install, Button check, Button delete, TextBlock runners, TextBlock status)
    {
        var rows = ViseRowsWhere(d => ZbgcIn(p, d));
        install.IsEnabled = check.IsEnabled = !_zbgcBusy;
        delete.IsEnabled = !_zbgcBusy && rows.Count > 0;
        runners.Text = rows.Count == 0
            ? "Not installed for any runner."
            : "Installed for: " + string.Join(", ", rows.Select(r => $"{r.T.Runner.Title} ({ZbgcVersion(p, r.Dir) ?? "?"})"));
        status.Text = ModPanelStatus(_zbgcBusy, latest, rows.Select(r => ZbgcVersion(p, r.Dir) ?? "?").ToList());
    }

    /// <summary>The folder with Install.ps1 of a release, downloading and unpacking it when it is not there yet.</summary>
    private async Task<string> ZbgcPackageAsync(ZbgcPack p, string tag, string url)
    {
        var folder = Path.Combine(p.Root, string.Concat(tag.Split(Path.GetInvalidFileNameChars())));
        if (Directory.Exists(folder) && ZbgcScriptFolder(folder) is { } ready) return ready;
        Directory.CreateDirectory(p.Root);
        var zip = Path.Combine(p.Root, Path.GetRandomFileName() + ".zip");
        var stage = Path.Combine(p.Root, Path.GetRandomFileName());
        try
        {
            await using (var output = File.Create(zip))
            {
                using var response = await DownloadHttp.GetAsync(url, System.Net.Http.HttpCompletionOption.ResponseHeadersRead);
                response.EnsureSuccessStatusCode();
                await response.Content.CopyToAsync(output);
            }
            await DownloadCheck.EnsureFileAsync(DownloadHttp, url, zip);
            await Task.Run(() => ZipFile.ExtractToDirectory(zip, stage));
            if (ZbgcScriptFolder(stage) == null) throw new InvalidDataException("The release zip has no Install.ps1.");
            if (Directory.Exists(folder)) Directory.Delete(folder, recursive: true);
            Directory.Move(stage, folder);
            return ZbgcScriptFolder(folder)!;
        }
        finally
        {
            if (File.Exists(zip)) File.Delete(zip);
            if (Directory.Exists(stage)) Directory.Delete(stage, recursive: true);
        }
    }

    private static string? ZbgcScriptFolder(string root) =>
        Directory.EnumerateFiles(root, "Install.ps1", SearchOption.AllDirectories)
            .Where(f => File.Exists(Path.Combine(Path.GetDirectoryName(f)!, "installer", "engine.ps1")))
            .Select(Path.GetDirectoryName).FirstOrDefault();

    /// <summary>
    /// Runs Install.ps1 for one runner folder in its own console window, which stays open until Enter so the notes
    /// can be read. The script looks for the game folder in launchers' launcher-config.json files under APPDATA; it
    /// is given one with the launcher's game folder, because it cannot ask for it in text mode.
    /// </summary>
    private async Task<int> ZbgcRunScriptAsync(ZbgcPack p, string package, string runnerDir, bool uninstall)
    {
        var psi = new ProcessStartInfo("powershell.exe") { UseShellExecute = false, WorkingDirectory = package };
        foreach (var arg in new[] { "-NoProfile", "-ExecutionPolicy", "Bypass", "-File", Path.Combine(package, "Install.ps1"),
                     "-RunnerDir", runnerDir.TrimEnd('\\'), "-Text", "-Pause" })
            psi.ArgumentList.Add(arg);
        if (uninstall) psi.ArgumentList.Add("-Uninstall");

        var game = new[] { _config.GameFolder, Path.Combine(_config.GameFolder, "game") }
            .FirstOrDefault(g => _config.GameFolder.Length > 0 && Directory.Exists(Path.Combine(g, "data", "ttdb")));
        if (game != null)
        {
            var appData = Path.Combine(p.Root, "appdata");
            var config = Path.Combine(appData, "app.americaslauncher");
            Directory.CreateDirectory(config);
            File.WriteAllText(Path.Combine(config, "launcher-config.json"),
                JsonSerializer.Serialize(new { paths = new { gameDir = game } }));
            psi.Environment["APPDATA"] = appData;
        }

        using var process = Process.Start(psi) ?? throw new InvalidOperationException("The mod's installer did not start.");
        await process.WaitForExitAsync();
        return process.ExitCode;
    }

    /// <summary>Install and Update are the same run; the installer remembers the parts the player left out.</summary>
    private async Task ZbgcInstallIntoAsync(ZbgcPack p, string tag, string url, List<(ViseTarget T, string Dir)> targets)
    {
        var package = await ZbgcPackageAsync(p, tag, url);
        var failed = new List<string>();
        foreach (var (t, dir) in targets)
        {
            var code = await ZbgcRunScriptAsync(p, package, dir, uninstall: false);
            _runnerLogs.Get(t.Runner.Id).Write($"[{p.Caption}] install into {dir}: exit {code}");
            if (code != 0 || !ZbgcIn(p, dir)) failed.Add(t.Runner.Title);
        }
        if (failed.Count > 0)
            throw new InvalidOperationException("The mod was not installed for: " + string.Join(", ", failed));
    }

    private List<(ViseTarget T, string Dir)>? ViseAskRunners(string caption, Func<string, bool> isInstalled)
    {
        var installed = ViseTargets()
            .Select(t => (T: t, Dir: ViseRunnerDir(t)))
            .Where(r => r.Dir != null)
            .Select(r => (r.T, Dir: r.Dir!, Vise: ViseInstalledVersion(r.Dir!) != null))
            .ToList();
        if (!installed.Any(r => r.Vise))
        {
            LocBox.Show(caption + " is a VISE mod, and VISE is not installed. Download Vise Mod (Trainers group) into a runner first.",
                caption, MessageBoxButton.OK, MessageBoxImage.Warning);
            return null;
        }
        var boxes = installed.Select(r => new CheckBox
        {
            Content = r.Vise ? r.T.Runner.Title : $"{r.T.Runner.Title} (VISE not installed)",
            IsEnabled = r.Vise,
            IsChecked = r.Vise && isInstalled(r.Dir),
            Margin = new Thickness(0, 0, 0, 8),
            FontSize = 13,
            Foreground = ThemeBrushes.Get("Text.Primary"),
        }).ToList();
        var ok = new Button { Content = "Install", Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(18, 8, 18, 8), IsDefault = true };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        var win = NewDialog(caption, 480, 200 + boxes.Count * 32);
        var picked = false;
        ok.Click += (_, _) =>
        {
            if (boxes.All(b => b.IsChecked != true))
            {
                LocBox.Show(win, "Choose at least one runner.", caption, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            picked = true;
            win.Close();
        };
        var body = new List<UIElement> { Txt("Install " + caption + " into:", 14, "Text.Heading") };
        body.AddRange(boxes);
        win.Content = DialogLayout(body, ok, cancel);
        win.ShowDialog();
        return picked ? installed.Where((_, i) => boxes[i].IsChecked == true).Select(r => (r.T, r.Dir)).ToList() : null;
    }

    private async void BrandsInstall_Click(object sender, RoutedEventArgs e) => await ZbgcInstallAsync(BrandsPack, t => _brandsLatestTag = t);
    private async void BrandsCheck_Click(object sender, RoutedEventArgs e) => await ZbgcCheckAsync(BrandsPack, t => _brandsLatestTag = t);
    private void BrandsGitHub_Click(object sender, RoutedEventArgs e) => ExternalLink.Open(BrandsPack.Page);
    private async void BrandsDelete_Click(object sender, RoutedEventArgs e) => await ZbgcDeleteAsync(BrandsPack);

    private async void IPhoneInstall_Click(object sender, RoutedEventArgs e) => await ZbgcInstallAsync(IPhonePack, t => _iphoneLatestTag = t);
    private async void IPhoneCheck_Click(object sender, RoutedEventArgs e) => await ZbgcCheckAsync(IPhonePack, t => _iphoneLatestTag = t);
    private void IPhoneGitHub_Click(object sender, RoutedEventArgs e) => ExternalLink.Open(IPhonePack.Page);
    private async void IPhoneDelete_Click(object sender, RoutedEventArgs e) => await ZbgcDeleteAsync(IPhonePack);

    private async Task ZbgcInstallAsync(ZbgcPack p, Action<string> latestTag)
    {
        if (_zbgcBusy || GameRunningFor(p.Caption)) return;
        if (ViseAskRunners(p.Caption, d => ZbgcIn(p, d)) is not { } chosen) return;
        await RunNewModAsync(p.Caption, ZbgcBusy, async () =>
        {
            var latest = await ZbgcLatestAsync(p);
            latestTag(latest.Tag);
            await ZbgcInstallIntoAsync(p, latest.Tag, latest.Url, chosen);
        });
    }

    private async Task ZbgcCheckAsync(ZbgcPack p, Action<string> latestTag)
    {
        if (_zbgcBusy) return;
        await RunNewModAsync(p.Caption, ZbgcBusy, async () => latestTag((await ZbgcLatestAsync(p)).Tag));
    }

    private async Task ZbgcDeleteAsync(ZbgcPack p)
    {
        if (_zbgcBusy || GameRunningFor(p.Caption)) return;
        var rows = ViseRowsWhere(d => ZbgcIn(p, d));
        if (rows.Count == 0) return;
        if (LocBox.Show("Remove " + p.Caption + " from: " + string.Join(", ", rows.Select(r => r.T.Runner.Title)) + "? VISE is kept.",
                p.Caption, MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        await RunNewModAsync(p.Caption, ZbgcBusy, async () =>
        {
            var package = Directory.Exists(p.Root)
                ? Directory.GetDirectories(p.Root).OrderByDescending(Directory.GetCreationTimeUtc)
                    .Select(ZbgcScriptFolder).FirstOrDefault(f => f != null)
                : null;
            if (package == null)
            {
                var latest = await ZbgcLatestAsync(p);
                package = await ZbgcPackageAsync(p, latest.Tag, latest.Url);
            }
            var kept = new List<string>();
            foreach (var (t, dir) in rows)
            {
                var code = await ZbgcRunScriptAsync(p, package, dir, uninstall: true);
                _runnerLogs.Get(t.Runner.Id).Write($"[{p.Caption}] remove from {dir}: exit {code}");
                if (code != 0 || ZbgcIn(p, dir)) kept.Add(t.Runner.Title);
            }
            if (kept.Count > 0)
                throw new InvalidOperationException("The mod is still installed for: " + string.Join(", ", kept));
        });
    }

    private Task<ModUpdate?> CheckBrandsUpdate() => CheckZbgcUpdate(BrandsPack, t => _brandsLatestTag = t);
    private Task<ModUpdate?> CheckIPhoneUpdate() => CheckZbgcUpdate(IPhonePack, t => _iphoneLatestTag = t);

    private async Task<ModUpdate?> CheckZbgcUpdate(ZbgcPack p, Action<string> latestTag)
    {
        if (ViseRowsWhere(d => ZbgcIn(p, d)).Count == 0) return null;
        var (tag, url) = await ZbgcLatestAsync(p);
        latestTag(tag);
        var behind = ViseRowsWhere(d => ZbgcIn(p, d)).Where(r => !SameTag(ZbgcVersion(p, r.Dir) ?? "?", tag)).ToList();
        return Behind(p.Caption, tag, behind.Select(r => r.T.Runner.Title), () => ZbgcInstallIntoAsync(p, tag, url, behind));
    }
}
