// SPDX-License-Identifier: GPL-2.0-only
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Navigation;
using ;
using Microsoft.Win32;
#endif
using AmericasLauncher.Controls;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

public partial class MainWindow : Window
{
    private readonly ConfigService _configService = new();
    private readonly RunnerService _runners = new();
    private readonly LaunchService _launcher = new();
    private readonly LauncherUpdateService _launcherUpdates = new();
    private readonly PortStatusService _portStatus = new();
    private readonly AppConfig _config;
    private readonly List<RunnerProfile> _profiles;
    private readonly List<RunnerProfile> _launchProfiles = new();   // the runners on the Launch list, in display order (see RebuildLaunchList)
    private bool _portLoadedOnce;
    private string? _latestReleaseUrl;
    private LauncherUpdateResult? _latestUpdate;   // the newer release, when one was found

    private Process? _runningProcess;
    private Task<bool>? _gitAvailability;
    private bool _reportedMissingGit;

    // Non-null from the moment Launch is clicked  until the game has exited or was stopped.
    private CancellationTokenSource? _launchCts;
    private RunnerProfile? _launchProfile;
    /// <summary>An Install, Build or Update Source of the Launch page is running.</summary>
    private bool _runnerBusy;
    /// <summary>Stop Game was clicked and the launch has not ended yet.</summary>
    private bool _stopRequested;

    public MainWindow()
    {
        InitializeComponent();
        _runners.ConfirmReplaceLocalChanges = AskReplaceLocalChanges;
        WireProgressSweep();
#if AVALONIA
        WireFolderDrop();
#endif

        // 1600x900 by default, but never larger than the usable area of a smaller screen.
        Width = Math.Min(1600, SystemParameters.WorkArea.Width);
        Height = Math.Min(900, SystemParameters.WorkArea.Height);
        BuildNvOtherSettings();

        // The version always comes from the assembly (csproj / release tag), never from hard-coded text.
        var version = LauncherUpdateService.CurrentVersionString;
        Title = "Americas Launcher";
        TitleBarText.Text = Title;
        SidebarVersionText.Text = $"v{version}";
        LauncherUpdateStatusText.Text = $"Current version: v{version}";

        // A fresh install has no config file yet. An existing install already has one, so it skips the welcome setup.
        var freshInstall = !File.Exists(Paths.ConfigFile) && !File.Exists(Paths.ConfigFile + ".bak");
        _config = _configService.Load();
        // Linux: LarpCity has its own Linux build. Only the untouched Windows default is changed, and only once.
        if (OperatingSystem.IsLinux() && !_config.CnfLinuxPlatformSet)
        {
            if (string.IsNullOrWhiteSpace(_config.CnfCommunityPlatform) || _config.CnfCommunityPlatform == "Windows-Nvidia")
                _config.CnfCommunityPlatform = "Linux";
            _config.CnfLinuxPlatformSet = true;
            _configService.Save(_config);
        }
        if (_config.WelcomeSetupDone == null)
        {
            _config.WelcomeSetupDone = !freshInstall;
            _configService.Save(_config);
        }
        MiniXsService.BaseFolder = _config.MiniXsFolder;
        MiniXsService.LinkedDir = _config.MiniXsLinkedDir;
        foreach (var (id, exe) in _config.LinkedRunners) RunnerService.Linked[id] = exe;
        ApplySidebarState(animate: false);
        Loaded += (_, _) => StartSidebarGlow();
        _configService.SaveFailed += ConfigSaveFailed;
        CnfFolderOverride = _config.CnfFolder;
        CnfCommunityFolderOverride = _config.CnfCommunityFolder;
        CnfAmdFolderOverride = _config.CnfAmdFolder;
        FoxHoundFolderOverride = _config.FoxHoundFolder;
        _profiles = ConfigService.LoadProfiles();
        foreach (var id in CustomIds)
        {
            var customProfile = _profiles.FirstOrDefault(p => string.Equals(p.Id, id, StringComparison.OrdinalIgnoreCase));
            var url = CustomUrl(id);
            if (customProfile != null && !string.IsNullOrWhiteSpace(url))
                customProfile.GitUrl = url;
            var (box, _) = CustomUi(id);
            if (box != null) box.Text = CustomLocal(id) is { Length: > 0 } local ? local : url;
        }
        _launchStore = LaunchOptionsStore.Load();   // never throws; an unreadable file is set aside
        if (_launchStore.LoadProblem != null) Log("[!] " + _launchStore.LoadProblem);

        // Darner, FoxHound and ReVIctory are release downloads with a card on the Launch list (MainWindow.RunnerList.cs); only Darner has a page too.
        foreach (var custom in _profiles.Where(p => p.IsCustom)) _defaultCustomNames[custom.Id] = custom.Name;
        ApplyCustomRunnerNames();
        RunnerService.CustomRunnersRoot = _config.CustomRunnersDir;
        RunnerService.CustomCacheRoot = _config.CustomCacheDir;
        RunnerService.LocalSources = _config.CustomRunnerLocalFolders;
        RunnerService.VodkaRoot = _config.VodkaRoot;

        MigrateAddedCustomRunners();
        RebuildLaunchList();   // fills the Launch list and selects the saved runner
        GameFolderBox.Text = _config.GameFolder;
        GameExeBox.Text = _config.GameExe;
        AutoUpdateToggle.IsChecked = _config.AutoUpdate;
        LimitStartupChecksToggle.IsChecked = _config.LimitStartupChecks;
#if AVALONIA
        InitMangoHud();
#endif
        DiscordRpcToggle.IsChecked = _config.DiscordRpcEnabled;
        DiscordRpcShowBuildToggle.IsChecked = _config.DiscordRpcShowBuild;

        // Restore the saved launcher language and colour theme.
        _languageInit = true;
        Localizer.SetLanguage(_config.Language);
        LanguageBox.SelectedValue = Localizer.Language;
        _languageInit = false;

        _themeInit = true;
        ThemeService.Apply(_config.Theme);
        ThemeService.ApplyWindowTheme(this);
        ThemeBox.SelectedValue = ThemeService.Mode;
        _themeInit = false;
        ThemeService.ThemeChanged += OnThemeChanged;

        // Interface size: a 4K TV at 300% Windows scaling has less room than the default window needs.
        UiScaleSlider.Value = Math.Clamp(_config.UiScale, 50, 100);
        StartMaximizedToggle.IsChecked = _config.StartMaximized;
        ApplyUiScale(UiScaleSlider.Value);
        Loaded += (_, _) => ClampWindowToScreen();
        Localizer.Apply(this);
        AutoUpdateToggle.Content = _config.AutoUpdate ? "Auto Update: ON" : "Auto Update: OFF";
        DiscordRpcToggle.Content = _config.DiscordRpcEnabled ? "Discord RPC: ON" : "Discord RPC: OFF";
        DiscordRpcShowBuildToggle.Content = _config.DiscordRpcShowBuild ? "Show Runners Name: ON" : "Show Runners Name: OFF";
        DiscordRpcService.SetShowBuild(_config.DiscordRpcShowBuild);
        DiscordRpcService.SetEnabled(_config.DiscordRpcEnabled);
        if (!_config.ReviewDefaultOff)
        {
            _config.ReviewBeforeBuild = false;   // Review Before Build now starts off for everyone
            _config.ReviewDefaultOff = true;
            _configService.Save(_config);
        }
        ReviewBeforeBuildToggle.IsChecked = _config.ReviewBeforeBuild;
        ApplyReviewBeforeBuild();
        SteamShowGameNameToggle.IsChecked = _config.SteamShowGameName;
        SteamGameNameBox.Text = _config.SteamGameName;
        SteamUpdateLabels();
        ControllerNavToggle.IsChecked = _config.EnableControllerNavigation;
        ApplyControllerNav();
        InitControllerNavigation();
        UpdateMissingPathsBanner();
        UpdateCustomDirBoxes();
        EnsureLogTimer();


        Loaded += (_, _) => { LoadReleaseNotes(); UpdateOneClickState(); Localizer.ApplyAll(); };   // the launcher opens on Home
        ReadCommandLine();   // --play <runner> from a shortcut (MainWindow.CommandLine.cs)
        Loaded += async (_, _) => await AutoCheckUpdateAsync();

        Loaded += async (_, _) => await CheckAllRunnersHealthAsync();
        Loaded += (_, _) => StartWelcomeIntroIfPending();   // MainWindow.Welcome.cs
        Loaded += async (_, _) => await FindGameOnFirstStartAsync();
        Loaded += (_, _) => UpdateTitleSection(HomeNavButton);
        Loaded += (_, _) => UpdatePlayTimeViews();
        Loaded += (_, _) => StartSaveBackupTimers();
        UpdateRunnerLegendAndButtons(Selected);

        InitNewTags();

        // Attached after the initial selection so it does not fire during setup.
#if AVALONIA
        RunnerBox.AddHandler(InputElement.PointerPressedEvent, RunnerBox_CardClicked, RoutingStrategies.Tunnel);
#else
        RunnerBox.PreviewMouseLeftButtonDown += RunnerBox_CardClicked;
#endif
        RunnerBox.SelectionChanged += async (_, _) =>
        {
            if (Selected?.Id is { } shown && shown != _revealedRunnerId)
            {
                _revealedRunnerId = shown;
                RevealBannerText(LaunchBannerText);
            }
            await OnRunnerSelectionChangedAsync();
        };
        Loaded += async (_, _) => await RefreshVersionAsync();
        Loaded += (_, _) => StartGameDetection();
        Closing += (_, _) => FlushLaunchOptionsSave();
        Closing += (_, _) => PlayTimeCheckpoint();   // a runner still running: its time so far is kept
        Closed += (_, _) => { ThemeService.ThemeChanged -= OnThemeChanged; StopPlayTracking(); };
        StateChanged += (_, _) => UpdateWindowCaption();
        if (_config.StartMaximized)
        {
            WindowState = WindowState.Maximized;
            UpdateWindowCaption();  // the window may not have a handle yet
        }
    }

    private void UpdateWindowCaption()
    {
        var isMax = WindowState == WindowState.Maximized;
        RootGrid.Margin = isMax ? new Thickness(7) : new Thickness(0);
        MaxRestoreIcon.Data = Geometry.Parse(isMax ? "M0,2 H7 V9 H0 Z M2,2 V0 H9 V7 H7" : "M0,0 H9 V9 H0 Z");
    }

    private void StartMaximized_Changed(object sender, RoutedEventArgs e)
    {
        var enabled = StartMaximizedToggle.IsChecked == true;
        if (_config.StartMaximized == enabled) return;
        _config.StartMaximized = enabled;
        _configService.Save(_config);
    }

    private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

    private void Maximize_Click(object sender, RoutedEventArgs e) =>
        WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;

    private void Close_Click(object sender, RoutedEventArgs e) => Close();

    private RunnerProfile? Selected => RunnerBox.SelectedItem as RunnerProfile;

    // Queue both logs so runner output can be received independently of UI rendering.
    private readonly ConcurrentQueue<string> _logQueue = new();
    private readonly ConcurrentQueue<string> _nvidiaLogQueue = new();
    private DispatcherTimer? _logTimer;

    private void Log(string msg) => _logQueue.Enqueue(msg);

    private void EnsureLogTimer()
    {
        if (_logTimer != null) return;
        _logTimer = new DispatcherTimer(DispatcherPriority.Background) { Interval = TimeSpan.FromMilliseconds(50) };
        _logTimer.Tick += (_, _) =>
        {
            // 20 passes a second while output arrives, 4 while the launcher is quiet.
            var idle = _logQueue.IsEmpty && _nvidiaLogQueue.IsEmpty && _reviLogQueue.IsEmpty && _cnfLogQueue.IsEmpty;
            var rate = TimeSpan.FromMilliseconds(idle ? 250 : 50);
            if (_logTimer!.Interval != rate) _logTimer.Interval = rate;
            FlushLog(_logQueue, LogBox);
            FlushLog(_nvidiaLogQueue, NvidiaLogBox);
            FlushLog(_reviLogQueue, ReVIctoryLogBox);
            FlushLog(_cnfLogQueue, CnfLogBox);
        };
        _logTimer.Start();
        Closed += (_, _) => { _logTimer!.Stop(); DiscordRpcService.Shutdown(); };
    }

    private void FlushLog(ConcurrentQueue<string> queue, AnsiLogBox log)
    {
        if (queue.IsEmpty) return;
        var lines = new List<string>();
        while (lines.Count < 80 && queue.TryDequeue(out var line))
            lines.Add(line);
        log.AppendLines(lines);
        MirrorSessionLog(log, lines);
    }

    private int _refreshCounter;

    private void SetStatus(string text, string brushKey)
    {
        // The words stay neutral; the state's colour goes to the dot.
        StatusText.Text = text;
        StatusText.SetResourceReference(TextBlock.ForegroundProperty, "Text.Heading");
        StatusDot.SetResourceReference(Avalonia.Controls.Shapes.Shape.FillProperty, brushKey);
        StatusDot.Visibility = string.IsNullOrEmpty(text) ? Visibility.Collapsed : Visibility.Visible;
    }

    internal string? GamePathProblem() => GamePaths.Problem(_config.GameFolder, _config.GameExe);

    // Two long paths often share a prefix. Show the file name and keep the full path available on hover.
    private void GamePath_Changed(object sender, RoutedEventArgs e)
    {
        if (sender is not TextBox box) return;
        Dispatcher.BeginInvoke(DispatcherPriority.Loaded, () => box.CaretIndex = box.Text?.Length ?? 0);
    }

    private void UpdateMissingPathsBanner()
    {
        if (MissingPathsBanner == null || GamePathHint == null) return;
        var problem = GamePathProblem();
        MissingPathsText.Text = GamePathHint.Text = problem ?? "";
        MissingPathsBanner.Visibility = GamePathHint.Visibility = problem == null ? Visibility.Collapsed : Visibility.Visible;
    }

    private void ShowGameSettings()
    {
        UpdateMissingPathsBanner();
        UpdateGameSetupIndicators();
        SettingsNavButton.IsChecked = true;
        ShowSettingsCategory(GameSetupCard);
        Dispatcher.BeginInvoke(DispatcherPriority.Loaded, () => GameSetupCard.BringIntoView());
    }

    /// <summary>
    /// A runner install needs the game folder and exe. Without them nothing is installed:
    /// a styled dialog names what is missing and offers Settings (the status line
    /// and the red banner say it too, but those are easy to miss from another page).
    /// </summary>
    private bool RequireGamePaths()
    {
        if (GamePathProblem() is not { } msg) return true;
        UpdateMissingPathsBanner();
        SetStatus(msg, "Status.Danger");
        var win = NewDialog("Settings", 500, 210);
        var open = new Button { Content = "Open Settings", Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(22, 8, 22, 8), IsDefault = true, Margin = new Thickness(0, 0, 8, 0) };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        open.Click += (_, _) => { win.Close(); ShowGameSettings(); };
        cancel.Click += (_, _) => win.Close();
        win.Content = DialogLayout(new UIElement[] { Txt(msg, 14, "Text.Heading") }, open, cancel);
        win.ShowDialog();
        return false;
    }

    // "both": a runner's recommended settings that name no graphics card (Vodka). "off" would skip them.
    private string SelectedGpu => "both";

    private static readonly string[] CustomIds = { "custom", "custom2", "custom3" };

    private static bool IsCustomId(string? id) =>
        CustomIds.Any(c => string.Equals(c, id, StringComparison.OrdinalIgnoreCase));

    private string CustomUrl(string id)
    {
        var configured = id.ToLowerInvariant() switch
        {
            "custom2" => _config.CustomRunner2GitUrl,
            "custom3" => _config.CustomRunner3GitUrl,
            _ => _config.CustomRunnerGitUrl
        };
        // A repository in runners.json also counts as configured when there
        // is no Settings override. Keep the box and the Launch card in sync.
        return !string.IsNullOrWhiteSpace(configured) ? configured
            : _profiles?.FirstOrDefault(p => string.Equals(p.Id, id, StringComparison.OrdinalIgnoreCase))?.GitUrl ?? "";
    }

    private void SetCustomUrl(string id, string url)
    {
        switch (id.ToLowerInvariant())
        {
            case "custom2": _config.CustomRunner2GitUrl = url; break;
            case "custom3": _config.CustomRunner3GitUrl = url; break;
            default: _config.CustomRunnerGitUrl = url; break;
        }
    }

    /// <summary>A Custom Runner's local source folder ("" when it uses a GitHub URL).</summary>
    private string CustomLocal(string id) =>
        _config.CustomRunnerLocalFolders.TryGetValue(id.ToLowerInvariant(), out var dir) ? dir : "";

    private void SetCustomLocal(string id, string dir)
    {
        if (string.IsNullOrWhiteSpace(dir)) _config.CustomRunnerLocalFolders.Remove(id.ToLowerInvariant());
        else _config.CustomRunnerLocalFolders[id.ToLowerInvariant()] = dir;
        RunnerService.LocalSources = _config.CustomRunnerLocalFolders;
    }

    private (TextBox? Box, TextBlock? Status) CustomUi(string id) => id.ToLowerInvariant() switch
    {
        "custom2" => (CustomRunner2UrlBox, CustomRunner2UrlStatusText),
        "custom3" => (CustomRunner3UrlBox, CustomRunner3UrlStatusText),
        _ => (CustomRunnerUrlBox, CustomRunnerUrlStatusText)
    };

    private void CustomRunnerUrlSave_Click(object sender, RoutedEventArgs e) =>
        SaveCustomUrl((sender as FrameworkElement)?.Tag as string ?? "custom");

    private bool SaveCustomUrl(string id)
    {
        var (box, status) = CustomUi(id);
        var text = (box?.Text ?? "").Trim().TrimEnd('/');
        // The box takes a GitHub URL or a local source folder: an existing folder is used as it is.
        var local = text.Length > 0 && Directory.Exists(text) ? Path.GetFullPath(text) : "";
        var url = local.Length > 0 ? "" : text;
        if (url.EndsWith(".git", StringComparison.OrdinalIgnoreCase))
            url = url[..^4];

        var changed = url != CustomUrl(id) || local != CustomLocal(id);
        if (changed)
        {
            if (CustomRunnerInUse()) return false;
            _config.InstalledVersions.Remove(id);
        }
        SetCustomLocal(id, local);
        SetCustomUrl(id, url);
        _configService.Save(_config);

        var custom = _profiles.FirstOrDefault(p => string.Equals(p.Id, id, StringComparison.OrdinalIgnoreCase));
        if (custom != null && changed)
        {
            custom.GitUrl = url;
            custom.HealthState = RunnerHealthState.NotInstalled;
        }

        if (status != null)
        {
            status.Text = local.Length > 0
                ? $"Local source saved: {local} (nothing is downloaded, updated or checked for it)"
                : string.IsNullOrWhiteSpace(CustomUrl(id))
                    ? "Cleared. This Custom Runner's buttons are disabled until a GitHub URL or a local folder is set."
                    : $"Saved: {CustomUrl(id)}";
            status.SetResourceReference(TextBlock.ForegroundProperty,
                local.Length > 0 || !string.IsNullOrWhiteSpace(CustomUrl(id)) ? "Status.SuccessVivid" : "Status.WarningVivid");
        }

        UpdateRunnerLegendAndButtons(Selected);

        // The health check (git ls-remote) that colours the card and gates its buttons only runs at
        // startup or after Update Source / Build / Delete. Without this, a slot saved after an earlier
        // failed check (e.g. the URL was empty before) stays red forever, even though it now builds fine.
        if (custom != null) _ = CheckAllRunnersHealthAsync();
        if (custom != null && Selected == custom) _ = RefreshVersionAsync();
        return true;
    }

