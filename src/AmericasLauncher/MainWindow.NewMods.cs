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
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Mods page: MK Trainer VI (a DLL in the mods folder), VR Mod (the mods folder files of the gta6-vr release) and
/// Sawgrass (a launcher of its own, kept in the launcher's data folder and tied to no runner).
/// </summary>
public partial class MainWindow
{
    private const string MkCaption = "MK Trainer VI";
    private const string MkFile = "mktrainervi.dll";
    private const string MkPage = "https://github.com/mikakod/MKTrainerVI";
    private const string MkLatestApi = "https://api.github.com/repos/mikakod/MKTrainerVI/releases/latest";
    private const string MkReleasesApi = "https://api.github.com/repos/mikakod/MKTrainerVI/releases?per_page=30";

    private const string VrCaption = "VR Mod";
    private const string VrPage = "https://github.com/vilaherba-design/gta6-vr";
    private const string VrLatestApi = "https://api.github.com/repos/vilaherba-design/gta6-vr/releases/latest";
    private static readonly string[] VrDlls = ["vivr_host.dll", "vivr.dll", "vivr_hud.dll"];
    private static readonly string[] VrSettings = ["vivr_host.toml", "vivr.toml", "vivr_hud.toml"];

    private const string SawgrassCaption = "Sawgrass";
    private const string SawgrassExeName = "SawgrassLauncher.exe";
    private const string SawgrassPage = "https://github.com/grass-mp/sawgrass";
    private const string SawgrassLatestApi = "https://api.github.com/repos/grass-mp/sawgrass/releases/latest";

    private string? _mkLatestTag, _vrLatestTag, _sawgrassLatestTag;
    private bool _mkBusy, _vrBusy, _sawgrassBusy;

    private static string SawgrassDir => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AmericasLauncher", "sawgrass");
    private static string SawgrassExe => Path.Combine(SawgrassDir, SawgrassExeName);
    private static string SawgrassVersionFile => Path.Combine(SawgrassDir, "version.txt");

    private static string? SawgrassVersion()
    {
        try { return File.Exists(SawgrassVersionFile) ? File.ReadAllText(SawgrassVersionFile).Trim() : null; }
        catch (IOException) { return null; }
    }

    // The runners MK Trainer VI and VR Mod can be installed into (the same as World Smith Trainer VI).
    private static readonly string[] ModFolderRunners =
    new string[]
    {
        RunnerIds.Darner, RunnerIds.Bogdy, RunnerIds.Vodka, RunnerIds.VodkaRdna, RunnerIds.VodkaContinued,
        RunnerIds.CnfCommunity, RunnerIds.Lmb, RunnerIds.CnfAmd, RunnerIds.Tequila,
    }.Where(RunnerRegistry.IsOffered).ToArray();

    private static List<string> InstalledKeys(Dictionary<string, string> record) =>
        ModFolderRunners.Where(record.ContainsKey).ToList();

    private static async Task<(string Tag, string Url)> ReadAssetReleaseAsync(string api, Func<string, bool> wanted, string what)
    {
        using var resp = await ApiHttp.GetAsync(api);
        resp.EnsureSuccessStatusCode();
        using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
        var tag = TagOfRelease(doc.RootElement);
        var url = FindAssetUrl(doc.RootElement, wanted);
        if (string.IsNullOrEmpty(tag) || url == null) throw new InvalidDataException($"The newest release has no {what}.");
        return (tag, url);
    }

    private Task<(string Tag, string Url)> MkLatestAsync() =>
        ReadAssetReleaseAsync(MkLatestApi, n => n.Equals(MkFile, StringComparison.OrdinalIgnoreCase), MkFile);

    private Task<(string Tag, string Url)> VrLatestAsync() => ReadAssetReleaseAsync(VrLatestApi,
        n => n.StartsWith("gta6-vr-", StringComparison.OrdinalIgnoreCase) && n.EndsWith(".zip", StringComparison.OrdinalIgnoreCase),
        "gta6-vr zip");

    private Task<(string Tag, string Url)> SawgrassLatestAsync() =>
        ReadAssetReleaseAsync(SawgrassLatestApi, n => n.Equals(SawgrassExeName, StringComparison.OrdinalIgnoreCase), SawgrassExeName);

    // ----- shared panel text and runner picker -----

