using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Tequila on Launch Game. The card uses the shared Install, Play and Check buttons (see PageRunnerActions).
/// Install offers Install Stable or Select Version. Play writes the Game Folder to runner\game_dir.txt, then starts launch.exe.
/// </summary>
public partial class MainWindow
{
    private void TequilaLog(string message) => _runnerLogs.Get(RunnerIds.Tequila).Write(message);

    private bool _tqRunning;
    private bool _tqBusy;

    private PageRunnerActions TequilaActions() => new(
        IsInstalled: () => TequilaService.IsInstalled,
        IsBusy: () => _tqBusy || _tqRunning,
        IsRunning: () => _tqRunning,
        GetExecutablePath: () => TequilaService.LauncherExe,
        GetVersionTag: () => TequilaService.LoadState().Tag ?? "",
        CheckInstalledVersionAsync: CheckTequilaChannelAsync,
        ShowStatus: _ => { },
        Install: ShowTequilaInstallMenu,
        CheckForUpdatesAsync: CheckTequilaAsync,
        Play: TequilaPlay_Click,
        // Play reads the Game Folder from Settings, so Settings opens the same window as the other runners.
        OpenSettings: _ => ShowGameSettings())
    {
        PlayLabel = "▶  Play",
    };

    /// <summary>Compares the installed tag with the newest release in the install's channel.</summary>
    private static async Task<UpdateStatus> CheckTequilaChannelAsync(string installedTag)
    {
        if (!TequilaService.IsInstalled) return UpdateStatus.NotInstalled;
        var channel = TequilaService.LoadState().Channel;
        var releases = await TequilaService.GetReleasesAsync().WaitAsync(TimeSpan.FromSeconds(25));
        if (releases.Count == 0) return UpdateStatus.Unknown;
        if (channel == "stable" && releases.All(r => r.PreRelease)) return UpdateStatus.Unknown;
        return TequilaService.FindUpdate(releases, installedTag, channel) != null
            ? UpdateStatus.UpdateAvailable
            : UpdateStatus.UpToDate;
    }

    private async Task CheckTequilaAsync()
    {
        if (!TequilaService.IsInstalled)
        {
            TequilaLog("Not installed. Click Install.");
            return;
        }
        var state = TequilaService.LoadState();
        _tqBusy = true;
        UpdatePageRunnerUi();
        try
        {
            var status = await CheckTequilaChannelAsync(state.Tag ?? "");
            if (_runnerRegistry.FindProfile(RunnerIds.Tequila) is { } profile)
                SetPageUpdate(profile, status == UpdateStatus.UpdateAvailable);
            TequilaLog(status switch
            {
                UpdateStatus.UpdateAvailable => "A newer Tequila release is available. Use Install to update.",
                UpdateStatus.UpToDate => $"Up to date: {state.Tag}.",
                _ => "Could not check for updates right now."
            });
        }
        catch (Exception ex)
        {
            TequilaLog("Could not check for updates: " + ex.Message);
        }
        finally
        {
            _tqBusy = false;
            UpdatePageRunnerUi();
        }
    }

    private Popup? _tqInstallMenu;

    /// <summary>Install ▾ opens a small menu under the button, like LMB's: Install Stable or Select Version.</summary>
    private void ShowTequilaInstallMenu()
    {
        if (_tqBusy || _tqRunning) return;
        var stable = new Button { Content = "Install Stable", Style = (Style)FindResource("MenuItemButton"), ToolTip = "The newest stable release." };
        var select = new Button { Content = "Select Version", Style = (Style)FindResource("MenuItemButton"), ToolTip = "Pick any release from the list, pre-releases included." };
        var menu = new Popup
        {
            Placement = PlacementMode.Bottom,
#if AVALONIA
            IsLightDismissEnabled = true,
#else
            StaysOpen = false,
            AllowsTransparency = true,
#endif
            PlacementTarget = InstallButton,
            Child = new Border
            {
                Style = (Style)FindResource("MenuSurface"),
                Child = new StackPanel { MinWidth = 220, Children = { stable, select } },
            },
        };
        stable.Click += (_, _) =>
        {
            menu.IsOpen = false;
            _ = TequilaInstallAsync(stable: true, pickedTag: null);
        };
        select.Click += async (_, _) =>
        {
            menu.IsOpen = false;
            await TequilaSelectVersionAsync();
        };
        _tqInstallMenu = menu;
        menu.IsOpen = true;
    }

    private async Task TequilaSelectVersionAsync()
    {
        if (_tqBusy || _tqRunning) return;
        List<TequilaService.Release> releases;
        try { releases = await TequilaService.GetReleasesAsync(); }
        catch (Exception ex) { TequilaLog("ERROR: Could not load releases: " + ex.Message); return; }
        var tag = PickTequilaRelease(releases);
        if (tag != null) await TequilaInstallAsync(stable: false, pickedTag: tag);
    }

