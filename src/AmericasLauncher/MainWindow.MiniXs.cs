using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;
#if !AVALONIA
using System.Windows.Input;
#endif

namespace AmericasLauncher;

/// <summary>The MiniXS page under Launch: Play (Series S or X), the game exe, Install, Check for updates and Runtime.</summary>
public partial class MainWindow
{
    private void MiniXsLog(string message) => _runnerLogs.Get(RunnerIds.MiniXs).Write(message);

    private bool _mxRunning;

    /// <summary>The result of the last Check for updates; it stays on the status line until the next install or check.</summary>
    private string? _mxCheckNote;
    private bool _mxBusy;

    /// <summary>Whether the Direct3D Agility SDK is there (MiniXS cannot start without it). Set by RefreshMiniXsPageAsync.</summary>
    private bool _mxReady;

    /// <summary>The game exe is the Game Executable of Settings: MiniXS plays that one.</summary>
    private string MiniXsGameExe => _config?.GameExe ?? "";

    /// <summary>Refreshes MiniXS's state (installed, runtime, game exe) and the Launch card that shows it.</summary>
    private async Task RefreshMiniXsPageAsync()
    {
        var state = MiniXsService.LoadState();
        bool installed = MiniXsService.IsInstalled;
        bool ready = await MiniXsRuntimeReadyAsync();
        _mxReady = ready;
        bool hasGame = File.Exists(MiniXsGameExe);
        if (!installed) MiniXsStatusText.Text = "Not installed. Click Install.";
        else if (!ready) MiniXsStatusText.Text = $"Installed: {state.Tag ?? "unknown"}. Download the Direct3D Agility SDK in Runtime first, Play stays off until then.";
        else if (!hasGame) MiniXsStatusText.Text = $"Installed: {state.Tag ?? "unknown"}. Set the Game Executable in Settings.";
        else MiniXsStatusText.Text = $"Installed: {state.Tag ?? "unknown"} ({(state.Channel == "stable" ? "Stable" : "Selected version")})";
        if (_mxCheckNote != null) MiniXsStatusText.Text = _mxCheckNote;

        if (SelectedProfile is { } shown && IsMiniXs(shown)) UpdatePageRunnerUi();
    }

    /// <summary>The Launch panel's buttons for MiniXS: Play (or Install), Check, Runtime with its yellow dot, and its status.</summary>
    private void MiniXsApplyLaunchUi(bool installed, bool idle)
    {
        bool playable = installed && _mxReady && File.Exists(MiniXsGameExe);
        LaunchButton.IsEnabled = installed ? idle && playable : idle;
        // MiniXS's own rows (Runtime, Install, Check for updates) sit under Play; the shared dock and Runtime button stay hidden.
        LaunchActionDock.Visibility = Visibility.Collapsed;
        RuntimeButton.Visibility = Visibility.Collapsed;
        MiniXsCardRows.Visibility = Visibility.Visible;
        MiniXsNotesCard.Visibility = FirstLaunchNoticeShown(RunnerIds.MiniXs) ? Visibility.Visible : Visibility.Collapsed;
        MiniXsLaunchRuntimeDot.Visibility = _mxReady ? Visibility.Collapsed : Visibility.Visible;
        MiniXsInstallButton.IsEnabled = idle;
        MiniXsCheckButton.IsEnabled = installed && idle;
        MiniXsConsoleSwitch.Visibility = Visibility.Visible;
        ApplyMiniXsConsoleThumb(MiniXsService.LoadState().SeriesS);
    }

    private void BindMiniXsStatus()
    {
#if AVALONIA
        _miniXsLegend?.Dispose();
        _miniXsLegend = RunnerColorLegendText.Bind(TextBlock.TextProperty, MiniXsStatusText.GetObservable(TextBlock.TextProperty));
#else
        RunnerColorLegendText.SetBinding(TextBlock.TextProperty,
            new System.Windows.Data.Binding(nameof(TextBlock.Text)) { Source = MiniXsStatusText });
#endif
    }

    private IDisposable? _miniXsLegend;

