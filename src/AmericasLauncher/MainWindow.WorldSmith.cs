// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Linq;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Services;

using AmericasLauncher.Models;

namespace AmericasLauncher;

/// <summary>
/// Auto Mod Installer (Mods page): World Smith Trainer VI. Install downloads worldsmith.dll from the newest GitHub
/// release, Install old lets the user pick an earlier release. Then the user chooses the runners (Darner, VIctory Based,
/// Vodka, Community CNF-Larp and Larp-AMD). Only a completed download replaces the installed file.
/// </summary>
public partial class MainWindow
{
    private const string WorldSmithApi = "https://git.gtahub.st/api/v1/repos/WorldSmith/WorldSmithTrainerVI/releases/latest";
    private const string WorldSmithReleasesApi = "https://git.gtahub.st/api/v1/repos/WorldSmith/WorldSmithTrainerVI/releases?limit=30";
    private const string WorldSmithPage = "https://git.gtahub.st/WorldSmith/WorldSmithTrainerVI";
    private const string WorldSmithFile = "worldsmith.dll";


    private string? _wsLatestTag;   // null until "Check for updates" (or Install) has read the release
    private string? _wsLatestUrl;
    private bool _wsBusy;

    private static string WorldSmithRunnerName(string key) => BuiltInRunners.Find(key)?.Title ?? "VIctory Based Runners";

    private string WorldSmithModsFolder(string key) => key switch
    {
        RunnerIds.Darner => Path.Combine(VictoryHome(), "mods"),
        RunnerIds.CnfCommunity => CnfCommunityModsPath,
        RunnerIds.Lmb => LmbModsPath,
        RunnerIds.CnfAmd => CnfAmdModsPath,
        RunnerIds.Vodka => RunnerService.VodkaModsFor(RuntimeVodkaProfile()),
        RunnerIds.VodkaRdna => RunnerService.VodkaModsFor(RuntimeVodkaRdnaProfile()),
        RunnerIds.VodkaContinued => RunnerService.VodkaModsFor(RuntimeVodkaContinuedProfile()),
        RunnerIds.Bogdy => Path.Combine(BogdyPackage.Root, "mods"),
        RunnerIds.Tequila => TequilaService.ModsDir,
        _ => Path.Combine(VictoryBasedHome(), "mods")
    };

    private List<string> WorldSmithInstalledRunners() =>
        new[] { RunnerIds.Darner, "victory", RunnerIds.Bogdy, RunnerIds.Vodka, RunnerIds.VodkaRdna, RunnerIds.VodkaContinued, RunnerIds.CnfCommunity, RunnerIds.Lmb, RunnerIds.CnfAmd, RunnerIds.Tequila }
            .Where(k => _config.WorldSmithInstalled.ContainsKey(k)).ToList();

    private void RefreshWorldSmithPanel()
    {
        if (WorldSmithInstallButton == null) return;
        var installed = WorldSmithInstalledRunners();
        var hasUpdate = _wsLatestTag != null && installed.Any(k =>
            !string.Equals(_config.WorldSmithInstalled[k], _wsLatestTag, StringComparison.OrdinalIgnoreCase));

        WorldSmithInstallButton.IsEnabled = !_wsBusy;
        WorldSmithCheckButton.IsEnabled = !_wsBusy;
        WorldSmithDeleteButton.IsEnabled = !_wsBusy && installed.Count > 0;

        WorldSmithRunnersText.Text = installed.Count == 0
            ? "Not installed for any runner."
            : "Installed for: " + string.Join(", ", installed.Select(k => $"{WorldSmithRunnerName(k)} ({_config.WorldSmithInstalled[k]})"));

        WorldSmithStatusText.Text = _wsBusy ? "Working..."
            : _wsLatestTag == null ? ""
            : hasUpdate ? $"Update available: {_wsLatestTag}"
            : installed.Count == 0 ? $"Latest version: {_wsLatestTag}"
            : $"Up to date ({_wsLatestTag}).";
    }

