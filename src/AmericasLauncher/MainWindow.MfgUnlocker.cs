// SPDX-License-Identifier: GPL-2.0-only
using System.Linq;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Auto Mod Installer (Mods page): MFG Unlocker for Nvidia (dashdogy/MFG-Unlocker). Install downloads the MFGUnlocker zip of
/// the newest release, Install old lets the user pick an earlier release. The zip's MFGUnlocker.dll is copied into the mods
/// folder of the chosen runners under its own name, MFGUnlocker.dll. Delete removes only that file. Nvidia only: AMD runners
/// are not offered.
/// </summary>
public partial class MainWindow
{
    private const string MfgApi = "https://api.github.com/repos/dashdogy/MFG-Unlocker/releases/latest";
    private const string MfgReleasesApi = "https://api.github.com/repos/dashdogy/MFG-Unlocker/releases?per_page=30";
    private const string MfgPage = "https://github.com/dashdogy/MFG-Unlocker";
    private const string MfgFileName = "MFGUnlocker.dll";

    private string? _mfgLatestTag;   // null until "Check for updates" (or Install) has read the release
    private string? _mfgLatestUrl;
    private bool _mfgBusy;

    private List<string> MfgInstalledRunners() =>
        new[] { WorldSmithKeyDarner, WorldSmithKeyVictory, WorldSmithKeyCommunity }
            .Where(k => _config.MfgUnlockerInstalled.ContainsKey(k)).ToList();

    private void RefreshMfgPanel()
    {
        if (MfgInstallButton == null) return;
        var installed = MfgInstalledRunners();
        var hasUpdate = _mfgLatestTag != null && installed.Any(k =>
            !string.Equals(_config.MfgUnlockerInstalled[k], _mfgLatestTag, StringComparison.OrdinalIgnoreCase));

        MfgInstallButton.IsEnabled = !_mfgBusy;
        MfgCheckButton.IsEnabled = !_mfgBusy;
        MfgDeleteButton.IsEnabled = !_mfgBusy && installed.Count > 0;

        MfgRunnersText.Text = installed.Count == 0
            ? Localizer.T("Not installed for any runner.")
            : string.Format(Localizer.T("Installed for: {0}"),
                string.Join(", ", installed.Select(k => $"{WorldSmithRunnerName(k)} ({_config.MfgUnlockerInstalled[k]})")));

        MfgStatusText.Text = _mfgBusy ? Localizer.T("Working...")
            : _mfgLatestTag == null ? ""
            : hasUpdate ? string.Format(Localizer.T("Update available: {0}"), _mfgLatestTag)
            : installed.Count == 0 ? string.Format(Localizer.T("Latest version: {0}"), _mfgLatestTag)
            : string.Format(Localizer.T("Up to date ({0})."), _mfgLatestTag);
    }

    /// <summary>Reads the tag and the MFGUnlocker zip URL of one release. The URL is empty when the release has no such zip.</summary>
    private static (string Tag, string Url) MfgReadRelease(System.Text.Json.JsonElement release)
    {
        var tag = JsonText(release, "tag_name");
        if (release.TryGetProperty("assets", out var assets) && assets.ValueKind == System.Text.Json.JsonValueKind.Array)
        {
            foreach (var asset in assets.EnumerateArray())
            {
                var name = JsonText(asset, "name");
                if (name.StartsWith("MFGUnlocker", StringComparison.OrdinalIgnoreCase) && name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                    return (tag, JsonText(asset, "browser_download_url"));
            }
        }
        return (tag, "");
    }

    /// <summary>Reads the newest release. Returns false (with a message) when it cannot.</summary>
    private async Task<bool> MfgFetchLatestAsync()
    {
        try
        {
            using var resp = await ApiHttp.GetAsync(MfgApi);
            resp.EnsureSuccessStatusCode();
            using var doc = System.Text.Json.JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
            var (tag, url) = MfgReadRelease(doc.RootElement);
            if (tag.Length == 0 || url.Length == 0) throw new InvalidOperationException(Localizer.T("The newest release has no MFGUnlocker zip."));
            _mfgLatestTag = tag;
            _mfgLatestUrl = url;
            return true;
        }
        catch (Exception ex)
        {
            _mfgLatestTag = null;
            _mfgLatestUrl = null;
            LocBox.Show(string.Format(Localizer.T("Could not read the MFG Unlocker release page: {0}"), ex.Message), "MFG Unlocker for Nvidia", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }
    }

    /// <summary>Reads up to 30 releases that have an MFGUnlocker zip, newest first.</summary>
    private static async Task<List<(string Tag, string Url)>> MfgFetchReleasesAsync()
    {
        var list = new List<(string Tag, string Url)>();
        using var resp = await ApiHttp.GetAsync(MfgReleasesApi);
        resp.EnsureSuccessStatusCode();
        using var doc = System.Text.Json.JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
        if (doc.RootElement.ValueKind != System.Text.Json.JsonValueKind.Array) return list;
        foreach (var release in doc.RootElement.EnumerateArray())
        {
            var (tag, url) = MfgReadRelease(release);
            if (tag.Length > 0 && url.Length > 0) list.Add((tag, url));
        }
        return list;
    }

    private async void MfgCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_mfgBusy) return;
        _mfgBusy = true;
        RefreshMfgPanel();
        try { await MfgFetchLatestAsync(); }
        finally { _mfgBusy = false; }
        RefreshMfgPanel();
    }

