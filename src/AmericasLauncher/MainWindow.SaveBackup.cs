// SPDX-License-Identifier: GPL-2.0-only
using System.Collections.Concurrent;
using System.IO;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using Primitives;
using System.Windows.Media;
using System.Windows.Threading;
#endif
using AmericasLauncher.Services;
#if !AVALONIA
using Microsoft.Win32;
#endif
using AmericasLauncher.Models;

namespace AmericasLauncher;

/// <summary>
/// Save Backup page. Looks in the saves folder of every runner (and in folders the user added), reads each save's
/// header (<see cref="SaveScanner"/>) and picks the best save: the most story progress, then the newest (or the other
/// way round). Shared saves get their own 10 slots, independent of the best ordinary save. Both are checked
/// when the launcher starts, every few minutes while it is open, and a few seconds after a game closes. A save that has
/// not changed is not backed up again. Back up, Restore, Lock and Delete are there to do the same by hand.
/// Backups are in %LOCALAPPDATA%\AmericasLauncher\save-backups.
/// </summary>
public partial class MainWindow
{
    // SaveSourceId identifies the Auto Save entry to clear after a restore.
    // User-added folders and the combined Shared Saves folder have no such entry.
    private sealed record BackupSource(string Label, string? Saves, string Hint, bool Custom,
        string? CustomPath = null, string? SaveSourceId = null, SharedSaves.State? Shared = null, bool RedirectedVodka = false);

    private sealed record ScannedSource(BackupSource Source, SaveScanner.SaveSummary? Summary, string? Error)
    {
        public bool HasSaves => Summary?.HasSaves == true;
    }

    private static readonly int[] SaveBackupIntervals = { 5, 10, 15, 30, 60, 0 };
    private static readonly TimeSpan SaveBackupStartDelay = TimeSpan.FromSeconds(20);
    private static readonly TimeSpan SaveBackupAfterGameDelay = TimeSpan.FromSeconds(8);

    // Paths.Root, not %LOCALAPPDATA%: a portable launcher keeps its backups beside itself.
    private static string SaveBackupRoot => Path.Combine(Paths.Root, "save-backups");

    private SaveBackupStore? _saveBackupStore;
    private SaveBackupStore BackupStore => _saveBackupStore ??= new SaveBackupStore(SaveBackupRoot);

    /// <summary>One backup or restore at a time: the automatic backup waits for nothing, a button waits its turn.</summary>
    private readonly SemaphoreSlim _saveBackupGate = new(1, 1);
    private bool _saveBackupBusy;
    private DispatcherTimer? _saveBackupTimer;
    private DispatcherTimer? _saveBackupSoon;
    private List<ScannedSource> _saveBackupScanned = new();
    private string _saveBackupStatus = "";
    private DateTime? _saveBackupLastCheck;

    /// <summary>Saves folder -> its fingerprint when it was last backed up (or found unchanged), so an idle check reads nothing.</summary>
    private readonly ConcurrentDictionary<string, SaveScanner.Fingerprint> _saveBackupSeen = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>True while another operation is actively mutating, moving, or deleting runner save folders.</summary>
    private bool SaveBackupFolderConflict => _autoSaveBusy || _vodkaMoving || _cnfBusy || _storageDeleting;

    // ---- Sources ------------------------------------------------------------------------------------------------

    private List<BackupSource> RunnerSaveSources()
    {
        static BackupSource RunnerSource(BuiltInRunner runner, string? saves, string hint, bool redirected = false) =>
            new(runner.Title, saves, hint, false, SaveSourceId: runner.Id, RedirectedVodka: redirected);

        static BackupSource DataFolderSource(BuiltInRunner runner, string data) =>
            RunnerSource(runner, FindSavesFolderIn(data), data);

        var victory = Path.Combine(VictoryBasedHome(), "data");
        var bogdyData = RuntimeBogdyProfile() is { } bogdy ? VodkaDataHome(bogdy) : null;
        var redirectedVodka = RedirectedVodkaRoot(RuntimeVodkaProfile());
        var vodka = redirectedVodka ?? VodkaDataHome();
        return new BackupSource[]
        {
            RunnerSource(BuiltInRunners.Darner, FindSavesFolder(), Path.Combine(VictoryHome(), "data")),
            new("VIctory Based Runners", FindSavesFolderIn(victory), victory, false, SaveSourceId: SaveSourceIds.VictoryBased),
            RunnerSource(BuiltInRunners.Vodka, VodkaSavesFolder(), vodka ?? "Vodka's data folder (not set)", redirectedVodka != null),
            DataFolderSource(BuiltInRunners.VodkaRdna, FamilyDataFolder(RunnerIds.VodkaRdna)),
            DataFolderSource(BuiltInRunners.VodkaContinued, Path.Combine(RunnerService.VodkaContinuedRoot, "data")),
            // Bogdy is started with its own profile, so its data folder is the one that profile passes to the game.
            DataFolderSource(BuiltInRunners.Bogdy, bogdyData ?? Path.Combine(BogdyPackage.Root, "data")),
            DataFolderSource(BuiltInRunners.Lmb, Path.Combine(LmbService.Root, "data")),
            DataFolderSource(BuiltInRunners.ReVictory, Path.Combine(ReVIctoryLocalFolder, "data")),
            DataFolderSource(BuiltInRunners.CnfOriginal, Path.Combine(CnfOriginalFolder, "data")),
            DataFolderSource(BuiltInRunners.CnfCommunity, Path.Combine(CnfCommunityFolder, "data")),
            DataFolderSource(BuiltInRunners.CnfAmd, Path.Combine(CnfAmdFolder, "data")),
            DataFolderSource(BuiltInRunners.CnfGimzzy, Path.Combine(GimzzyDataRoot, "data")),
            DataFolderSource(BuiltInRunners.Tequila, TequilaService.DataDir),
            DataFolderSource(BuiltInRunners.Coroq, Path.Combine(CoroqService.Dir, "data")),
        }.Where(source => RunnerRegistry.IsOffered(source.SaveSourceId)).ToList();
    }