    private async Task TequilaInstallAsync(bool stable, string? pickedTag)
    {
        bool first = TequilaService.LoadState().Tag == null;
        bool installed = false;
        _tqBusy = true;
        UpdatePageRunnerUi();
        try
        {
            var releases = await TequilaService.GetReleasesAsync();
            var chosen = stable
                ? TequilaService.LatestStable(releases) ?? throw new InvalidOperationException("No stable release was found.")
                : releases.FirstOrDefault(r => r.Tag == pickedTag) ?? throw new InvalidOperationException("No version was picked.");

            await TequilaService.InstallAsync(chosen, _config?.GameFolder ?? "", msg => Dispatcher.BeginInvoke(() => TequilaLog(msg)));

            var state = TequilaService.LoadState();
            state.Channel = stable ? "stable" : "select";
            TequilaService.SaveState(state);
            TequilaLog($"Installed {chosen.Tag} ({(stable ? "Install Stable" : "Select Version")}).");
            SyncPageRunnerStates();   // the card turns green
            RefreshLocationBars();
            installed = true;
        }
        catch (Exception ex)
        {
            TequilaLog("ERROR: Installation failed: " + ex.Message);
        }
        finally
        {
            _tqBusy = false;
            UpdatePageRunnerUi();
        }
        // First install: runtime first, then the game settings once the runtime window is closed.
        if (installed && first)
        {
            ShowTequilaRuntimeDialog();
            ShowTequilaGameSettings();
        }
    }