    /// <summary>Reads the tag and the worldsmith.dll download URL of one release. The URL is empty when the release has no dll.</summary>
    private static (string Tag, string Url) WorldSmithReadRelease(System.Text.Json.JsonElement release)
    {
        var tag = JsonText(release, "tag_name");
        if (release.TryGetProperty("assets", out var assets) && assets.ValueKind == System.Text.Json.JsonValueKind.Array)
        {
            foreach (var asset in assets.EnumerateArray())
            {
                if (string.Equals(JsonText(asset, "name"), WorldSmithFile, StringComparison.OrdinalIgnoreCase))
                    return (tag, JsonText(asset, "browser_download_url"));
            }
        }
        return (tag, "");
    }

    /// <summary>Reads the newest release. Returns false (with a message) when it cannot.</summary>
    private async Task<bool> WorldSmithFetchLatestAsync()
    {
        try
        {
            using var resp = await ApiHttp.GetAsync(WorldSmithApi);
            resp.EnsureSuccessStatusCode();
            using var doc = System.Text.Json.JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
            var (tag, url) = WorldSmithReadRelease(doc.RootElement);
            if (tag.Length == 0 || url.Length == 0) throw new InvalidOperationException("the newest release has no worldsmith.dll.");
            _wsLatestTag = tag;
            _wsLatestUrl = url;
            return true;
        }
        catch (Exception ex)
        {
            _wsLatestTag = null;
            _wsLatestUrl = null;
            LocBox.Show("Could not read the World Smith Trainer VI release page: " + ex.Message, "World Smith Trainer VI", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }
    }

    /// <summary>Reads up to 30 releases that have a worldsmith.dll, newest first.</summary>
    private static async Task<List<(string Tag, string Url)>> WorldSmithFetchReleasesAsync()
    {
        var list = new List<(string Tag, string Url)>();
        using var resp = await ApiHttp.GetAsync(WorldSmithReleasesApi);
        resp.EnsureSuccessStatusCode();
        using var doc = System.Text.Json.JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
        if (doc.RootElement.ValueKind != System.Text.Json.JsonValueKind.Array) return list;
        foreach (var release in doc.RootElement.EnumerateArray())
        {
            var (tag, url) = WorldSmithReadRelease(release);
            if (tag.Length > 0 && url.Length > 0) list.Add((tag, url));
        }
        return list;
    }

    private async void WorldSmithCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_wsBusy) return;
        _wsBusy = true;
        RefreshWorldSmithPanel();
        try { await WorldSmithFetchLatestAsync(); }
        finally { _wsBusy = false; }
        RefreshWorldSmithPanel();
    }

    private void WorldSmithGitHub_Click(object sender, RoutedEventArgs e) =>
        AmericasLauncher.Services.ExternalLink.Open(WorldSmithPage);

    /// <summary>Deletes only worldsmith.dll from the runners it is installed for.</summary>
    private void WorldSmithDelete_Click(object sender, RoutedEventArgs e)
    {
        if (_wsBusy) return;
        var installed = WorldSmithInstalledRunners();
        if (installed.Count == 0) return;
        if (LocBox.Show("Delete worldsmith.dll from: " + string.Join(", ", installed.Select(WorldSmithRunnerName)) + "? Other mods are not touched.",
                "World Smith Trainer VI", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;
        var errors = new List<string>();
        foreach (var key in installed)
        {
            try
            {
                ModPackage.Delete(WorldSmithModsFolder(key), WorldSmithFile);
                _config.WorldSmithInstalled.Remove(key);
            }
            catch (Exception ex) { errors.Add(WorldSmithRunnerName(key) + ": " + ex.Message); }
        }
        _configService.Save(_config);
        RefreshWorldSmithPanel();
        RefreshModsPage();
        if (errors.Count > 0)
            LocBox.Show("Could not delete everything: " + string.Join("; ", errors), "World Smith Trainer VI", MessageBoxButton.OK, MessageBoxImage.Error);
    }

    /// <summary>Asks which runner(s) to install into. Installed runners start checked. Null when cancelled.</summary>
    /// <summary>A runner counts as installed when its mods folder's parent (the runner folder) exists.</summary>
    private bool WorldSmithRunnerReady(string key)
    {
        var parent = Path.GetDirectoryName(WorldSmithModsFolder(key));
        return !string.IsNullOrEmpty(parent) && Directory.Exists(parent);
    }

    private List<string>? WorldSmithAskRunners(List<string> preselected)
    {
        CheckBox RunnerBox(BuiltInRunner runner) => new()
        {
            Visibility = RunnerRegistry.IsOffered(runner.Id) ? Visibility.Visible : Visibility.Collapsed,
            Content = runner.Title,
            IsChecked = preselected.Contains(runner.Id) && WorldSmithRunnerReady(runner.Id),
            IsEnabled = WorldSmithRunnerReady(runner.Id),
            Margin = new Thickness(0, 0, 0, 8),
            FontSize = 13,
            Foreground = ThemeBrushes.Get("Text.Primary")
        };
        var darnerBox = RunnerBox(BuiltInRunners.Darner);
        var bogdyBox = RunnerBox(BuiltInRunners.Bogdy);
        var vodkaBox = RunnerBox(BuiltInRunners.Vodka);
        var vodkaRdnaBox = RunnerBox(BuiltInRunners.VodkaRdna);
        var vodkaContinuedBox = RunnerBox(BuiltInRunners.VodkaContinued);
        var tequilaBox = RunnerBox(BuiltInRunners.Tequila);
        var communityBox = RunnerBox(BuiltInRunners.CnfCommunity);
        var lmbBox = RunnerBox(BuiltInRunners.Lmb);
        var amdBox = RunnerBox(BuiltInRunners.CnfAmd);
        var ok = new Button { Content = "Install", Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(18, 8, 18, 8), IsDefault = true };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        var win = NewDialog("World Smith Trainer VI", 460, 580);
        var picked = false;
        ok.Click += (_, _) =>
        {
            if (darnerBox.IsChecked != true && bogdyBox.IsChecked != true && vodkaBox.IsChecked != true && vodkaRdnaBox.IsChecked != true && vodkaContinuedBox.IsChecked != true && tequilaBox.IsChecked != true && communityBox.IsChecked != true && lmbBox.IsChecked != true && amdBox.IsChecked != true)
            {
                LocBox.Show(win, "Choose at least one runner.", "World Smith Trainer VI", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            picked = true;
            win.Close();
        };
        win.Content = DialogLayout(new UIElement[]
        {
            Txt("Install worldsmith.dll into:", 14, "Text.Heading"),
            darnerBox,
            bogdyBox,
            vodkaBox,
            vodkaRdnaBox,
            vodkaContinuedBox,
            communityBox,
            lmbBox,
            amdBox,
            tequilaBox
        }, ok, cancel);
        win.ShowDialog();
        if (!picked) return null;

        var chosen = new List<string>();
        if (darnerBox.IsChecked == true) chosen.Add(RunnerIds.Darner);
        if (bogdyBox.IsChecked == true) chosen.Add(RunnerIds.Bogdy);
        if (vodkaBox.IsChecked == true) chosen.Add(RunnerIds.Vodka);
        if (vodkaRdnaBox.IsChecked == true) chosen.Add(RunnerIds.VodkaRdna);
        if (vodkaContinuedBox.IsChecked == true) chosen.Add(RunnerIds.VodkaContinued);
        if (tequilaBox.IsChecked == true) chosen.Add(RunnerIds.Tequila);
        if (communityBox.IsChecked == true) chosen.Add(RunnerIds.CnfCommunity);
        if (lmbBox.IsChecked == true) chosen.Add(RunnerIds.Lmb);
        if (amdBox.IsChecked == true) chosen.Add(RunnerIds.CnfAmd);
        return chosen;
    }

    private void WorldSmithInstallMenu_Click(object sender, RoutedEventArgs e)
    {
        if (_wsBusy) return;
        WorldSmithInstallMenu.IsOpen = true;
    }

    /// <summary>Install: downloads the newest worldsmith.dll.</summary>
    private async void WorldSmithInstallLatest_Click(object sender, RoutedEventArgs e)
    {
        WorldSmithInstallMenu.IsOpen = false;
        if (_wsBusy) return;
        if (_wsLatestTag == null || _wsLatestUrl == null)
        {
            _wsBusy = true;
            RefreshWorldSmithPanel();
            try { await WorldSmithFetchLatestAsync(); }
            finally { _wsBusy = false; }
            RefreshWorldSmithPanel();
            if (_wsLatestTag == null || _wsLatestUrl == null) return;
        }
        await WorldSmithInstallAsync(_wsLatestTag!, _wsLatestUrl!);
    }

    /// <summary>Install old: the user picks an earlier release, then the runners, then that release's dll is downloaded.</summary>
    private async void WorldSmithInstallOld_Click(object sender, RoutedEventArgs e)
    {
        WorldSmithInstallMenu.IsOpen = false;
        if (_wsBusy) return;

        _wsBusy = true;
        RefreshWorldSmithPanel();
        List<(string Tag, string Url)> releases;
        try { releases = await WorldSmithFetchReleasesAsync(); }
        catch (Exception ex)
        {
            LocBox.Show("Could not read the World Smith Trainer VI releases: " + ex.Message, "World Smith Trainer VI", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        finally
        {
            _wsBusy = false;
            RefreshWorldSmithPanel();
        }
        if (releases.Count == 0)
        {
            LocBox.Show("No World Smith Trainer VI release with a worldsmith.dll was found.", "World Smith Trainer VI", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var (tag, url) = WorldSmithPickRelease(releases);
        if (tag == null || url == null) return;
        await WorldSmithInstallAsync(tag, url);
    }

    /// <summary>Lists the releases, one button each. Returns the picked release, or nulls when closed.</summary>
    private (string? Tag, string? Url) WorldSmithPickRelease(List<(string Tag, string Url)> releases)
    {
        var win = NewDialog("Install an older World Smith Trainer VI", 520, 560);
        string? pickedTag = null, pickedUrl = null;
        var stack = new StackPanel();
        foreach (var (tag, url) in releases)
        {
            var label = tag + (string.Equals(tag, _wsLatestTag, StringComparison.OrdinalIgnoreCase) ? "  (newest)" : "");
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
            Txt("Choose a World Smith Trainer VI version to download:", 14, "Text.Heading"),
            new ScrollViewer { Content = stack, Height = 410, VerticalScrollBarVisibility = ScrollBarVisibility.Auto }
        }, close);
        win.ShowDialog();
        return (pickedTag, pickedUrl);
    }

    /// <summary>Asks the runners, then downloads one release's worldsmith.dll and copies it into each chosen runner.</summary>
    private async Task WorldSmithInstallAsync(string tag, string url)
    {
        var chosen = WorldSmithAskRunners(WorldSmithInstalledRunners());
        if (chosen == null || chosen.Count == 0) return;
        var enableDarnerMods = chosen.Contains(RunnerIds.Darner) &&
            NvReadSettings().GetValueOrDefault("DARNER_MODS") != "1" &&
            LocBox.Show("Enable mods for Darner? Darner will load every DLL in its mods folder the next time it starts.",
                "World Smith Trainer VI", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;

        _wsBusy = true;
        RefreshWorldSmithPanel();
        var errors = new List<string>();
        try
        {
            var targets = chosen.ToDictionary(key => key, WorldSmithModsFolder);
            using var dll = await ModPackage.DownloadAsync(DownloadHttp, url);
            foreach (var (key, folder) in targets)
            {
                try
                {
                    ModPackage.Install(dll, folder, WorldSmithFile, WorldSmithModsFolder(key));
                    _config.WorldSmithInstalled[key] = tag;
                    if (key == RunnerIds.Darner && enableDarnerMods)
                        NvWriteSettings(new[] { ("DARNER_MODS", "1", "") });
                }
                catch (Exception ex) { errors.Add(WorldSmithRunnerName(key) + ": " + ex.Message); }
            }
            _configService.Save(_config);
        }
        catch (Exception ex)
        {
            errors.Add(ex.Message);
        }
        finally { _wsBusy = false; }
        RefreshWorldSmithPanel();
        RefreshModsPage();
        if (errors.Count > 0)
            LocBox.Show("Could not install World Smith Trainer VI: " + string.Join("; ", errors), "World Smith Trainer VI", MessageBoxButton.OK, MessageBoxImage.Error);
    }
}