    private static string ModPanelStatus(bool busy, string? latest, IReadOnlyCollection<string> versions) =>
        busy ? "Working..."
        : latest == null ? ""
        : versions.Count == 0 ? $"Latest version: {latest}"
        : versions.Any(v => !SameTag(v, latest)) ? $"Update available: {latest}"
        : $"Up to date ({latest}).";

    private void RefreshFolderModPanel(Dictionary<string, string> record, bool busy, string? latest,
        Button install, Button check, Button delete, TextBlock runners, TextBlock status)
    {
        var keys = InstalledKeys(record);
        install.IsEnabled = check.IsEnabled = !busy;
        delete.IsEnabled = !busy && keys.Count > 0;
        runners.Text = keys.Count == 0
            ? "Not installed for any runner."
            : "Installed for: " + string.Join(", ", keys.Select(k => $"{WorldSmithRunnerName(k)} ({record[k]})"));
        status.Text = ModPanelStatus(busy, latest, keys.Select(k => record[k]).ToList());
    }

    private void RefreshNewModPanels()
    {
        if (SawgrassInstallButton == null) return;
        RefreshFolderModPanel(_config.MkTrainerInstalled, _mkBusy, _mkLatestTag,
            MkInstallButton, MkCheckButton, MkDeleteButton, MkRunnersText, MkStatusText);
        RefreshFolderModPanel(_config.VrModInstalled, _vrBusy, _vrLatestTag,
            VrInstallButton, VrCheckButton, VrDeleteButton, VrRunnersText, VrStatusText);

        RefreshFolderModPanel(_config.SnowInstalled, _snowBusy, _snowLatestTag,
            SnowInstallButton, SnowCheckButton, SnowDeleteButton, SnowRunnersText, SnowStatusText);

        RefreshFolderModPanel(_config.InfernoInstalled, _infernoBusy, _infernoLatestTag,
            InfernoInstallButton, InfernoCheckButton, InfernoDeleteButton, InfernoRunnersText, InfernoStatusText);

        var installed = File.Exists(SawgrassExe);
        SawgrassInstallButton.IsEnabled = SawgrassCheckButton.IsEnabled = !_sawgrassBusy;
        SawgrassLaunchButton.IsEnabled = SawgrassDeleteButton.IsEnabled = !_sawgrassBusy && installed;
        SawgrassRunnersText.Text = installed ? $"Installed ({SawgrassVersion() ?? "?"})." : "Not installed.";
        SawgrassStatusText.Text = ModPanelStatus(_sawgrassBusy, _sawgrassLatestTag,
            installed ? [SawgrassVersion() ?? "?"] : []);
    }

    /// <summary>Runs one mod's job with its busy flag set, and reports a failure.</summary>
    private async Task RunNewModAsync(string caption, Action<bool> busy, Func<Task> work)
    {
        busy(true);
        RefreshNewModPanels();
        try { await work(); }
        catch (Exception ex) { LocBox.Show(ex.Message, caption, MessageBoxButton.OK, MessageBoxImage.Warning); }
        finally
        {
            busy(false);
            RefreshNewModPanels();
        }
    }

    /// <summary>Offers only the runners installed on this PC. Null when there are none or the player cancels.</summary>
    private List<string>? AskInstalledRunners(string caption, string heading, List<string> preselected)
    {
        var keys = ModFolderRunners.Where(WorldSmithRunnerReady).ToList();
        if (keys.Count == 0)
        {
            LocBox.Show("None of the supported runners is installed.", caption, MessageBoxButton.OK, MessageBoxImage.Information);
            return null;
        }
        var boxes = keys.Select(k => new CheckBox
        {
            Content = WorldSmithRunnerName(k),
            IsChecked = preselected.Contains(k),
            Margin = new Thickness(0, 0, 0, 8),
            FontSize = 13,
            Foreground = ThemeBrushes.Get("Text.Primary"),
        }).ToList();
        var ok = new Button { Content = "Install", Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(18, 8, 18, 8), IsDefault = true };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        var win = NewDialog(caption, 460, 200 + boxes.Count * 32);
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
        var body = new List<UIElement> { Txt(heading, 14, "Text.Heading") };
        body.AddRange(boxes);
        win.Content = DialogLayout(body, ok, cancel);
        win.ShowDialog();
        return picked ? keys.Where((_, i) => boxes[i].IsChecked == true).ToList() : null;
    }