    /// <summary>Select Version: every release, pre-releases included. Returns the tag picked, or null.</summary>
    private string? PickTequilaRelease(List<TequilaService.Release> releases)
    {
        if (releases.Count == 0) return null;
        string? picked = null;
        var list = new ListBox
        {
            Height = 300,
            Margin = new Thickness(0, 0, 0, 12),
            ItemsSource = releases.Select(r => r.Tag + (r.PreRelease ? "   (pre-release)" : "")).ToList(),
            SelectedIndex = 0,
        };
        var install = new Button { Content = "Install", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 6, 18, 7), IsDefault = true, HorizontalAlignment = HorizontalAlignment.Left };
        var window = new Window
        {
            Title = "Select Tequila version",
            Owner = this,
            Width = 380,
            SizeToContent = SizeToContent.Height,
            ResizeMode = ResizeMode.NoResize,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Background = ThemeBrushes.Get("Surface.Card"),
        };
        ThemeService.ApplyWindowTheme(window);
        install.Click += (_, _) =>
        {
            if (list.SelectedIndex < 0) return;
            picked = releases[list.SelectedIndex].Tag;
            window.Close();
        };
        window.Content = new StackPanel { Margin = new Thickness(20), Children = { list, install } };
        window.ShowDialog();
        return picked;
    }

    /// <summary>
    /// Play: writes the Game Folder to runner\game_dir.txt (so a changed folder is used at each start),
    /// then runs launch.exe with the Series S or Series X flag.
    /// </summary>
    private async void TequilaPlay_Click(object sender, RoutedEventArgs e)
    {
        if (_tqRunning || _tqBusy || !TequilaService.IsInstalled || BlockedByRunningGame()) return;
        var gameFolder = _config?.GameFolder ?? "";
        if (string.IsNullOrWhiteSpace(gameFolder))
        {
            TequilaLog("Set the Game Folder in Settings first.");
            return;
        }
        if (!BeginSharedPlay(BuiltInRunners.Tequila)) return;
        _tqRunning = true;
        _tqCts = new CancellationTokenSource();
        try
        {
            // Starts the play-time count and the session screen (MainWindow.Session.cs), as for the other runners.
            PlayTimeStart(BuiltInRunners.Tequila);
            TequilaTryWriteGameDir(gameFolder);
            var state = TequilaService.LoadState();
            TequilaLog($"Launching Tequila ({(state.SeriesS ? "Series S" : "Series X")}) for {gameFolder}");
            HideRunProblem();
            var code = await ProcessRunner.RunAsync(TequilaService.LauncherExe, state.SeriesS ? "--series-s" : "--series-x",
                TequilaService.Dir, line => TequilaLog(line), _tqCts.Token);
            TequilaLog($"launch.exe exited with code {code}.");
        }
        catch (Exception ex)
        {
            TequilaLog("ERROR: " + ex.Message);
        }
        finally
        {
            _tqRunning = false;
            _tqCts?.Dispose();
            _tqCts = null;
            // Stops the count, ends the shared-saves session, backs up the saves and closes the session screen.
            var summary = PlayTimeStop(RunnerIds.Tequila);
            if (summary != null) TequilaLog(summary);
            UpdatePageRunnerUi();
        }
    }

    private CancellationTokenSource? _tqCts;

    /// <summary>Session screen's Stop: cancels the launch.exe process.</summary>
    private void TequilaStop() => _tqCts?.Cancel();

    /// <summary>The "Installed in" bar: the Tequila folder, with Open only.</summary>
    private Spot TequilaSpot() => new(RunnerIds.Tequila, "Tequila", TequilaService.Dir,
        TequilaService.IsInstalled ? SpotState.Installed : SpotState.NotInstalled, null, null, []);

    /// <summary>
    /// Which runtime components are in runner\bin. Tequila ships its own builds, so a component counts when its
    /// folder there has files (the hashes of Vodka's copies would not match).
    /// </summary>
    private static Dictionary<string, bool> TequilaRuntimePresence()
    {
        var found = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
        var vodka = RuntimeCheck.Manifest().GetValueOrDefault(RunnerIds.Vodka);
        foreach (var (key, _) in TequilaService.Runtimes)
        {
            var files = vodka?.Files.Where(f => f.Component == key).ToList() ?? new List<RuntimeCheck.RuntimeFile>();
            if (key == "MFG")
            {
                // The MFG-Unlocker counts as installed when its DLL is in runner\mods.
                found[key] = File.Exists(TequilaService.MfgDll);
                continue;
            }
            found[key] = files.Any(f => File.Exists(Path.Combine(TequilaService.BinDir, f.Path)))
                || files.Select(f => Path.GetDirectoryName(Path.Combine(TequilaService.BinDir, f.Path))).Distinct()
                    .Any(dir => dir != null && Directory.Exists(dir) && Directory.EnumerateFiles(dir).Any());
        }
        return found;
    }

    /// <summary>Downloads runtime files into Tequila's runner folder (runner\bin), with Vodka's runtime script.</summary>
    private async Task DownloadTequilaRuntimeAsync(string[] keys, Action<string> show)
    {
        var profile = RuntimeVodkaProfile();
        if (profile == null)
        {
            show("Vodka's source is not downloaded. Pick Install Stable in the Vodka Install Source menu first.");
            return;
        }
        Directory.CreateDirectory(TequilaService.BinDir);
        await DownloadVodkaRuntimesAsync(profile, keys, msg => Dispatcher.BeginInvoke(() => show(msg)), TequilaService.BinDir, RunnerIds.Tequila);

        // The MFG-Unlocker DLL goes into runner\mods (no sub-folder), where the check looks for it.
        if (keys.Contains("MFG"))
        {
            var dll = Path.Combine(TequilaService.BinDir, "mfg", "MFGUnlocker.dll");
            if (File.Exists(dll))
            {
                Directory.CreateDirectory(TequilaService.ModsDir);
                File.Copy(dll, TequilaService.MfgDll, true);
            }
            else
            {
                show("MFG-Unlocker was not found after the download: " + dll);
            }
        }
    }

    /// <summary>Runtime: one row per component with its status and an Install button when it is missing.</summary>
    private void ShowTequilaRuntimeDialog()
    {
        var rows = new StackPanel();
        var note = new TextBlock { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 12, 0, 0), FontSize = 12, Foreground = ThemeBrushes.Get("Text.Muted") };
        var downloadAll = new Button { Content = "Download all", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(14, 6, 14, 7), HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 16, 0, 0) };
        var panel = new StackPanel { Margin = new Thickness(20), Children = { rows, downloadAll, note } };
        var window = new Window
        {
            Title = "Tequila runtime",
            Owner = this,
            Width = 520,
            SizeToContent = SizeToContent.Height,
            ResizeMode = ResizeMode.NoResize,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Background = ThemeBrushes.Get("Surface.Card"),
            Content = panel,
        };
        ThemeService.ApplyWindowTheme(window);

        async Task Refresh()
        {
            rows.Children.Clear();
            var presence = TequilaRuntimePresence();
            foreach (var (key, label) in TequilaService.Runtimes)
            {
                bool done = presence.GetValueOrDefault(key);

                var line = new Grid { Margin = new Thickness(0, 5, 0, 5) };
                line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                line.Children.Add(new TextBlock { Text = label, FontSize = 13, Foreground = ThemeBrushes.Get("Text.Body"), VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap });
                var status = new TextBlock
                {
                    Text = done ? "✓ found in runner\\bin" : "✗ not found",
                    FontSize = 12, FontWeight = FontWeights.SemiBold, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12, 0, 0, 0),
                    Foreground = ThemeBrushes.Get(done ? "Status.Success" : "Status.Attention"),
                };
                Grid.SetColumn(status, 1);
                line.Children.Add(status);
                if (!done)
                {
                    var install = new Button { Content = "Install", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(12, 3, 12, 4), FontSize = 12, Margin = new Thickness(12, 0, 0, 0) };
                    install.Click += async (_, _) =>
                    {
                        install.IsEnabled = false;
                        await DownloadTequilaRuntimeAsync(new[] { key }, msg => note.Text = msg);
                        await Refresh();
                    };
                    Grid.SetColumn(install, 2);
                    line.Children.Add(install);
                }
                rows.Children.Add(line);
            }
        }

        downloadAll.Click += async (_, _) =>
        {
            downloadAll.IsEnabled = false;
            await DownloadTequilaRuntimeAsync(TequilaService.Runtimes.Select(r => r.Key).ToArray(), msg => note.Text = msg);
            downloadAll.IsEnabled = true;
            await Refresh();
        };
        window.Closed += (_, _) => UpdatePageRunnerUi();

        _ = Refresh();
        window.ShowDialog();
    }

    /// <summary>Deletes everything in the Tequila folder except the data folder, after a confirmation.</summary>
    private void TequilaUninstall_Click(object sender, RoutedEventArgs e)
    {
        if (LocBox.Show("Uninstall Tequila? Every file in the Tequila folder is deleted except the data folder.",
                "Uninstall Tequila", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;
        var root = TequilaService.Dir;
        var failed = new List<string>();
        if (Directory.Exists(root))
        {
            foreach (var entry in Directory.EnumerateFileSystemEntries(root))
            {
                if (string.Equals(Path.GetFileName(entry), "data", StringComparison.OrdinalIgnoreCase)) continue;
                try
                {
                    if (Directory.Exists(entry)) Directory.Delete(entry, recursive: true);
                    else File.Delete(entry);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    failed.Add(Path.GetFileName(entry));
                }
            }
        }
        UpdatePageRunnerUi();
        if (failed.Count > 0)
            LocBox.Show("Some files could not be deleted (is Tequila running?): " + string.Join(", ", failed),
                "Uninstall Tequila", MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    /// <summary>Hides the Tequila rows for other runners.</summary>
    private void HideTequilaCardRows()
    {
        TequilaBreakA.Visibility = Visibility.Collapsed;
        TequilaToolRow.Visibility = Visibility.Collapsed;
        TequilaBreakB.Visibility = Visibility.Collapsed;
        TequilaGameSettingsButton.Visibility = Visibility.Collapsed;
        TequilaRuntimeButton.Visibility = Visibility.Collapsed;
        TequilaUninstallButton.Visibility = Visibility.Collapsed;
    }

    /// <summary>
    /// The LMB-style card: Install and Check for updates are always there, Launch Game stays off until Tequila is installed,
    /// and the version and GitHub link show under them.
    /// </summary>
    private void ApplyTequilaCardLayout(bool installed, bool idle, string versionTag)
    {
        if (_launchCts == null) SetLaunchButtonAction(RunnerPrimaryAction.Play, "▶  Play");
        LaunchButton.Visibility = Visibility.Visible;
        LaunchButton.IsEnabled = installed && idle;

        InstallButton.Visibility = Visibility.Visible;
        InstallButton.Content = "Install ▾";
        InstallButton.ToolTip = "Install Stable gets the newest stable release. Select Version lists every release.";
        InstallButton.IsEnabled = idle;

        RunnerCheckButton.Visibility = Visibility.Visible;
        RunnerGithubButton.Visibility = Visibility.Visible;
        // Tequila has its own Runtime button in the tool row; the shared one stays hidden.
        RuntimeButton.Visibility = Visibility.Collapsed;
        TequilaBreakA.Visibility = Visibility.Visible;
        TequilaToolRow.Visibility = Visibility.Visible;
        TequilaGameSettingsButton.Visibility = Visibility.Visible;
        TequilaRuntimeButton.Visibility = Visibility.Visible;
        TequilaUninstallButton.Visibility = installed ? Visibility.Visible : Visibility.Collapsed;
        TequilaBreakB.Visibility = Visibility.Visible;

        VersionText.Visibility = Visibility.Visible;
        VersionText.Text = "Version: " + (installed && !string.IsNullOrWhiteSpace(versionTag) ? versionTag : "-");

        // Install and Check live in LaunchActionDock, which was sized before these buttons became visible.
        SyncActionDock(LaunchActionDock);
    }

    private void TequilaTryWriteGameDir(string gameFolder)
    {
        try { TequilaService.WriteGameDir(gameFolder); }
        catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException or ArgumentException)
        {
            TequilaLog("Could not write runner\\game_dir.txt: " + ex.Message);
        }
    }
}