    private bool CustomRunnerInUse()
    {
        if (!Progress.IsIndeterminate && _launchCts == null) return false;
        LocBox.Show("Wait for the current operation or game to finish before changing a Custom Runner.",
            "Custom Runner", MessageBoxButton.OK, MessageBoxImage.Information);
        return true;
    }

    private void UpdateCustomDirBoxes()
    {
        if (CustomRunnersDirBox != null)
            CustomRunnersDirBox.Text = string.IsNullOrWhiteSpace(_config.CustomRunnersDir) ? Paths.Root : _config.CustomRunnersDir;
        if (CustomCacheDirBox != null)
            CustomCacheDirBox.Text = string.IsNullOrWhiteSpace(_config.CustomCacheDir) ? RunnerService.PipelineCacheDir : _config.CustomCacheDir;
    }

    private static string GetFolderDialogInitialDirectory(string? candidate)
    {
        if (!string.IsNullOrWhiteSpace(candidate))
        {
            try
            {
                var fullPath = Path.GetFullPath(candidate);
                if (Directory.Exists(fullPath)) return fullPath;

                var parent = Path.GetDirectoryName(fullPath);
                if (!string.IsNullOrWhiteSpace(parent) && Directory.Exists(parent)) return parent;
            }
            catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
            {
                // A stale or malformed saved path should not prevent the folder picker from opening.
            }
        }

        var userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        return Directory.Exists(userProfile) ? userProfile : AppContext.BaseDirectory;
    }
    private void BrowseCustomRunnersDir_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFolderDialog
        {
            Title = Localizer.T("Select Custom Runners Directory"),
            InitialDirectory = GetFolderDialogInitialDirectory(CustomRunnersDirBox?.Text)
        };
        if (dlg.ShowDialog() == true)
        {
            _config.CustomRunnersDir = dlg.FolderName;
            RunnerService.CustomRunnersRoot = dlg.FolderName;
            _configService.Save(_config);
            UpdateCustomDirBoxes();
            RefreshStorage_Click(this, new RoutedEventArgs());
            _ = CheckAllRunnersHealthAsync();
            _ = RefreshVersionAsync();
        }
    }

    private void ResetCustomRunnersDir_Click(object sender, RoutedEventArgs e)
    {
        _config.CustomRunnersDir = "";
        RunnerService.CustomRunnersRoot = "";
        _configService.Save(_config);
        UpdateCustomDirBoxes();
        RefreshStorage_Click(this, new RoutedEventArgs());
        _ = CheckAllRunnersHealthAsync();
        _ = RefreshVersionAsync();
    }

    private void BrowseCustomCacheDir_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFolderDialog
        {
            Title = Localizer.T("Select Custom Pipeline / Shader Cache Directory"),
            InitialDirectory = GetFolderDialogInitialDirectory(CustomCacheDirBox?.Text)
        };
        if (dlg.ShowDialog() == true)
        {
            _config.CustomCacheDir = dlg.FolderName;
            RunnerService.CustomCacheRoot = dlg.FolderName;
            _configService.Save(_config);
            UpdateCustomDirBoxes();
            RefreshStorage_Click(this, new RoutedEventArgs());
        }
    }

    private void ResetCustomCacheDir_Click(object sender, RoutedEventArgs e)
    {
        _config.CustomCacheDir = "";
        RunnerService.CustomCacheRoot = "";
        _configService.Save(_config);
        UpdateCustomDirBoxes();
        RefreshStorage_Click(this, new RoutedEventArgs());
    }

    private static void DeleteKeepingSavesAndMods(string dir) => RunnerCleanup.RemoveBuild(dir);

    private async void CoolStart_Click(object sender, RoutedEventArgs e)
    {
        if (!CanResetStorage()) return;
        try
        {
            var targets = CoolStartTargets();
            if (targets.Count == 0)
            {
                LocBox.Show("No default builds or caches to remove. Custom folders are kept.", "Cool Start",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (!ConfirmCoolStart(targets.Keys) || !CanResetStorage()) return;
            _storageDeleting = true;
            IsEnabled = false;
            try
            {
                foreach (var (path, forget) in targets)
                {
                    if (!CanResetDirectory(path)) continue;
                    await Task.Run(() => DeleteKeepingSavesAndMods(path));
                    forget();
                    _configService.Save(_config);
                }
            }
            finally
            {
                _storageDeleting = false;
                IsEnabled = true;
                RefreshLocationBars();
                RefreshCnfPaths();
                UpdateCnfState();
                UpdateFoxHoundState();
                LoadLaunchOptionsEditor();
                _ = RefreshStorageAsync();
                _ = CheckAllRunnersHealthAsync();
                _ = RefreshVersionAsync();
            }
            LocBox.Show("Cool Start finished. Your save exports, data, mods and custom folders were kept.",
                "Cool Start", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            LocBox.Show("Cool Start failed: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>The console a launch uses: Vodka's own choice (Series S by default), other runners keep none.</summary>
    private string ConsoleModeFor(RunnerProfile profile) =>
        IsVodka(profile) || IsBogdy(profile) ? (IsVodka(profile) ? CommandLineConsoleFor(profile) : null) ?? (_config.ConsoleMode.GetValueOrDefault(VodkaKey(profile)) == "x" ? "x" : "s") : "off";

    /// <summary>Shows the current page after the title, e.g. "Americas Launcher - CNF".</summary>
    private RadioButton? _titleNav;

    private void UpdateTitleSection(RadioButton? nav)
    {
        if (nav == null || TitleSectionText == null) return;
        _titleNav = nav;
        // A nav item is a bare TextBlock or a panel (icon, label, badge). A label with a badge beside it sits in an inner
        // StackPanel; the icon outside it is not the name. Sub-pages also hold a monogram for the collapsed rail.
        var row = nav.Content as Panel;
        var names = row?.Children.OfType<StackPanel>().FirstOrDefault() ?? row;
        var label = nav.Content is TextBlock only
            ? only.Text
            : names?.Children.OfType<TextBlock>().LastOrDefault(t => !Equals(t.Tag, "Monogram") && t.Text != "New")?.Text;
        TitleSectionText.Text = string.IsNullOrWhiteSpace(label) ? "" : " - " + label;
    }

    private void SetUpdateIndicator(bool available)
    {
        var v = available ? Visibility.Visible : Visibility.Collapsed;
        TitleUpdateText.Visibility = v;
        SettingsUpdateDot.Visibility = v;
    }

    // ---- Darner page ----------------------------------------------------------------------------

    private static bool IsNvidiaProfile(RunnerProfile p) => string.Equals(p.Id, "nvidia", StringComparison.OrdinalIgnoreCase);

    private const string NvidiaSite = "https://git.gtahub.st";
    private const string NvidiaRepo = "TrustNo1/Darner";

    // Install old always lists these three versions first, even offline. Their links are fixed here, the launcher does
    // not read link.txt. Newest first.
    private static readonly (string Tag, string Url)[] NvidiaBundledVersions =
    {
        ("v2026.12.02.03-test", "https://fluxerusercontent.com/attachments/1577726860270252033/1577946068081967106/darner.v2026.12.02.03-test.exe?ex=6b12684b&is=6b1116cb&hm=75a25f5bbe40b3c149227a6da0a6f65ba9b86e64341d61d67762530418d35949"),
        ("v2026.12.02.02", "https://fluxerusercontent.com/attachments/1577726860270252033/1577849534250221570/darner.exe?ex=6b120e63&is=6b10bce3&hm=f2d77843c1c20f774ebf99328861a0fe63fa9b736fe962e91cb0ec1a67468a43"),
        ("v2026.12.02.01", "https://fluxerusercontent.com/attachments/1577726860270252033/1577736132261576705/darner.exe?ex=6b11a4c6&is=6b105346&hm=9b58ddccadfeb75327e40f28155650c1e674093461dfc9018423ca5d6406398f"),
    };

    /// <summary>Downloads: a large zip or exe on a slow connection needs minutes.</summary>
    private static readonly System.Net.Http.HttpClient NvidiaHttp = CreateHttp(TimeSpan.FromMinutes(15));

    /// <summary>
    /// Release and API checks: a small JSON answer. A server that stops answering fails within seconds instead of
    /// leaving "Checking for updates..." and its disabled buttons on screen for the downloads' 15 minutes.
    /// </summary>
    private static readonly System.Net.Http.HttpClient ApiHttp = CreateHttp(TimeSpan.FromSeconds(20));

    private static System.Net.Http.HttpClient CreateHttp(TimeSpan timeout)
    {
        // When the GitHub API's request limit is used up, the handler answers a release check from GitHub's release
        // pages, and turns any other request into an error that says so.
        var client = new System.Net.Http.HttpClient(new GitHubRateLimitHandler()) { Timeout = timeout };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("AmericasLauncher");
        return client;
    }

    private string NvidiaExe => string.IsNullOrWhiteSpace(_config.NvidiaFolder) ? "" : Path.Combine(_config.NvidiaFolder, "darner.exe");

    private bool NvidiaInstalled => NvidiaExe != "" && File.Exists(NvidiaExe);

    private bool _nvidiaBusy;
    private bool _nvidiaRunning;
    private bool _preloadOnce;   // the Preload shaders button: for the next launch only
    private CancellationTokenSource? _nvidiaCts;
    private Action<string>? _nvidiaSend;

    private void UpdateNvidiaState()
    {
        if (NvidiaStatusText == null) return;
        UpdateNvidiaButtons();
        SyncPageRunnerStates();   // its card and panel on the Launch page
    }

    /// <summary>Darner's status line, pill and buttons. Also used by the Launch card, which has no sync of its own.</summary>
    private void UpdateNvidiaButtons()
    {
        if (NvidiaStatusText == null) return;
        var installed = NvidiaInstalled;
        if (!_nvidiaBusy)
            NvidiaStatusText.Text = installed
                ? (string.IsNullOrEmpty(_config.NvidiaTag) ? "Installed" : $"Installed: release {_config.NvidiaTag}")
                : "Not installed yet. Click Install.";
        NvidiaInstallButton.IsEnabled = !_nvidiaBusy && !_nvidiaRunning;
        NvidiaCheckButton.IsEnabled = !_nvidiaBusy && installed;
        NvidiaFramegenButton.IsEnabled = !_nvidiaBusy && !_nvidiaRunning && installed;
        NvidiaStopButton.IsEnabled = _nvidiaRunning;
        NvidiaPreloadButton.IsEnabled = !_nvidiaBusy && !_nvidiaRunning && installed;
        NvidiaUninstallButton.Visibility = installed && OwnsRunnerExecutable(NvidiaExe, _config.LauncherInstalledDarnerExe)
            ? Visibility.Visible : Visibility.Collapsed;
        NvidiaUninstallButton.IsEnabled = !_nvidiaBusy && !_nvidiaRunning;
        SetPagePill(NvidiaPill, NvidiaPillDot, NvidiaLineDot, _nvidiaRunning, _nvidiaBusy, installed);
    }

    private void NvidiaLog(string msg) => _nvidiaLogQueue.Enqueue(msg);

    /// <summary>Reads a JSON answer of the Darner releases API (on the release host).</summary>
    private static async Task<System.Text.Json.JsonElement> GetNvidiaApiAsync(string path)
    {
        using var resp = await ApiHttp.GetAsync($"{NvidiaSite}/api/v1/repos/{NvidiaRepo}/{path}");
        resp.EnsureSuccessStatusCode();
        using var doc = System.Text.Json.JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
        return doc.RootElement.Clone();
    }

    /// <summary>The download link of a release's darner.exe ("" when the release has none).</summary>
    private static string DarnerAssetUrl(System.Text.Json.JsonElement release)
    {
        if (!release.TryGetProperty("assets", out var assets) || assets.ValueKind != System.Text.Json.JsonValueKind.Array) return "";
        var fallback = "";
        foreach (var asset in assets.EnumerateArray())
        {
            var name = JsonText(asset, "name");
            var url = JsonText(asset, "browser_download_url");
            if (string.Equals(name, "darner.exe", StringComparison.OrdinalIgnoreCase)) return url;
            if (fallback.Length == 0 && name.StartsWith("darner", StringComparison.OrdinalIgnoreCase)
                && name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) fallback = url;
        }
        return fallback;
    }

    /// <summary>Install last / Check for updates: the newest release on the release host and its darner.exe.</summary>
    private static async Task<(string Tag, string Url)> GetLatestNvidiaAsync()
    {
        var release = await GetNvidiaApiAsync("releases/latest");
        var tag = JsonText(release, "tag_name");
        var url = DarnerAssetUrl(release);
        if (tag.Length == 0 || url.Length == 0)
            throw new InvalidOperationException("the latest release has no darner.exe.");
        return (tag, url);
    }

    /// <summary>
    /// Install old: the three bundled versions first, then every other release with a darner.exe on the release host.
    /// If the release host cannot be read, the bundled versions are still returned, with the reason in <paramref name="warning"/>.
    /// </summary>
    private static async Task<(List<(string Tag, string Url)> Versions, string? Warning)> GetNvidiaLinksAsync()
    {
        var list = new List<(string Tag, string Url)>(NvidiaBundledVersions);
        string? warning = null;
        var seen = new HashSet<string>(list.Select(v => v.Tag), StringComparer.OrdinalIgnoreCase);
        try
        {
            var releases = await GetNvidiaApiAsync("releases?limit=50");
            if (releases.ValueKind == System.Text.Json.JsonValueKind.Array)
                foreach (var release in releases.EnumerateArray())
                {
                    var tag = JsonText(release, "tag_name");
                    var url = DarnerAssetUrl(release);
                    if (tag.Length == 0 || url.Length == 0 || !seen.Add(tag)) continue;
                    list.Add((tag, url));
                }
        }
        catch (Exception ex)
        {
            warning = ex.Message;
        }
        return (list, warning);
    }

    private void NvidiaInstall_Click(object sender, RoutedEventArgs e)
    {
        if (!RequireGamePaths()) return;
        NvidiaInstallMenu.IsOpen = true;
    }

    private void NvidiaGear_Click(object sender, RoutedEventArgs e) => NvidiaGearMenu.IsOpen = true;

    /// <summary>Gear > Delete darner.exe in folder: removes the darner.exe of the folder chosen at Install.</summary>
    private void NvidiaDeleteExe_Click(object sender, RoutedEventArgs e)
    {
        NvidiaGearMenu.IsOpen = false;
        if (_nvidiaBusy || _nvidiaRunning)
        {
            LocBox.Show("Stop the game before deleting darner.exe.", "Darner", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var exe = NvidiaExe;
        if (exe == "" || !File.Exists(exe))
        {
            LocBox.Show("There is no darner.exe to delete yet. Install the runner first.", "Darner", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (RefusePlayerCopy(exe, "Darner") || !StorageIdle()
            || !ConfirmRemoval("Delete only darner.exe? Other files are kept.", exe)
            || !StorageIdle() || exe != NvidiaExe || !CanDeleteRunnerExe(exe)) return;
        try
        {
            File.Delete(exe);
            _config.NvidiaTag = "";
            _config.LauncherInstalledDarnerExe = "";
            _configService.Save(_config);
        }
        catch (Exception ex)
        {
            LocBox.Show("Could not delete darner.exe: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        UpdateNvidiaState();
    }

    /// <summary>Gear > Uninstall Darner: keep player files by default.</summary>
    private void NvidiaDeleteAll_Click(object sender, RoutedEventArgs e)
    {
        NvidiaGearMenu.IsOpen = false;
        if (_nvidiaBusy || _nvidiaRunning)
        {
            LocBox.Show("Stop the game before deleting darner.", "Darner", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var localDarner = Path.Combine(Paths.GameLocalAppData, "darner");
        var exe = NvidiaExe;
        if (exe == "" && !Directory.Exists(localDarner))
        {
            LocBox.Show("There is nothing to delete yet. Install the runner first.", "Darner", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        try
        {
            bool MayDelete() => exe.Length == 0 || !IsPlayerRunnerPath(exe);
            if (RefusePlayerCopy(exe, "Darner") || !ConfirmRunnerRemoval("Darner", exe, localDarner, out var preserve)
                || exe != NvidiaExe || !MayDelete()) return;
            if (exe != "" && File.Exists(exe)) File.Delete(exe);
            if (preserve && Directory.Exists(localDarner)) DeleteKeepingSavesAndMods(localDarner);
            else RunnerService.DeleteDirectorySafe(localDarner);
            _config.NvidiaTag = "";
            _config.NvidiaFolder = "";
            _config.LauncherInstalledDarnerExe = "";
            if (!preserve) _config.AutoSaveInstalled.Remove(AutoSaveDarner);
            _configService.Save(_config);
            RebuildAutoSaveList();
        }
        catch (Exception ex)
        {
            LocBox.Show("Could not delete everything about darner: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        UpdateNvidiaState();
        LoadNvidiaSettings();
    }

    private async void NvidiaInstallLast_Click(object sender, RoutedEventArgs e)
    {
        NvidiaInstallMenu.IsOpen = false;
        await NvidiaInstallAsync(null, null);
    }

    private async void NvidiaInstallOld_Click(object sender, RoutedEventArgs e)
    {
        NvidiaInstallMenu.IsOpen = false;
        await ShowNvidiaOldReleasesAsync();
    }

    private bool IsRunnerDestination(string target)
    {
        var full = Path.GetFullPath(target);
        return !new[] { _config.GameExe, Environment.ProcessPath }.Any(path =>
            !string.IsNullOrWhiteSpace(path) && full.Equals(Path.GetFullPath(path), StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Downloads darner.exe into a folder the user picks. No tag = the newest release; else that release's file.</summary>
    private async Task NvidiaInstallAsync(string? releaseTag, string? downloadUrl)
    {
        if (_nvidiaBusy || _nvidiaRunning) return;

        // Asked only the first time: later updates reuse the folder darner.exe was saved in.
        string folder;
        if (!string.IsNullOrWhiteSpace(_config.NvidiaFolder) && Directory.Exists(_config.NvidiaFolder))
        {
            folder = _config.NvidiaFolder;
        }
        else
        {
            LocBox.Show(
                "darner.exe must be downloaded into the folder where your game files and the game's exe are " +
                "(the folder that contains game_scarlett_master.exe).\n\nNext, choose that folder.",
                "Darner", MessageBoxButton.OK, MessageBoxImage.Information);

            var dlg = new OpenFolderDialog
            {
                Title = Localizer.T("Choose the folder with your game files and exe"),
                InitialDirectory = Directory.Exists(_config.GameFolder) ? _config.GameFolder : ""
            };
            if (dlg.ShowDialog(this) != true || string.IsNullOrWhiteSpace(dlg.FolderName)) return;
            folder = dlg.FolderName;
        }

        var target = Path.Combine(folder, "darner.exe");
        var previous = (_config.NvidiaFolder, _config.NvidiaTag, _config.LauncherInstalledDarnerExe);
        string? failure = null;
        _nvidiaBusy = true;
        UpdateNvidiaState();
        NvidiaStatusText.Text = "Downloading darner.exe...";
        NvidiaLog(releaseTag == null
            ? $"Downloading the newest darner.exe from {NvidiaSite}/{NvidiaRepo}/releases ..."
            : $"Downloading darner.exe of release {releaseTag} from {NvidiaSite}/{NvidiaRepo}/releases ...");
        try
        {
            var tag = releaseTag ?? "";
            string exeUrl;
            if (releaseTag == null)
            {
                // Install last: the tag and the download link come from link.txt.
                var latest = await GetLatestNvidiaAsync();
                tag = latest.Tag;
                exeUrl = latest.Url;
            }
            else
            {
                // Install old: only the darner.exe file of the chosen release (never a zip).
                exeUrl = downloadUrl ?? $"{NvidiaSite}/{NvidiaRepo}/releases/download/{tag}/darner.exe";
            }
            var lastShown = DateTime.MinValue;
            await RunnerExecutable.InstallAsync(NvidiaHttp, exeUrl, target,
                () => previous == (_config.NvidiaFolder, _config.NvidiaTag, _config.LauncherInstalledDarnerExe)
                    && !_nvidiaRunning && IsRunnerDestination(target),
                () =>
                {
                    (_config.NvidiaFolder, _config.NvidiaTag, _config.LauncherInstalledDarnerExe) = (folder, tag, target);
                    try { _configService.SaveOrThrow(_config); }
                    catch
                    {
                        (_config.NvidiaFolder, _config.NvidiaTag, _config.LauncherInstalledDarnerExe) = previous;
                        throw;
                    }
                },
                (done, total) =>
                {
                    if (DateTime.UtcNow - lastShown <= TimeSpan.FromMilliseconds(300)) return;
                    lastShown = DateTime.UtcNow;
                    NvidiaStatusText.Text = total > 0
                        ? $"Downloading darner.exe... {done * 100 / total}%"
                        : $"Downloading darner.exe... {done / 1048576} MB";
                }, verify: file => DownloadCheck.EnsureAsync(NvidiaHttp, exeUrl, file));
            NvidiaLog($"Downloaded: {target}" + (tag.Length > 0 ? $" (release {tag})" : ""));
        }
        catch (Exception ex)
        {
            failure = "Install failed: " + ex.Message;
            NvidiaLog(failure);
        }
        finally
        {
            _nvidiaBusy = false;
            UpdateNvidiaState();
            if (failure != null) NvidiaStatusText.Text = failure;
        }
    }

    /// <summary>Gear > Check manually added exe: uses a darner.exe the user put in place, as if it had been downloaded.
    /// Its release is found by its SHA-256 among all releases (asset digest or a hash in the release notes); when no
    /// release has that hash, the version is "unknown".</summary>
    /// <summary>Gear > Change folder: sets the folder darner.exe is kept in. Nothing is downloaded or moved.</summary>
    private void NvidiaChangeFolder_Click(object sender, RoutedEventArgs e)
    {
        NvidiaGearMenu.IsOpen = false;
        if (_nvidiaBusy || _nvidiaRunning)
        {
            LocBox.Show("Wait until darner has finished.", "Darner", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var dlg = new OpenFolderDialog
        {
            Title = Localizer.T("Choose the folder with your game files and exe"),
            InitialDirectory = Directory.Exists(_config.NvidiaFolder) ? _config.NvidiaFolder
                : Directory.Exists(_config.GameFolder) ? _config.GameFolder : ""
        };
        if (dlg.ShowDialog(this) != true || string.IsNullOrWhiteSpace(dlg.FolderName)) return;

        _config.NvidiaFolder = dlg.FolderName;
        if (File.Exists(NvidiaExe) && !OwnsRunnerExecutable(NvidiaExe, _config.LauncherInstalledDarnerExe))
            RememberPlayerRunnerFolder(dlg.FolderName);
        _configService.Save(_config);
        if (!File.Exists(NvidiaExe))
            LocBox.Show("No darner.exe is in that folder yet. Click Install to download it there.", "Darner", MessageBoxButton.OK, MessageBoxImage.Information);
        UpdateNvidiaState();
    }

    private async void NvidiaCheckManual_Click(object sender, RoutedEventArgs e)
    {
        NvidiaGearMenu.IsOpen = false;
        if (_nvidiaBusy || _nvidiaRunning)
        {
            LocBox.Show("Wait until darner has finished.", "Darner", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var dlg = new OpenFileDialog
        {
            Title = Localizer.T("Choose the darner.exe you added yourself"),
            Filter = "darner.exe|darner.exe",
            InitialDirectory = Directory.Exists(_config.NvidiaFolder) ? _config.NvidiaFolder : ""
        };
        if (dlg.ShowDialog(this) != true) return;

        var path = dlg.FileName;
        if (!string.Equals(Path.GetFileName(path), "darner.exe", StringComparison.OrdinalIgnoreCase))
        {
            LocBox.Show("The file must be darner.exe.", "Darner", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        _nvidiaBusy = true;
        UpdateNvidiaState();
        NvidiaStatusText.Text = "Checking darner.exe against all releases...";
        string tag = "unknown";
        string? problem = null;
        try
        {
            using (var fs = File.OpenRead(path))
            {
                var hash = Convert.ToHexString(await System.Security.Cryptography.SHA256.HashDataAsync(fs)).ToLowerInvariant();
                tag = await FindNvidiaReleaseByHashAsync(hash) ?? "unknown";
            }
        }
        catch (Exception ex)
        {
            problem = ex.Message;
        }
        finally
        {
            _nvidiaBusy = false;
        }
        if (problem != null)
        {
            LocBox.Show("Could not check the release page: " + problem, "Darner", MessageBoxButton.OK, MessageBoxImage.Warning);
            tag = "unknown";
        }

        _config.NvidiaFolder = Path.GetDirectoryName(path)!;
        RememberPlayerRunnerFolder(_config.NvidiaFolder);
        _config.LauncherInstalledDarnerExe = "";
        _config.NvidiaTag = tag;
        _configService.Save(_config);
        if (!File.Exists(Path.Combine(_config.NvidiaFolder, "game_scarlett_master.exe")))
            LocBox.Show("darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder.",
                "Darner", MessageBoxButton.OK, MessageBoxImage.Warning);
        UpdateNvidiaState();
    }

    /// <summary>
    /// The release tag whose darner.exe has this SHA-256: from the asset's digest ("sha256:&lt;hex&gt;") or a hash in the
    /// release notes. Reads every page of the releases. Null when no release has it.
    /// </summary>
    private static async Task<string?> FindNvidiaReleaseByHashAsync(string sha256)
    {
        for (var page = 1; page <= 50; page++)
        {
            var releases = await GetNvidiaApiAsync($"releases?limit=50&page={page}");
            if (releases.ValueKind != System.Text.Json.JsonValueKind.Array) break;
            var count = 0;
            foreach (var release in releases.EnumerateArray())
            {
                count++;
                var tag = JsonText(release, "tag_name");
                if (tag.Length == 0) continue;
                if (release.TryGetProperty("assets", out var assets) && assets.ValueKind == System.Text.Json.JsonValueKind.Array)
                    foreach (var asset in assets.EnumerateArray())
                    {
                        var digest = JsonText(asset, "digest");
                        if (digest.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase)
                            && string.Equals(digest[7..], sha256, StringComparison.OrdinalIgnoreCase))
                            return tag;
                    }
                if (JsonText(release, "body").Contains(sha256, StringComparison.OrdinalIgnoreCase)) return tag;
            }
            if (count < 50) break;
        }
        return null;
    }

    private async void NvidiaCheck_Click(object sender, RoutedEventArgs e)
    {
        _nvidiaBusy = true;
        UpdateNvidiaState();
        NvidiaStatusText.Text = "Checking for updates...";
        string message;
        try
        {
            var latest = (await GetLatestNvidiaAsync()).Tag;
            if (latest.Length == 0) message = "Could not read the latest release.";
            else if (string.IsNullOrEmpty(_config.NvidiaTag)) message = $"Latest release: {latest}. The installed version is unknown: click Install to update.";
            else if (string.Equals(_config.NvidiaTag, "unknown", StringComparison.OrdinalIgnoreCase)) message = $"The installed version is unknown. Latest release: {latest}. Click Install to get it.";
            else if (string.Equals(latest, _config.NvidiaTag, StringComparison.OrdinalIgnoreCase)) message = $"Up to date (release {latest}).";
            else message = $"An update is available ({_config.NvidiaTag} -> {latest}). Click Install to update.";
        }
        catch
        {
            message = "Could not check (offline?).";
        }
        _nvidiaBusy = false;
        UpdateNvidiaState();
        NvidiaStatusText.Text = message;
    }

    private async void NvidiaFramegen_Click(object sender, RoutedEventArgs e)
    {
        if (!NvidiaInstalled || _nvidiaRunning || BlockedByRunningGame()) return;
        if (!BeginSharedPlay("nvidia", "Darner")) return;
        var exe = NvidiaExe;
        var cts = new CancellationTokenSource();
        _nvidiaCts = cts;
        _nvidiaRunning = true;
        UpdateNvidiaState();
        DiscordRpcService.SetBuild("Darner");
        PlayTimeStart("nvidia", "Darner");
        NvidiaLog($"> {exe}");
        HideRunProblem();
        var diagnosis = new RunDiagnosis(Path.Combine(Path.GetDirectoryName(exe)!, "game_scarlett_master.exe"));
        // "Preload shaders" is for this start only.
        var preload = _preloadOnce;
        _preloadOnce = false;
        if (preload)
        {
            NvidiaLog("Preloading shaders first (DARNER_PRELOAD=1). This can take a while.");
        }
        try
        {
            var code = await ProcessRunner.RunInteractiveAsync(
                exe, "", Path.GetDirectoryName(exe), line => { NvidiaLog(line); diagnosis.Watch(line); },
                send => { _nvidiaSend = send; },
                cts.Token,
                // Current Darner uses DARNER_PRELOAD. Keep the older name for Install old.
                preload ? new Dictionary<string, string?> { ["DARNER_PRELOAD"] = "1", ["VICTORY_PRELOAD"] = "1" } : null);
            NvidiaLog($"darner.exe exited with code {code}.");
            ShowRunProblem(diagnosis.Finish(code), NvidiaLog);
        }
        catch (OperationCanceledException)
        {
            NvidiaLog("Stopped.");
        }
        catch (Exception ex)
        {
            NvidiaLog("ERROR: " + ex.Message);
        }
        finally
        {
            _nvidiaSend = null;
            _nvidiaCts = null;
            cts.Dispose();
            _nvidiaRunning = false;
            UpdateNvidiaState();
            DiscordRpcService.ClearBuild();
            if (PlayTimeStop("nvidia") is { } played) NvidiaLog(played);
            LoadNvidiaSettings();   // the first run creates the settings file
        }
    }

    private void NvidiaStop_Click(object sender, RoutedEventArgs e) => _nvidiaCts?.Cancel();

    private void NvidiaInputBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        SendNvidiaInput();
    }

    private void NvidiaInputSend_Click(object sender, RoutedEventArgs e) => SendNvidiaInput();

    private void SendNvidiaInput()
    {
        var text = NvidiaInputBox.Text;
        NvidiaInputBox.Clear();
        NvidiaLog($"> {text}");
        if (_nvidiaSend != null) _nvidiaSend(text);
        else NvidiaLog("(darner.exe is not running, so nothing received this.)");
    }

    // ---- Darner: DLSS settings (the game's own settings file) -----------------------------------

    /// <summary>The Series S scene size each DLSS mode saves as (DLAA's 1080 is not supported on Series S; it is shown disabled).</summary>
    private static readonly (string Size, string Mode)[] NvSeriesSModes =
        { ("720", "quality"), ("626", "balanced"), ("540", "performance"), ("360", "ultraperformance") };

    private bool _nvLoading;
    private bool _nvDirty;

    /// <summary>
    /// The file the game's F1 menu saves to, found the way darner.exe finds it: DARNER_MENU_FILE,
    /// else DARNER_HOME (or the older VICTORY_HOME), else %LOCALAPPDATA%\darner (inside the game's Wine prefix on Linux).
    /// </summary>
    private static string NvSettingsPath()
    {
        string? Env(string name) => Environment.GetEnvironmentVariable(name) is { Length: > 0 } v ? v : null;
        if (Env("DARNER_MENU_FILE") is { } file) return file;
        var home = Env("DARNER_HOME") ?? Env("VICTORY_HOME")
            ?? Path.Combine(Paths.GameLocalAppData, "darner");
        return Path.Combine(home, "darner-settings.txt");
    }

    private string _nvFileStamp = "";
    private DispatcherTimer? _nvWatchTimer;

    /// <summary>Changes when the settings file is created or saved by the game (or by anything else).</summary>
    private static string NvSettingsStamp()
    {
        var path = NvSettingsPath();
        return File.Exists(path) ? path + "|" + File.GetLastWriteTimeUtc(path).Ticks : "";
    }

    /// <summary>While the Nvidia page is open, reloads the settings whenever the file appears or changes.</summary>
    private void NvWatchSettingsFile()
    {
        if (_nvWatchTimer != null) return;
        _nvWatchTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
        _nvWatchTimer.Tick += (_, _) =>
        {
            if (NvidiaNavButton.IsChecked != true || _nvLoading || _nvDirty) return;
            if (NvSettingsStamp() != _nvFileStamp) LoadNvidiaSettings();
        };
        _nvWatchTimer.Start();
    }

    /// <summary>KEY=value lines of the file (the last one of a key wins); a missing file is empty.</summary>
    private static Dictionary<string, string> NvReadSettings()
    {
        var d = new Dictionary<string, string>(StringComparer.Ordinal);
        try
        {
            var path = NvSettingsPath();
            if (!File.Exists(path)) return d;
            foreach (var line in File.ReadAllLines(path))
            {
                var i = line.IndexOf('=');
                if (i <= 0) continue;
                var key = line[..i].Trim();
                if (key.StartsWith("DARNER_", StringComparison.Ordinal)) d[key] = line[(i + 1)..].Trim();
            }
        }
        catch { /* unreadable: the defaults are shown */ }
        return d;
    }

    private static string NvSelectedTag(ComboBox box) =>
        (box.SelectedItem as ComboBoxItem)?.Tag as string ?? "";

    private static void NvSelectTag(ComboBox box, string tag, string fallback)
    {
        foreach (var o in box.Items)
            if (o is ComboBoxItem it && string.Equals(it.Tag as string, tag, StringComparison.Ordinal))
            {
                box.SelectedItem = it;
                return;
            }
        if (tag != fallback) NvSelectTag(box, fallback, fallback);
    }

    private static string NvSizeForMode(string mode) =>
        NvSeriesSModes.FirstOrDefault(m => m.Mode == mode).Size ?? "720";

    /// <summary>Shows what the settings file holds (the game's own defaults for what it does not hold).</summary>
    private void LoadNvidiaSettings()
    {
        if (NvDlssBox == null) return;
        NvWatchSettingsFile();
        _nvFileStamp = NvSettingsStamp();
        // The file is created by the game's first run: without it the settings stay locked.
        var exists = File.Exists(NvSettingsPath());
        NvSettingsBody.IsEnabled = exists;
        NvSettingsLockText.Visibility = exists ? Visibility.Collapsed : Visibility.Visible;
        if (!exists) { NvSettingsStatus.Text = ""; return; }
        if (_nvDirty) return;
        var d = NvReadSettings();
        string Get(string key, string def) => d.TryGetValue(key, out var v) ? v : def;

        _nvLoading = true;
        try
        {
            var dlss = Get("DARNER_MENU_DLSS", "quality");
            NvSelectTag(NvDlssBox, dlss, "quality");
            NvSelectTag(NvXInputBox, dlss, "quality");
            var fg = Get("DARNER_MENU_FRAMEGEN", "0");
            NvSelectTag(NvFramegenBox, fg == "1" ? "2" : fg, "0");   // "1" is from an older file: 2x
            NvSelectTag(NvFgTypeBox, Get("DARNER_MENU_FG_TYPE", "auto"), "auto");
            NvSelectTag(NvFpsBox, Get("DARNER_MENU_FPS", "1000"), "1000");
            NvSelectTag(NvReflexBox, Get("DARNER_REFLEX", ""), "");
            NvSelectTag(NvConsoleBox, Get("DARNER_MENU_CONSOLE", "series-x"), "series-x");
            NvSelectTag(NvXResBox, Get("DARNER_MENU_RES", "1440"), "1440");
            NvSelectTag(NvAspectBox, Get("DARNER_ASPECT", ""), "");
            NvSelectTag(NvSResBox, dlss, "quality");   // Series S input is the DLSS mode too
            NvSelectTag(NvSOutBox, Get("DARNER_MENU_S_OUT", ""), "");
            NvSelectTag(NvModelBox, Get("DARNER_DLSS_PRESET", ""), "");
            NvSelectTag(NvTexQualityBox, Get("DARNER_TEXTURE_QUALITY", "full"), "full");
            NvMfgCheck.IsChecked = Get("DARNER_MFG_UNLOCKER", "") == "1";
            NvFpsLineCheck.IsChecked = Get("DARNER_FPS_LINE", "1") != "0";
            NvPanelCheck.IsChecked = Get("DARNER_PANEL", "0") == "1";
            NvFullscreenCheck.IsChecked = Get("DARNER_FULLSCREEN", "") == "1";
            NvMouseCheck.IsChecked = Get("DARNER_MOUSE_CAPTURE", "") == "1";
            NvMnkCheck.IsChecked = Get("DARNER_MNK", "") == "1";
            LoadNvOther(d);
            NvUpdatePictureRows();
            UpdateUpscaleInfo();
        }
        finally { _nvLoading = false; }
        NvSettingsStatus.Text = "Loaded from " + NvSettingsPath();
    }

    private void NvSettingsExpander_Expanded(object sender, RoutedEventArgs e) => LoadNvidiaSettings();

    /// <summary>The default mouse and keyboard keys (bindings.ini); the game's F1 > KEY BINDINGS changes them.</summary>
    private void NvKeybinds_Click(object sender, RoutedEventArgs e)
    {
        new KeybindsWindow(Path.GetDirectoryName(NvSettingsPath()) ?? "") { Owner = this }.ShowDialog();
    }

    // ---- Darner: "Other settings" (the rest of the game's F1 menu) ---------------------------------

    private readonly Dictionary<string, FrameworkElement> _nvOtherControls = new();

    /// <summary>Builds the controls of every F1 menu setting that has no control of its own above.</summary>
    private void BuildNvOtherSettings()
    {
        foreach (var group in NvOtherSettings.All.GroupBy(d => d.Group))
        {
            NvOtherPanel.Children.Add(ThemeBrushes.Bind(new TextBlock
            {
                Text = group.Key,
                FontSize = 13,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 8, 0, 8)
            }, TextBlock.ForegroundProperty, "Text.Primary"));
            var wrap = new WrapPanel();
            foreach (var def in group) wrap.Children.Add(BuildNvOtherRow(def));
            NvOtherPanel.Children.Add(wrap);
        }
    }

    private static bool NvIsSwitch(NvOtherSetting def) =>
        !def.IsText && def.Values.Length == 2 &&
        def.Values.Any(v => v.Label == "On") && def.Values.Any(v => v.Label == "Off");

    private FrameworkElement BuildNvOtherRow(NvOtherSetting def)
    {
        if (NvIsSwitch(def))
        {
            var box = new CheckBox
            {
                Content = def.Label,
                ToolTip = def.Hint,
                Width = 270,
                Margin = new Thickness(0, 0, 24, 10),
                FontSize = 13
            };
#if AVALONIA
            box.IsCheckedChanged += NvSetting_Changed;
#else
            box.Checked += NvSetting_Changed;
            box.Unchecked += NvSetting_Changed;
#endif
            _nvOtherControls[def.Key] = box;
            return box;
        }

        var panel = new StackPanel { Margin = new Thickness(0, 0, 24, 12), Width = 270 };
        panel.Children.Add(ThemeBrushes.Bind(new TextBlock
        {
            Text = def.Label.ToUpperInvariant(),
            FontSize = 12,
            FontWeight = FontWeights.SemiBold,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 4),
            ToolTip = def.Hint
        }, TextBlock.ForegroundProperty, "Text.Muted"));

        if (def.IsText)
        {
            var text = new TextBox
            {
                Width = 260,
                FlowDirection = FlowDirection.LeftToRight,
                HorizontalAlignment = HorizontalAlignment.Left,
                ToolTip = def.Hint,
                FontSize = 13
            };
            if (TryFindResource("ModernTextBox") is Style textStyle) text.Style = textStyle;
            text.TextChanged += (_, _) => { if (!_nvLoading && IsLoaded) _nvDirty = true; };
            _nvOtherControls[def.Key] = text;
            panel.Children.Add(text);
            return panel;
        }

        var combo = new ComboBox { Width = 260, HorizontalAlignment = HorizontalAlignment.Left, ToolTip = def.Hint };
        if (TryFindResource("ModernComboBox") is Style comboStyle) combo.Style = comboStyle;
        foreach (var (value, label) in def.Values)
            combo.Items.Add(new ComboBoxItem { Tag = value, Content = label });
        combo.SelectedIndex = 0;
        combo.SelectionChanged += NvSetting_Changed;
        _nvOtherControls[def.Key] = combo;
        panel.Children.Add(combo);
        return panel;
    }

    /// <summary>Shows what the settings file holds for the other settings (the game's own default for what it does not hold).</summary>
    private void LoadNvOther(Dictionary<string, string> file)
    {
        foreach (var def in NvOtherSettings.All)
        {
            if (!_nvOtherControls.TryGetValue(def.Key, out var control)) continue;
            var value = file.TryGetValue(def.Key, out var v) ? v : def.Default;
            // The game's own reading: water light is on unless "0"; an empty shadow lift is 0.
            if (def.Key == "DARNER_WATER_LIGHT" && value != "0") value = "";
            if (def.Key == "DARNER_SHADOW_LIFT" && value == "") value = "0";

            switch (control)
            {
                case CheckBox box:
                    box.IsChecked = value == def.Values.First(x => x.Label == "On").Value;
                    break;
                case TextBox text:
                    text.Text = value;
                    break;
                case ComboBox combo:
                    NvSelectTag(combo, value, def.Default);
                    break;
            }
        }
    }

    /// <summary>The key / value / game-default triples of the other settings, for the settings file.</summary>
    private IEnumerable<(string Key, string Value, string Default)> NvOtherWanted()
    {
        foreach (var def in NvOtherSettings.All)
        {
            if (!_nvOtherControls.TryGetValue(def.Key, out var control)) continue;
            string value = control switch
            {
                CheckBox box =>
                    def.Values.First(x => x.Label == (box.IsChecked == true ? "On" : "Off")).Value,
                TextBox text =>
                    text.Text.Replace("\r", "").Replace("\n", "").Trim(),
                ComboBox combo => NvSelectedTag(combo),
                _ => def.Default
            };
            yield return (def.Key, value, def.Default);
        }
    }

    private void NvUpdatePictureRows()
    {
        var s = NvSelectedTag(NvConsoleBox) == "series-s";
        NvSResRow.Visibility = s ? Visibility.Visible : Visibility.Collapsed;
        NvSOutRow.Visibility = s ? Visibility.Visible : Visibility.Collapsed;
        NvXInputRow.Visibility = s ? Visibility.Collapsed : Visibility.Visible;
        NvXResRow.Visibility = s ? Visibility.Collapsed : Visibility.Visible;
        NvAspectRow.Visibility = s ? Visibility.Collapsed : Visibility.Visible;
    }

    private void NvSetting_Changed(object sender, RoutedEventArgs e)
    {
        UpdateUpscaleInfo();
        if (!_nvLoading && IsLoaded) _nvDirty = true;
    }

    /// <summary>On Series S the picture size and the DLSS mode are one setting: DLSS sets the size, the size sets DLSS.</summary>
    private void NvDlss_Changed(object sender, RoutedEventArgs e)
    {
        UpdateUpscaleInfo();
        if (_nvLoading || !IsLoaded) return;   // (also skips the events of InitializeComponent)
        _nvDirty = true;
        var dlss = NvSelectedTag(NvDlssBox);
        _nvLoading = true;
        try
        {
            NvSelectTag(NvXInputBox, dlss, "quality");   // Series X input follows the DLSS mode
            if (NvSelectedTag(NvConsoleBox) == "series-s")
                NvSelectTag(NvSResBox, dlss, "quality");
        }
        finally { _nvLoading = false; }
        UpdateUpscaleInfo();
    }

    /// <summary>Series X input: picking it sets the DLSS mode, as the Series S picture does.</summary>
    private void NvXInput_Changed(object sender, RoutedEventArgs e)
    {
        if (_nvLoading || !IsLoaded) return;
        _nvDirty = true;
        if (NvSelectedTag(NvConsoleBox) == "series-s") return;
        _nvLoading = true;
        try { NvSelectTag(NvDlssBox, NvSelectedTag(NvXInputBox), "quality"); }
        finally { _nvLoading = false; }
        UpdateUpscaleInfo();
    }

    /// <summary>Series S input: picking it sets the DLSS mode, as the Series X input does.</summary>
    private void NvSRes_Changed(object sender, RoutedEventArgs e)
    {
        UpdateUpscaleInfo();
        if (_nvLoading || !IsLoaded) return;   // (also skips the events of InitializeComponent)
        _nvDirty = true;
        if (NvSelectedTag(NvConsoleBox) != "series-s") return;
        _nvLoading = true;
        try { NvSelectTag(NvDlssBox, NvSelectedTag(NvSResBox), "quality"); }
        finally { _nvLoading = false; }
        UpdateUpscaleInfo();
    }

    private void NvConsole_Changed(object sender, RoutedEventArgs e)
    {
        UpdateUpscaleInfo();
        if (_nvLoading || !IsLoaded) return;   // (also skips the events of InitializeComponent)
        _nvDirty = true;
        NvUpdatePictureRows();
    }

    /// <summary>Writes the settings above into darner-settings.txt; every other line of the file stays as it is.</summary>
    private void NvSaveSettings_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var dlss = NvSelectedTag(NvDlssBox);
            var series = NvSelectedTag(NvConsoleBox);
            // (key, value, the value the game assumes when the key is missing: then a missing key stays missing)
            var wanted = new List<(string Key, string Value, string Default)>
            {
                ("DARNER_MENU_DLSS", dlss, "quality"),
                ("DARNER_MENU_FRAMEGEN", NvSelectedTag(NvFramegenBox), "0"),
                ("DARNER_MENU_FG_TYPE", NvSelectedTag(NvFgTypeBox), "auto"),
                ("DARNER_MFG_UNLOCKER", NvMfgCheck.IsChecked == true ? "1" : "", ""),
                ("DARNER_MENU_FPS", NvSelectedTag(NvFpsBox), "1000"),
                ("DARNER_REFLEX", NvSelectedTag(NvReflexBox), ""),
                ("DARNER_FPS_LINE", NvFpsLineCheck.IsChecked == true ? "1" : "0", "1"),
                ("DARNER_PANEL", NvPanelCheck.IsChecked == true ? "1" : "0", "0"),
                ("DARNER_FULLSCREEN", NvFullscreenCheck.IsChecked == true ? "1" : "", ""),
                ("DARNER_MOUSE_CAPTURE", NvMouseCheck.IsChecked == true ? "1" : "", ""),
                ("DARNER_MNK", NvMnkCheck.IsChecked == true ? "1" : "", ""),
                ("DARNER_MENU_CONSOLE", series, "series-x"),
                ("DARNER_DLSS_PRESET", NvSelectedTag(NvModelBox), ""),
                ("DARNER_TEXTURE_QUALITY", NvSelectedTag(NvTexQualityBox), "full")
            };
            if (series == "series-s")
            {
                wanted.Add(("DARNER_MENU_S_RES", NvSizeForMode(dlss), NvSizeForMode(dlss)));
                wanted.Add(("DARNER_MENU_S_OUT", NvSelectedTag(NvSOutBox), ""));
            }
            else
            {
                wanted.Add(("DARNER_MENU_RES", NvSelectedTag(NvXResBox), "1440"));
                wanted.Add(("DARNER_ASPECT", NvSelectedTag(NvAspectBox), ""));
            }

            wanted.AddRange(NvOtherWanted());

            var path = NvWriteSettings(wanted);
            _nvDirty = false;
            NvSettingsStatus.Text = "Saved. Applies at the next start of darner.exe.";
            NvidiaLog("Settings saved to " + path);
        }
        catch (Exception ex)
        {
            NvSettingsStatus.Text = "Could not save: " + ex.Message;
        }
    }

    private static string NvWriteSettings(IEnumerable<(string Key, string Value, string Default)> wanted)
    {
        var path = NvSettingsPath();
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var lines = File.Exists(path) ? File.ReadAllLines(path).ToList() : new List<string>();

        foreach (var (key, value, def) in wanted)
        {
            var found = false;
            for (var i = 0; i < lines.Count; i++)
            {
                var eq = lines[i].IndexOf('=');
                if (eq <= 0 || lines[i][..eq].Trim() != key) continue;
                lines[i] = key + "=" + value;
                found = true;
            }
            if (!found && value != def) lines.Add(key + "=" + value);
        }
        if (lines.Count == 0 || !lines.Any(l => l.Trim().Length > 0))
            lines.Insert(0, "# Saved by the F1 menu; applied over the play settings at every start (an empty value: unset).");

        File.WriteAllText(path, string.Join("\r\n", lines) + "\r\n", new System.Text.UTF8Encoding(false));
        return path;
    }

    // Release Notes: see MainWindow.ReleaseNotes.cs

    private async void Nav_Checked(object sender, RoutedEventArgs e)
    {
        UpdateTitleSection(sender as RadioButton);
        Dispatcher.BeginInvoke(PlacePageConsoles);   // Darner's console: back on its page, or on Launch
        if (LaunchView == null || ReleaseNotesView == null || PortStatusView == null || SettingsView == null || NvidiaView == null || CnfView == null || HomeView == null || SaveView == null || ModsView == null) return;
        FlushLaunchOptionsSave();   // an edit made just before leaving Settings is saved
        HomeView.Visibility = HomeNavButton.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        if (HomeNavButton.IsChecked == true) UpdateOneClickState();
        ReleaseNotesView.Visibility = ReleaseNotesNavButton.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        if (ReleaseNotesNavButton.IsChecked == true) { LoadReleaseNotes(); _ = FetchAvailableReleaseAsync(); }
        SaveView.Visibility = SaveNavButton.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        if (SaveNavButton.IsChecked == true) { RefreshSavePage(); RefreshVictorySavePage(); RefreshVodkaSavePage(); _ = RefreshAutoSaveListAsync(); }
        if (ModsNavButton.IsChecked != true && PortwatchHost?.Content is Controls.PortwatchBrowser browser) browser.Close();
        ModsView.Visibility = ModsNavButton.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        if (SaveNavButton.IsChecked == true && SaveBackupsTab.IsChecked == true) _ = RefreshSaveBackupPageAsync();
        RuntimeView.Visibility = RuntimeNavButton.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        if (RuntimeNavButton.IsChecked == true) _ = RefreshRuntimePageAsync();
        if (ModsNavButton.IsChecked == true) { RefreshModsPage(); RefreshVictoryModsPage(); }
        if (SaveNavButton.IsChecked == true || ModsNavButton.IsChecked == true) RefreshCnfPaths();
        LaunchView.Visibility = LaunchNavButton.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        if (LaunchNavButton.IsChecked == true) SyncPageRunnerStates();   // FoxHound and ReVIctory have no page of their own to refresh them
        NvidiaView.Visibility = NvidiaNavButton.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        if (NvidiaNavButton.IsChecked == true) { UpdateNvidiaState(); LoadNvidiaSettings(); }
        CnfView.Visibility = CnfNavButton.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        if (CnfNavButton.IsChecked != true) SetVodkaOnCnf(false);   // leaving the page puts the Launch panel back
        if (CnfNavButton.IsChecked == true && !EnsureCnfShown()) { UpdateCnfState(); LoadCnfSettings(); }
        PortStatusView.Visibility = PortStatusNavButton.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        SettingsView.Visibility = SettingsNavButton.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        if (Localizer.Translating) Localizer.ApplyAll();

        if (PortStatusNavButton.IsChecked == true && !_portLoadedOnce)
        {
            _portLoadedOnce = true;
            await LoadPortStatusAsync();
        }

        if (SettingsNavButton.IsChecked == true)
        {
            UpdateMissingPathsBanner();
            UpdateGameSetupIndicators();
            LoadLaunchOptionsEditor();
            await RefreshStorageAsync();
        }
    }

    // Settings > Launch Options: the runner shown in the editor and its variable rows. Changes save automatically.
    private readonly LaunchOptionsStore _launchStore;
    private RunnerProfile? _launchOptionsRunner;   // the runner whose rows the editor shows
    private RunnerProfile? _launchOptionsTarget;   // set by a card's gear: show this one next
    private readonly System.Collections.ObjectModel.ObservableCollection<EnvVarRow> _envRows = new();
    private bool _loadingLaunchOptions;
    private DispatcherTimer? _launchOptionsSaveTimer;

    /// <summary>
    /// Fills the runner dropdown with the installed runners and shows one runner's settings: the one already
    /// shown if it is still installed, else the runner selected on the Launch page, else the first installed one.
    /// </summary>
    private void LoadLaunchOptionsEditor()
    {
        FlushLaunchOptionsSave();
        LaunchEnvRows.ItemsSource = _envRows;

        var installed = _launchProfiles.Where(p => !p.IsPageRunner && RunnerInstalled(p)).ToList();   // page runners have their own settings, not launch options
        if (!_vodkaOnCnf && _profiles.FirstOrDefault(IsVodkaOnly) is { } vodka && RunnerInstalled(vodka))
            installed.Add(vodka);
        // Vodka-RDNA is listed here too, whether or not it is on Launch.
        foreach (var family in new[] { "vodka-rdna", "victory-bogdy" })
            if (_profiles.FirstOrDefault(p => p.Id == family) is { } member && RunnerInstalled(member) && installed.All(p => p.Id != family))
                installed.Add(member);
        var requested = _launchOptionsTarget;
        _launchOptionsTarget = null;
        // Quick Play sets a runner up before it is installed: it is listed anyway. So is a runner whose gear was
        // clicked while it is not in the Launch list (Vodka, shown on Larp Based).
        if (requested is { IsPageRunner: false } && installed.All(p => p.Id != requested.Id))
            installed.Add(requested);
        var target = installed.FirstOrDefault(p => p.Id == requested?.Id)
                     ?? installed.FirstOrDefault(p => p.Id == _launchOptionsRunner?.Id)
                     ?? installed.FirstOrDefault(p => p.Id == Selected?.Id)
                     ?? installed.FirstOrDefault();

        _loadingLaunchOptions = true;
        LaunchOptionsRunnerBox.ItemsSource = installed;
        LaunchOptionsRunnerBox.SelectedItem = target;
        _loadingLaunchOptions = false;

        var enabled = target != null;
        LaunchOptionsRunnerBox.IsEnabled = LaunchOptionsArgsBox.IsEnabled = enabled;
        AddEnvRowButton.IsEnabled = PasteEnvListButton.IsEnabled = RemoveAllEnvRowsButton.IsEnabled = enabled;

        if (target == null)
        {
            _launchOptionsRunner = null;
            _loadingLaunchOptions = true;
            ClearEnvRows();
            LaunchOptionsArgsBox.Text = "";
            _loadingLaunchOptions = false;
            UpdateEnvRowsEmptyText();
            SetLaunchOptionsStatus("No runners are installed yet. Install one on the Launch page first.", "Text.StatusIdle");
            return;
        }

        ShowLaunchOptions(target);
    }

    /// <summary>Loads one runner's saved launch options into the editor.</summary>
    private void ShowLaunchOptions(RunnerProfile profile)
    {
        _launchOptionsRunner = profile;
        var options = _launchStore.Get(profile.Id);

        _loadingLaunchOptions = true;
        ClearEnvRows();
        if (options != null)
            foreach (var (name, value) in options.Env) AddEnvRow(name, value);
        LaunchOptionsArgsBox.Text = options?.ExtraArgs ?? "";
        _loadingLaunchOptions = false;

        UpdateEnvRowsEmptyText();
        if (_launchStore.LoadProblem is { } problem)
            SetLaunchOptionsStatus(problem, "Status.WarningVivid");
        else
            SetLaunchOptionsStatus(DescribeLaunchOptions(options), "Text.StatusIdle");
    }

    /// <summary>The gear on a runner card: opens Settings with that runner's launch options (or Custom Runner settings).</summary>
    private void OpenRunnerSettings_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: RunnerProfile profile }) return;
        e.Handled = true;
        OpenRunnerSettings(profile);
    }

    /// <summary>The gear on the Launch banner: the same as the gear on the selected runner's card.</summary>
    private void RunnerGear_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is { } profile) OpenRunnerSettings(profile);
    }

    private void OpenRunnerSettings(RunnerProfile profile)
    {
        if (IsCustomId(profile.Id))
        {
            ShowRunnerSettingsPopup(profile, finishSetup: false);   // name, GitHub URL and Remove
            return;
        }
        if (profile.IsPageRunner)
        {
            OpenPageRunnerSettings(profile);   // Darner's page, FoxHound's settings pop-up, ReVIctory's options
            return;
        }

        if (!RunnerInstalled(profile))
        {
            Log($"{profile.Name} is not installed yet. Install it to give it launch options.");
            return;
        }

        FlushLaunchOptionsSave();
        _launchOptionsTarget = profile;   // the editor switches to it when it next loads

        if (SettingsNavButton.IsChecked == true) LoadLaunchOptionsEditor();
        else SettingsNavButton.IsChecked = true;   // Nav_Checked loads the editor
        ShowSettingsCategory(RunnerSettingsExpander);
        RunnerSettingsExpander.IsExpanded = true;
        Dispatcher.BeginInvoke(DispatcherPriority.Loaded, () => LaunchOptionsCard.BringIntoView());
    }

    private void LaunchOptionsRunner_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_loadingLaunchOptions || LaunchOptionsRunnerBox.SelectedItem is not RunnerProfile profile) return;
        if (profile.Id == _launchOptionsRunner?.Id) return;
        FlushLaunchOptionsSave();   // the previous runner's last edit is saved before switching
        ShowLaunchOptions(profile);
    }

    private EnvVarRow AddEnvRow(string name = "", string value = "")
    {
        var row = new EnvVarRow { Name = name, Value = value };
        row.PropertyChanged += EnvRow_PropertyChanged;
        _envRows.Add(row);
        UpdateEnvRowsEmptyText();
        return row;
    }

    private void ClearEnvRows()
    {
        foreach (var row in _envRows) row.PropertyChanged -= EnvRow_PropertyChanged;
        _envRows.Clear();
    }

    private void UpdateEnvRowsEmptyText()
    {
        var empty = _envRows.Count == 0;
        LaunchEnvEmptyText.Visibility = empty ? Visibility.Visible : Visibility.Collapsed;
        LaunchEnvHeader.Visibility = empty ? Visibility.Collapsed : Visibility.Visible;
    }

    private void EnvRow_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(EnvVarRow.Name) or nameof(EnvVarRow.Value)) ScheduleLaunchOptionsSave();
    }

    private void LaunchOptionsArgs_TextChanged(object sender, TextChangedEventArgs e) =>
        ScheduleLaunchOptionsSave();

    private void AddEnvRow_Click(object sender, RoutedEventArgs e) => AddEnvRow();

    private void RemoveEnvRow_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: EnvVarRow row }) return;
        row.PropertyChanged -= EnvRow_PropertyChanged;
        _envRows.Remove(row);
        UpdateEnvRowsEmptyText();
        ScheduleLaunchOptionsSave();
    }

    private void RemoveAllEnvRows_Click(object sender, RoutedEventArgs e)
    {
        if (_launchOptionsRunner is not { } profile || _envRows.Count == 0) return;
        var answer = LocBox.Show(this, $"Remove all {_envRows.Count} environment variable(s) for {profile.Name}?",
            "Remove all variables", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (answer != MessageBoxResult.Yes) return;
        ClearEnvRows();
        UpdateEnvRowsEmptyText();
        ScheduleLaunchOptionsSave();
    }

    /// <summary>Adds NAME=value lines from the clipboard; a name that already has a row gets the new value.</summary>
    private void PasteEnvList_Click(object sender, RoutedEventArgs e)
    {
        string text;
        try { text = Clipboard.GetText(); }
        catch { text = ""; }

        var env = LaunchOptionsService.ParseEnv(text, out var errors);
        if (env.Count == 0)
        {
            SetLaunchOptionsStatus("Nothing to paste: copy lines like NAME=value first.", "Status.DangerMuted");
            return;
        }

        // Drop empty rows left from "Add variable" so the pasted list is not split by blanks.
        foreach (var blank in _envRows.Where(r => r.Name.Trim() == "" && r.Value.Trim() == "").ToList())
        {
            blank.PropertyChanged -= EnvRow_PropertyChanged;
            _envRows.Remove(blank);
        }

        foreach (var (name, value) in env)
        {
            var existing = _envRows.FirstOrDefault(r => string.Equals(r.Name.Trim(), name, StringComparison.OrdinalIgnoreCase));
            if (existing != null) existing.Value = value;
            else AddEnvRow(name, value);
        }

        UpdateEnvRowsEmptyText();
        FlushLaunchOptionsSave(force: true);
        if (errors.Count > 0)
            SetLaunchOptionsStatus(LaunchOptionsStatusText.Text + $" Skipped {errors.Count} line(s). {errors[0]}", "Status.WarningVivid");
    }

    /// <summary>Copies the variables as NAME=value lines (what Paste list reads), plus the extra arguments as a comment.</summary>
    private void CopyEnvList_Click(object sender, RoutedEventArgs e)
    {
        var rows = _envRows.Where(r => r.Name.Trim() != "").ToList();
        var args = (LaunchOptionsArgsBox.Text ?? "").Trim();
        if (rows.Count == 0 && args == "")
        {
            SetLaunchOptionsStatus("Nothing to copy yet.", "Text.StatusIdle");
            return;
        }

        var sb = new System.Text.StringBuilder();
        if (_launchOptionsRunner != null) sb.Append("# ").Append(_launchOptionsRunner.Name).AppendLine(" launch options");
        if (args != "") sb.Append("# Extra arguments: ").AppendLine(args);
        foreach (var row in rows) sb.Append(row.Name.Trim()).Append('=').AppendLine(row.Value);

        try
        {
            Clipboard.SetText(sb.ToString());
            SetLaunchOptionsStatus($"Copied {rows.Count} variable(s) to the clipboard.", "Status.SuccessVivid");
        }
        catch (Exception ex)
        {
            SetLaunchOptionsStatus("Could not copy: " + ex.Message, "Status.DangerMuted");
        }
    }

    /// <summary>Saves shortly after the last change, so typing does not write the file on every key.</summary>
    private void ScheduleLaunchOptionsSave()
    {
        if (_loadingLaunchOptions || _launchOptionsRunner == null) return;
        if (_launchOptionsSaveTimer == null)
        {
            _launchOptionsSaveTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(400) };
            _launchOptionsSaveTimer.Tick += (_, _) => FlushLaunchOptionsSave(force: true);
        }
        _launchOptionsSaveTimer.Stop();
        _launchOptionsSaveTimer.Start();
    }

    /// <summary>Saves now if a save is waiting (or always, with <paramref name="force"/>).</summary>
    private void FlushLaunchOptionsSave(bool force = false)
    {
        var pending = _launchOptionsSaveTimer?.IsEnabled == true;
        _launchOptionsSaveTimer?.Stop();
        if (pending || force) SaveLaunchOptions();
    }

    /// <summary>
    /// Saves the rows that are valid. A row with a missing, invalid or repeated name is marked and left out,
    /// and the status line says why. A fully empty row is ignored.
    /// </summary>
    private void SaveLaunchOptions()
    {
        if (_launchOptionsRunner is not { } profile) return;

        var env = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var problems = 0;
        string? firstProblem = null;
        for (var i = 0; i < _envRows.Count; i++)
        {
            var row = _envRows[i];
            var name = row.Name.Trim();
            var value = row.Value;   // used exactly as typed: spaces can matter in a value

            if (name == "" && value.Trim() == "") { row.Error = null; continue; }
            if (name == "") row.Error = "Add a name.";
            else if (!LaunchOptionsService.IsValidName(name)) row.Error = "A name cannot contain =.";
            else if (env.ContainsKey(name)) row.Error = "This name is already in a row above.";
            else if (LaunchOptionsService.CheckValue(value) is { } valueProblem) row.Error = valueProblem;
            else { env[name] = value; row.Error = null; continue; }

            problems++;
            firstProblem ??= $"Row {i + 1}: {row.Error}";
        }

        var options = new RunnerLaunchOptions { Env = env, ExtraArgs = (LaunchOptionsArgsBox.Text ?? "").Trim() };
        _launchStore.Set(profile.Id, options);
        if (_launchStore.Save() is { } saveError)
        {
            SetLaunchOptionsStatus("Not saved: " + saveError, "Status.DangerMuted");
            return;
        }

        var saved = "Saved. " + DescribeLaunchOptions(options);
        if (_launchStore.TakeNotice() is { } notice)
            SetLaunchOptionsStatus($"{saved} {notice}", "Status.WarningVivid");
        else if (problems > 0)
            SetLaunchOptionsStatus($"{saved} {problems} row(s) skipped. {firstProblem}", "Status.WarningVivid");
        else
            SetLaunchOptionsStatus(saved, "Status.SuccessVivid");
    }

    private static string DescribeLaunchOptions(RunnerLaunchOptions? options)
    {
        if (options is not { IsEmpty: false }) return "No launch options. It starts normally.";
        var text = $"{options.Env.Count} variable(s)";
        if (!string.IsNullOrWhiteSpace(options.ExtraArgs)) text += $", arguments: {options.ExtraArgs.Trim()}";
        return text + ".";
    }

    private void SetLaunchOptionsStatus(string text, string brushKey)
    {
        LaunchOptionsStatusText.Text = text;
        LaunchOptionsStatusText.SetResourceReference(TextBlock.ForegroundProperty, brushKey);
    }

    private sealed record RunnerStorageItem(RunnerProfile? Profile, string Name, string SizeText, bool CanDelete, string Location = "");

    private async void RefreshStorage_Click(object sender, RoutedEventArgs e) => await RefreshStorageAsync();

    private async Task RefreshStorageAsync()
    {
        var cacheDir = RunnerService.PipelineCacheDir;
        PipelineCachePathText.Text = cacheDir;
        PipelineCacheLoadingText.Visibility = Visibility.Visible;
        DarnerCacheLoadingText.Visibility = Visibility.Visible;
        CnfOriginalCacheLoadingText.Visibility = Visibility.Visible;
        CnfCacheLoadingText.Visibility = Visibility.Visible;
        CnfAmdCacheLoadingText.Visibility = Visibility.Visible;
        RunnerStorageLoadingText.Visibility = Visibility.Visible;

        var (cacheBytes, items) = await Task.Run(() =>
        {
            var cBytes = RunnerService.GetDirectorySize(cacheDir);
            // Built-in runners first, then the three CNF runners, then Custom Runners that have a GitHub link (last).
            // A Custom Runner without a link is not shown here.
            var list = _profiles.Where(p => !p.IsCustom).Select(StorageItemFor).ToList();
            list.Add(CnfStorageItem(CnfDisplayName(CnfRunner.Original), CnfOriginalFolder));
            list.Add(CnfStorageItem(CnfDisplayName(CnfRunner.Community), CnfCommunityFolder));
            list.Add(CnfStorageItem(CnfDisplayName(CnfRunner.Amd), CnfAmdFolder));
            list.Add(CnfStorageItem(CnfDisplayName(CnfRunner.Gimzzy), CnfGimzzyFolder));
            list.AddRange(_profiles.Where(p => p.IsCustom && !string.IsNullOrWhiteSpace(p.GitUrl)).Select(StorageItemFor));
            return (cBytes, list);
        });

        PipelineCacheSizeText.Text = Directory.Exists(cacheDir) ? RunnerService.FormatBytes(cacheBytes) : "0 B";
        DeletePipelineCacheButton.IsEnabled = Directory.Exists(cacheDir);
        PipelineCacheLoadingText.Visibility = Visibility.Collapsed;

        var vodkaCache = VodkaCacheDir();
        var vodkaCacheBytes = await Task.Run(() => RunnerService.GetDirectorySize(vodkaCache));
        VodkaCachePathText.Text = vodkaCache;
        VodkaCacheSizeText.Text = Directory.Exists(vodkaCache) ? RunnerService.FormatBytes(vodkaCacheBytes) : "0 B";
        DeleteVodkaCacheButton.IsEnabled = Directory.Exists(vodkaCache);
        RunnerStorageList.ItemsSource = items.Select(item => item with
        {
            CanDelete = item.CanDelete && (item.Profile is { } profile
                ? HasRemovableBuild(profile) : !IsPlayerRunnerPath(item.Location))
        }).ToList();
        RunnerStorageLoadingText.Visibility = Visibility.Collapsed;

        var darnerCache = DarnerCacheDir;
        var darnerBytes = await Task.Run(() => RunnerService.GetDirectorySize(darnerCache));
        DarnerCachePathText.Text = darnerCache;
        DarnerCacheSizeText.Text = Directory.Exists(darnerCache) ? RunnerService.FormatBytes(darnerBytes) : "0 B";
        DeleteDarnerCacheButton.IsEnabled = Directory.Exists(darnerCache);
        DarnerCacheLoadingText.Visibility = Visibility.Collapsed;

        await RefreshCacheRowAsync(CnfOriginalFolder, CnfOriginalCachePathText, CnfOriginalCacheSizeText, DeleteCnfOriginalCacheButton, CnfOriginalCacheLoadingText);
        await RefreshCacheRowAsync(CnfCommunityFolder, CnfCachePathText, CnfCacheSizeText, DeleteCnfCacheButton, CnfCacheLoadingText);
        await RefreshCacheRowAsync(CnfAmdFolder, CnfAmdCachePathText, CnfAmdCacheSizeText, DeleteCnfAmdCacheButton, CnfAmdCacheLoadingText);
    }

    private static RunnerStorageItem StorageItemFor(RunnerProfile p)
    {
        // The source folder, and for a Custom Runner the release installed from GitHub too. The row's location is the
        // source folder, or the release folder when only that one is there.
        var dir = RunnerService.SourceDir(p);
        var release = RunnerService.ReleaseDir(p);
        var dirs = new[] { dir, release }.Where(Directory.Exists).ToList();
        var exists = dirs.Count > 0;
        return new RunnerStorageItem(p, p.Name, exists ? RunnerService.FormatBytes(dirs.Sum(RunnerService.GetDirectorySize)) : "Not installed", exists,
            Directory.Exists(dir) || !Directory.Exists(release) ? dir : release);
    }

    /// <summary>One CNF runner's row in Installed Runners: its own folder, deletable when it exists.</summary>
    private static RunnerStorageItem CnfStorageItem(string name, string folder)
    {
        // A retained data or mods directory by itself is not an installed runner.
        var exists = CnfFilesPresentIn(folder);
        return new RunnerStorageItem(null, name,
            exists ? RunnerService.FormatBytes(RunnerService.GetDirectorySize(folder)) : "Not installed",
            exists, folder);
    }

    /// <summary>Shows one shared cache row: the cache folder inside a CNF runner's folder.</summary>
    private static async Task RefreshCacheRowAsync(string folder, Controls.PathChip pathText, TextBlock sizeText, Button deleteButton, TextBlock loadingText)
    {
        var cache = Path.Combine(folder, "cache");
        var bytes = await Task.Run(() => RunnerService.GetDirectorySize(cache));
        pathText.Text = cache;
        sizeText.Text = Directory.Exists(cache) ? RunnerService.FormatBytes(bytes) : "0 B";
        deleteButton.IsEnabled = Directory.Exists(cache);
        loadingText.Visibility = Visibility.Collapsed;
    }

    private async void DeleteCnfCache_Click(object sender, RoutedEventArgs e) => await DeleteCnfCacheAsync(CnfCommunityFolder, CnfDisplayName(CnfRunner.Community));
    private async void DeleteCnfOriginalCache_Click(object sender, RoutedEventArgs e) => await DeleteCnfCacheAsync(CnfOriginalFolder, CnfDisplayName(CnfRunner.Original));
    private async void DeleteCnfAmdCache_Click(object sender, RoutedEventArgs e) => await DeleteCnfCacheAsync(CnfAmdFolder, CnfDisplayName(CnfRunner.Amd));

    private Task DeleteCnfCacheAsync(string folder, string name) => DeleteCacheAsync(Path.Combine(folder, "cache"), name);

    /// <summary>%LOCALAPPDATA%\darner\cache: the shared cache folder inside the Darner folder.</summary>
    private static string DarnerCacheDir =>
        Path.Combine(Paths.GameLocalAppData, "darner", "cache");

    private async void DeleteDarnerCache_Click(object sender, RoutedEventArgs e) => await DeleteCacheAsync(DarnerCacheDir, "Darner");

    private async void DeleteVodkaCache_Click(object sender, RoutedEventArgs e) => await DeleteCacheAsync(VodkaCacheDir(), "Vodka");

    private async void DeletePipelineCache_Click(object sender, RoutedEventArgs e) =>
        await DeleteCacheAsync(RunnerService.PipelineCacheDir, "pipeline / shader");

    private async void DeleteRunner_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: RunnerStorageItem item }) return;
        if (item.Profile is null)
        {
            await DeleteCnfFolderAsync(item);
            return;
        }
        await DeleteManagedBuildAsync(item.Profile, item.Location);
    }

    private async Task DeleteManagedBuildAsync(RunnerProfile profile, string? displayedPath = null)
    {
        if (RunnerService.LinkedExe(profile) != null) return;
        try
        {
            var dir = RunnerService.SourceDir(profile);
            var release = RunnerService.ReleaseDir(profile);
            if (string.IsNullOrWhiteSpace(profile.Id) || profile.Id is "." or ".."
                || profile.Id.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) return;
            if (displayedPath != null && !dir.Equals(displayedPath, StringComparison.OrdinalIgnoreCase)
                && !release.Equals(displayedPath, StringComparison.OrdinalIgnoreCase))
            { await RefreshStorageAsync(); return; }
            bool StillOwned(string path, Func<RunnerProfile, string> getPath) =>
                RunnerService.LinkedExe(profile) == null && path.Equals(getPath(profile), StringComparison.OrdinalIgnoreCase)
                && !IsPlayerRunnerPath(path);
            var removed = false;
            // Vodka and Vodka-RDNA: the whole source folder goes. Their saves and data are not inside it.
            var complete = RunnerService.IsChannelRunner(profile);
            if (Directory.Exists(dir) && StillOwned(dir, RunnerService.SourceDir))
                removed |= await RemoveStorageFolderAsync(dir,
                    complete ? $"Delete {profile.Name}'s whole source folder: the source, the builds and anything left in it?"
                        : $"Delete {profile.Name}'s source and builds? Clearing the checkbox also removes saves, backups and mods.",
                    offerKeep: !complete, stillOwned: () => StillOwned(dir, RunnerService.SourceDir));
            // A Custom Runner's release from GitHub (releases\<id>) is its own folder.
            if (Directory.Exists(release) && StillOwned(release, RunnerService.ReleaseDir))
                removed |= await RemoveStorageFolderAsync(release,
                    $"Delete {profile.Name}'s installed release? Clearing the checkbox also removes saves, backups and mods.",
                    offerKeep: true, stillOwned: () => StillOwned(release, RunnerService.ReleaseDir));
            if (!removed) return;
            _config.InstalledVersions.Remove(profile.Id);
            _configService.Save(_config);

            // Show it as not installed right away: card colour, its launch-options gear, and the Launch Options list.
            SyncCardInstallState(profile, installed: false);
            LoadLaunchOptionsEditor();

            await RefreshStorageAsync();
            await RefreshVersionAsync();
            await CheckAllRunnersHealthAsync();   // also refreshes anything else that counts installed runners
        }
        catch (Exception ex)
        {
            LocBox.Show($"Failed to delete {profile.Name}: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>Removes a CNF install, keeping data and mods unless the user opts out.</summary>
    private async Task DeleteCnfFolderAsync(RunnerStorageItem item)
    {
        var folder = item.Location;
        if (_cnfConfiguring || string.IsNullOrEmpty(folder) || !Directory.Exists(folder) || IsPlayerRunnerPath(folder)) return;
        var matches = Enum.GetValues<CnfRunner>()
            .Where(runner => AtOrUnder(CnfFolderFor(runner), folder) || AtOrUnder(folder, CnfFolderFor(runner)))
            .ToArray();
        if (matches.Length > 1)
        {
            LocBox.Show("Several runners use this folder. Check the folder shown under each runner's Play button before deleting it.",
                "Delete", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (matches.Length != 1) { await RefreshStorageAsync(); return; }
        var runner = matches[0];
        bool StillOwned() => !_cnfConfiguring && folder.Equals(CnfFolderFor(runner), StringComparison.OrdinalIgnoreCase)
            && item.Name == CnfDisplayName(runner) && CnfFilesPresentIn(folder) && !IsPlayerRunnerPath(folder);
        try
        {
            if (!StillOwned() || !await RemoveStorageFolderAsync(folder,
                    $"Delete {item.Name}? Clearing the checkbox also deletes saves, settings and mods in this folder.",
                    offerKeep: true, stillOwned: StillOwned)) return;
            ForgetCnfInstall(folder);
            _configService.Save(_config);
            await RefreshStorageAsync();
            RefreshCnfPaths();
            UpdateCnfState();
        }
        catch (Exception ex)
        {
            LocBox.Show($"Failed to delete {item.Name}: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void NvidiaUninstall_Click(object sender, RoutedEventArgs e) => NvidiaDeleteExe_Click(sender, e);

    private async void Uninstall_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } profile || RunnerService.LinkedExe(profile) != null
            || Progress.IsIndeterminate || !StorageIdle()) return;
        if (!profile.IsPageRunner)
        {
            if (_runners.IsInstalled(profile)) await DeleteManagedBuildAsync(profile);
            return;
        }
        if (PageRunnerBusy(profile) || PageRunnerRunning(profile)) return;
        if (IsNvidiaProfile(profile)) { NvidiaDeleteExe_Click(sender, e); return; }
        if (IsReVIctory(profile)) { ReVIctoryDeleteExe_Click(sender, e); return; }
        if (!IsFoxHound(profile) || !FoxHoundInstalled) return;
        var folder = FoxHoundRoot;
        bool StillOwned() => FoxHoundInstalled && folder == FoxHoundRoot && !IsPlayerRunnerPath(folder);
        try
        {
            if (!await RemoveStorageFolderAsync(folder, "Delete FoxHound's installed files?",
                    offerKeep: true, stillOwned: StillOwned)) return;
            _config.FoxHoundTag = "";
            _configService.Save(_config);
            UpdateFoxHoundState();
            await RefreshStorageAsync();
        }
        catch (Exception ex)
        {
            LocBox.Show("Failed to delete FoxHound: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void GithubPageButton_Click(object sender, RoutedEventArgs e) =>
        AmericasLauncher.Services.ExternalLink.Open("https://github.com/isaac-btw/AmericasLauncher");

    private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
    {
        AmericasLauncher.Services.ExternalLink.Open(e.Uri.AbsoluteUri);
        e.Handled = true;
    }

    private async void PortRefresh_Click(object sender, RoutedEventArgs e) => await LoadPortStatusAsync();

    private async Task LoadPortStatusAsync()
    {
        PortRefreshButton.IsEnabled = false;
        PortUpdatedText.Text = "Loading...";
        try
        {
            var report = await _portStatus.FetchAsync();
            var leader = report.Leader;
            PortUpdatedText.Text = string.IsNullOrWhiteSpace(report.UpdatedAt) ? "Updated" : $"Updated: {report.UpdatedAt}";
            PortLeaderNameText.Text = leader?.Name ?? "-";
            PortOverallScoreText.Text = leader == null ? "--%" : leader.ScoreText;
            PortOverallProgressBar.Value = leader?.Score ?? 0;
            PortTop3Text.Text = $"Top 3 avg: {report.Top3Average:0.0}% · Reached: {leader?.Reached ?? "-"}";
            PortRaceList.ItemsSource = report.Race;
        }
        catch (Exception ex)
        {
            PortUpdatedText.Text = "Failed to load: " + ex.Message;
        }
        finally
        {
            PortRefreshButton.IsEnabled = true;
        }
    }

    private void PortReport_Click(object sender, RoutedEventArgs e) => OpenSite(PortStatusService.SiteUrl);

    private void PortRepo_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string url } && url.Length > 0) OpenSite(url);
    }

    private static void OpenSite(string url)
    {
        try { AmericasLauncher.Services.ExternalLink.Open(url); }
        catch (Exception ex) { LocBox.Show("Could not open browser: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error); }
    }

    // A manual check supersedes a slow startup request and any retry it has scheduled.
    private int _launcherCheckGeneration;

    private void RememberLauncherCheck(LauncherUpdateResult? result)
    {
        if (!_config.LimitStartupChecks) return;
        var check = result is { HasRelease: true } && Version.TryParse(result.LatestVersion?.TrimStart('v', 'V'), out _)
            ? new LauncherCheck(DateTimeOffset.UtcNow, LauncherUpdateService.CurrentVersionString, result.IsUpdateAvailable, result.LatestVersion)
            : null;
        if (_config.LastLauncherCheck == check) return;
        _config.LastLauncherCheck = check;
        _configService.Save(_config);
    }

    private async void CheckLauncherUpdate_Click(object sender, RoutedEventArgs e)
    {
        _launcherCheckGeneration++;
        CheckLauncherUpdateButton.IsEnabled = false;
        OpenReleaseButton.Visibility = Visibility.Collapsed;
        LauncherUpdateStatusText.Text = "Checking for updates...";
        LauncherUpdateStatusText.SetResourceReference(TextBlock.ForegroundProperty, "Text.StatusNeutral");

        try
        {
            var res = await _launcherUpdates.CheckForUpdateAsync();
            RememberLauncherCheck(res);
            SetUpdateIndicator(res.IsUpdateAvailable);
            ShowOutdatedWarning(res.LatestVersion);
            LauncherUpdateStatusText.Text = res.Message;
            LauncherUpdateStatusText.SetResourceReference(TextBlock.ForegroundProperty, res.IsUpdateAvailable
                ? "Status.WarningVivid"
                : res.HasRelease ? "Status.SuccessVivid" : "Text.StatusNeutral");

            _latestReleaseUrl = res.ReleaseUrl;
            _latestUpdate = res.IsUpdateAvailable ? res : null;
            ShowAvailableRelease();
            OpenReleaseButton.Content = CanInstall(res) ? "Update Now" : "Open Release";
            OpenReleaseButton.Visibility = res.IsUpdateAvailable &&
                (!string.IsNullOrWhiteSpace(res.DownloadUrl) || !string.IsNullOrWhiteSpace(res.ReleaseUrl))
                ? Visibility.Visible
                : Visibility.Collapsed;
        }
        catch (Exception ex)
        {
            RememberLauncherCheck(null);
            LauncherUpdateStatusText.Text = "Could not check for updates: " + ex.Message;
            LauncherUpdateStatusText.SetResourceReference(TextBlock.ForegroundProperty, "Status.Danger");
        }
        finally
        {
            CheckLauncherUpdateButton.IsEnabled = !_launcherUpdating;
        }
    }

    private async void OpenRelease_Click(object sender, RoutedEventArgs e)
    {
        if (_latestUpdate is { } update && CanInstall(update))
        {
            if (_launcherUpdating) return;   // Auto Update is already installing this one, or waiting to
            _launcherUpdating = true;
            CheckLauncherUpdateButton.IsEnabled = false;
            OpenReleaseButton.IsEnabled = false;
            try
            {
                await _launcherUpdates.DownloadAndApplyUpdateAsync(
                    update,
                    msg => Dispatcher.Invoke(() => LauncherUpdateStatusText.Text = msg),
                    beforeInstall: () => WaitUntilLauncherIdleAsync(() => LauncherUpdateStatusText.Text = UpdateWaitingText));
                Application.Current.Shutdown();
            }
            catch (Exception ex)
            {
                LauncherUpdateService.LogProblem($"manual update to {update.LatestVersion} failed: " + ex);
                LauncherUpdateStatusText.Text = "Update failed: " + ex.Message;
                LauncherUpdateStatusText.SetResourceReference(TextBlock.ForegroundProperty, "Status.Danger");
                CheckLauncherUpdateButton.IsEnabled = true;
                OpenReleaseButton.IsEnabled = true;
                EndLauncherUpdate();
            }
            return;
        }

        if (!string.IsNullOrWhiteSpace(_latestReleaseUrl))
            AmericasLauncher.Services.ExternalLink.Open(_latestReleaseUrl);
    }

    /// <summary>"Update Now" installs in place; a release without its zip yet, or a development build, opens the page.</summary>
    private static bool CanInstall(LauncherUpdateResult res) =>
        res.IsUpdateAvailable && !string.IsNullOrWhiteSpace(res.DownloadUrl) && LauncherUpdateService.CanSelfUpdate;

    /// <summary>
    /// An update is being downloaded, is waiting or is being installed. Only one runs at a time: two would unpack into
    /// the same temporary folder and swap the same files.
    /// </summary>
    private bool _launcherUpdating;
    private bool _updateLockedWindow;

    // Multiple Runtime downloads can be in progress at the same time.
    private int _runtimeDownloads;

    /// <summary>An update failed: the window is usable again and another update can start.</summary>
    private void EndLauncherUpdate()
    {
        _launcherUpdating = false;
        CheckLauncherUpdateButton.IsEnabled = true;
        OpenReleaseButton.IsEnabled = true;
        if (!_updateLockedWindow) return;
        _updateLockedWindow = false;
        IsEnabled = true;
    }

    private const string UpdateWaitingText = "The update is ready. It installs when the running install or game has finished.";

    /// <summary>
    /// True while the launcher runs something that closing it would cut off: a download, an install or a build of any
    /// runner, a configure, or a game it started.
    /// </summary>
    private bool LauncherBusyExcludingSaveOps =>
        _runnerBusy || _launchCts != null || _detected.Count > 0
        || _nvidiaBusy || _nvidiaRunning
        || _cnfBusy || _cnfRunning
        || _reviBusy || _reviRunning
        || _mxBusy || _mxRunning || _menyooBusy || _vodkaMoving
        || _storageDeleting || _runtimeDownloads > 0
        || _foxBusy || _wsBusy;

    private bool LauncherBusyExcludingSaveBackup => LauncherBusyExcludingSaveOps || _autoSaveBusy;

    private bool LauncherBusy => LauncherBusyExcludingSaveBackup || _saveBackupBusy;

    /// <summary>
    /// Returns once nothing is running. An update restarts the launcher, so it waits here: closing the launcher in the
    /// middle of a build leaves git and cargo running with nobody reading them, and a game loses its log and input.
    /// </summary>
    private Task WaitUntilLauncherIdleAsync(Action onWaiting) => Dispatcher.InvokeAsync(async () =>
    {
        var told = false;
        while (LauncherBusy || PortwatchHost.Content != null || !IsEnabled || OwnedWindows.Cast<Window>().Any(w => w.IsVisible))
        {
            if (!told)
            {
                told = true;
                onWaiting();
            }
            await Task.Delay(TimeSpan.FromSeconds(1));
        }
        // Nothing is running, and nothing can be started any more: the files are swapped and the launcher restarts
        // within a moment, so a click on Install or Launch in that moment would be cut off.
        _updateLockedWindow = true;
        IsEnabled = false;
    });

    private async Task AutoCheckUpdateAsync()
    {
        if (_config.LimitStartupChecks && _config.LastLauncherCheck is { } check
            && check.CanReuse(DateTimeOffset.UtcNow, LauncherUpdateService.CurrentVersionString, _config.AutoUpdate))
        {
            SetUpdateIndicator(check.UpdateAvailable);
            ShowOutdatedWarning(check.LatestVersion);
            return;
        }
        var generation = ++_launcherCheckGeneration;
        // Auto Update ON: the new version is downloaded and installed right away, no click needed.
        // A failed check (no network yet, GitHub busy) is tried once more.
        for (var attempt = 1; attempt <= 2; attempt++)
        {
            if (generation != _launcherCheckGeneration) return;
            try
            {
                var res = await _launcherUpdates.CheckForUpdateAsync();
                if (generation != _launcherCheckGeneration) return;
                RememberLauncherCheck(res);
                SetUpdateIndicator(res.IsUpdateAvailable);
                ShowOutdatedWarning(res.LatestVersion);
                _latestReleaseUrl = res.ReleaseUrl;
                _latestUpdate = res.IsUpdateAvailable ? res : null;
                ShowAvailableRelease();
                // A development build (run from the source tree) never installs over its own build output.
                // Started from a shortcut with --play: the game starts now, the update waits for the next normal start.
                if (_config.AutoUpdate && res.IsUpdateAvailable && LauncherUpdateService.CanSelfUpdate && !StartedToPlay)
                {
                    if (string.IsNullOrWhiteSpace(res.DownloadUrl))
                    {
                        LauncherUpdateStatusText.Text = $"Update {res.LatestVersion} found, but its download is not ready yet.";
                        LauncherUpdateService.LogProblem($"auto update: {res.LatestVersion} has no zip asset yet");
                        return;
                    }
                    if (_launcherUpdating) return;   // Update Now was clicked first
                    _launcherUpdating = true;
                    CheckLauncherUpdateButton.IsEnabled = false;
                    OpenReleaseButton.IsEnabled = false;
                    AutoUpdateBannerText.Text = $"Updating to {res.LatestVersion}... the launcher restarts by itself.";
                    AutoUpdateBanner.Visibility = Visibility.Visible;
#if AVALONIA
                    if (_launcherUpdating) return;   // Update Now was clicked first
                    _launcherUpdating = true;
#endif
                    try
                    {
                        await _launcherUpdates.DownloadAndApplyUpdateAsync(res, msg => Dispatcher.Invoke(() =>
                        {
                            AutoUpdateBannerText.Text = $"Updating to {res.LatestVersion}: {msg}";
                            LauncherUpdateStatusText.Text = msg;
                        }), beforeInstall: () => WaitUntilLauncherIdleAsync(() =>
                        {
                            AutoUpdateBannerText.Text = $"Updating to {res.LatestVersion}: {UpdateWaitingText}";
                            LauncherUpdateStatusText.Text = UpdateWaitingText;
                        }));
                    }
                    catch
                    {
                        AutoUpdateBanner.Visibility = Visibility.Collapsed;
                        EndLauncherUpdate();
                        throw;
                    }
                    Application.Current.Shutdown();
                }
                return;
            }
            catch (Exception ex)
            {
                if (generation != _launcherCheckGeneration) return;
                RememberLauncherCheck(null);
                // Silent on startup, but written to %LocalAppData%\AmericasLauncher\update.log
                LauncherUpdateService.LogProblem($"startup update check failed (attempt {attempt}): " + ex.Message);
                if (attempt == 2) { LauncherUpdateStatusText.Text = "Auto Update failed: " + ex.Message; return; }
                await Task.Delay(TimeSpan.FromSeconds(3));
            }
        }
    }

    /// <summary>Game opens its download page in the browser; it never becomes a page, so it stays unchecked.</summary>
    private void DownloadGameNav_Click(object sender, RoutedEventArgs e)
    {
        DownloadGameNavButton.IsChecked = false;
        try { AmericasLauncher.Services.ExternalLink.Open("https://gtahub.st/a/ddls"); }
        catch (Exception ex) { LocBox.Show(ex.Message, "Game", MessageBoxButton.OK, MessageBoxImage.Error); }
    }

    private void Quit_Click(object sender, RoutedEventArgs e)
    {
        if (LocBox.Show("Quit Americas Launcher?", "Quit", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        Application.Current.Shutdown();
    }

    private void Coffee_Click(object sender, RoutedEventArgs e)
    {
        try { AmericasLauncher.Services.ExternalLink.Open("https://buymeacoffee.com/americaslauncher"); }
        catch (Exception ex) { LocBox.Show("Could not open browser: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error); }
    }

    private void Discord_Click(object sender, RoutedEventArgs e)
    {
        try { AmericasLauncher.Services.ExternalLink.Open("https://discord.gg/NSMRVUbHmJ"); }
        catch (Exception ex) { LocBox.Show("Could not open browser: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error); }
    }

    private void Discussions_Click(object sender, RoutedEventArgs e)
    {
        try { AmericasLauncher.Services.ExternalLink.Open("https://github.com/isaac-btw/AmericasLauncher/discussions"); }
        catch (Exception ex) { LocBox.Show("Could not open browser: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error); }
    }

    private bool _languageInit;
    private bool _themeInit;

    private void Theme_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (_themeInit || !IsLoaded || ThemeBox.SelectedItem is not ComboBoxItem { Tag: string theme }) return;
        var normalized = ThemeService.Normalize(theme);
        if (_config.Theme != normalized)
        {
            _config.Theme = normalized;
            _configService.Save(_config);
        }
        ThemeService.Apply(normalized);
    }

    private void OnThemeChanged()
    {
        RefreshReleaseNotesTheme();
        UpdateCnfCards();
        RefreshCnfLocationBar();
        UpdateRunnerLegendAndButtons(Selected);
        _ = RefreshSaveBackupPageIfShownAsync();
    }

#if AVALONIA
    private void UiScale_Changed(object sender, RangeBaseValueChangedEventArgs e)
#else
    private void UiScale_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
#endif
    {
        if (!IsLoaded || UiScaleSlider == null) return;
        var pct = Math.Round(e.NewValue / 5) * 5;
        _config.UiScale = pct;
        _configService.Save(_config);
        ApplyUiScale(pct);
    }

    /// <summary>Scales the whole window content (the layout is measured at the scaled size, so it fills the window).</summary>
    private void ApplyUiScale(double pct)
    {
        if (UiScaleText != null) UiScaleText.Text = $"{pct:0}%";
#if AVALONIA
        if (RootScale != null) RootScale.LayoutTransform = new ScaleTransform(pct / 100, pct / 100);
#else
        if (RootGrid != null) RootGrid.LayoutTransform = new ScaleTransform(pct / 100, pct / 100);
#endif
    }

    /// <summary>The default 1600x900 window is taller than a 4K TV at 300% (about 1280x720 points): fit it to the work area.</summary>
    private void ClampWindowToScreen()
    {
        var area = SystemParameters.WorkArea;
        if (Width > area.Width) Width = area.Width;
        if (Height > area.Height) Height = area.Height;
    }

    private void Language_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (_languageInit || !IsLoaded || LanguageBox.SelectedItem is not ComboBoxItem { Tag: string language }) return;
        _config.Language = language;
        _configService.Save(_config);
        Localizer.SetLanguage(language);
        // The page name after the title is a copy of the translated menu label: copy it again in the new language.
        UpdateTitleSection(_titleNav);
        UpdatePlayTimeViews();
        if (!CnfSaveOpenButton.IsEnabled)
        {
            CnfSavePathBox.Text = Localizer.T("Not found yet. Start CNF once so its data\\TITLE_ID\\saves folder is created, then press Refresh.");
            CnfSavePathBox.FlowDirection = Localizer.RightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        }
    }

    private void LimitStartupChecks_Changed(object sender, RoutedEventArgs e)
    {
        var enabled = LimitStartupChecksToggle.IsChecked == true;
        if (_config.LimitStartupChecks == enabled) return;
        _config.LimitStartupChecks = enabled;
        _config.LastLauncherCheck = null;
        _configService.Save(_config);
    }

    private void AutoUpdate_Changed(object sender, RoutedEventArgs e)
    {
        var enabled = AutoUpdateToggle.IsChecked == true;
        AutoUpdateToggle.Content = enabled ? "Auto Update: ON" : "Auto Update: OFF";
        if (_config.AutoUpdate == enabled) return;   // set at startup
        _config.AutoUpdate = enabled;
        _configService.Save(_config);
    }

    private const FileAttributes ConfigBlockingAttributes = FileAttributes.ReadOnly | FileAttributes.Hidden | FileAttributes.System;
    private bool _configSaveWarned;

    /// <summary>config.json could not be written: log every failure, explain it once per session and offer the fix.</summary>
    private void ConfigSaveFailed(Exception error)
    {
        Log("[!!] Settings could not be saved: " + error.Message);
        if (_configSaveWarned) return;
        _configSaveWarned = true;
        Dispatcher.BeginInvoke(() => ShowConfigSaveProblem(error));   // the constructor can save before the window is shown
    }

    private void ShowConfigSaveProblem(Exception error)
    {
        var file = new FileInfo(Paths.ConfigFile);
        if (file.Exists && (file.Attributes & ConfigBlockingAttributes) != 0)
        {
            if (LocBox.Show(this,
                    $"Americas Launcher cannot save your settings because this file is marked read-only, hidden or system:\n\n{file.FullName}\n\nClear those flags and save again?",
                    "Settings not saved", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
            try
            {
                file.Attributes &= ~ConfigBlockingAttributes;
                _configSaveWarned = false;   // explain again if something else still blocks the file
                _configService.Save(_config);
                return;
            }
            catch (Exception ex) when (ex is UnauthorizedAccessException or IOException) { error = ex; }
        }

        if (LocBox.Show(this,
                $"Americas Launcher cannot save your settings to:\n\n{Paths.ConfigFile}\n\n{error.Message}\n\nAnother program may be blocking the file: antivirus (Windows Security > Ransomware protection > Controlled folder access) or a sync tool. Allow AmericasLauncher.exe there, or make sure your account can edit that folder. Changes made now last until the launcher closes.\n\nOpen the folder?",
                "Settings not saved", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            OpenFolder(Paths.Root);
    }

    private void DiscordRpc_Changed(object sender, RoutedEventArgs e)
    {
        // The XAML sets the toggle's state before the config is loaded in the constructor; the constructor applies the saved value.
        if (_config is null) return;
        var enabled = DiscordRpcToggle.IsChecked == true;
        DiscordRpcToggle.Content = enabled ? "Discord RPC: ON" : "Discord RPC: OFF";
        if (_config.DiscordRpcEnabled == enabled)
        {
            DiscordRpcService.SetEnabled(enabled);
            return;
        }
        _config.DiscordRpcEnabled = enabled;
        _configService.Save(_config);
        DiscordRpcService.SetEnabled(enabled);
    }

    private void DiscordRpcShowBuild_Changed(object sender, RoutedEventArgs e)
    {
        // The XAML sets the toggle's state before the config is loaded in the constructor; the constructor applies the saved value.
        if (_config is null) return;
        var enabled = DiscordRpcShowBuildToggle.IsChecked == true;
        DiscordRpcShowBuildToggle.Content = enabled ? "Show Runners Name: ON" : "Show Runners Name: OFF";
        if (_config.DiscordRpcShowBuild == enabled)
        {
            DiscordRpcService.SetShowBuild(enabled);
            return;
        }
        _config.DiscordRpcShowBuild = enabled;
        _configService.Save(_config);
        DiscordRpcService.SetShowBuild(enabled);
    }

    private void ReviewBeforeBuild_Changed(object sender, RoutedEventArgs e)
    {
        var enabled = ReviewBeforeBuildToggle.IsChecked == true;
        if (_config.ReviewBeforeBuild == enabled) return;   // set at startup
        _config.ReviewBeforeBuild = enabled;
        _configService.Save(_config);
        ApplyReviewBeforeBuild();
        _ = RefreshVersionAsync();
    }

    /// <summary>
    /// Off: one "Install / Update" button (download and build). On: "Update Source" (download only)
    /// and "Build" (build the downloaded source only), so new runner code can be checked in between.
    /// </summary>
    private void ApplyReviewBeforeBuild()
    {
        var review = _config.ReviewBeforeBuild;
        ReviewBeforeBuildToggle.Content = review ? "Review Before Build: ON" : "Review Before Build: OFF";
        ApplyActionButtons(Selected);
        UpdateRunnerLegendAndButtons(Selected);   // Update Source and Build follow the switch (UpdatePageRunnerUi)
    }

    /// <summary>One line of the Runners card: the runner's name, its address and the page it opens.</summary>
    private sealed record RunnerLink(string Name, string Description, string Url);

    /// <summary>Custom Runners first, then Darner, FoxHound, ReVIctory, CNF and VIctory - SandBar.</summary>
    private List<RunnerLink> BuildRunnerLinks()
    {
        var links = new List<RunnerLink>();
        foreach (var p in _profiles.Where(p => p.IsCustom))
        {
            var url = (p.GitUrl ?? "").Trim();
            var local = CustomLocal(p.Id);
            links.Add(new RunnerLink(p.Name,
                url.Length > 0 ? url : local.Length > 0 ? "Local: " + local : "No GitHub URL set yet. Set it in Custom Runners above.",
                url.Length > 0 ? url : local));
        }
        foreach (var (name, url) in new[]
        {
            ("Darner", "https://git.gtahub.st/TrustNo1/Darner"),
            ("FoxHound", FoxHoundPage),
            ("ReVIctory", "https://github.com/ReTerryDavis/ReVIctory"),
            ("CNF", CnfPage),
            ("VIctory - SandBar", "https://github.com/SandBar-developer/VIctory-SandBar"),
        })
            links.Add(new RunnerLink(name, url, url));
        // Runners this build still has in runners.json beyond those above (the Linux build keeps XCL, CGBJ and xmem).
        foreach (var p in _profiles.Where(p => !p.IsCustom && !string.IsNullOrWhiteSpace(p.GitUrl)))
        {
            var url = p.GitUrl!.Trim();
            if (url.EndsWith(".git", StringComparison.OrdinalIgnoreCase)) url = url[..^4];
            if (!links.Any(l => string.Equals(l.Url.TrimEnd('/'), url.TrimEnd('/'), StringComparison.OrdinalIgnoreCase)))
                links.Add(new RunnerLink(p.Name, url, url));
        }
        return links;
    }

    /// <summary>Rebuilt each time the card opens, so a custom URL or name set since then shows.</summary>
    private void RunnersExpander_Expanded(object sender, RoutedEventArgs e) =>
        RunnersDirectoryList.ItemsSource = BuildRunnerLinks();

    private void OpenRunnerGithub_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: RunnerLink link }) return;
        var url = link.Url.Trim();
        if (Directory.Exists(url)) { OpenFolder(url); return; }
        if (string.IsNullOrWhiteSpace(url))
        {
            LocBox.Show("No GitHub URL is set for this runner yet.", "Runners", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (url.EndsWith(".git", StringComparison.OrdinalIgnoreCase))
            url = url[..^4];
        try
        {
            AmericasLauncher.Services.ExternalLink.Open(url);
        }
        catch (Exception ex)
        {
            LocBox.Show("Could not open browser: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    // Only a successful comparison can clear a known update or declare the build current.
    private void SyncCardInstallState(RunnerProfile profile, bool installed, bool updateAvailable = false, bool checkedUpstream = false)
    {
        var before = profile.HealthState;
        if (!installed)
            profile.HealthState = before == RunnerHealthState.Broken ? before : RunnerHealthState.NotInstalled;
        else if (updateAvailable) profile.HealthState = RunnerHealthState.UpdateAvailable;
        else if (checkedUpstream) profile.HealthState = RunnerHealthState.UpToDate;
        else if (before is not (RunnerHealthState.UpdateAvailable or RunnerHealthState.Broken))
            profile.HealthState = RunnerHealthState.Installed;

        if (profile.HealthState != before && Selected?.Id == profile.Id) UpdateRunnerLegendAndButtons(profile);
    }

    private async Task<bool> CanCheckRunnerUpdatesAsync()
    {
        if (_gitAvailability is null || _gitAvailability.IsCompleted)
            _gitAvailability = DependencyService.IsCommandAvailableAsync("git.exe");

        var available = await _gitAvailability;
        if (!available && !_reportedMissingGit)
            Log("[!] Git is unavailable. Install Git or add it to PATH, then reopen AmericasLauncher to check for runner updates.");

        _reportedMissingGit = !available;
        return available;
    }

    /// <summary>Shows the installed version and whether a newer one exists upstream.</summary>
    private async Task RefreshVersionAsync()
    {
        var ticket = ++_refreshCounter;   // ignore results if the selection changed meanwhile
        UpdatePlayTimeViews();

        if (Selected is not { } profile)
        {
            VersionText.Text = "Emulator version: -";
            SetStatus("", "Text.StatusNone");
            return;
        }
        if (profile.IsPageRunner)
        {
            UpdatePageRunnerUi();   // no git: it has its own update check
            return;
        }

        // git takes a moment to answer: the card shown before must not leave its pill and version line on this one.
        VersionText.Text = "";
        SetStatus("", "Text.StatusNone");
        if (profile.IsCustom) _ = LoadCustomReleasesAsync(profile);   // shows Install Release when the repository has releases

        try
        {
            // A Custom Runner that runs its installed GitHub release: checked against the latest release (no git needed).
            if (await RefreshReleaseVersionAsync(profile, ticket)) return;

            var gitAvailable = await CanCheckRunnerUpdatesAsync();
            if (ticket != _refreshCounter) return;
            if (profile.IsCustom && !IsMissingCustomUrl(profile))
            {
                var problem = await RunnerService.CustomSourceProblemAsync(profile);
                if (ticket != _refreshCounter) return;
                if (problem != null)
                {
                    VersionText.Text = "Check the Custom Runner URL and source folder";
                    SetStatus("Source unavailable", "Status.WarningVivid");
                    SyncCardInstallState(profile, installed: false);
                    Log("[!!] " + problem);
                    return;
                }
            }
            if (!gitAvailable)
            {
                SyncCardInstallState(profile, RunnerInstalled(profile));
                VersionText.Text = RunnerInstalled(profile)
                    ? "Emulator version: " + (BuiltVersion(profile) ?? "unknown")
                    : "Emulator version: not installed";
                SetStatus("Git is unavailable", "Text.StatusIdle");
                return;
            }

            if (!RunnerInstalled(profile))
            {
                var source = await _runners.GetSourceVersionAsync(profile);
                if (ticket != _refreshCounter) return;
                if (source != "")
                {
                    VersionText.Text = $"Source: {source} · not built yet";
                    SetStatus("Downloaded, not built", "Status.WarningVivid");
                }
                else
                {
                    VersionText.Text = "Emulator version: not installed";
                    SetStatus("Not installed", "Text.StatusIdle");
                }
                SyncCardInstallState(profile, installed: false);
                return;
            }

            var version = await _runners.GetInstalledVersionAsync(profile);
            if (ticket != _refreshCounter) return;
            var built = BuiltVersion(profile);
            var needsBuild = built != null && version != "" && !string.Equals(built, version, StringComparison.OrdinalIgnoreCase);
            VersionText.Text = needsBuild
                ? $"Source: {version} · built: {built}"
                : "Emulator version: " + (version == "" ? "unknown" : version);
            SetStatus("Checking for updates...", "Text.StatusIdle");

            var status = await _runners.CheckForUpdateAsync(profile);
            if (ticket != _refreshCounter) return;
            SyncCardInstallState(profile, installed: true,
                updateAvailable: status == UpdateStatus.UpdateAvailable || needsBuild,
                checkedUpstream: status is UpdateStatus.UpToDate or UpdateStatus.UpdateAvailable);

            switch (status)
            {
                case UpdateStatus.NotChecked when !needsBuild:
                    SetStatus(Localizer.T("Installed"), "Text.StatusIdle");
                    break;
                case UpdateStatus.NotChecked:
                case UpdateStatus.UpToDate when needsBuild:
                    SetStatus("Source newer than build", "Status.WarningVivid");
                    break;
                case UpdateStatus.UpToDate:
                    SetStatus("Up to date", "Status.SuccessVivid");
                    break;
                case UpdateStatus.UpdateAvailable:
                    SetStatus("New update available", "Status.WarningVivid");
                    break;
                default:
                    SetStatus("Could not check for updates", "Text.StatusIdle");
                    break;
            }
        }
        catch
        {
            if (ticket != _refreshCounter) return;
            SyncCardInstallState(profile, RunnerInstalled(profile));
            SetStatus("Could not check for updates", "Text.StatusIdle");
        }
    }

    /// <summary>The short revision this runner was last built from, or null if the launcher does not know.</summary>
    private string? BuiltVersion(RunnerProfile profile) =>
        _config.InstalledVersions.TryGetValue(profile.Id, out var v) && !string.IsNullOrWhiteSpace(v) ? v : null;

    private bool IsMissingCustomUrl(RunnerProfile? profile) =>
        profile != null &&
        IsCustomId(profile.Id) &&
        string.IsNullOrWhiteSpace(CustomUrl(profile.Id)) &&
        string.IsNullOrWhiteSpace(CustomLocal(profile.Id));

    private void SetBusy(bool busy)
    {
        _runnerBusy = busy;
        ApplyRunnerButtons();
    }

    /// <summary>Check for updates on a git runner's card: off while a job or a game runs, on again when it ends.</summary>
    private void SyncGitCheckButton()
    {
        if (VodkaCheckButton != null)
            VodkaCheckButton.IsEnabled = !_checkingChannel && !Progress.IsIndeterminate && _launchCts == null;
        if (PageRunnerCheckButton != null && Selected is { IsPageRunner: false } p && !RunnerService.IsChannelRunner(p))
            PageRunnerCheckButton.IsEnabled = !Progress.IsIndeterminate && _launchCts == null;
        SyncCustomReleaseButton();
    }

    /// <summary>Switches the Launch button between "Launch Game" and "Stop Game" and locks the rest of the UI.</summary>
    private void SetLaunchUi(bool active)
    {
        LaunchButton.Content = active ? "■  Stop Game" : "▶  Launch Game";
        if (active) _stopRequested = false;   // a new launch starts with a clickable Stop
        ApplyRunnerButtons();
    }

    /// <summary>
    /// The one place that enables or disables the buttons, the runner list and the progress bar of the Launch page
    /// for the git runners. It reads what is really going on (a build, a running game, a Stop that was clicked) and
    /// never what the controls show, so it gives the same answer whoever calls it: a settings change or a health
    /// check during a game leaves Stop Game clickable. A page runner keeps its own rules (UpdatePageRunnerUi).
    /// </summary>
    private void ApplyRunnerButtons()
    {
        var profile = Selected;
        var idle = !_runnerBusy && _launchCts == null;
        RunnerBox.IsEnabled = idle;
        RuntimeButton.IsEnabled = idle;
        Progress.IsIndeterminate = !idle;
        if (profile is { IsPageRunner: true })
        {
            UpdatePageRunnerUi();   // its own rules; refreshed here so its buttons come back when a game or a build ends
            return;
        }
        var canInstall = idle && profile != null && profile.HealthState != RunnerHealthState.Broken && !IsMissingCustomUrl(profile);
        UpdateSourceButton.IsEnabled = canInstall;
        InstallButton.IsEnabled = canInstall;
        LaunchButton.IsEnabled = LaunchButtonEnabled(profile);
        SyncGitCheckButton();
    }

    /// <summary>
    /// Launch Game / Stop Game of a git runner. While a game runs it is the Stop button: clickable until it was
    /// clicked once. Otherwise it needs an idle page, a link for a custom runner and, for Vodka and VIctory-Bogdy,
    /// a built exe.
    /// </summary>
    private bool LaunchButtonEnabled(RunnerProfile? profile)
    {
        if (_launchCts != null) return !_stopRequested;
        if (_runnerBusy || IsMissingCustomUrl(profile)) return false;
        return (!RunnerService.IsChannelRunner(profile) && !IsBogdy(profile)) || (profile != null && _runners.IsInstalled(profile));
    }

    private void EndLaunch(CancellationTokenSource cts)
    {
        if (!ReferenceEquals(_launchCts, cts)) return;   // already ended
        _launchCts = null;
        if (_launchProfile?.Id is { } playKey && PlayTimeStop(playKey) is { } played) Log(played);
        _launchProfile = null;
        _stopRequested = false;
        _runningProcess = null;
        SetLogInputSender(null);
        cts.Dispose();
        SetLaunchUi(false);
        UpdateRunnerLegendAndButtons(Selected);   // the card that is shown may be another one than the game's by now
        DiscordRpcService.ClearBuild();
        CommandLineGameEnded();
    }

    private static string DiscordBuildName(CnfRunner runner) => CnfDisplayName(runner);

    private string DiscordBuildName(RunnerProfile profile)
    {
        if (string.Equals(profile.Id, "nvidia", StringComparison.OrdinalIgnoreCase))
            return "Darner";
        if (profile.IsCustom
            && (!_config.CustomRunnerNames.TryGetValue(profile.Id, out var customName) || string.IsNullOrWhiteSpace(customName))
            && RepoNameFromUrl(profile.GitUrl) is { } repoName)
            return repoName;
        return string.IsNullOrWhiteSpace(profile.Name) ? profile.Id : profile.Name;
    }

    private static string? RepoNameFromUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return null;
        var trimmed = url.Trim();
        var path = Uri.TryCreate(trimmed, UriKind.Absolute, out var uri) ? uri.AbsolutePath : trimmed;
        path = path.TrimEnd('/');
        if (path.EndsWith(".git", StringComparison.OrdinalIgnoreCase))
            path = path[..^4];
        var sep = path.LastIndexOfAny(['/', ':']);
        var name = sep >= 0 ? path[(sep + 1)..] : path;
        return string.IsNullOrWhiteSpace(name) ? null : name;
    }

    /// <summary>
    /// Works at any time after Launch was clicked: while the game runs.
    /// Stops the game and any leftover process of the runner's exe (e.g. darner.exe).
    /// </summary>
    private void StopGame()
    {
        var cts = _launchCts;
        var profile = _launchProfile;
        if (cts == null) return;

        Log("Stopping...");
        _stopRequested = true;   // prevent double clicks until the launch has fully ended
        ApplyRunnerButtons();

        try { cts.Cancel(); } catch (ObjectDisposedException) { }

        try { _runningProcess?.Kill(entireProcessTree: true); }
        catch { /* already exited */ }

        if (profile != null)
        {
            var killed = RunnerService.KillRunnerProcesses(profile);
            if (killed > 0) Log($"Closed {killed} background {profile.Name} process(es).");
        }

        Log("Stopped.");
        EndLaunch(cts);
    }

    private int _healthRequest;

    private async Task CheckAllRunnersHealthAsync()
    {
        var request = ++_healthRequest;
        SyncPageRunnerStates();   // their own installed check, no git
        if (!await CanCheckRunnerUpdatesAsync()) return;

        var tasks = _launchProfiles.Where(p => !p.IsPageRunner).Select(async p =>
        {
            var url = p.GitUrl;
            var before = p.HealthState;
            var dir = RunnerService.SourceDir(p);
            var state = await _runners.CheckHealthAsync(p);
            // Source already updated but not built yet: show it like an update (yellow). Not for a runner that runs its release.
            if (state is RunnerHealthState.UpToDate or RunnerHealthState.Installed && !RunnerService.UsesRelease(p) && BuiltVersion(p) is { } built)
            {
                var source = await _runners.GetSourceVersionAsync(p);
                if (source != "" && !string.Equals(source, built, StringComparison.OrdinalIgnoreCase))
                    state = RunnerHealthState.UpdateAvailable;
            }
            Dispatcher.Invoke(() =>
            {
                if (p.GitUrl != url) return;
                if (request != _healthRequest || dir != RunnerService.SourceDir(p) || before != p.HealthState) return;
                if (state == RunnerHealthState.Installed && before == RunnerHealthState.UpdateAvailable) return;
                p.HealthState = state;
                if (Selected?.Id == p.Id)
                    UpdateRunnerLegendAndButtons(p);
            });
        });
        await Task.WhenAll(tasks);
    }

    private void UpdateRunnerLegendAndButtons(RunnerProfile? profile)
    {
        ApplyRunnerLegendAndButtons(profile);
        HideLinkedActions(profile);
        RefreshLocationBars();
    }

    private void ApplyRunnerLegendAndButtons(RunnerProfile? profile)
    {
        ApplyActionButtons(profile);
        if (profile == null)
        {
            RunnerColorLegendText.Text = "Please select a runner";
            ApplyRunnerButtons();
            UpdatePageRunnerUi();
            return;
        }
        if (profile.IsPageRunner)
        {
            UpdatePageRunnerUi();   // its own installed check and actions
            return;
        }

        var review = _config.ReviewBeforeBuild;
        var release = profile.IsCustom && RunnerService.UsesRelease(profile);
        var canRelease = CustomHasReleases(profile);
        RunnerColorLegendText.Text = profile.HealthState switch
        {
            RunnerHealthState.Installed => Localizer.T("Installed"),
            RunnerHealthState.UpToDate => "Green: Runner is installed and up to date.",
            RunnerHealthState.UpdateAvailable when release => "Yellow: A newer release is available (Update Release).",
            RunnerHealthState.NotInstalled when canRelease => review
                ? "Black: Not installed. Install Release, or Update Source then Build."
                : "Black: Not installed. Install Release, or Install / Update to build it.",
            RunnerHealthState.Broken => "Red: Runner repository was deleted or is no longer working.",
            RunnerHealthState.UpdateAvailable => review
                ? "Yellow: New source upstream (Update Source), or downloaded but not built yet (Build)."
                : "Yellow: Runner is installed, but an update is available.",
            _ => review ? "Black: Runner is not built yet." : "Black: Runner is not installed yet."
        };

        ApplyRunnerButtons();
        UpdatePageRunnerUi();   // puts back the git runners' buttons after a page runner was shown
    }

    private void BrowseFolder_Click(object sender, RoutedEventArgs e) => ChooseGameFolder(this);

    internal void ChooseGameFolder(Window dialogOwner)
    {
        var dlg = new OpenFolderDialog { Title = Localizer.T("Select the game folder") };
        if (dlg.ShowDialog(dialogOwner) != true) return;
        // The folder has the game in it: its exe is selected too, unless one inside this folder already is.
        var exe = GamePaths.Problem(dlg.FolderName, _config.GameExe) == null ? _config.GameExe
            : GameFinder.ExeIn(dlg.FolderName) ?? _config.GameExe;
        SaveGamePaths(dlg.FolderName, exe);
    }

    private void BrowseExe_Click(object sender, RoutedEventArgs e) => ChooseGameExe(this);

    internal void ChooseGameExe(Window dialogOwner)
    {
        var dlg = new OpenFileDialog
        {
            Title = Localizer.T("Select the game exe (game_scarlett_master.exe)"),
            Filter = Localizer.T("Game executable (*.exe)") + "|*.exe"
        };
        if (Directory.Exists(_config.GameFolder)) dlg.InitialDirectory = _config.GameFolder;
        if (dlg.ShowDialog(dialogOwner) == true) UseGameExecutable(dlg.FileName);
    }

    private void UseGameExecutable(string exe)
    {
        if (!GamePaths.GameExeExists(exe) || Path.GetDirectoryName(exe) is not { } parent)
        {
            SetStatus(GamePaths.ChooseGameExe, "Status.Danger");
            return;
        }
        if (GamePaths.Is32BitProgram(exe))
        {
            LocBox.Show(GamePaths.NotThe64BitGame, "AmericasLauncher", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;   // the earlier choice stays
        }

        var folder = _config.GameFolder;
        if (string.IsNullOrWhiteSpace(folder)) folder = parent;
        else if (!Directory.Exists(folder) || !GamePaths.InsideGameFolder(folder, exe))
        {
            // Changing the game folder also changes where some runners are installed.
            // Keep both selections until the player accepts the new pair.
            var win = NewDialog("Change game folder", 560, 320);
            var change = new Button { Content = "Change game folder", Style = (Style)FindResource("PatriotBlueButton"), Margin = new Thickness(0, 0, 8, 0) };
            var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), IsCancel = true, IsDefault = true };
            change.Click += (_, _) => win.DialogResult = true;
            cancel.Click += (_, _) => win.DialogResult = false;
            var details = new StackPanel();
            details.Children.Add(Txt("Use the folder containing this .exe as your new Game Folder?", 14, "Text.Heading"));
            foreach (var (label, path) in new[] { ("Game Folder", folder), ("Game Executable", exe) })
            {
                details.Children.Add(Txt(label, 13, "Text.Heading"));
                var value = Txt(path);
                value.FlowDirection = FlowDirection.LeftToRight;
                details.Children.Add(value);
            }
            win.Content = DialogLayout(new ScrollViewer { Content = details, VerticalScrollBarVisibility = ScrollBarVisibility.Auto }, change, cancel);
            win.Loaded += (_, _) => cancel.Focus();
            if (win.ShowDialog() != true || !GamePaths.GameExeExists(exe)) return;
            folder = parent;
        }
        SaveGamePaths(folder, exe);
    }

    private void SaveGamePaths(string folder, string exe)
    {
        GameFolderBox.Text = _config.GameFolder = folder;
        GameExeBox.Text = _config.GameExe = exe;
        _configService.Save(_config);
        UpdateOneClickState();
        UpdateMissingPathsBanner();
    }

    private async void UpdateSource_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } profile || profile.IsPageRunner) return;   // hidden for page runners
        if (RunnerService.IsChannelRunner(profile)) { VodkaSourceMenu.IsOpen = true; return; }   // Stable / Experimental menu
        SetBusy(true);
        try
        {
            var ok = await _runners.UpdateSourceAsync(profile, Log);
            _config.SelectedRunnerId = profile.Id;
            _configService.Save(_config);
            if (!ok) Log("Source update did not finish. Check the messages above.");

            await RefreshVersionAsync();
            await CheckAllRunnersHealthAsync();
        }
        catch (Exception ex)
        {
            Log("ERROR: " + ex.Message);
        }
        finally
        {
            SetBusy(false);
        }
    }

    /// <summary>"Install / Update" (download and build), or "Build" (build only) with Review Before Build on.</summary>
    private async void Install_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } profile) return;
        if (IsBogdy(profile))   // a ready-made package: Install last or Select Version
        {
            BogdyInstallMenu.PlacementTarget = InstallButton;
            BogdyInstallMenu.IsOpen = true;
            return;
        }
        if (profile.IsPageRunner) { PageRunnerInstall(profile); return; }   // its own Install menu
        if (RunnerService.IsChannelRunner(profile) && !_config.ReviewBeforeBuild && !_vodkaBuildingAfterDownload)
        {
            // Review Before Build off: Install / Update opens the Stable / Select Version menu; the build follows the download.
            VodkaSourceMenu.PlacementTarget = InstallButton;
            VodkaSourceMenu.IsOpen = true;
            return;
        }
        if (!RequireGamePaths()) return;
        if (RunnerService.LinkedExe(profile) != null) return;
        if (RunnerService.IsChannelRunner(profile))
        {
            if (!RunnerService.HasSource(profile))
            {
                Log($"Install {profile.Name}'s source first: pick 'Install Stable' in the 'Install Source' menu, then click 'Build'.");
                VodkaSourceMenu.IsOpen = true;
                return;
            }
            // Grey Build: nothing new to build. A source whose exe is missing (failed or deleted build) can still be built.
            if (!VodkaBuildPending(profile) && _runners.IsInstalled(profile)) return;
        }
        // A first download and first build of Vodka or Vodka-RDNA: Use Pre-Settings opens by itself when the build is done.
        var firstBuild = !_runners.IsInstalled(profile);
        SetBusy(true);
        try
        {
            var ok = _config.ReviewBeforeBuild || RunnerService.IsChannelRunner(profile)
                ? await _runners.BuildAsync(profile, _config, Log)
                : await _runners.InstallOrUpdateAsync(profile, _config, Log);
            _config.SelectedRunnerId = profile.Id;
            _configService.Save(_config);
            if (ok && RunnerService.IsChannelRunner(profile)) VodkaSource.MarkBuilt(RunnerService.SourceDir(profile));
            if (ok && firstBuild && profile.Id is "vodka" or "vodka-rdna")
                Dispatcher.BeginInvoke(new Action(() => VodkaPreSettings_Click(this, new RoutedEventArgs())),
                    DispatcherPriority.ApplicationIdle);

            if (ok)
            {
                if (!profile.IsCustom) Log("Done. You can launch the game now.");
                if (!string.IsNullOrWhiteSpace(profile.Notes)) Log("NOTE: " + profile.Notes);
            }
            else
            {
                Log("Setup did not finish. Check the messages above.");
            }

            await RefreshVersionAsync();
            await CheckAllRunnersHealthAsync();   // recolours the cards (yellow -> green after an update)
        }
        catch (Exception ex)
        {
            Log("ERROR: " + ex.Message);
        }
        finally
        {
            SetBusy(false);
            if (RunnerService.IsChannelRunner(profile)) UpdateRunnerLegendAndButtons(Selected);
            UpdateCnfCards();   // the green tick on the Vodka card follows the build at once
        }
    }

    private async void Launch_Click(object sender, RoutedEventArgs e)
    {
        // The button is "Stop Game" from the first moment of the launch.
        if (_launchCts != null)
        {
            StopGame();
            return;
        }
        if (_vodkaMoving) return;   // Vodka's saves and cache are between two folders (location bar)

        if (Selected is not { } profile) return;
        if (!profile.IsPageRunner && BlockedByRunningGame()) return;
        if (profile.IsPageRunner) { PageRunnerPrimary(profile); return; }   // Install or start, by its own handlers
        FlushLaunchOptionsSave();

        if (profile.IsCustom && !RunnerService.UsesRelease(profile))   // a runner that runs its release does not use the source folder
        {
            var problem = await RunnerService.CustomSourceProblemAsync(profile);
            if (Selected != profile || _launchCts != null || Progress.IsIndeterminate) return;
            if (problem != null) { Log("[!!] " + problem); return; }
        }
        if (!RunnerInstalled(profile))
        {
            if (RunnerService.IsChannelRunner(profile) && !RunnerService.HasSource(profile))
            {
                // Nothing downloaded yet: open the menu the first step is in, rather than only naming it.
                Log($"{profile.Name} is not installed yet. Pick 'Install Stable' in the 'Install Source' menu, then click 'Build'.");
                VodkaSourceMenu.IsOpen = true;
                return;
            }
            if (CustomHasReleases(profile))
            {
                // The repository publishes ready-made builds: offer those first.
                Log(_config.ReviewBeforeBuild
                    ? "Click 'Install Release' first (a ready-made build from GitHub), or 'Update Source', then 'Build'."
                    : "Click 'Install Release' first (a ready-made build from GitHub), or 'Install / Update' to build it.");
                CustomRelease_Click(this, new RoutedEventArgs());
                return;
            }
            Log(RunnerService.IsChannelRunner(profile) ? $"{profile.Name}'s source is downloaded but not built. Click 'Build' first."
                : _config.ReviewBeforeBuild ? "Click 'Update Source', then 'Build' first." : "Click 'Install / Update' first.");
            return;
        }
        if (GamePathProblem() is { } pathProblem)
        {
            Log(pathProblem);
            ShowGameSettings();
            return;
        }

        var exe = Path.GetFullPath(_config.GameExe);

        // Vodka cannot start without the Direct3D 12 runtime next to vodka.exe: get it first (#625, #647).
        if (IsVodka(profile) && !await EnsureVodkaD3D12Async(profile)) return;
        if (IsBogdy(profile) && !File.Exists(BogdyPackage.ExePath))
        {
            LocBox.Show("Install VIctory - Bogdy first (Install / Update).", "Not Installed", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        if (!BeginSharedPlay(profile.Id, DiscordBuildName(profile))) return;

        var cts = new CancellationTokenSource();
        HideRunProblem();
        _launchCts = cts;
        _launchProfile = profile;
        DiscordRpcService.SetBuild(DiscordBuildName(profile));
        PlayTimeStart(profile.Id, DiscordBuildName(profile));
        SetLaunchUi(true);

        await Start(null);

        // Also the restart Darner's F1 menu asks for on Linux (extraEnv: its variables).
        async Task Start(IReadOnlyDictionary<string, string>? extraEnv)
        {
            try
            {
            if (IsBogdy(profile))
            {
                await BogdyLaunchAsync(profile, cts.Token);
                EndLaunch(cts);
                return;
            }

                var options = _launchStore.Get(profile.Id);
                var process = await _launcher.Launch(
                    profile, _config.GameFolder, exe, Log,
                    onExited: () =>
                    {
                        var restart = LaunchService.TakeDarnerRestart();
                        try
                        {
                            Dispatcher.Invoke(() =>
                            {
                                if (restart == null || !ReferenceEquals(_launchCts, cts)) { EndLaunch(cts); return; }
                                Log("Starting the game again (F1 menu)...");
                                _ = Start(restart);
                            });
                        }
                        catch { /* the window is closing */ }
                    },
                    ct: cts.Token,
                    options: options,
                    consoleMode: ConsoleModeFor(profile),
                    resolution: ResolutionFor(profile),
                    gpu: SelectedGpu,
                    useRecommended: _config.UseRecommended,
                    extraEnv: extraEnv,
                    onProblem: problem => ShowRunProblem(problem, Log));

                // Stop was clicked just as the game process was being started: close it right away.
                if (!ReferenceEquals(_launchCts, cts))
                {
                    try { process.Kill(entireProcessTree: true); } catch { /* already exited */ }
                    return;
                }

                _runningProcess = process;
                // The log's input box writes to the game's input.
                SetLogInputSender(text =>
                {
                    try
                    {
                        if (!process.HasExited)
                        {
                            process.StandardInput.WriteLine(text);
                            process.StandardInput.Flush();
                        }
                    }
                    catch { /* the game has exited */ }
                });
                Log("Started.");
            }
            catch (OperationCanceledException)
            {
                // Stop Game: StopGame() has already cleaned up and logged.
                EndLaunch(cts);
            }
            catch (Exception ex)
            {
                if (ReferenceEquals(_launchCts, cts)) Log("ERROR: " + ex.Message);
                EndLaunch(cts);
            }
        }
    }

    private Action<string>? _sendLogInput;

    private void SetLogInputSender(Action<string>? sender)
    {
        _sendLogInput = sender;
        Dispatcher.Invoke(() =>
        {
            if (sender != null)
                LogInputBox?.Focus();
        });
    }

    private void LogInputBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            e.Handled = true;
            SendCurrentLogInput();
        }
    }

    private void LogInputSend_Click(object sender, RoutedEventArgs e) => SendCurrentLogInput();

    private void SendCurrentLogInput()
    {
        if (LogInputBox == null) return;
        var text = LogInputBox.Text;
        LogInputBox.Clear();
        Log($"> {text}");
        if (_sendLogInput != null) _sendLogInput(text);
        else Log("(Nothing is running that can receive this.)");
    }

    private void RunnerGithub_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } profile) return;
        var url = (profile.GitUrl ?? "").Trim();
        if (string.IsNullOrWhiteSpace(url))
        {
            LocBox.Show("No GitHub URL is set for this runner yet.", "GitHub", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (url.EndsWith(".git", StringComparison.OrdinalIgnoreCase))
            url = url[..^4];
        try
        {
            AmericasLauncher.Services.ExternalLink.Open(url);
        }
        catch (Exception ex)
        {
            LocBox.Show("Could not open browser: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

}