    private List<BackupSource> SaveBackupSources()
    {
        var list = RunnerSaveSources();
        foreach (var folder in _config.SaveBackupFolders)
            list.Add(new BackupSource(CustomFolderLabel(folder), ResolveSavesFolder(folder), folder, true, folder));

        // A shared slot belongs to the runner that wrote it, not the first junction scanned.
        var state = _sharedSaves.ReadAvailable();
        if (state != null || Directory.Exists(_sharedSaves.Folder))
        {
            var isShared = _sharedSaves.ProtectionFor(state);
            list.RemoveAll(s => s.Saves != null && isShared(s.Saves));
        }
        if (state is { Enabled: true, Busy: false }) list.Insert(0, SharedSource(state));

        // Two runners can share a folder (a moved or added folder): each saves folder is listed once.
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        return list.Where(s => s.Saves == null || seen.Add(Path.GetFullPath(s.Saves))).ToList();
    }

    private static BackupSource SharedSource(SharedSaves.State state)
    {
        var folder = _sharedSaves.DataFolder(state);
        return new("Shared saves", folder, folder, false, Shared: state);
    }

    private static string CustomFolderLabel(string folder)
    {
        var name = Path.GetFileName(folder.TrimEnd('\\', '/'));
        return string.IsNullOrEmpty(name) ? folder : name;
    }

