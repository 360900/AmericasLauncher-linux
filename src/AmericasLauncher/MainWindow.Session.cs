// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

// The running screen: it covers the launcher while a game runs and holds what is needed during play. It follows the
// play time tracking (PlayTimeStart/PlayTimeStop), so every runner the launcher starts itself shows up here, and so
// does a game found already running (MainWindow.Detect.cs).
public partial class MainWindow
{
    private const int SessionLogSeedLines = 200;
    private readonly List<(string Key, DateTime Started)> _sessions = new();
    private string? _sessionKey;
    private bool _sessionLeft;      // the player went back to the launcher; a new game brings the screen back
    private bool _sessionStopping;
    private DispatcherTimer? _sessionTimer;

    private void SessionStarted(string key)
    {
        _sessions.RemoveAll(s => s.Key == key);
        _sessions.Add((key, DateTime.UtcNow));
        _sessionLeft = false;
        ShowSession(key);
        // Larp More Better starts through larp-launcher.exe, which waits for the game: the game seen here is the
        // moment --close-on-start closes the launcher (MainWindow.CommandLine.cs). Without it, this does nothing.
        if (key == RunnerIds.Lmb) CommandLineGameRunning();
    }

    private void SessionEnded(string key)
    {
        _sessions.RemoveAll(s => s.Key == key);
        if (_sessions.Count > 0)
        {
            ShowSession(_sessions[^1].Key);
            return;
        }
        _sessionKey = null;
        SessionLogBox.BindLog(null);
        SessionInputBox.Clear();
        _sessionLeft = false;
        _sessionTimer?.Stop();
        UpdateSessionVisibility();
    }

    private void ShowSession(string key)
    {
        if (_sessionKey != key) SessionInputBox.Clear();
        _sessionKey = key;
        _sessionStopping = false;
        SessionStatusText.Text = "";
        SetSessionArt();
        SeedSessionLog();
        UpdateSessionDetails();
        BuildSessionSwitcher();
        UpdateSessionVisibility();
        if (_sessionTimer == null)
        {
            _sessionTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _sessionTimer.Tick += (_, _) => UpdateSessionClock();
        }
        _sessionTimer.Start();
        UpdateSessionClock();
    }

    private void UpdateSessionVisibility()
    {
        var running = _sessions.Count > 0;
        var shown = running && !_sessionLeft;
        SessionView.Visibility = shown ? Visibility.Visible : Visibility.Collapsed;
        // Hidden, not disabled: the pages underneath cannot be clicked or tabbed into, and their state stays as it is.
        MainArea.Visibility = shown ? Visibility.Hidden : Visibility.Visible;
        var bar = running && _sessionLeft;
        NowPlayingBar.Visibility = bar ? Visibility.Visible : Visibility.Collapsed;
        _mainAreaMargin ??= MainArea.Margin;
        var margin = _mainAreaMargin.Value;
        MainArea.Margin = bar ? new Thickness(margin.Left, margin.Top, margin.Right, margin.Bottom + NowPlayingBar.Height) : margin;
        UpdatePlayLocks();
        // The focus goes to the harmless link: an Enter or a controller press that was meant for the game must not stop it.
        if (shown) Dispatcher.BeginInvoke(DispatcherPriority.Input, () => SessionLeaveButton.Focus());
    }

    // ---- What is running ------------------------------------------------------------------------------------------

    private static CnfRunner? SessionCnf(string key) =>
        RunnerRegistry.CnfFromId(key);

    private RunnerProfile? SessionProfile(string key) =>
        _launchProfile?.Id == key ? _launchProfile
        : _runnerRegistry.FindCard(key)?.Profile is { } profile && DedicatedActionsFor(profile) == null ? profile : null;

    private string SessionName(string key) =>
        _playRuns.TryGetValue(key, out var run) ? run.Name : key;

    private string SessionRunnerFolder(string key)
    {
        if (key == RunnerIds.Darner) return Path.GetDirectoryName(DarnerExe) ?? "";
        if (key == RunnerIds.ReVictory) return _config.ReVIctoryFolder;
        if (key == RunnerIds.Lmb) return LmbService.Root;
        if (key == RunnerIds.Tequila) return TequilaService.Dir;
        if (key == RunnerIds.Coroq) return CoroqService.Dir;
#if AVALONIA
        if (key == RunnerIds.PengVIn) return PengVInService.DataDir;
#endif
        if (SessionCnf(key) is { } cnf) return CnfFolderFor(cnf);
        return SessionProfile(key) is { } profile ? RunnerService.RunDir(profile) : "";
    }