    /// <summary>Darner loads its mods folder only when told to.</summary>
    private void AskDarnerMods(List<string> chosen, string caption)
    {
        if (chosen.Contains(RunnerIds.Darner) && NvReadSettings().GetValueOrDefault("DARNER_MODS") != "1" &&
            LocBox.Show("Enable mods for Darner? Darner will load every DLL in its mods folder the next time it starts.",
                caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            NvWriteSettings(new[] { ("DARNER_MODS", "1", "") });
    }

    private bool GameRunningFor(string caption)
    {
        if (_launchCts == null && _sessions.Count == 0) return false;
        LocBox.Show("Close the game first.", caption, MessageBoxButton.OK, MessageBoxImage.Information);
        return true;
    }

    private void DeleteFolderMod(string caption, Dictionary<string, string> record, string[] files, string question)
    {
        var keys = InstalledKeys(record);
        if (keys.Count == 0 || GameRunningFor(caption)) return;
        if (LocBox.Show(question + " " + string.Join(", ", keys.Select(WorldSmithRunnerName)),
                caption, MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        var errors = new List<string>();
        foreach (var key in keys)
        {
            try
            {
                foreach (var file in files) ModPackage.Delete(WorldSmithModsFolder(key), file);
                record.Remove(key);
            }
            catch (DirectoryNotFoundException) { record.Remove(key); }
            catch (Exception ex) { errors.Add($"{WorldSmithRunnerName(key)}: {ex.Message}"); }
        }
        _configService.Save(_config);
        RefreshNewModPanels();
        if (errors.Count > 0)
            LocBox.Show(string.Join(Environment.NewLine, errors), caption, MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    // ----- MK Trainer VI -----

    private async Task MkInstallIntoAsync(string tag, string url, List<string> keys)
    {
        using var dll = await ModPackage.DownloadAsync(DownloadHttp, url);
        foreach (var key in keys)
        {
            var folder = WorldSmithModsFolder(key);
            ModPackage.Install(dll, folder, MkFile, folder);
            _config.MkTrainerInstalled[key] = tag;
            _configService.Save(_config);
        }
    }

    private async Task MkChooseAndInstallAsync(string tag, string url)
    {
        if (AskInstalledRunners(MkCaption, "Install mktrainervi.dll into:", InstalledKeys(_config.MkTrainerInstalled))
            is not { } chosen) return;
        AskDarnerMods(chosen, MkCaption);
        await RunNewModAsync(MkCaption, b => _mkBusy = b, () => MkInstallIntoAsync(tag, url, chosen));
    }

    private void MkInstallMenu_Click(object sender, RoutedEventArgs e)
    {
        if (!_mkBusy) MkInstallMenu.IsOpen = true;
    }

    private async void MkInstallLatest_Click(object sender, RoutedEventArgs e)
    {
        MkInstallMenu.IsOpen = false;
        if (_mkBusy || GameRunningFor(MkCaption)) return;
        (string Tag, string Url)? release = null;
        await RunNewModAsync(MkCaption, b => _mkBusy = b, async () => release = await MkLatestAsync());
        if (release is not { } latest) return;
        _mkLatestTag = latest.Tag;
        await MkChooseAndInstallAsync(latest.Tag, latest.Url);
    }

    private async void MkInstallOld_Click(object sender, RoutedEventArgs e)
    {
        MkInstallMenu.IsOpen = false;
        if (_mkBusy || GameRunningFor(MkCaption)) return;
        var releases = new List<(string Tag, string Url)>();
        await RunNewModAsync(MkCaption, b => _mkBusy = b, async () =>
        {
            using var resp = await ApiHttp.GetAsync(MkReleasesApi);
            resp.EnsureSuccessStatusCode();
            using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
            foreach (var release in doc.RootElement.EnumerateArray())
            {
                var tag = TagOfRelease(release);
                var url = FindAssetUrl(release, n => n.Equals(MkFile, StringComparison.OrdinalIgnoreCase));
                if (!string.IsNullOrEmpty(tag) && url != null) releases.Add((tag, url));
            }
            if (releases.Count == 0) throw new InvalidDataException($"No release with {MkFile} was found.");
        });
        if (releases.Count == 0 || PickOldRelease(MkCaption, releases) is not { } picked) return;
        await MkChooseAndInstallAsync(picked.Tag, picked.Url);
    }

    private (string Tag, string Url)? PickOldRelease(string caption, List<(string Tag, string Url)> releases)
    {
        var win = NewDialog(caption, 520, 560);
        (string Tag, string Url)? picked = null;
        var stack = new StackPanel();
        foreach (var release in releases)
        {
            var button = new Button
            {
                Content = release.Tag,
                Style = (Style)FindResource("SecondaryButton"),
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Padding = new Thickness(14, 8, 14, 8),
                Margin = new Thickness(0, 0, 0, 6),
            };
            button.Click += (_, _) =>
            {
                picked = release;
                win.Close();
            };
            stack.Children.Add(button);
        }
        var close = new Button { Content = "Close", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        win.Content = DialogLayout(new UIElement[]
        {
            Txt("Choose a version to download:", 14, "Text.Heading"),
            new ScrollViewer { Content = stack, Height = 410, VerticalScrollBarVisibility = ScrollBarVisibility.Auto },
        }, close);
        win.ShowDialog();
        return picked;
    }

    private async void MkCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_mkBusy) return;
        await RunNewModAsync(MkCaption, b => _mkBusy = b, async () => _mkLatestTag = (await MkLatestAsync()).Tag);
    }

    private void MkGitHub_Click(object sender, RoutedEventArgs e) => ExternalLink.Open(MkPage);

    private void MkDelete_Click(object sender, RoutedEventArgs e)
    {
        if (!_mkBusy)
            DeleteFolderMod(MkCaption, _config.MkTrainerInstalled, [MkFile], "Delete mktrainervi.dll from:");
    }

    // ----- VR Mod -----

    /// <summary>Downloads the release zip once and copies its mods files into each runner. A player's .toml settings
    /// are left as they are.</summary>
    private async Task VrInstallIntoAsync(string tag, string url, List<string> keys)
    {
        var temp = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName() + ".zip");
        try
        {
            await using (var output = File.Create(temp))
            {
                using var response = await DownloadHttp.GetAsync(url, System.Net.Http.HttpCompletionOption.ResponseHeadersRead);
                response.EnsureSuccessStatusCode();
                await response.Content.CopyToAsync(output);
            }
            await DownloadCheck.EnsureFileAsync(DownloadHttp, url, temp);

            using var zip = ZipFile.OpenRead(temp);
            var files = new Dictionary<string, MemoryStream>();
            foreach (var name in VrDlls.Concat(VrSettings))
            {
                var entry = zip.Entries.FirstOrDefault(x => x.FullName.Replace('\\', '/')
                    .EndsWith("/mods/" + name, StringComparison.OrdinalIgnoreCase))
                    ?? throw new InvalidDataException($"The release zip has no mods/{name}.");
                var data = new MemoryStream();
                using (var input = entry.Open()) input.CopyTo(data);
                if (VrDlls.Contains(name)) ModPackage.CheckDll(data, requireX64: true);
                files[name] = data;
            }
            foreach (var key in keys)
            {
                var folder = WorldSmithModsFolder(key);
                foreach (var (name, data) in files)
                {
                    if (VrSettings.Contains(name) && File.Exists(Path.Combine(folder, name))) continue;
                    ModPackage.Install(data, folder, name, folder);
                }
                _config.VrModInstalled[key] = tag;
                _configService.Save(_config);
            }
        }
        finally
        {
            if (File.Exists(temp)) File.Delete(temp);
        }
    }

    private async void VrInstall_Click(object sender, RoutedEventArgs e)
    {
        if (_vrBusy || GameRunningFor(VrCaption)) return;
        if (AskInstalledRunners(VrCaption, "Install the VR mod into:", InstalledKeys(_config.VrModInstalled))
            is not { } chosen) return;
        AskDarnerMods(chosen, VrCaption);
        await RunNewModAsync(VrCaption, b => _vrBusy = b, async () =>
        {
            var latest = await VrLatestAsync();
            _vrLatestTag = latest.Tag;
            await VrInstallIntoAsync(latest.Tag, latest.Url, chosen);
        });
    }

    private async void VrCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_vrBusy) return;
        await RunNewModAsync(VrCaption, b => _vrBusy = b, async () => _vrLatestTag = (await VrLatestAsync()).Tag);
    }

    private void VrGitHub_Click(object sender, RoutedEventArgs e) => ExternalLink.Open(VrPage);

    private void VrDelete_Click(object sender, RoutedEventArgs e)
    {
        if (!_vrBusy)
            DeleteFolderMod(VrCaption, _config.VrModInstalled, VrDlls, "Delete the VR mod (your .toml settings are kept) from:");
    }

    // ----- Sawgrass -----

    private async Task SawgrassDownloadAsync()
    {
        var (tag, url) = await SawgrassLatestAsync();
        _sawgrassLatestTag = tag;
        Directory.CreateDirectory(SawgrassDir);
        var temp = SawgrassExe + ".download";
        try
        {
            await using (var output = File.Create(temp))
            {
                using var response = await DownloadHttp.GetAsync(url, System.Net.Http.HttpCompletionOption.ResponseHeadersRead);
                response.EnsureSuccessStatusCode();
                await response.Content.CopyToAsync(output);
            }
            await DownloadCheck.EnsureFileAsync(DownloadHttp, url, temp);
            File.Move(temp, SawgrassExe, overwrite: true);
            File.WriteAllText(SawgrassVersionFile, tag);
        }
        finally
        {
            if (File.Exists(temp)) File.Delete(temp);
        }
    }

    private async void SawgrassInstall_Click(object sender, RoutedEventArgs e)
    {
        if (_sawgrassBusy) return;
        await RunNewModAsync(SawgrassCaption, b => _sawgrassBusy = b, SawgrassDownloadAsync);
    }

#if AVALONIA
    private async void SawgrassLaunch_Click(object sender, RoutedEventArgs e)
    {
        if (_sawgrassBusy || !File.Exists(SawgrassExe)) return;
        try
        {
            var log = _runnerLogs.WriterFor(SawgrassCaption);
            await Services.Proton.EnsureAsync(log, CancellationToken.None);
            Process.Start(Services.Proton.Wrap(new ProcessStartInfo(SawgrassExe) { WorkingDirectory = SawgrassDir }, log));
        }
        catch (Exception ex) { LocBox.Show(ex.Message, SawgrassCaption, MessageBoxButton.OK, MessageBoxImage.Warning); }
    }
#else
    private void SawgrassLaunch_Click(object sender, RoutedEventArgs e)
    {
        if (_sawgrassBusy || !File.Exists(SawgrassExe)) return;
        try { Process.Start(new ProcessStartInfo(SawgrassExe) { UseShellExecute = true, WorkingDirectory = SawgrassDir }); }
        catch (Exception ex) { LocBox.Show(ex.Message, SawgrassCaption, MessageBoxButton.OK, MessageBoxImage.Warning); }
    }
#endif

    private async void SawgrassCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_sawgrassBusy) return;
        await RunNewModAsync(SawgrassCaption, b => _sawgrassBusy = b,
            async () => _sawgrassLatestTag = (await SawgrassLatestAsync()).Tag);
    }

