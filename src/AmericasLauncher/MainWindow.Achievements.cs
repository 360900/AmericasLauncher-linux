// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Linq;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
#endif
using AmericasLauncher.Services;

using AmericasLauncher.Models;

namespace AmericasLauncher;

/// <summary>
/// Auto Mod Installer (Mods page): SumoNoir Achievements (Sumo1433/SumoNoir-Achievements). The release's
/// Achievements.dll goes into the mods folder of each chosen runner, the same way as World Smith Trainer VI.
/// The author lists larp, Vodka, MiniXS and larp-amd; the runners here are the ones the launcher knows of those.
/// </summary>
public partial class MainWindow
{
    private const string AchievementsApi = "https://api.github.com/repos/Sumo1433/SumoNoir-Achievements/releases/latest";
    private const string AchievementsReleasesApi = "https://api.github.com/repos/Sumo1433/SumoNoir-Achievements/releases?per_page=30";
    private const string AchievementsPage = "https://github.com/Sumo1433/SumoNoir-Achievements";
    private const string AchievementsFile = "Achievements.dll";


    private string? _achLatestTag;   // null until "Check for updates" (or Install) has read the release
    private string? _achLatestUrl;
    private bool _achBusy;

    private static string AchievementsRunnerName(string key) => BuiltInRunners.TitleFor(key);

    private string AchievementsModsFolder(string key) => key switch
    {
        RunnerIds.Vodka => RunnerService.VodkaModsDirectory,
        RunnerIds.VodkaContinued => RunnerService.VodkaModsFor(RuntimeVodkaContinuedProfile()),
        RunnerIds.CnfCommunity => CnfCommunityModsPath,
        RunnerIds.Lmb => LmbModsPath,
        RunnerIds.CnfAmd => CnfAmdModsPath,
        _ => Path.Combine(MiniXsService.Dir, "mods")
    };

    private List<string> AchievementsInstalledRunners() =>
        new[] { RunnerIds.Vodka, RunnerIds.VodkaContinued, RunnerIds.CnfCommunity, RunnerIds.Lmb, RunnerIds.CnfAmd, RunnerIds.MiniXs }
            .Where(k => _config.AchievementsInstalled.ContainsKey(k)).ToList();

    private void RefreshAchievementsPanel()
    {
        if (AchievementsInstallButton == null) return;
        var installed = AchievementsInstalledRunners();
        var hasUpdate = _achLatestTag != null && installed.Any(k =>
            !string.Equals(_config.AchievementsInstalled[k], _achLatestTag, StringComparison.OrdinalIgnoreCase));

        AchievementsInstallButton.IsEnabled = !_achBusy;
        AchievementsCheckButton.IsEnabled = !_achBusy;
        AchievementsDeleteButton.IsEnabled = !_achBusy && installed.Count > 0;

        AchievementsRunnersText.Text = installed.Count == 0
            ? "Not installed for any runner."
            : "Installed for: " + string.Join(", ", installed.Select(k => $"{AchievementsRunnerName(k)} ({_config.AchievementsInstalled[k]})"));

        AchievementsStatusText.Text = _achBusy ? "Working..."
            : _achLatestTag == null ? ""
            : hasUpdate ? $"Update available: {_achLatestTag}"
            : installed.Count == 0 ? $"Latest version: {_achLatestTag}"
            : $"Up to date ({_achLatestTag}).";
    }

    /// <summary>Reads the tag and the Achievements.dll download URL of one release. The URL is empty when the release has no dll.</summary>
    private static (string Tag, string Url) AchievementsReadRelease(System.Text.Json.JsonElement release)
    {
        var tag = JsonText(release, "tag_name");
        if (release.TryGetProperty("assets", out var assets) && assets.ValueKind == System.Text.Json.JsonValueKind.Array)
        {
            foreach (var asset in assets.EnumerateArray())
            {
                if (string.Equals(JsonText(asset, "name"), AchievementsFile, StringComparison.OrdinalIgnoreCase))
                    return (tag, JsonText(asset, "browser_download_url"));
            }
        }
        return (tag, "");
    }