    private string? SessionConsole(string key)
    {
        // For a game discovered after it started, the saved console may differ from
        // the one actually in use. Only label sessions the launcher started itself.
        if (_detected.ContainsKey(key)) return null;
        if (key == RunnerIds.Tequila) return TequilaService.LoadState().SeriesS ? "Xbox Series S" : "Xbox Series X";
        // Bogdy maps the picker to a picture mode. Only a console argument tells us
        // which Xbox console to name in the session details.
        if (SessionProfile(key) is { } profile && profile.Supports(RunnerCapability.ConsoleArgument))
            return ConsoleModeFor(profile) == "x" ? "Xbox Series X" : "Xbox Series S";
        return null;
    }

    private void UpdateSessionDetails()
    {
        if (_sessionKey is not { } key) return;
        SessionNameText.Text = SessionName(key);
        var folder = SessionRunnerFolder(key);
        var version = SessionVersion(key);
        SessionInfoText.Text = string.Join("  ·  ", new[] { version, SessionConsole(key) }.Where(s => !string.IsNullOrEmpty(s)));
        SessionInfoText.Visibility = SessionInfoText.Text.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
        SessionStopButton.IsEnabled = !_sessionStopping;
        NowPlayingStopButton.IsEnabled = !_sessionStopping;
        SessionInputBox.IsEnabled = !_detected.ContainsKey(key);
        SessionStopButton.Content = Localizer.T(_sessionStopping ? "Stopping…" : "Stop game");

        var hasSettings = key == RunnerIds.Darner || SessionCnf(key) != null;
        SessionSettingsTile.IsEnabled = hasSettings;
        SessionControlsTile.IsEnabled = key == RunnerIds.Darner;
        SessionRunnerTile.IsEnabled = Directory.Exists(folder);
        SessionGameTile.IsEnabled = Directory.Exists(_config.GameFolder);
        SessionSavesTile.IsEnabled = SessionSource(key)?.Saves is { } saves && Directory.Exists(saves);
        SessionBackupTile.IsEnabled = SessionSavesTile.IsEnabled;
        SessionModsTile.IsEnabled = SessionModsFolder(key) is { } mods && Directory.Exists(mods);
        SessionExportTile.IsEnabled = !_detected.ContainsKey(key);
        // Only the shortcuts this runner has: nothing greyed out to read past.
        foreach (var tile in new[] { SessionSettingsTile, SessionControlsTile, SessionRunnerTile, SessionGameTile, SessionSavesTile, SessionBackupTile, SessionModsTile, SessionExportTile })
            tile.Visibility = tile.IsEnabled ? Visibility.Visible : Visibility.Collapsed;
        BuildSessionDetails(key, folder, version);
        _ = UpdateSessionBackupAsync();
        SessionTipText.Text = Localizer.T("Tip: inside the game, press F1 for the game's own menu. Settings changed here apply the next time the game starts.");
    }

    private void UpdateSessionClock()
    {
        if (_sessionKey is not { } key) return;
        var started = _sessions.FirstOrDefault(s => s.Key == key).Started;
        var elapsed = DateTime.UtcNow - started;
        SessionElapsedText.Text = $"{(int)elapsed.TotalHours:0}:{elapsed.Minutes:00}:{elapsed.Seconds:00}";
        var total = _config.PlayTime.TryGetValue(key, out var entry) ? entry.Seconds : 0;
        SessionTotalText.Text = Localizer.T(FormatPlayTime(Math.Max(total, (long)elapsed.TotalSeconds)));
        SessionStartedText.Text = started.ToLocalTime().ToString("t");
        NowPlayingText.Text = $"{SessionName(key)}  ·  {SessionElapsedText.Text}";
        // A Stop button elsewhere, or the folders a first run creates, are picked up within a second or two.
        if ((int)elapsed.TotalSeconds % 10 == 5) UpdateSessionDetails();
    }