    private void SawgrassGitHub_Click(object sender, RoutedEventArgs e) => ExternalLink.Open(SawgrassPage);

    private void SawgrassDelete_Click(object sender, RoutedEventArgs e)
    {
        if (_sawgrassBusy || !File.Exists(SawgrassExe)) return;
        if (LocBox.Show("Delete the Sawgrass launcher? Its own settings are kept.", SawgrassCaption,
                MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        try
        {
            File.Delete(SawgrassExe);
            File.Delete(SawgrassVersionFile);
        }
        catch (Exception ex) { LocBox.Show(ex.Message, SawgrassCaption, MessageBoxButton.OK, MessageBoxImage.Warning); }
        RefreshNewModPanels();
    }

    // ----- "Check updates for all mods" -----

    private async Task<ModUpdate?> CheckFolderModUpdate(string name, Dictionary<string, string> record,
        Func<Task<(string Tag, string Url)>> fetch, Func<string, string, List<string>, Task> install)
    {
        if (InstalledKeys(record).Count == 0) return null;
        var (tag, url) = await fetch();
        var keys = InstalledKeys(record).Where(k => !SameTag(record[k], tag)).ToList();
        return Behind(name, tag, keys.Select(WorldSmithRunnerName), () => install(tag, url, keys));
    }

    private Task<ModUpdate?> CheckMkUpdate() =>
        CheckFolderModUpdate(MkCaption, _config.MkTrainerInstalled, MkLatestAsync, MkInstallIntoAsync);

    private Task<ModUpdate?> CheckVrUpdate() =>
        CheckFolderModUpdate(VrCaption, _config.VrModInstalled, VrLatestAsync, VrInstallIntoAsync);

    private async Task<ModUpdate?> CheckSawgrassUpdate()
    {
        if (!File.Exists(SawgrassExe)) return null;
        var tag = (await SawgrassLatestAsync()).Tag;
        _sawgrassLatestTag = tag;
        return Behind(SawgrassCaption, tag, SameTag(SawgrassVersion(), tag) ? [] : [SawgrassCaption], SawgrassDownloadAsync);
    }
}