    /// <summary>
    /// The saves folder inside a folder the user picked: the folder itself when it is called "saves", its "saves"
    /// subfolder, data\TITLE_ID\saves inside it, or a folder that holds the save containers directly. Null when none.
    /// </summary>
    private static string? ResolveSavesFolder(string folder)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder)) return null;
            if (string.Equals(Path.GetFileName(folder.TrimEnd('\\', '/')), "saves", StringComparison.OrdinalIgnoreCase)) return folder;
            var direct = Path.Combine(folder, "saves");
            if (Directory.Exists(direct)) return direct;
            if (FindSavesFolderIn(Path.Combine(folder, "data")) is { } inData) return inData;
            if (FindSavesFolderIn(folder) is { } inTitle) return inTitle;
            return HasSaveContainers(folder, 4) ? folder : null;
        }
        catch { return null; }
    }

    /// <summary>True when a SARC save container is within <paramref name="depth"/> levels. Never walks a whole drive.</summary>
    private static bool HasSaveContainers(string folder, int depth)
    {
        if (depth < 0) return false;
        try
        {
            foreach (var dir in Directory.EnumerateDirectories(folder))
            {
                if (Path.GetFileName(dir).StartsWith("SARC", StringComparison.OrdinalIgnoreCase)) return true;
                if (HasSaveContainers(dir, depth - 1)) return true;
            }
        }
        catch { }
        return false;
    }

    private static Task<List<ScannedSource>> ScanSourcesAsync(List<BackupSource> sources) => Task.Run(() =>
        sources.Select(s =>
        {
            if (s.Saves == null || !Directory.Exists(s.Saves)) return new ScannedSource(s, null, null);
            try { return new ScannedSource(s, SaveScanner.Scan(s.Saves), null); }
            catch (Exception ex) { return new ScannedSource(s, null, ex.Message); }
        }).ToList());

    /// <summary>The best save: most progress then newest ("progress"), or newest then most progress ("latest").</summary>
    private ScannedSource? PickBestSave(IEnumerable<ScannedSource> scanned)
    {
        var withSaves = scanned.Where(s => s.HasSaves && s.Source.Shared == null).ToList();
        if (withSaves.Count == 0) return null;
        return _config.SaveBackupPick == "latest"
            ? withSaves.OrderByDescending(s => s.Summary!.SavedAtUtc).ThenByDescending(s => s.Summary!.Progress).First()
            : withSaves.OrderByDescending(s => s.Summary!.Progress).ThenByDescending(s => s.Summary!.SavedAtUtc).First();
    }

    // ---- Backing up ---------------------------------------------------------------------------------------------

    /// <summary>
    /// Backs up one saves folder. The folder is first copied to a snapshot (again if a file changed while it was being
    /// copied), so a save the game writes at that moment is never zipped half-written. Returns a line for the status.
    /// Call it with the gate held.
    /// </summary>
    private Task<string> BackupSourceCoreAsync(BackupSource source, bool manual, string note = "",
        Action? secured = null) => Task.Run(() =>
    {
        var saves = source.Saves;
        if (saves == null || !Directory.Exists(saves)) return source.Label + ": no saves folder found.";

        if (source.Shared != null) FolderTransfer.Measure(saves);
        else if (_sharedSaves.Protects(saves)) throw new IOException("The shared saves changed. Refresh and try again.");
        var now = SaveScanner.Quick(saves);
        if (!manual && _saveBackupSeen.TryGetValue(saves, out var seen) && seen == now)
        {
            secured?.Invoke();
            return source.Label + " has not changed since the last backup.";
        }

        var snapshot = Path.Combine(Path.GetTempPath(), "AmericasLauncher-backup-" + Guid.NewGuid().ToString("N")[..8]);
        try
        {
            SaveScanner.Fingerprint before = default;
            var steady = false;
            for (var attempt = 0; attempt < 3 && !steady; attempt++)
            {
                if (attempt > 0) Thread.Sleep(1500);
                if (Directory.Exists(snapshot)) Directory.Delete(snapshot, true);
                before = SaveScanner.Quick(saves);
                SaveBackupStore.CopySnapshot(saves, snapshot);
                steady = SaveScanner.Quick(saves) == before;
            }
            if (!steady) return source.Label + " is being written by the game. The next check tries again.";

            var summary = SaveScanner.Scan(snapshot, identifySlots: source.Shared != null);
            if (!summary.HasSaves && summary.FileCount == 0)
            {
                secured?.Invoke();
                return source.Label + ": the saves folder is empty.";
            }
            var hash = SaveScanner.ContentHash(snapshot);
            var result = source.Shared != null
                ? _sharedSaves.BackUp(snapshot, saves, summary, hash, manual, note)
                : BackupStore.Create(snapshot, source.Label, hash, summary, manual, note, saves);
            if (result.Outcome != SaveBackupStore.Outcome.AllLocked)
                _saveBackupSeen[saves] = before;
            if (result.Outcome is SaveBackupStore.Outcome.Created or SaveBackupStore.Outcome.Unchanged)
                secured?.Invoke();
            return result.Outcome switch
            {
                SaveBackupStore.Outcome.Created => "Backed up " + source.Label + DescribeSave(summary)
                    + (result.Removed.Count > 0 ? " The oldest backup made room." : ""),
                SaveBackupStore.Outcome.Unchanged => source.Label + " is already backed up (" + result.Entry!.CreatedUtc.ToLocalTime().ToString("g") + ").",
                _ => (source.Shared != null ? "Shared saves: " : "") + "All " + SaveBackupStore.SlotCount + " slots are locked. Unlock or delete a backup to make room.",
            };
        }
        finally
        {
            try { if (Directory.Exists(snapshot)) Directory.Delete(snapshot, true); } catch { /* the temp folder is cleaned by Windows */ }
        }
    });

    private static string DescribeSave(SaveScanner.SaveSummary summary) => summary.HasSaves
        ? ": " + (string.IsNullOrEmpty(summary.Title) ? "save" : summary.Title) + ", " + SaveScanner.FormatProgress(summary.Progress) + "."
        : ".";

    /// <summary>Try both rotations, even if one fails, is locked, or has higher story progress.</summary>
    private async Task AutoSaveBackupAsync(string reason)
    {
        if (!_config.SaveBackupAuto || SaveBackupFolderConflict) return;
        if (!await _saveBackupGate.WaitAsync(0)) return;   // a backup is running already
        _saveBackupBusy = true;
        try
        {
            _saveBackupScanned = await ScanSourcesAsync(SaveBackupSources());
            _saveBackupLastCheck = DateTime.Now;
            var shared = _saveBackupScanned.FirstOrDefault(s => s.Source.Shared != null);
            var best = PickBestSave(_saveBackupScanned);
            var lines = new List<string>();
            foreach (var candidate in new[] { shared, best })
            {
                if (candidate == null) continue;
                try { lines.Add(await BackupSourceCoreAsync(candidate.Source, manual: false)); }
                catch (Exception ex) { lines.Add(candidate.Source.Label + ": automatic backup failed: " + ex.Message); }
            }
            var line = lines.Count == 0 ? "No saves found yet." : string.Join(" ", lines);
            SetSaveBackupStatus(DateTime.Now.ToString("t") + " (" + reason + "): " + line);
        }
        catch (Exception ex)
        {
            SetSaveBackupStatus(DateTime.Now.ToString("t") + ": automatic backup failed: " + ex.Message);
        }
        finally
        {
            _saveBackupBusy = false;
            _saveBackupGate.Release();
        }
        await RefreshSaveBackupPageIfShownAsync();
    }

    private void SetSaveBackupStatus(string text)
    {
        _saveBackupStatus = text;
        if (SaveBackupStatusText != null) SaveBackupStatusText.Text = text;
    }

    /// <summary>Runs a button's work with the gate held; says so when a backup or conflicting save/folder op is already running.</summary>
    private async Task RunSaveBackupActionAsync(string working, Func<Task<string>> action, bool allowDuringFolderConflict = false)
    {
        if (!allowDuringFolderConflict && SaveBackupFolderConflict)
        {
            SetSaveBackupStatus("Wait for the current save or folder operation to finish, then try again.");
            return;
        }
        if (!await _saveBackupGate.WaitAsync(0))
        {
            SetSaveBackupStatus("A backup is running. Try again in a moment.");
            return;
        }
        _saveBackupBusy = true;
        try
        {
            SetSaveBackupStatus(working);
            SetSaveBackupStatus(await action());
        }
        catch (Exception ex)
        {
            SetSaveBackupStatus("Failed: " + ex.Message);
        }
        finally
        {
            _saveBackupBusy = false;
            _saveBackupGate.Release();
        }
        await RefreshSaveBackupPageAsync();
    }

    // ---- Timers -------------------------------------------------------------------------------------------------

    /// <summary>Called once when the window has loaded: the first check soon after start, then every few minutes.</summary>
    private void StartSaveBackupTimers()
    {
        ScheduleSaveBackupSoon(SaveBackupStartDelay, "launcher started");
        RestartSaveBackupTimer();
    }

    private void RestartSaveBackupTimer()
    {
        _saveBackupTimer?.Stop();
        var minutes = _config.SaveBackupIntervalMinutes;
        if (!_config.SaveBackupAuto || minutes <= 0) return;
        _saveBackupTimer ??= new DispatcherTimer();
        _saveBackupTimer.Tick -= SaveBackupTimer_Tick;
        _saveBackupTimer.Tick += SaveBackupTimer_Tick;
        _saveBackupTimer.Interval = TimeSpan.FromMinutes(minutes);
        _saveBackupTimer.Start();
    }

    private async void SaveBackupTimer_Tick(object? sender, EventArgs e) => await AutoSaveBackupAsync("every " + _config.SaveBackupIntervalMinutes + " min");

    /// <summary>One check after a short wait; a second call before it fires moves it back.</summary>
    private void ScheduleSaveBackupSoon(TimeSpan delay, string reason)
    {
        if (!Dispatcher.CheckAccess())
        {
            Dispatcher.BeginInvoke(() => ScheduleSaveBackupSoon(delay, reason));
            return;
        }
        _saveBackupSoon?.Stop();
        var timer = new DispatcherTimer { Interval = delay };
        timer.Tick += async (_, _) =>
        {
            timer.Stop();
            await AutoSaveBackupAsync(reason);
        };
        _saveBackupSoon = timer;
        timer.Start();
    }

    /// <summary>A game has closed (from <see cref="PlayTimeStop"/>): its last save is backed up a few seconds later.</summary>
    private void SaveBackupAfterGame() => ScheduleSaveBackupSoon(SaveBackupAfterGameDelay, "game closed");

    // ---- Page ---------------------------------------------------------------------------------------------------

    private TextBlock? SaveBackupStatusText;

    private async Task RefreshSaveBackupPageIfShownAsync()
    {
        if (SaveBackupView?.IsVisible == true) await RefreshSaveBackupPageAsync();
    }

    private async void SaveBackupRefresh_Click(object sender, RoutedEventArgs e) => await RefreshSaveBackupPageAsync();

    private async Task RefreshSaveBackupPageAsync()
    {
        if (SaveBackupPanel == null || SaveBackupSlotsPanel == null || SaveSourcesPanel == null) return;
        if (_saveBackupGate.CurrentCount > 0 && !SaveBackupFolderConflict)   // not while a backup or save/folder op runs: avoid reading headers mid-swap
            _saveBackupScanned = await ScanSourcesAsync(SaveBackupSources());
        var backups = await ReadHistoryAsync(BackupStore);
        var shared = await ReadHistoryAsync(_sharedSaves.Backups);
        var best = PickBestSave(_saveBackupScanned);

        SaveBackupPanel.Children.Clear();
        SaveBackupPanel.Children.Add(AutoBackupCard(best));
        SaveSourcesPanel.Children.Clear();
        SaveSourcesPanel.Children.Add(SourcesCard(best));
        SaveBackupSlotsPanel.Children.Clear();
        if (shared.Count != 0 || _saveBackupScanned.Any(s => s.Source.Shared != null))
            SaveBackupSlotsPanel.Children.Add(BackupsCard(_sharedSaves.Backups, shared));
        SaveBackupSlotsPanel.Children.Add(BackupsCard(BackupStore, backups));
        if (Localizer.Translating) { Localizer.Apply(SaveBackupPanel); Localizer.Apply(SaveSourcesPanel); Localizer.Apply(SaveBackupSlotsPanel); }
    }

    private async Task<List<SaveBackupStore.Entry>> ReadHistoryAsync(SaveBackupStore store)
    {
        try { return await Task.Run(store.List); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            SetSaveBackupStatus("Could not read backups in " + store.Root + ". " + ex.Message);
            return [];
        }
    }

    private Border Card(UIElement content, double bottom = 20) => new()
    {
        Style = (Style)FindResource("FolderListCard"),
        Margin = new Thickness(0, 0, 0, bottom),
        Child = content,
    };

    private static TextBlock CardTitle(string text) => new()
    {
        Text = text, FontSize = 16, FontWeight = FontWeights.SemiBold, Foreground = ThemeBrushes.Get("Text.Heading"), VerticalAlignment = VerticalAlignment.Center,
    };

    private static Border Pill(string text, string background = "Surface.Elevated", string foreground = "Text.Secondary") => new()
    {
        Background = ThemeBrushes.Get(background),
        CornerRadius = new CornerRadius(6),
        Padding = new Thickness(7, 1, 7, 2),
        Margin = new Thickness(8, 0, 0, 0),
        VerticalAlignment = VerticalAlignment.Center,
        Child = new TextBlock { Text = text, FontSize = 11, FontWeight = FontWeights.SemiBold, Foreground = ThemeBrushes.Get(foreground) },
    };

    private Button RowButton(string text, string glyph, bool enabled, Func<Task> onClick, string? tip = null)
    {
        var b = new Button { Content = text, Tag = glyph, Style = (Style)FindResource("DockButton"), IsEnabled = enabled };
        if (tip != null) b.ToolTip = tip;
        b.Click += async (_, _) => await onClick();
        return b;
    }

    private static Border Divider() => new() { Height = 1, Background = ThemeBrushes.Get("Border.Divider") };

    private UIElement AutoBackupCard(ScannedSource? best)
    {
        var stack = new StackPanel();

        // The switch and what it does on the left, the two actions on the right
        var head = new Grid();
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        var toggle = new ToggleButton
        {
            Style = (Style)FindResource("SettingsSwitchRow"),
            IsChecked = _config.SaveBackupAuto,
            Content = "Automatic backup: " + (_config.SaveBackupAuto ? "ON" : "OFF"),
            Padding = new Thickness(20, 16, 20, 16),
            Margin = new Thickness(0, -1, 0, 0),
            ToolTip = null,
        };
        var hint = _saveBackupScanned.Any(s => s.Source.Shared != null)
            ? Localizer.T("Shared saves and the best independent save each get {0} backup slots.")
            : Localizer.T("Keeps your best save in {0} backup slots.");
        ToolTipService.SetToolTip(toggle, hint.Replace("{0}", SaveBackupStore.SlotCount.ToString()));
        toggle.Click += async (_, _) =>
        {
            _config.SaveBackupAuto = toggle.IsChecked == true;
            _configService.Save(_config);
            RestartSaveBackupTimer();
            if (_config.SaveBackupAuto) await AutoSaveBackupAsync("turned on");
            await RefreshSaveBackupPageAsync();
        };
        // The switch row draws a line above itself; inside the top of a card that line is clipped away
        head.Children.Add(new Border { ClipToBounds = true, Child = toggle });

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 20, 0) };
        var open = new Button { Content = "Open backups folder", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(16, 0, 16, 0), Height = 38, Margin = new Thickness(0, 0, 10, 0) };
        open.Click += (_, _) => { Directory.CreateDirectory(SaveBackupRoot); OpenFolder(SaveBackupRoot); };
        var now = new Button { Content = "Back up best save now", Style = (Style)FindResource("PatriotRedButton"), Padding = new Thickness(20, 0, 20, 0), Height = 38, IsEnabled = best != null };
        now.Click += async (_, _) =>
        {
            if (best == null) return;
            await RunSaveBackupActionAsync("Backing up " + best.Source.Label + "...", () => BackupSourceCoreAsync(best.Source, manual: true));
        };
        buttons.Children.Add(open);
        buttons.Children.Add(now);
        Grid.SetColumn(buttons, 1);
        head.Children.Add(buttons);
        stack.Children.Add(head);
        stack.Children.Add(Divider());

        // The best save right now, and the two rules
        var body = new Grid { Margin = new Thickness(20, 14, 20, 14) };
        body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        body.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        body.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        var bestStack = new StackPanel { Margin = new Thickness(0, 0, 20, 0), VerticalAlignment = VerticalAlignment.Center };
        bestStack.Children.Add(new TextBlock { Text = "Best save now", Style = (Style)FindResource("StatLabel") });
        var bestLine = new TextBlock { TextWrapping = TextWrapping.Wrap, FontSize = 14, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 6, 0, 0), Foreground = ThemeBrushes.Get("Text.Heading") };
        if (best == null)
            bestLine.Text = _saveBackupScanned.Any(s => s.Source.Shared != null)
                ? "No independent saves found. Shared saves have their own backup history."
                : "No saves found yet. Start a runner and save the game once, or add a folder below.";
        else
        {
            var s = best.Summary!;
            bestLine.Text = best.Source.Label + " · " + (string.IsNullOrEmpty(s.Title) ? "untitled" : s.Title)
                + " · " + SaveScanner.FormatProgress(s.Progress) + " · saved " + s.SavedAtUtc!.Value.ToLocalTime().ToString("g");
        }
        bestStack.Children.Add(bestLine);
        body.Children.Add(bestStack);

        var pick = new ComboBox { Style = (Style)FindResource("ModernComboBox"), Width = 226, Margin = new Thickness(0, 4, 0, 0) };
        pick.Items.Add(new ComboBoxItem { Content = "Most progress, then newest", Tag = "progress" });
        pick.Items.Add(new ComboBoxItem { Content = "Newest, then most progress", Tag = "latest" });
        pick.SelectedIndex = _config.SaveBackupPick == "latest" ? 1 : 0;
        pick.SelectionChanged += async (_, _) =>
        {
            if (pick.SelectedItem is not ComboBoxItem { Tag: string tag } || tag == _config.SaveBackupPick) return;
            _config.SaveBackupPick = tag;
            _configService.Save(_config);
            await RefreshSaveBackupPageAsync();
        };
        var every = new ComboBox { Style = (Style)FindResource("ModernComboBox"), Width = 226, Margin = new Thickness(0, 4, 0, 0), IsEnabled = _config.SaveBackupAuto };
        foreach (var m in SaveBackupIntervals)
            every.Items.Add(new ComboBoxItem { Content = m == 0 ? "Only on start and after a game" : "Every " + m + " minutes", Tag = m });
        every.SelectedIndex = Math.Max(0, Array.IndexOf(SaveBackupIntervals, _config.SaveBackupIntervalMinutes));
        every.SelectionChanged += (_, _) =>
        {
            if (every.SelectedItem is not ComboBoxItem { Tag: int m }) return;
            _config.SaveBackupIntervalMinutes = m;
            _configService.Save(_config);
            RestartSaveBackupTimer();
        };
        var pickBox = (FrameworkElement)Labeled("Best save", pick);
        var everyBox = (FrameworkElement)Labeled("Check", every);
        everyBox.Margin = new Thickness(12, 0, 0, 0);
        Grid.SetColumn(pickBox, 1);
        Grid.SetColumn(everyBox, 2);
        body.Children.Add(pickBox);
        body.Children.Add(everyBox);
        stack.Children.Add(body);

        var status = _saveBackupStatus;
        if (string.IsNullOrEmpty(status) && _saveBackupLastCheck is { } last) status = "Last check: " + last.ToString("t");
        SaveBackupStatusText = new TextBlock { Text = status, Style = (Style)FindResource("PanelStatus"), Margin = new Thickness(20, 0, 20, 14) };
        stack.Children.Add(SaveBackupStatusText);
        return Card(stack, 0);
    }

    private static UIElement Labeled(string label, UIElement control)
    {
        var s = new StackPanel();
        s.Children.Add(new TextBlock { Text = label, FontSize = 12, Foreground = ThemeBrushes.Get("Text.Secondary") });
        s.Children.Add(control);
        return s;
    }

    private UIElement SourcesCard(ScannedSource? best)
    {
        var stack = new StackPanel();
        var head = new DockPanel { Margin = new Thickness(20, 18, 14, 12) };
        var add = new Button { Content = "Add folder", Tag = "", Style = (Style)FindResource("DockButton"), ToolTip = "Add a saves folder the launcher does not know, e.g. a copy on another drive" };
        add.Click += async (_, _) => await AddSaveBackupFolderAsync();
        DockPanel.SetDock(add, Dock.Right);
        head.Children.Add(add);
        head.Children.Add(CardTitle("Saves found"));
        stack.Children.Add(head);

        var found = _saveBackupScanned.Where(s => s.Source.Saves != null || s.Source.Custom).ToList();
        foreach (var s in found)
        {
            stack.Children.Add(Divider());
            stack.Children.Add(SourceRow(s, ReferenceEquals(s, best)));
        }

        var missing = _saveBackupScanned.Where(s => s.Source.Saves == null && !s.Source.Custom).Select(s => s.Source.Label).ToList();
        if (missing.Count > 0)
        {
            stack.Children.Add(Divider());
            stack.Children.Add(new TextBlock
            {
                Text = "No saves folder yet: " + string.Join(", ", missing) + ".",
                ToolTip = "A runner makes its saves folder (data\\TITLE_ID\\saves) the first time it runs.",
                Style = (Style)FindResource("FolderRowNote"),
                Margin = new Thickness(20, 12, 20, 14),
            });
        }
        return Card(stack);
    }

    private UIElement SourceRow(ScannedSource s, bool isBest)
    {
        var grid = new Grid { Margin = new Thickness(20, 12, 14, 12) };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        var dot = new Ellipse
        {
            Width = 8, Height = 8, Margin = new Thickness(0, 6, 14, 0), VerticalAlignment = VerticalAlignment.Top,
            Fill = ThemeBrushes.Get(s.HasSaves ? "Status.SuccessVivid" : s.Source.Saves == null ? "Status.Attention" : "Text.Muted"),
        };
        grid.Children.Add(dot);

        var text = new StackPanel();
        var line = new WrapPanel();
        line.Children.Add(new TextBlock { Text = s.Source.Label, Style = (Style)FindResource("FolderRowTitle"), FontSize = 14 });
        if (isBest) line.Children.Add(Pill("Best", "Badge.InfoSurface", "Badge.InfoText"));
        if (s.Source.Custom) line.Children.Add(Pill("Added folder"));
        if (s.HasSaves)
        {
            line.Children.Add(Pill(SaveScanner.FormatProgress(s.Summary!.Progress)));
            line.Children.Add(Pill(s.Summary.SavedAtUtc!.Value.ToLocalTime().ToString("g")));
        }
        text.Children.Add(line);

        string detail = s.Error != null ? "Could not read: " + s.Error
            : s.Source.Saves == null ? "No saves folder found in " + s.Source.Hint
            : !s.HasSaves ? "No save slots in this folder yet."
            : "Last: " + (string.IsNullOrEmpty(s.Summary!.Title) ? "untitled" : s.Summary.Title) + " · " + s.Summary.Slots.Count + " save slot" + (s.Summary.Slots.Count == 1 ? "" : "s");
        text.Children.Add(new TextBlock { Text = detail, FontSize = 12, Foreground = ThemeBrushes.Get(s.Error != null || s.Source.Saves == null ? "Status.Attention" : "Text.Body"), Margin = new Thickness(0, 4, 0, 0), TextWrapping = TextWrapping.Wrap });
        if (s.Source.Saves != null)
            text.Children.Add(new Controls.PathChip { Text = s.Source.Saves, Margin = new Thickness(0, 6, 0, 0) });
        Grid.SetColumn(text, 1);
        grid.Children.Add(text);

        var actions = new WrapPanel { Margin = new Thickness(-10, 6, 0, 0) };
        var saves = s.Source.Saves;
        actions.Children.Add(RowButton("Back up", "", saves != null && Directory.Exists(saves),
            () => RunSaveBackupActionAsync("Backing up " + s.Source.Label + "...", () => BackupSourceCoreAsync(s.Source, manual: true))));
        actions.Children.Add(RowButton("Open folder", "", saves != null && Directory.Exists(saves), () => { OpenFolder(saves!); return Task.CompletedTask; }));
        if (s.Source.Custom)
            actions.Children.Add(RowButton("Remove", "", true, async () =>
            {
                _config.SaveBackupFolders.RemoveAll(f => string.Equals(f, s.Source.CustomPath, StringComparison.OrdinalIgnoreCase));
                _configService.Save(_config);
                SetSaveBackupStatus("Removed " + s.Source.Label + " from the list. Its files and backups are not touched.");
                await RefreshSaveBackupPageAsync();
            }, "Take this folder off the list. Nothing is deleted."));
        text.Children.Add(actions);
        return grid;
    }

    private UIElement BackupsCard(SaveBackupStore store, List<SaveBackupStore.Entry> backups)
    {
        var stack = new StackPanel();
        var head = new DockPanel { Margin = new Thickness(20, 16, 20, 10) };
        var count = new TextBlock { Text = Localizer.T("{0} of {1}").Replace("{0}", backups.Count.ToString()).Replace("{1}", SaveBackupStore.SlotCount.ToString()), Style = (Style)FindResource("StatLabel"), VerticalAlignment = VerticalAlignment.Center };
        DockPanel.SetDock(count, Dock.Right);
        head.Children.Add(count);
        head.Children.Add(CardTitle(store == _sharedSaves.Backups ? "Shared save backups" : "Backup history"));
        stack.Children.Add(head);

        // One segment per slot: how full the rotation is, at a glance
        var meter = new UniformGrid { Rows = 1, Height = 4, Margin = new Thickness(18, 0, 18, 14) };
        for (int i = 0; i < SaveBackupStore.SlotCount; i++)
            meter.Children.Add(new Border { Margin = new Thickness(2, 0, 2, 0), CornerRadius = new CornerRadius(2), Background = ThemeBrushes.Get(i < backups.Count ? "Accent.Light" : "Surface.Elevated") });
        stack.Children.Add(meter);

        if (backups.Count == 0)
        {
            var empty = new StackPanel { Margin = new Thickness(24, 28, 24, 36), HorizontalAlignment = HorizontalAlignment.Center };
            empty.Children.Add(new TextBlock
            {
                Text = "\uE74E", FontFamily = (FontFamily)FindResource("Font.Icon"), FontSize = 32, Foreground = ThemeBrushes.Get("Text.Tertiary"),
                HorizontalAlignment = HorizontalAlignment.Center,
            });
            var title = CardTitle("No backups yet");
            title.HorizontalAlignment = HorizontalAlignment.Center;
            title.Margin = new Thickness(0, 12, 0, 4);
            empty.Children.Add(title);
            empty.Children.Add(new TextBlock
            {
                Text = "The first one appears here after a runner has saved the game.", Style = (Style)FindResource("StatLabel"),
                TextWrapping = TextWrapping.Wrap, TextAlignment = TextAlignment.Center,
            });
            stack.Children.Add(empty);
        }
        for (int i = 0; i < backups.Count; i++)
        {
            stack.Children.Add(Divider());
            stack.Children.Add(BackupRow(store, i + 1, backups[i]));
        }
        return Card(stack, store == _sharedSaves.Backups ? 20 : 0);
    }

    private static UIElement SlotNumber(int n, bool filled) => new TextBlock
    {
        Text = n.ToString(), Width = 26, FontSize = 13, FontWeight = FontWeights.SemiBold, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 1, 6, 0),
        Foreground = ThemeBrushes.Get(filled ? "Text.Secondary" : "Text.Tertiary"),
    };

    private UIElement BackupRow(SaveBackupStore store, int n, SaveBackupStore.Entry e)
    {
        var grid = new Grid { Margin = new Thickness(20, 12, 14, 12) };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.Children.Add(SlotNumber(n, true));

        var text = new StackPanel();
        var line = new WrapPanel();
        line.Children.Add(new TextBlock { Text = string.IsNullOrEmpty(e.Title) ? "Untitled save" : e.Title, Style = (Style)FindResource("FolderRowTitle"), FontSize = 14 });
        if (e.SlotsInSave > 0) line.Children.Add(Pill(SaveScanner.FormatProgress(e.Progress)));
        line.Children.Add(Pill(e.Source));
        line.Children.Add(Pill(e.Manual ? "Manual" : "Auto"));
        if (e.Locked) line.Children.Add(Pill("Locked", "Badge.InfoSurface", "Badge.InfoText"));
        text.Children.Add(line);

        var parts = new List<string>();
        if (e.SavedAtUtc is { } saved) parts.Add("Saved in game " + saved.ToLocalTime().ToString("g"));
        parts.Add("backed up " + e.CreatedUtc.ToLocalTime().ToString("g"));
        parts.Add(FormatBytes(e.Bytes));
        if (!string.IsNullOrEmpty(e.Note)) parts.Add(e.Note);
        text.Children.Add(new TextBlock { Text = string.Join(" · ", parts), FontSize = 12, Foreground = ThemeBrushes.Get("Text.Muted"), Margin = new Thickness(0, 4, 0, 0), TextWrapping = TextWrapping.Wrap });
        Grid.SetColumn(text, 1);
        grid.Children.Add(text);

        var actions = new WrapPanel { Margin = new Thickness(-10, 6, 0, 0) };
        actions.Children.Add(RowButton("Restore", "", true, () => RestoreBackupAsync(store, e),
            store == _sharedSaves.Backups ? "Restore shared progress or choose an independent runner" : "Put this save back into a runner's saves folder"));
        if (store == _sharedSaves.Backups && e.SharedSlots is { Count: > 0 } slots)
            actions.Children.Add(RowButton("View saves", "", true, () =>
            {
                ShowSharedSlots(slots, e.CreatedUtc.ToLocalTime().ToString("g"));
                return Task.CompletedTask;
            }));
        actions.Children.Add(RowButton(e.Locked ? "Unlock" : "Lock", e.Locked ? "" : "", true, () =>
            RunSaveBackupActionAsync("", async () =>
            {
                var locked = !e.Locked;
                await Task.Run(() => store.SetLocked(e, locked));
                return locked ? "Locked: this backup is kept when the slots fill up." : "Unlocked: this backup can make room for newer ones.";
            }, allowDuringFolderConflict: true),
            e.Locked ? "Let the rotation delete this backup when the slots are full" : "Keep this backup: the rotation never deletes a locked backup"));
        actions.Children.Add(RowButton("Delete", "", true, () => DeleteBackupAsync(store, e)));
        text.Children.Add(actions);
        return grid;
    }

    private static string FormatBytes(long bytes) =>
        bytes >= 1024 * 1024 ? (bytes / 1024.0 / 1024.0).ToString("0.0") + " MB" : Math.Max(1, bytes / 1024) + " KB";

    // ---- Manual actions -----------------------------------------------------------------------------------------

    private async Task AddSaveBackupFolderAsync()
    {
        var dlg = new OpenFolderDialog { Title = "Choose a saves folder, a runner's data folder, or the runner folder" };
        if (dlg.ShowDialog(this) != true || string.IsNullOrWhiteSpace(dlg.FolderName)) return;
        var folder = dlg.FolderName.TrimEnd('\\', '/');
        if (ResolveSavesFolder(folder) == null)
        {
            LocBox.Show("No saves were found in that folder. Choose a saves folder, the data folder that holds TITLE_ID\\saves, or the runner folder that holds data.",
                "Save Backup", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (!_config.SaveBackupFolders.Contains(folder, StringComparer.OrdinalIgnoreCase))
        {
            _config.SaveBackupFolders.Add(folder);
            _configService.Save(_config);
        }
        SetSaveBackupStatus("Added " + folder + ".");
        await RefreshSaveBackupPageAsync();
    }

    private async Task DeleteBackupAsync(SaveBackupStore store, SaveBackupStore.Entry e)
    {
        var text = "Delete the backup \"" + (string.IsNullOrEmpty(e.Title) ? "Untitled save" : e.Title) + "\" from " + e.CreatedUtc.ToLocalTime().ToString("g") + "? This cannot be undone.";
        if (e.Locked) text += "\n\n" + Localizer.T("This backup is locked.");
        if (LocBox.Show(text, "Save Backup", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        await RunSaveBackupActionAsync("Deleting...", async () =>
        {
            await Task.Run(() => store.Delete(e));
            if (store == _sharedSaves.Backups)
                _saveBackupSeen.TryRemove(_sharedSaves.DataFolder(_sharedSaves.ReadAvailable()), out _);
            return "Deleted the backup from " + e.CreatedUtc.ToLocalTime().ToString("g") + ".";
        }, allowDuringFolderConflict: true);
    }

    private bool SaveRestoreBlockedByGameOrBusy() =>
        _playRuns.Count > 0 || LauncherBusy;

    private async Task RestoreBackupAsync(SaveBackupStore store, SaveBackupStore.Entry e)
    {
        if (SaveRestoreBlockedByGameOrBusy())
        {
            LocBox.Show("Close any running game and wait for save or folder operations to finish before restoring.", "Restore", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var zip = store.PathOf(e);
        if (!File.Exists(zip))
        {
            await RefreshSaveBackupPageAsync();
            return;
        }

        // Where to: every place that has a saves folder; the place the backup came from first.
        var targets = SaveBackupSources().Where(s => s.Saves != null && Directory.Exists(s.Saves)).ToList();
        var isShared = _sharedSaves.Protection();
        var excluded = targets.RemoveAll(s => isShared(s.Saves!) || !CanRestoreVodkaTarget(s));
        if (store == _sharedSaves.Backups && _sharedSaves.ReadAvailable() is { } group && SharedSaves.CanRestore(group, e))
            targets.Insert(0, SharedSource(group));
        if (targets.Count == 0)
        {
            LocBox.Show(excluded > 0 ? "Restore cannot replace shared saves. Choose a runner with its own saves folder."
                : "No runner has a saves folder yet. Start a runner once so its saves folder (data\\TITLE_ID\\saves) is created.",
                "Restore", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        targets = targets.OrderByDescending(s => string.Equals(s.Saves, e.SourcePath, StringComparison.OrdinalIgnoreCase) || s.Label == e.Source).ToList();
        var target = PickRestoreTarget(targets, e);
        if (target == null) return;
        if (target.Shared != null)
        {
            try
            {
                if (await RestoreSharedSavesAsync(e, target.Saves!))
                    SetSaveBackupStatus("Restored shared saves.");
            }
            catch (Exception ex) { LocBox.Show(ex.Message, "Restore", MessageBoxButton.OK, MessageBoxImage.Warning); }
            await RefreshSaveBackupPageAsync();
            return;
        }

        if (LocBox.Show(Localizer.T("Restore this save into " + target.Label + "?") + "\n\n"
                + Localizer.T("The current save there is backed up first, then replaced. The replaced folder is also kept as saves.replaced until the next restore or install."),
                "Restore", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;

        if (SaveRestoreBlockedByGameOrBusy())
        {
            LocBox.Show("Close any running game and wait for save or folder operations to finish before restoring.", "Restore", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        await RunSaveBackupActionAsync("Restoring into " + target.Label + "...", async () =>
        {
            if (_playRuns.Count > 0 || LauncherBusyExcludingSaveBackup)
                return "Restore cancelled: a game or another operation started.";
            // The safety backup may rotate the backup being restored away: restore from a copy of it.
            var copy = Path.Combine(Path.GetTempPath(), "AmericasLauncher-restore-" + Guid.NewGuid().ToString("N") + ".zip");
            _autoSaveBusy = true;
            try
            {
                using var mutation = _sharedSaves.BeginPrivateMutation();
                if (!CanRestoreVodkaTarget(target)) return "Restore cancelled: the selected saves folder changed.";
                mutation.VerifyTarget(target.Saves!);
                File.Copy(zip, copy, true);
                var safety = await BackupSourceCoreAsync(target, manual: true, note: "Before restore");
                if (_playRuns.Count > 0 || LauncherBusyExcludingSaveOps)
                    return "Restore cancelled: a game or another operation started. " + safety;
                await Task.Run(() => ReplaceSavesFolder(mutation, copy, target.Saves!, () => Dispatcher.Invoke(() => CanRestoreVodkaTarget(target))));
                _saveBackupSeen.TryRemove(target.Saves!, out _);
                if (target.SaveSourceId is { } sourceId && _config.AutoSaveInstalled.Remove(sourceId))
                    _configService.Save(_config);
                return "Restored \"" + (string.IsNullOrEmpty(e.Title) ? "save" : e.Title) + "\" into " + target.Label + ". " + safety;
            }
            finally
            {
                _autoSaveBusy = false;
                try { if (File.Exists(copy)) File.Delete(copy); } catch { /* removed by Windows later */ }
            }
        });
    }

    private bool CanRestoreVodkaTarget(BackupSource source) =>
        source.SaveSourceId != RunnerIds.Vodka
        || ConfirmSaveTarget(RunnerIds.Vodka, source.Saves, source.RedirectedVodka);

    private BackupSource? PickRestoreTarget(List<BackupSource> targets, SaveBackupStore.Entry e)
    {
        BackupSource? result = null;
        var win = NewDialog("Restore", 440, double.NaN);
        win.SizeToContent = SizeToContent.Height;
        var stack = new StackPanel();
        stack.Children.Add(Txt("Restore \"" + (string.IsNullOrEmpty(e.Title) ? "Untitled save" : e.Title) + "\" into:", 14, "Text.Heading"));
        foreach (var t in targets)
        {
            var target = t;
            var button = new Button
            {
                Content = target.Label + (target.Label == e.Source ? "  (where it came from)" : ""),
                Style = (Style)FindResource("SecondaryButton"),
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Padding = new Thickness(14, 8, 14, 8),
                Margin = new Thickness(0, 0, 0, 6),
                ToolTip = target.Saves,
            };
            button.Click += (_, _) => { result = target; win.Close(); };
            stack.Children.Add(button);
        }
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        cancel.Click += (_, _) => win.Close();
        win.Content = DialogLayout(new UIElement[] { stack }, cancel);
        win.ShowDialog();
        return result;
    }
}