    private void BuildSessionSwitcher()
    {
        SessionSwitcher.Children.Clear();
        SessionSwitcher.Visibility = _sessions.Count > 1 ? Visibility.Visible : Visibility.Collapsed;
        if (_sessions.Count < 2) return;
        foreach (var (key, _) in _sessions)
        {
            var pick = new Button
            {
                Content = SessionName(key), Margin = new Thickness(0, 0, 8, 0), Padding = new Thickness(12, 3, 12, 3),
                Style = (Style)FindResource(key == _sessionKey ? "PatriotBlueButton" : "SecondaryButton")
            };
            pick.Click += (_, _) => ShowSession(key);
            SessionSwitcher.Children.Add(pick);
        }
    }

    // ---- Details --------------------------------------------------------------------------------------------------

    private Thickness? _mainAreaMargin;

    private string? SessionVersion(string key)
    {
        var tag = key == RunnerIds.Darner ? _config.DarnerTag
            : key == RunnerIds.ReVictory ? _config.ReVIctoryTag
            : key == RunnerIds.Lmb ? LmbService.InstalledVersion()
            : key == RunnerIds.Tequila ? TequilaService.LoadState().Tag
            : key == RunnerIds.Coroq ? CoroqService.LoadState().Tag
#if AVALONIA
            : key == RunnerIds.PengVIn ? PengVInService.InstalledCommit()
#endif
            : SessionCnf(key) switch
            {
                CnfRunner.Original => _config.CnfTag,
                CnfRunner.Community => _config.CnfCommunityTag,
                CnfRunner.Amd => CnfInstalledTag(CnfRunner.Amd),
                CnfRunner.Gimzzy => _config.CnfGimzzyTag,
                _ => SessionProfile(key) is { } profile ? BuiltVersion(profile) : null
            };
        return string.IsNullOrWhiteSpace(tag) ? null : tag;
    }

    private void BuildSessionDetails(string key, string folder, string? version)
    {
        SessionDetailsPanel.Children.Clear();
        void Row(string label, string? value, bool isPath = false)
        {
            if (string.IsNullOrEmpty(value)) return;
            var row = new StackPanel { Margin = new Thickness(0, 10, 0, 0) };
            row.Children.Add(new TextBlock { Text = Localizer.T(label), Style = (Style)FindResource("StatLabel") });
            if (isPath) row.Children.Add(new Controls.PathChip { Text = value, Margin = new Thickness(0, 4, 0, 0) });
            else
            {
                var text = new TextBlock { Text = value, FontSize = 13, Margin = new Thickness(0, 2, 0, 0), TextWrapping = TextWrapping.Wrap };
                text.SetResourceReference(TextBlock.ForegroundProperty, "Text.Heading");
                row.Children.Add(text);
            }
            SessionDetailsPanel.Children.Add(row);
        }
        Row("Version", version);
        Row("Console", SessionConsole(key));
        Row("Runner folder", folder, isPath: true);
        Row("Game folder", _config.GameFolder, isPath: true);
        Row("Saves folder", SessionSource(key)?.Saves, isPath: true);
        if (SessionHistoryPanel.Visibility == Visibility.Visible) BuildSessionHistory();
    }

    private void BuildSessionHistory()
    {
        SessionHistoryList.Children.Clear();
        var entries = _config.PlayTime.Where(p => p.Value != null).OrderByDescending(p => p.Value.Seconds).Take(6).ToList();
        var most = Math.Max(1, entries.Count == 0 ? 1 : entries.Max(p => p.Value.Seconds));
        foreach (var (key, entry) in entries)
        {
            var head = new DockPanel { Margin = new Thickness(0, 12, 0, 6) };
            var time = new TextBlock { Text = Localizer.T(FormatPlayTime(entry.Seconds)), Style = (Style)FindResource("StatLabel") };
            DockPanel.SetDock(time, Dock.Right);
            head.Children.Add(time);
            var name = new TextBlock { Text = string.IsNullOrWhiteSpace(entry.Name) ? key : entry.Name, FontSize = 13, FontWeight = FontWeights.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis };
            name.SetResourceReference(TextBlock.ForegroundProperty, "Text.Heading");
            head.Children.Add(name);
            var bar = new ProgressBar { Height = 4, Minimum = 0, Maximum = most, Value = entry.Seconds, BorderThickness = new Thickness(0) };
            bar.SetResourceReference(Control.ForegroundProperty, "Accent.Light");
            bar.SetResourceReference(Control.BackgroundProperty, "Surface.Elevated");
            SessionHistoryList.Children.Add(head);
            SessionHistoryList.Children.Add(bar);
        }
    }