    /// <summary>Reads the newest release. Returns false (with a message) when it cannot.</summary>
    private async Task<bool> AchievementsFetchLatestAsync()
    {
        try
        {
            using var resp = await ApiHttp.GetAsync(AchievementsApi);
            resp.EnsureSuccessStatusCode();
            using var doc = System.Text.Json.JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
            var (tag, url) = AchievementsReadRelease(doc.RootElement);
            if (tag.Length == 0 || url.Length == 0) throw new InvalidOperationException("the newest release has no Achievements.dll.");
            _achLatestTag = tag;
            _achLatestUrl = url;
            return true;
        }
        catch (Exception ex)
        {
            _achLatestTag = null;
            _achLatestUrl = null;
            LocBox.Show("Could not read the SumoNoir Achievements release page: " + ex.Message, "SumoNoir Achievements", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }
    }

    /// <summary>Reads up to 30 releases that have an Achievements.dll, newest first.</summary>
    private static async Task<List<(string Tag, string Url)>> AchievementsFetchReleasesAsync()
    {
        var list = new List<(string Tag, string Url)>();
        using var resp = await ApiHttp.GetAsync(AchievementsReleasesApi);
        resp.EnsureSuccessStatusCode();
        using var doc = System.Text.Json.JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
        if (doc.RootElement.ValueKind != System.Text.Json.JsonValueKind.Array) return list;
        foreach (var release in doc.RootElement.EnumerateArray())
        {
            var (tag, url) = AchievementsReadRelease(release);
            if (tag.Length > 0 && url.Length > 0) list.Add((tag, url));
        }
        return list;
    }

    private async void AchievementsCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_achBusy) return;
        _achBusy = true;
        RefreshAchievementsPanel();
        try { await AchievementsFetchLatestAsync(); }
        finally { _achBusy = false; }
        RefreshAchievementsPanel();
    }

    private void AchievementsGitHub_Click(object sender, RoutedEventArgs e) =>
        AmericasLauncher.Services.ExternalLink.Open(AchievementsPage);

    /// <summary>Deletes only Achievements.dll from the runners it is installed for.</summary>
    private void AchievementsDelete_Click(object sender, RoutedEventArgs e)
    {
        if (_achBusy) return;
        var installed = AchievementsInstalledRunners();
        if (installed.Count == 0) return;
        if (LocBox.Show("Delete Achievements.dll from: " + string.Join(", ", installed.Select(AchievementsRunnerName)) + "? Other mods are not touched. Your progress and settings are kept.",
                "SumoNoir Achievements", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;
        var errors = new List<string>();
        foreach (var key in installed)
        {
            try
            {
                ModPackage.Delete(AchievementsModsFolder(key), AchievementsFile);
                _config.AchievementsInstalled.Remove(key);
            }
            catch (Exception ex) { errors.Add(AchievementsRunnerName(key) + ": " + ex.Message); }
        }
        _configService.Save(_config);
        RefreshAchievementsPanel();
        RefreshModsPage();
        if (errors.Count > 0)
            LocBox.Show("Could not delete everything: " + string.Join("; ", errors), "SumoNoir Achievements", MessageBoxButton.OK, MessageBoxImage.Error);
    }

    /// <summary>Asks which runner(s) to install into. Installed runners start checked. Null when cancelled.</summary>
    private List<string>? AchievementsAskRunners(List<string> preselected)
    {
        CheckBox RunnerBox(BuiltInRunner runner) => new()
        {
            Visibility = RunnerRegistry.IsOffered(runner.Id) ? Visibility.Visible : Visibility.Collapsed,
            Content = runner.Title,
            IsChecked = preselected.Contains(runner.Id),
            Margin = new Thickness(0, 0, 0, 8),
            FontSize = 13,
            Foreground = ThemeBrushes.Get("Text.Primary")
        };
        var vodkaBox = RunnerBox(BuiltInRunners.Vodka);
        var vodkaContinuedBox = RunnerBox(BuiltInRunners.VodkaContinued);
        var communityBox = RunnerBox(BuiltInRunners.CnfCommunity);
        var lmbBox = RunnerBox(BuiltInRunners.Lmb);
        var amdBox = RunnerBox(BuiltInRunners.CnfAmd);
        var miniXsBox = RunnerBox(BuiltInRunners.MiniXs);
        var ok = new Button { Content = "Install", Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(18, 8, 18, 8), IsDefault = true };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        var win = NewDialog("SumoNoir Achievements", 460, 410);
        var picked = false;
        ok.Click += (_, _) =>
        {
            if (vodkaBox.IsChecked != true && vodkaContinuedBox.IsChecked != true && communityBox.IsChecked != true && lmbBox.IsChecked != true && amdBox.IsChecked != true && miniXsBox.IsChecked != true)
            {
                LocBox.Show(win, "Choose at least one runner.", "SumoNoir Achievements", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            picked = true;
            win.Close();
        };
        win.Content = DialogLayout(new UIElement[]
        {
            Txt("Install Achievements.dll into:", 14, "Text.Heading"),
            vodkaBox,
            vodkaContinuedBox,
            communityBox,
            lmbBox,
            amdBox,
            miniXsBox
        }, ok, cancel);
        win.ShowDialog();
        if (!picked) return null;

        var chosen = new List<string>();
        if (vodkaBox.IsChecked == true) chosen.Add(RunnerIds.Vodka);
        if (vodkaContinuedBox.IsChecked == true) chosen.Add(RunnerIds.VodkaContinued);
        if (communityBox.IsChecked == true) chosen.Add(RunnerIds.CnfCommunity);
        if (lmbBox.IsChecked == true) chosen.Add(RunnerIds.Lmb);
        if (amdBox.IsChecked == true) chosen.Add(RunnerIds.CnfAmd);
        if (miniXsBox.IsChecked == true) chosen.Add(RunnerIds.MiniXs);
        return chosen;
    }

    private void AchievementsInstallMenu_Click(object sender, RoutedEventArgs e)
    {
        if (_achBusy) return;
        AchievementsInstallMenu.IsOpen = true;
    }

    /// <summary>Install: downloads the newest Achievements.dll.</summary>
    private async void AchievementsInstallLatest_Click(object sender, RoutedEventArgs e)
    {
        AchievementsInstallMenu.IsOpen = false;
        if (_achBusy) return;
        if (_achLatestTag == null || _achLatestUrl == null)
        {
            _achBusy = true;
            RefreshAchievementsPanel();
            try { await AchievementsFetchLatestAsync(); }
            finally { _achBusy = false; }
            RefreshAchievementsPanel();
            if (_achLatestTag == null || _achLatestUrl == null) return;
        }
        await AchievementsInstallAsync(_achLatestTag!, _achLatestUrl!);
    }

    /// <summary>Install old: the user picks an earlier release, then the runners, then that release's dll is downloaded.</summary>
    private async void AchievementsInstallOld_Click(object sender, RoutedEventArgs e)
    {
        AchievementsInstallMenu.IsOpen = false;
        if (_achBusy) return;

        _achBusy = true;
        RefreshAchievementsPanel();
        List<(string Tag, string Url)> releases;
        try { releases = await AchievementsFetchReleasesAsync(); }
        catch (Exception ex)
        {
            LocBox.Show("Could not read the SumoNoir Achievements releases: " + ex.Message, "SumoNoir Achievements", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        finally
        {
            _achBusy = false;
            RefreshAchievementsPanel();
        }
        if (releases.Count == 0)
        {
            LocBox.Show("No SumoNoir Achievements release with an Achievements.dll was found.", "SumoNoir Achievements", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var (tag, url) = AchievementsPickRelease(releases);
        if (tag == null || url == null) return;
        await AchievementsInstallAsync(tag, url);
    }

    /// <summary>Lists the releases, one button each. Returns the picked release, or nulls when closed.</summary>
    private (string? Tag, string? Url) AchievementsPickRelease(List<(string Tag, string Url)> releases)
    {
        var win = NewDialog("Install an older SumoNoir Achievements", 520, 560);
        string? pickedTag = null, pickedUrl = null;
        var stack = new StackPanel();
        foreach (var (tag, url) in releases)
        {
            var label = tag + (string.Equals(tag, _achLatestTag, StringComparison.OrdinalIgnoreCase) ? "  (newest)" : "");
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
            Txt("Choose a SumoNoir Achievements version to download:", 14, "Text.Heading"),
            new ScrollViewer { Content = stack, Height = 410, VerticalScrollBarVisibility = ScrollBarVisibility.Auto }
        }, close);
        win.ShowDialog();
        return (pickedTag, pickedUrl);
    }

    /// <summary>Asks the runners, then downloads one release's Achievements.dll and copies it into each chosen runner.</summary>
    private async Task AchievementsInstallAsync(string tag, string url)
    {
        var chosen = AchievementsAskRunners(AchievementsInstalledRunners());
        if (chosen == null || chosen.Count == 0) return;

        _achBusy = true;
        RefreshAchievementsPanel();
        var errors = new List<string>();
        try
        {
            using var dll = await ModPackage.DownloadAsync(DownloadHttp, url);
            foreach (var key in chosen)
            {
                var folder = AchievementsModsFolder(key);
                try
                {
                    ModPackage.Install(dll, folder, AchievementsFile, folder);
                    _config.AchievementsInstalled[key] = tag;
                }
                catch (Exception ex) { errors.Add(AchievementsRunnerName(key) + ": " + ex.Message); }
            }
            _configService.Save(_config);
        }
        catch (Exception ex)
        {
            errors.Add(ex.Message);
        }
        finally { _achBusy = false; }
        RefreshAchievementsPanel();
        RefreshModsPage();
        if (errors.Count > 0)
            LocBox.Show("Could not install SumoNoir Achievements: " + string.Join("; ", errors), "SumoNoir Achievements", MessageBoxButton.OK, MessageBoxImage.Error);
    }
}