    /// <summary>Slides the Series S / Series X thumb to the console the switch shows (same travel as Larpcity's switch).</summary>
    private void ApplyMiniXsConsoleThumb(bool seriesS)
    {
        MiniXsSeriesSButton.SetResourceReference(Control.ForegroundProperty, seriesS ? "Text.OnAccent" : "Text.Secondary");
        MiniXsSeriesXButton.SetResourceReference(Control.ForegroundProperty, seriesS ? "Text.Secondary" : "Text.OnAccent");
        double target = seriesS ? 0 : 101;
        if (Math.Abs(MiniXsConsoleThumbOffset.X - target) < 0.5) return;
#if AVALONIA
        Anim.Run(MiniXsConsoleThumbOffset, TranslateTransform.XProperty, null, target, 180, new Avalonia.Animation.Easings.QuadraticEaseOut());
#else
        var anim = new System.Windows.Media.Animation.DoubleAnimation(target, TimeSpan.FromMilliseconds(180))
        {
            EasingFunction = new System.Windows.Media.Animation.QuadraticEase { EasingMode = System.Windows.Media.Animation.EasingMode.EaseOut }
        };
        MiniXsConsoleThumbOffset.BeginAnimation(TranslateTransform.XProperty, anim);
#endif
    }

    /// <summary>The Direct3D Agility SDK is what MiniXS cannot run without: Play waits for it.</summary>
    private async Task<bool> MiniXsRuntimeReadyAsync()
    {
        var result = await MiniXsRuntimeStatusAsync();
        return result?.Components.Any(c => c.Name == "D3D12" && c.Total > 0 && c.Ok == c.Total) ?? false;
    }

    /// <summary>The runtime files of MiniXS, checked by SHA-256 against Vodka's runtime list (the same files Vodka's script downloads).</summary>
    private static async Task<RuntimeCheck.RuntimeResult?> MiniXsRuntimeStatusAsync()
    {
        if (!RuntimeCheck.Manifest().TryGetValue(RunnerIds.Vodka, out var vodka)) return null;
        var keys = MiniXsService.Runtimes.Select(r => r.Key).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var set = new RuntimeCheck.RuntimeSet(RunnerIds.MiniXs, vodka.Files.Where(f => keys.Contains(f.Component)).ToList());
        return await RuntimeCheck.VerifyAsync(set, MiniXsService.Dir);
    }

    private async void MiniXsPlay_Click(object sender, RoutedEventArgs e)
    {
        if (_mxRunning || _mxBusy || !MiniXsService.IsInstalled || !_mxReady || !File.Exists(MiniXsGameExe) || BlockedByRunningGame()) return;
        var state = MiniXsService.LoadState();
        if (!BeginSharedPlay(BuiltInRunners.MiniXs)) return;
        _mxRunning = true;
        try
        {
            await RefreshMiniXsPageAsync();
            MiniXsLog($"Launching {MiniXsGameExe} ({(state.SeriesS ? "Series S" : "Series X")})");
            // MiniXS keeps its logs, saves and cache in its own folder, not in %LocalAppData%\victory.
            var env = new Dictionary<string, string?>
            {
                ["VICTORY_HOME"] = MiniXsService.Dir,
                ["VICTORY_DATA_DIR"] = Path.Combine(MiniXsService.Dir, "data"),
                ["VICTORY_CACHE_DIR"] = Path.Combine(MiniXsService.Dir, "cache"),
            };
            HideRunProblem();
            var diagnosis = new RunDiagnosis(MiniXsGameExe);
            var code = await ProcessRunner.RunAsync(MiniXsService.Exe, MiniXsService.PlayArguments(MiniXsGameExe, state.SeriesS), MiniXsService.Dir,
                line => { MiniXsLog(line); diagnosis.Watch(line); }, CancellationToken.None, environment: env);
            ShowRunProblem(diagnosis.Finish(code), MiniXsLog);
        }
        catch (Exception ex)
        {
            MiniXsLog("ERROR: " + ex.Message);
        }
        finally
        {
            EndSharedPlay(RunnerIds.MiniXs);
            _mxRunning = false;
            SaveBackupAfterGame();
            await RefreshMiniXsPageAsync();
        }
    }

    private void MiniXsSeriesS_Click(object sender, RoutedEventArgs e) => SetMiniXsSeries(seriesS: true);

    private void MiniXsSeriesX_Click(object sender, RoutedEventArgs e) => SetMiniXsSeries(seriesS: false);

    /// <summary>Saves the console Play uses and slides the switch to it.</summary>
    private void SetMiniXsSeries(bool seriesS)
    {
        var state = MiniXsService.LoadState();
        state.SeriesS = seriesS;
        MiniXsService.SaveState(state);
        ApplyMiniXsConsoleThumb(seriesS);
    }

    private void MiniXsInstall_Click(object sender, RoutedEventArgs e) => MiniXsInstallMenu.IsOpen = true;

    private async void MiniXsInstallStable_Click(object sender, RoutedEventArgs e)
    {
        MiniXsInstallMenu.IsOpen = false;
        await MiniXsInstallAsync(stable: true, pickedTag: null);
    }