    /// <summary>When the saves were last backed up, read off the newest backup.</summary>
    private async Task UpdateSessionBackupAsync()
    {
        DateTime? newest = null;
        try
        {
            var store = _sessionKey is { } key && SessionSource(key)?.Shared != null ? _sharedSaves.Backups : BackupStore;
            newest = await Task.Run(() => store.List().Select(e => (DateTime?)e.CreatedUtc).Max());
        }
        catch { /* shown as none */ }
        SessionBackupText.Text = newest is { } when
            ? when.ToLocalTime().ToString(when.ToLocalTime().Date == DateTime.Today ? "t" : "d")
            : Localizer.T("None yet");
    }

    private void SetSessionArt()
    {
        if (SessionArt.Background != null) return;
#if AVALONIA
        using var bgStream = Avalonia.Platform.AssetLoader.Open(new Uri("avares://AmericasLauncher/assets/background.jpg"));
        var art = LoadCoverArt() ?? new Bitmap(bgStream);
        SessionArt.Background = new ImageBrush(art) { Stretch = Stretch.UniformToFill, AlignmentX = AlignmentX.Right };
        NowPlayingArt.Background = new ImageBrush(art) { Stretch = Stretch.UniformToFill };
#else
        var art = LoadCoverArt() ?? new System.Windows.Media.Imaging.BitmapImage(new Uri("pack://application:,,,/AmericasLauncher;component/assets/background.jpg"));
        SessionArt.Background = new System.Windows.Media.ImageBrush(art) { Stretch = System.Windows.Media.Stretch.UniformToFill, AlignmentX = System.Windows.Media.AlignmentX.Right };
        NowPlayingArt.Background = new System.Windows.Media.ImageBrush(art) { Stretch = System.Windows.Media.Stretch.UniformToFill };
#endif
    }

    // ---- One game at a time ---------------------------------------------------------------------------------------

    // The shared Launch button can become Stop. The other three controls always
    // start a game, so they stay locked even when the shared button can stop it.
    private void UpdatePlayLocks()
    {
        if (LaunchLock == null) return;
        var gameRunning = _sessions.Count > 0;
        ApplyPlayLock(LaunchLock, gameRunning, _launchButtonAction);
        ApplyPlayLock(OneClickLock, gameRunning, RunnerPrimaryAction.Play);
        ApplyPlayLock(DarnerLock, gameRunning, RunnerPrimaryAction.Play);
        ApplyPlayLock(CnfLock, gameRunning, RunnerPrimaryAction.Play);
    }

    internal static void ApplyPlayLock(Border wrapper, bool gameRunning, RunnerPrimaryAction action)
    {
        var locked = gameRunning && action != RunnerPrimaryAction.Stop;
        wrapper.IsEnabled = !locked;
        wrapper.ToolTip = locked ? Localizer.T("Stop the running game before starting another one.") : null;
        ToolTipService.SetShowOnDisabled(wrapper, true);
    }

    // ---- Log ------------------------------------------------------------------------------------------------------

    private void SeedSessionLog()
    {
        var found = _sessionKey is { } running && _detected.ContainsKey(running);
        SessionLogPanel.Visibility = found ? Visibility.Collapsed : Visibility.Visible;
        SessionHistoryPanel.Visibility = found ? Visibility.Visible : Visibility.Collapsed;
        var source = !found && _sessionKey is { } key ? _runnerLogs.Get(key) : null;
        SessionLogBox.BindLog(source, SessionLogSeedLines);
    }