    private void MfgGitHub_Click(object sender, RoutedEventArgs e) =>
        AmericasLauncher.Services.ExternalLink.Open(MfgPage);

    /// <summary>Deletes only the MFGUnlocker.dll this mod placed, from the runners it is installed for.</summary>
    private void MfgDelete_Click(object sender, RoutedEventArgs e)
    {
        if (_mfgBusy) return;
        var installed = MfgInstalledRunners();
        if (installed.Count == 0) return;
        if (LocBox.Show(string.Format(Localizer.T("Delete MFGUnlocker.dll from: {0}? Other mods are not touched."),
                string.Join(", ", installed.Select(WorldSmithRunnerName))),
                "MFG Unlocker for Nvidia", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;
        var errors = new List<string>();
        foreach (var key in installed)
        {
            try
            {
                ModPackage.Delete(WorldSmithModsFolder(key), MfgFileName);
                _config.MfgUnlockerInstalled.Remove(key);
            }
            catch (Exception ex) { errors.Add(WorldSmithRunnerName(key) + ": " + ex.Message); }
        }
        _configService.Save(_config);
        RefreshMfgPanel();
        RefreshModsPage();
        if (errors.Count > 0)
            LocBox.Show(string.Format(Localizer.T("Could not delete everything: {0}"), string.Join("; ", errors)), "MFG Unlocker for Nvidia", MessageBoxButton.OK, MessageBoxImage.Error);
    }

    /// <summary>Asks which runner(s) to install into. Installed runners start checked. Null when cancelled.</summary>
    private List<string>? MfgAskRunners(List<string> preselected)
    {
        CheckBox RunnerBox(string label, string key) => new()
        {
            Content = label,
            IsChecked = preselected.Contains(key),
            Margin = new Thickness(0, 0, 0, 8),
            FontSize = 13,
            Foreground = ThemeBrushes.Get("Text.Primary")
        };
        var darnerBox = RunnerBox("Darner", WorldSmithKeyDarner);
        var victoryBox = RunnerBox("VIctory Based Runners", WorldSmithKeyVictory);
        var communityBox = RunnerBox("Larpcity (Community)", WorldSmithKeyCommunity);
        var ok = new Button { Content = "Install", Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(18, 8, 18, 8), IsDefault = true };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        var win = NewDialog("MFG Unlocker for Nvidia", 460, 330);
        var picked = false;
        ok.Click += (_, _) =>
        {
            if (darnerBox.IsChecked != true && victoryBox.IsChecked != true && communityBox.IsChecked != true)
            {
                LocBox.Show(win, "Choose at least one runner.", "MFG Unlocker for Nvidia", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            picked = true;
            win.Close();
        };
        win.Content = DialogLayout(new UIElement[]
        {
            Txt("Install MFG Unlocker into:", 14, "Text.Heading"),
            darnerBox,
            victoryBox,
            communityBox
        }, ok, cancel);
        win.ShowDialog();
        if (!picked) return null;

        var chosen = new List<string>();
        if (darnerBox.IsChecked == true) chosen.Add(WorldSmithKeyDarner);
        if (victoryBox.IsChecked == true) chosen.Add(WorldSmithKeyVictory);
        if (communityBox.IsChecked == true) chosen.Add(WorldSmithKeyCommunity);
        return chosen;
    }

    private void MfgInstallMenu_Click(object sender, RoutedEventArgs e)
    {
        if (_mfgBusy) return;
        MfgInstallMenu.IsOpen = true;
    }

    /// <summary>Install: downloads the newest MFGUnlocker zip.</summary>
    private async void MfgInstallLatest_Click(object sender, RoutedEventArgs e)
    {
        MfgInstallMenu.IsOpen = false;
        if (_mfgBusy) return;
        if (_mfgLatestTag == null || _mfgLatestUrl == null)
        {
            _mfgBusy = true;
            RefreshMfgPanel();
            try { await MfgFetchLatestAsync(); }
            finally { _mfgBusy = false; }
            RefreshMfgPanel();
            if (_mfgLatestTag == null || _mfgLatestUrl == null) return;
        }
        await MfgInstallAsync(_mfgLatestTag!, _mfgLatestUrl!);
    }

    /// <summary>Install old: the user picks an earlier release, then the runners, then that release is installed.</summary>
    private async void MfgInstallOld_Click(object sender, RoutedEventArgs e)
    {
        MfgInstallMenu.IsOpen = false;
        if (_mfgBusy) return;

        _mfgBusy = true;
        RefreshMfgPanel();
        List<(string Tag, string Url)> releases;
        try { releases = await MfgFetchReleasesAsync(); }
        catch (Exception ex)
        {
            LocBox.Show(string.Format(Localizer.T("Could not read the MFG Unlocker releases: {0}"), ex.Message), "MFG Unlocker for Nvidia", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        finally
        {
            _mfgBusy = false;
            RefreshMfgPanel();
        }
        if (releases.Count == 0)
        {
            LocBox.Show("No MFG Unlocker release with a zip was found.", "MFG Unlocker for Nvidia", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var (tag, url) = MfgPickRelease(releases);
        if (tag == null || url == null) return;
        await MfgInstallAsync(tag, url);
    }

    /// <summary>Lists the releases, one button each. Returns the picked release, or nulls when closed.</summary>
    private (string? Tag, string? Url) MfgPickRelease(List<(string Tag, string Url)> releases)
    {
        var win = NewDialog("Install an older MFG Unlocker", 520, 560);
        string? pickedTag = null, pickedUrl = null;
        var stack = new StackPanel();
        foreach (var (tag, url) in releases)
        {
            var label = tag + (string.Equals(tag, _mfgLatestTag, StringComparison.OrdinalIgnoreCase) ? "  " + Localizer.T("(newest)") : "");
            var button = new Button
            {
                Content = label,
                Style = (Style)FindResource("SecondaryButton"),
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Padding = new Thickness(14, 8, 14, 8),
                Margin = new Thickness(0, 0, 0, 6)
            };
            button.Click += (_, _) =>
            {
                pickedTag = tag;
                pickedUrl = url;
                win.Close();
            };
            stack.Children.Add(button);
        }
        var close = new Button { Content = "Close", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        win.Content = DialogLayout(new UIElement[]
        {
            Txt("Choose an MFG Unlocker version to download:", 14, "Text.Heading"),
            new ScrollViewer { Content = stack, Height = 410, VerticalScrollBarVisibility = ScrollBarVisibility.Auto }
        }, close);
        win.ShowDialog();
        return (pickedTag, pickedUrl);
    }

    /// <summary>Downloads one release's zip, copies its MFGUnlocker.dll under the same name, and copies it into each chosen runner.</summary>
    private async Task MfgInstallAsync(string tag, string url)
    {
        var chosen = MfgAskRunners(MfgInstalledRunners());
        if (chosen == null || chosen.Count == 0) return;

        _mfgBusy = true;
        RefreshMfgPanel();
        var errors = new List<string>();
        try
        {
            var targets = chosen.ToDictionary(key => key, WorldSmithModsFolder);
            using var dll = await ModPackage.DownloadAsync(NvidiaHttp, url, MfgFileName);
            foreach (var (key, folder) in targets)
            {
                try
                {
                    ModPackage.Install(dll, folder, MfgFileName, WorldSmithModsFolder(key));
                    _config.MfgUnlockerInstalled[key] = tag;
                }
                catch (Exception ex) { errors.Add(WorldSmithRunnerName(key) + ": " + ex.Message); }
            }
            _configService.Save(_config);
        }
        catch (Exception ex)
        {
            errors.Add(ex.Message);
        }
        finally { _mfgBusy = false; }
        RefreshMfgPanel();
        RefreshModsPage();
        if (errors.Count > 0)
            LocBox.Show(string.Format(Localizer.T("Could not install MFG Unlocker: {0}"), string.Join("; ", errors)), "MFG Unlocker for Nvidia", MessageBoxButton.OK, MessageBoxImage.Error);
    }
}