    private async void MiniXsSelectVersion_Click(object sender, RoutedEventArgs e)
    {
        MiniXsInstallMenu.IsOpen = false;
        List<MiniXsService.Release> releases;
        try { releases = await MiniXsService.GetReleasesAsync(); }
        catch (Exception ex) { MiniXsLog("ERROR: Could not load releases: " + ex.Message); return; }
        var tag = PickMiniXsRelease(releases);
        if (tag != null) await MiniXsInstallAsync(stable: false, pickedTag: tag);
    }

    private async Task<bool> MiniXsInstallAsync(bool stable, string? pickedTag)
    {
        _mxBusy = true;
        _mxCheckNote = null;
        await RefreshMiniXsPageAsync();
        try
        {
            string tag, channel;
            if (stable)
            {
                var latest = MiniXsService.LatestStable(await MiniXsService.GetReleasesAsync())
                    ?? throw new InvalidOperationException("No stable release was found.");
                tag = latest.Tag;
                channel = "stable";
            }
            else
            {
                tag = pickedTag ?? throw new InvalidOperationException("No version was picked.");
                channel = "select";
            }

            await MiniXsService.InstallAsync(tag, line => Dispatcher.BeginInvoke(() => MiniXsStatusText.Text = line));
            var state = MiniXsService.LoadState();
            state.Tag = tag;
            state.Channel = channel;
            MiniXsService.SaveState(state);
            MiniXsLog($"Installed {tag} ({(channel == "stable" ? "Install Stable" : "Select Version")}).");
            SyncPageRunnerStates();   // the card turns green
            return true;
        }
        catch (Exception ex)
        {
            MiniXsLog("ERROR: Installation failed: " + ex.Message);
            return false;
        }
        finally
        {
            _mxBusy = false;
            await RefreshMiniXsPageAsync();
        }
    }

    /// <summary>Select Version: every release, pre-releases included. Returns the tag picked, or null.</summary>
    private string? PickMiniXsRelease(List<MiniXsService.Release> releases)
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
            Title = "Select MiniXS version",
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

    private async Task CheckMiniXsAsync()
    {
        if (!MiniXsService.IsInstalled) { MiniXsStatusText.Text = "Not installed. Click Install."; return; }
        var state = MiniXsService.LoadState();
        MiniXsStatusText.Text = "Checking for updates...";
        _mxBusy = true;
        UpdatePageRunnerUi();
        try
        {
            bool stable = state.Channel == "stable";
            var update = MiniXsService.FindUpdate(await MiniXsService.GetReleasesAsync(), state.Tag, state.Channel);
            if (_runnerRegistry.FindProfile(RunnerIds.MiniXs) is { } profile)
                SetPageUpdate(profile, update != null);
            _mxCheckNote = update == null
                ? (stable
                    ? $"Up to date: {state.Tag} is the newest stable release."
                    : $"Up to date: {state.Tag} is the newest release, pre-releases included.")
                : $"New {(stable ? "stable" : "")} release: {state.Tag} -> {update.Tag}. Use Install to update.".Replace("  ", " ");
            MiniXsStatusText.Text = _mxCheckNote;
        }
        catch (Exception ex)
        {
            _mxCheckNote = "Could not check for updates: " + ex.Message;
            MiniXsStatusText.Text = _mxCheckNote;
        }
        finally
        {
            _mxBusy = false;
            await RefreshMiniXsPageAsync();
        }
    }

    private void MiniXsRuntime_Click(object sender, RoutedEventArgs e)
    {
        if (IsMiniXs(SelectedProfile)) ShowMiniXsRuntimeDialog();
    }