    private void SessionInput_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        SessionSend_Click(sender, e);
    }

    private void SessionSend_Click(object sender, RoutedEventArgs e)
    {
        if (_sessionKey is not { } key) return;
        var text = SessionInputBox.Text;
        SessionInputBox.Clear();
        SessionStatusText.Text = TrySendRunnerInput(key, text)
            ? "" : Localizer.T("The game is not waiting for any input.");
    }

    // ---- Actions --------------------------------------------------------------------------------------------------

    private void SessionStop_Click(object sender, RoutedEventArgs e)
    {
        if (_sessionKey is not { } key || _sessionStopping) return;
        _sessionStopping = true;
        UpdateSessionDetails();
        if (_detected.ContainsKey(key))
        {
            if (StopDetectedGame(key)) return;
            _sessionStopping = false;
            UpdateSessionDetails();
            SessionStatusText.Text = Localizer.T("Could not stop the game. Close it from the game itself or Task Manager.");
        }
        else if (key == RunnerIds.Darner) DarnerStop_Click(sender, e);
        else if (key == RunnerIds.ReVictory) ReVIctoryStop_Click(sender, e);
        else if (key == RunnerIds.Tequila) TequilaStop();
        else if (key == RunnerIds.Coroq) CoroqStop();
#if AVALONIA
        else if (key == RunnerIds.PengVIn) PengVInStop();
#endif
        else if (SessionCnf(key) != null) CnfStop_Click(sender, e);
        else StopGame();
    }

    private void SessionLeave_Click(object sender, RoutedEventArgs e)
    {
        _sessionLeft = true;
        UpdateSessionVisibility();
    }

    private void SessionReturn_Click(object sender, RoutedEventArgs e)
    {
        _sessionLeft = false;
        UpdateSessionDetails();
        UpdateSessionVisibility();
    }

    private void SessionSettings_Click(object sender, RoutedEventArgs e)
    {
        if (_sessionKey is not { } key) return;
        if (key == RunnerIds.Darner) DarnerGameSettings_Click(sender, e);
        else if (SessionCnf(key) is { } runner) ShowCnfGameSettings(runner);
    }

    private void SessionExport_Click(object sender, RoutedEventArgs e) => ExportLog(SessionLogBox);

    private void SessionControls_Click(object sender, RoutedEventArgs e)
    {
        if (_sessionKey == RunnerIds.Darner) NvKeybinds_Click(sender, e);
    }

    /// <summary>The saves source of the running game, as Save Backup lists it.</summary>
    private BackupSource? SessionSource(string key)
    {
        // Look up the playing profile before the backup list combines identical folders.
        var sourceId = SaveSourceIds.ForRunner(key);
        var source = RunnerSaveSources().FirstOrDefault(s => s.SaveSourceId == sourceId);
        if (source?.Saves is not { } folder) return null;
        var state = _sharedSaves.ReadAvailable();
        if (state != null && state.Runners.Any(r => string.Equals(r.Folder, folder, StringComparison.OrdinalIgnoreCase)))
            return state.Busy ? null : SharedSource(state);
        return _sharedSaves.ProtectionFor(state)(folder) ? null : source;
    }

    private string? SessionModsFolder(string key)
    {
        if (key == RunnerIds.Darner) return Path.Combine(VictoryHome(), "mods");
        if (SessionCnf(key) is { } cnf) return Path.Combine(CnfFolderFor(cnf), "mods");
        if (SessionProfile(key) is not { IsCustom: false } profile) return null;
        return RunnerService.SeparateModsFolder(profile) ?? Path.Combine(VictoryBasedHome(), "mods");
    }

    private async void SessionBackup_Click(object sender, RoutedEventArgs e)
    {
        if (_sessionKey is not { } key || SessionSource(key) is not { } source) return;
        SessionBackupTile.IsEnabled = false;
        await RunSaveBackupActionAsync("Backing up " + source.Label + "...", () => BackupSourceCoreAsync(source, manual: true));
        SessionStatusText.Text = _saveBackupStatus;
        SessionBackupTile.IsEnabled = true;
    }

    private void SessionSaves_Click(object sender, RoutedEventArgs e) => OpenSessionFolder(_sessionKey is { } k ? SessionSource(k)?.Saves : null);
    private void SessionMods_Click(object sender, RoutedEventArgs e) => OpenSessionFolder(_sessionKey is { } k ? SessionModsFolder(k) : null);
    private void SessionRunnerFolder_Click(object sender, RoutedEventArgs e) => OpenSessionFolder(_sessionKey is { } k ? SessionRunnerFolder(k) : null);
    private void SessionGameFolder_Click(object sender, RoutedEventArgs e) => OpenSessionFolder(_config.GameFolder);

    private void OpenSessionFolder(string? folder)
    {
        if (!string.IsNullOrEmpty(folder) && Directory.Exists(folder)) OpenFolder(Path.GetFullPath(folder));
        else SessionStatusText.Text = Localizer.T("That folder does not exist yet.");
    }
}