    /// <summary>Folders: Move folder. The minixs folder (MiniXS.exe, its runtimes and logs) moves into the folder picked.</summary>
    private void MoveMiniXsFolder()
    {
        if (_mxBusy || _mxRunning)
        {
            LocBox.Show("Wait until MiniXS has finished.", "Folders", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var current = string.IsNullOrWhiteSpace(MiniXsService.BaseFolder)
            ? Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
            : MiniXsService.BaseFolder;
        var picked = PickFolder("Choose the folder for MiniXS (a minixs folder is created inside it)", current);
        if (picked == null) return;
        var target = Path.Combine(picked, "minixs");
        if (string.Equals(Path.GetFullPath(target).TrimEnd('\\'), Path.GetFullPath(MiniXsService.Dir).TrimEnd('\\'), StringComparison.OrdinalIgnoreCase)) return;
        try
        {
            if (Directory.Exists(target) && Directory.EnumerateFileSystemEntries(target).Any())
            {
                LocBox.Show("The minixs folder in that location is not empty. Pick another folder.", "Folders", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (Directory.Exists(MiniXsService.Dir))
            {
                Directory.CreateDirectory(picked);
                if (Directory.Exists(target)) Directory.Delete(target);
                Directory.Move(MiniXsService.Dir, target);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            LocBox.Show("Could not move the MiniXS folder: " + ex.Message, "Folders", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        MiniXsService.BaseFolder = picked;
        _config.MiniXsFolder = picked;
        try { _configService.Save(_config); } catch { }
        RefreshLocationBars();
        SyncPageRunnerStates();
    }

    /// <summary>Downloads the given runtime components straight into the MiniXS folder, with Vodka's runtime script.</summary>
    private async Task DownloadMiniXsRuntimeAsync(string[] keys, Action<string> show)
    {
        var profile = RuntimeVodkaProfile();
        if (profile == null)
        {
            show("Vodka's source is not downloaded. Pick Install Stable in the Vodka Install Source menu first.");
            return;
        }
        Directory.CreateDirectory(MiniXsService.Dir);
        await DownloadVodkaRuntimesAsync(profile, keys, msg => Dispatcher.BeginInvoke(() => show(msg)), MiniXsService.Dir, RunnerIds.MiniXs);
    }

    private void ShowMiniXsRuntimeDialog()
    {
        var rows = new StackPanel();
        var note = new TextBlock { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 12, 0, 0), FontSize = 12, Foreground = ThemeBrushes.Get("Text.Muted") };
        var downloadAll = new Button { Content = "Download all", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(14, 6, 14, 7), HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 16, 0, 0) };

        var nvRow = new StackPanel { Margin = new Thickness(0, 18, 0, 0) };
        nvRow.Children.Add(new TextBlock { Text = "NV-Profile", FontWeight = FontWeights.SemiBold, Foreground = ThemeBrushes.Get("Text.Heading") });
        nvRow.Children.Add(new TextBlock
        {
            Text = "Creates the \"Larp (shader heap)\" NVIDIA driver profile. Run it once, from an administrator console.",
            TextWrapping = TextWrapping.Wrap, FontSize = 12, Foreground = ThemeBrushes.Get("Text.Muted"), Margin = new Thickness(0, 4, 0, 8),
        });
        var nvButtons = new StackPanel { Orientation = Orientation.Horizontal };
        foreach (var mb in new[] { 2048, 1024 })
        {
            var button = new Button { Content = mb.ToString(), Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(14, 6, 14, 7), Margin = new Thickness(0, 0, 10, 0) };
            button.Click += (_, _) =>
            {
                try { MiniXsService.NvProfile(mb); }
                catch (Exception ex) { note.Text = "NV-Profile did not start: " + ex.Message; }
            };
            nvButtons.Children.Add(button);
        }
        nvRow.Children.Add(nvButtons);

        var panel = new StackPanel { Margin = new Thickness(20) };
        panel.Children.Add(rows);
        panel.Children.Add(downloadAll);
        panel.Children.Add(note);
#if !AVALONIA
        panel.Children.Add(nvRow);   // the profile is made with Windows' NVIDIA driver API, from an administrator console
#endif
        var window = new Window
        {
            Title = "MiniXS runtime",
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
            var result = await MiniXsRuntimeStatusAsync();
            foreach (var (key, label) in MiniXsService.Runtimes)
            {
                var component = result?.Components.FirstOrDefault(c => c.Name == key);
                int ok = component?.Ok ?? 0, total = component?.Total ?? 0;
                bool done = total > 0 && ok == total;

                var line = new Grid { Margin = new Thickness(0, 5, 0, 5) };
                line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                var name = new TextBlock { Text = label, FontSize = 13, Foreground = ThemeBrushes.Get("Text.Body"), VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap };
                line.Children.Add(name);
                var status = new TextBlock
                {
                    Text = done ? "✓ installed" : $"✗ {ok}/{total} files",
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
                        await DownloadMiniXsRuntimeAsync(new[] { key }, msg => note.Text = msg);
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
            await DownloadMiniXsRuntimeAsync(MiniXsService.Runtimes.Select(r => r.Key).ToArray(), msg => note.Text = msg);
            downloadAll.IsEnabled = true;
            await Refresh();
        };
        window.Closed += (_, _) => _ = RefreshMiniXsPageAsync();

        _ = Refresh();
        window.ShowDialog();
    }
}
