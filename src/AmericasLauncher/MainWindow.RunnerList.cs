// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using ;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

// The Launch page runner list: Custom Runners that were added, favourites, and the "Add Custom Runner" card.
public partial class MainWindow
{
    /// <summary>True while RebuildLaunchList swaps the list: selection changes then have no side effects.</summary>
    private bool _rebuildingLaunchList;

    private void LaunchDetailPanel_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        // Keep the input and at least two log lines visible, even on Larp Based with the first-launch notice.
        LaunchSummary.MaxHeight = Math.Max(0, e.NewSize.Height - 116);
    }

    /// <summary>Custom runner id -> the name from Data\runners.json, restored when a Custom Runner is removed.</summary>
    private readonly Dictionary<string, string> _defaultCustomNames = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The last entry of the list. It is not a runner and is never selected.</summary>
    private readonly RunnerProfile _addCustomItem = new() { Id = RunnerProfile.AddCustomItemId, Name = "Add Custom Runner" };

    private static bool SameId(string? a, string? b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

    /// <summary>Existing users keep their Custom Runners: a slot with a URL or a name counts as added.</summary>
    private void MigrateAddedCustomRunners()
    {
        var before = string.Join(",", _config.AddedCustomRunners);
        var added = _config.AddedCustomRunners.Where(IsCustomId).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var migrateNames = added.Count == 0;
        foreach (var id in CustomIds)
        {
            if (added.Any(slot => SameId(slot, id))) continue;
            var named = migrateNames && _config.CustomRunnerNames.TryGetValue(id, out var n) && !string.IsNullOrWhiteSpace(n);
            if (!string.IsNullOrWhiteSpace(CustomUrl(id)) || named) added.Add(id);
        }
        _config.AddedCustomRunners = added;
        if (before != string.Join(",", added)) _configService.Save(_config);
    }

    /// <summary>The runners of the Launch list before favourites are applied: the built-in ones, the page runners, then the added Custom Runners.</summary>
    private IEnumerable<RunnerProfile> LaunchRunnerCandidates()
    {
        foreach (var p in _profiles.Where(p => !p.IsCustom && !p.IsPageRunner && ((!IsVodka(p) || _vodkaOnCnf) && (!IsBogdy(p) || (_vodkaOnCnf && _vodkaFamilyId == "victory-bogdy")))))
            yield return p;
        foreach (var p in PageRunners())
            yield return p;
        foreach (var id in _config.AddedCustomRunners)
            if (_profiles.FirstOrDefault(p => SameId(p.Id, id)) is { } custom)
                yield return custom;
    }

    /// <summary>
    /// Builds what the Launch list shows: favourites first, then the other runners (each group in its original order), then
    /// the "Add Custom Runner" card while fewer than 3 are added. The previous selection is restored by id without any
    /// side effects; callers that change the selection run <see cref="OnRunnerSelectionChangedAsync"/> themselves.
    /// </summary>
    private void RebuildLaunchList(string? select = null, bool selectFirst = false)
    {
        var wanted = selectFirst ? null : select ?? Selected?.Id ?? _config.SelectedRunnerId;
        _rebuildingLaunchList = true;
        try
        {
            var runners = LaunchRunnerCandidates().ToList();
            foreach (var r in runners) r.IsFavorite = _config.FavoriteRunnerIds.Contains(r.Id, StringComparer.OrdinalIgnoreCase);
            var ordered = runners.Where(r => r.IsFavorite).Concat(runners.Where(r => !r.IsFavorite)).ToList();

            _launchProfiles.Clear();
            _launchProfiles.AddRange(ordered);
            var items = new List<RunnerProfile>(ordered);
            if (_config.AddedCustomRunners.Count < CustomIds.Length) items.Add(_addCustomItem);

            ForgetSeenRunnerTags(items.OfType<RunnerProfile>());
            RunnerBox.ItemsSource = items;
            RunnerBox.SelectedItem = ordered.FirstOrDefault(p => SameId(p.Id, wanted)) ?? ordered.FirstOrDefault();
            UpdateCustomRunnerBlocks();
            SyncPageRunnerStates();
        }
        finally { _rebuildingLaunchList = false; }
        Dispatcher.BeginInvoke(DispatcherPriority.Loaded, () => Localizer.Apply(RunnerBox));   // the new cards' tooltips and label
    }

    private async Task OnRunnerSelectionChangedAsync()
    {
        if (_rebuildingLaunchList) return;
        if (RunnerBox.SelectedItem is RunnerProfile { IsAddItem: true })
        {
            // Not a runner: put the selection back (the card's own button adds a Custom Runner).
            _rebuildingLaunchList = true;
            try { RunnerBox.SelectedItem = _launchProfiles.FirstOrDefault(p => SameId(p.Id, _config.SelectedRunnerId)) ?? _launchProfiles.FirstOrDefault(); }
            finally { _rebuildingLaunchList = false; }
            return;
        }
        if (Selected is { } profile)
        {
            _config.SelectedRunnerId = profile.Id;
            _configService.Save(_config);
        }
        UpdateRunnerLegendAndButtons(Selected);
        await RefreshVersionAsync();
    }

    // ---- Add / remove Custom Runners ------------------------------------------------------------------------------

    private StackPanel CustomBlock(string id) => id.ToLowerInvariant() switch
    {
        "custom2" => CustomRunnerBlock2,
        "custom3" => CustomRunnerBlock3,
        _ => CustomRunnerBlock1
    };

    /// <summary>Settings > Custom Runners shows a URL block only for added slots (or only <paramref name="only"/>, in the pop-up).</summary>
    private string? _customPopupSlot;   // set while a custom runner's settings pop-up shows its URL block

    private void UpdateCustomRunnerBlocks(string? only = null)
    {
        only ??= _customPopupSlot;
        var first = true;
        foreach (var id in CustomIds)
        {
            var show = only != null ? SameId(id, only) : _config.AddedCustomRunners.Contains(id, StringComparer.OrdinalIgnoreCase);
            var block = CustomBlock(id);
            block.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
            if (!show) continue;
            block.Margin = new Thickness(0, first ? 0 : 16, 0, 0);
            first = false;
        }
        if (only == null) CustomRunnerCard.Visibility = _config.AddedCustomRunners.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void AddCustomRunner_Click(object sender, RoutedEventArgs e)
    {
        e.Handled = true;
        var free = CustomIds.FirstOrDefault(id => !_config.AddedCustomRunners.Contains(id, StringComparer.OrdinalIgnoreCase));
        if (free == null || _profiles.FirstOrDefault(p => SameId(p.Id, free)) is not { } profile) return;

        var previousId = Selected?.Id ?? _config.SelectedRunnerId;
        _config.AddedCustomRunners.Add(free);
        _configService.Save(_config);
        RebuildLaunchList(free);
        _ = OnRunnerSelectionChangedAsync();   // the rebuild is silent; the new runner is now the selected one
        var kept = ShowRunnerSettingsPopup(profile, finishSetup: false, isNew: true);   // name and GitHub URL
        if (kept || !string.IsNullOrWhiteSpace(profile.GitUrl)) return;

        // Cancelled (or closed) without a URL: undo the add and go back to the runner that was selected before.
        var (box, status) = CustomUi(free);
        if (box != null) box.Text = "";
        if (status != null) status.Text = "";
        _config.AddedCustomRunners.RemoveAll(x => SameId(x, free));
        _configService.Save(_config);
        RebuildLaunchList(previousId);
        _ = OnRunnerSelectionChangedAsync();
    }

    /// <summary>Takes a Custom Runner off the list: clears its URL and name. Nothing on disk is deleted.</summary>
    private void RemoveCustomRunner(RunnerProfile profile)
    {
        var id = profile.Id;
        SetCustomUrl(id, "");
        _config.InstalledVersions.Remove(id);
        profile.GitUrl = "";
        var (box, status) = CustomUi(id);
        if (box != null) box.Text = "";
        if (status != null) status.Text = "";

        _config.CustomRunnerNames.Remove(id);
        if (_defaultCustomNames.TryGetValue(id, out var defaultName)) profile.Name = defaultName;
        _config.AddedCustomRunners.RemoveAll(x => SameId(x, id));
        _config.FavoriteRunnerIds.RemoveAll(x => SameId(x, id));
        profile.IsFavorite = false;
        profile.HealthState = RunnerHealthState.NotInstalled;
        if (SameId(_config.OneClickRunnerId, id))
        {
            _config.OneClickRunnerId = "";
            _oneClickUpdateReady = false;
        }
        _configService.Save(_config);

        RebuildLaunchList(selectFirst: true);
        UpdateOneClickState();
        _ = OnRunnerSelectionChangedAsync();
    }

    // ---- Page runners: Darner, FoxHound, ReVIctory -----------------------------------------------------------------
    // Runners that come as a release (no git, no build). Darner is also a page in the sidebar: that page installs,
    // starts and sets it up, and the Launch panel only shows its state and calls the page's handlers. FoxHound and
    // ReVIctory have no page: their install menu, update check, settings, options and console are all on the Launch
    // panel, shown while their card is selected. CNF stays on its own page and is not listed.

    private readonly RunnerProfile _foxHoundItem = new()
    {
        Id = "foxhound", Name = "FoxHound", Author = "  by readmet3xt-lab",
        Notes = "Runs standalone. Install downloads the FoxHound zip and unpacks it; Launch Game starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings)."
    };
    private readonly RunnerProfile _reVIctoryItem = new()
    {
        Id = "revictory", Name = "ReVIctory", Author = "  by ReTerryDavis",
        Notes = "Install downloads victory.exe into your Game Folder (set in Settings). Launch Game starts it; Stop Game ends it."
    };

    private readonly RunnerProfile _miniXsItem = new()
    {
        Id = "minixs", Name = "MiniXS", Author = "  by Androtim", IsNew = true,
        Notes = "Runs MiniXS.exe from " + (OperatingSystem.IsLinux() ? "~/.local/share/minixs" : "%LocalAppData%\\minixs") + ". Install downloads a MiniXS release; Play starts the Game Executable from Settings in Series S or Series X mode. Runtime downloads the files it needs."
    };

    private static bool IsMiniXs(RunnerProfile? p) => SameId(p?.Id, "minixs");
    private static bool IsFoxHound(RunnerProfile? p) => SameId(p?.Id, "foxhound");
    private static bool IsReVIctory(RunnerProfile? p) => SameId(p?.Id, "revictory");

    /// <summary>Darner (its entry in Data\runners.json), FoxHound and ReVIctory.</summary>
    private IEnumerable<RunnerProfile> PageRunners()
    {
        if (_profiles?.FirstOrDefault(IsNvidiaProfile) is { } darner)
        {
            darner.Author = "  by TrustNo1-Coder";   // as on its page
            yield return darner;
        }
        yield return _foxHoundItem;
        yield return _reVIctoryItem;
        yield return _miniXsItem;
    }

    /// <summary>Installed: Darner / FoxHound / ReVIctory by their own check (the file is there), every other runner by the git check.</summary>
    private bool RunnerInstalled(RunnerProfile p) =>
        p.IsPageRunner ? PageRunnerInstalled(p) : _runners.IsInstalled(p);

    private bool PageRunnerInstalled(RunnerProfile p) =>
        IsNvidiaProfile(p) ? NvidiaInstalled : IsFoxHound(p) ? FoxHoundInstalled : IsMiniXs(p) ? MiniXsService.IsInstalled : ReVIctoryInstalled;

    /// <summary>Downloading, checking or unpacking.</summary>
    private bool PageRunnerBusy(RunnerProfile p) =>
        IsNvidiaProfile(p) ? _nvidiaBusy : IsFoxHound(p) ? _foxBusy : IsMiniXs(p) ? (_mxBusy || _mxRunning) : _reviBusy;

    /// <summary>Darner and ReVIctory run inside the launcher (with a log and an input line); FoxHound runs in its own window.</summary>
    private bool PageRunnerRunning(RunnerProfile p) =>
        IsNvidiaProfile(p) ? _nvidiaRunning : IsMiniXs(p) ? false : !IsFoxHound(p) && _reviRunning;   // MiniXS has no Stop

    private (string Exe, string Tag) PageRunnerFiles(RunnerProfile p) =>
        IsNvidiaProfile(p) ? (NvidiaExe, _config.NvidiaTag)
        : IsFoxHound(p) ? (FoxHoundExe, _config.FoxHoundTag)
        : IsMiniXs(p) ? (MiniXsService.Exe, MiniXsService.LoadState().Tag ?? "")
        : (ReVIctoryExe, _config.ReVIctoryTag);

    /// <summary>
    /// The page runners' cards follow their own installed check (green = installed, dark = not). Called when the list is
    /// built, when the Launch page is shown, and whenever one of them changes state (after an install, a delete, a
    /// start or a stop).
    /// </summary>
    private void SyncPageRunnerStates()
    {
        if (_config == null || _profiles == null) return;   // a page updated its state before the list exists
        _ = RefreshMiniXsPageAsync();   // MiniXS: its runtime check (the card's Play and yellow dot) is read again
        foreach (var p in PageRunners())
            p.HealthState = PageRunnerInstalled(p) ? RunnerHealthState.UpToDate : RunnerHealthState.NotInstalled;
        if (Selected is { IsPageRunner: true }) UpdatePageRunnerUi();
    }

    /// <summary>
    /// Sets the panel's actions for the selected runner. A page runner gets Launch Game (or Install when it is not
    /// installed), Install and Check for updates; Update Source, Build and GitHub belong to the git runners and are
    /// hidden. Darner also gets Open page; FoxHound its Settings and its tip; ReVIctory its options (the gear) and
    /// its console. Called after every other button update, so it has the last word.
    /// </summary>
    private void UpdatePageRunnerUi()
    {
        ApplyPageRunnerUi();
        // A game that was started from another card is still running (the panel went to Larp Based and back, or a
        // list rebuild selected another card): whichever card is shown, the primary button stops that game.
        if (_launchCts != null && LaunchButton != null)
        {
            LaunchButton.Content = "■  Stop Game";
            LaunchButton.IsEnabled = !_stopRequested;   // clickable until it was clicked once (LaunchButtonEnabled)
        }
    }

    private void ApplyPageRunnerUi()
    {
        if (PageRunnerOpenButton == null || UninstallButton == null) return;
        UninstallButton.Visibility = Visibility.Collapsed;
        // Vodka and other source runners return early, so clear MiniXS controls before choosing the new layout.
        if (!IsMiniXs(Selected))
        {
            MiniXsInstallMenu.IsOpen = false;
            MiniXsCardRows.Visibility = Visibility.Collapsed;
            MiniXsNotesCard.Visibility = Visibility.Collapsed;
            MiniXsConsoleSwitch.Visibility = Visibility.Collapsed;
        }

        var review = _config.ReviewBeforeBuild;
        var fox = IsFoxHound(Selected);
        CustomReleaseButton.Visibility = Visibility.Collapsed;   // Custom Runners with releases only (set below)
        // The gear on the banner is the gear on the card: the runner's settings or options.
        RunnerGearButton.Visibility = Selected != null ? Visibility.Visible : Visibility.Collapsed;
        RunnerGearButton.ToolTip = fox ? "Settings"
            : IsReVIctory(Selected) ? "More options"
            : Selected is { IsPageRunner: true } ? "Open its page: settings, updates and the log."
            : "Launch options for this runner";
        LaunchButton.ToolTip = fox && FoxHoundInstalled
            ? "Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window." : null;
        // Vodka and VIctory-Bogdy turn the primary button grey until they are built: every other runner gets it back.
        LaunchButton.Style = (Style)FindResource("PatriotRedButton");
        if (Selected is not { IsPageRunner: true } page)
        {
            // A page runner that is not installed hides Install and the version line and makes the primary button
            // "Install": the next card must not inherit that.
            InstallButton.Visibility = Visibility.Visible;
            VersionText.Visibility = Visibility.Visible;
            if (_launchCts == null) LaunchButton.Content = "▶  Launch Game";
            // Vodka and VIctory-Bogdy: ApplyActionButtons already set their Install / Build / Runtime buttons.
            // The generic lines below would overwrite them, so they stop here.
            if (RunnerService.IsChannelRunner(Selected) || IsBogdy(Selected))
            {
                PageRunnerOpenButton.Visibility = Visibility.Collapsed;
                PageRunnerCheckButton.Visibility = Visibility.Collapsed;
                PageRunnerReleasesButton.Visibility = Visibility.Collapsed;
                PageRunnerNoteText.Visibility = Visibility.Collapsed;
                RunnerGithubButton.Visibility = Visibility.Visible;
                VodkaCheckButton.Visibility = Visibility.Visible;
                SyncGitCheckButton();
                // Launch needs a built vodka.exe; until then it is the dark dock style, like Update Source.
                var built = Selected is { } current && _runners.IsInstalled(current);
                LaunchButton.IsEnabled = LaunchButtonEnabled(Selected);   // Stop Game stays clickable while the game runs
                LaunchButton.Style = (Style)FindResource(built ? "PatriotRedButton" : "DockButton");
                ApplySourceUninstallButton();
                PageRunnerEmptyState.Visibility = Visibility.Collapsed;
                PlacePageConsoles();
                SyncActionDock(LaunchActionDock);
                return;
            }
            VodkaCheckButton.Visibility = Visibility.Collapsed;
            UpdateSourceButton.Visibility = review ? Visibility.Visible : Visibility.Collapsed;
            InstallButton.Content = review ? "⚙  Build" : "Install / Update";
            InstallButton.Tag = review ? "\uE90F" : "\uE896";   // wrench for Build, download for Install / Update
            InstallButton.ToolTip = review ? "Build the source that is already downloaded. The source is not updated." : null;
            RunnerGithubButton.Visibility = Visibility.Visible;
            PageRunnerOpenButton.Visibility = Visibility.Collapsed;
            PageRunnerCheckButton.Visibility = Visibility.Visible;   // every card has it; here it runs the git check again
            PageRunnerCheckButton.IsEnabled = !Progress.IsIndeterminate && _launchCts == null;
            PageRunnerReleasesButton.Visibility = Visibility.Collapsed;
            PageRunnerNoteText.Visibility = Visibility.Collapsed;
#if AVALONIA
            _legendBinding?.Dispose();
            _legendBinding = null;
            _miniXsLegend?.Dispose();
            _miniXsLegend = null;
#else
            BindingOperations.ClearBinding(RunnerColorLegendText, TextBlock.TextProperty);
#endif
            PageRunnerEmptyState.Visibility = Visibility.Collapsed;   // the normal runners' log is back
            ApplyCustomReleaseButton();
            ApplySourceUninstallButton();
            PlacePageConsoles();
            SyncActionDock(LaunchActionDock);
            return;
        }

        var installed = PageRunnerInstalled(page);
        var busy = PageRunnerBusy(page);
        var running = PageRunnerRunning(page);
        var (exe, tag) = PageRunnerFiles(page);
        var idle = !busy && !running && _launchCts == null;
        var darner = IsNvidiaProfile(page);

        UpdateSourceButton.Visibility = Visibility.Collapsed;
        RunnerGithubButton.Visibility = Visibility.Collapsed;
        PageRunnerOpenButton.Visibility = IsMiniXs(page) ? Visibility.Visible : Visibility.Collapsed;   // MiniXS has a page; Darner's buttons are on its card
        DarnerActionDock.Visibility = darner ? Visibility.Visible : Visibility.Collapsed;
        if (darner) UpdateNvidiaButtons();
        PageRunnerCheckButton.Visibility = installed ? Visibility.Visible : Visibility.Collapsed;
        PageRunnerCheckButton.IsEnabled = idle;
        PageRunnerReleasesButton.Visibility = Visibility.Visible;
        PageRunnerNoteText.Visibility = Visibility.Collapsed;
        // Darner and ReVIctory run inside the launcher: while one runs, the primary button stops it.
        VodkaCheckButton.Visibility = Visibility.Collapsed;
        var stoppable = running && !IsFoxHound(page);
        LaunchButton.Content = stoppable ? "■  Stop Game" : installed ? "▶  Launch Game" : "Install";
        LaunchButton.IsEnabled = idle || stoppable;
        // Darner's Install goes to its page; FoxHound's and ReVIctory's opens their menu here (Install last / Install old).
        InstallButton.Content = darner ? "Install / Update" : "Install ▾";
        InstallButton.Tag = "\uE896";
        InstallButton.ToolTip = darner ? null
            : IsFoxHound(page) ? "Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included."
            : "Install last downloads the newest victory.exe. Install old lets you pick any release.";
        InstallButton.Visibility = installed ? Visibility.Visible : Visibility.Collapsed;   // not installed: the primary button installs
        InstallButton.IsEnabled = idle;
        var removable = darner ? OwnsRunnerExecutable(NvidiaExe, _config.LauncherInstalledDarnerExe)
            : fox ? !IsPlayerRunnerPath(FoxHoundRoot)
            : IsReVIctory(page) && OwnsRunnerExecutable(ReVIctoryExe, _config.LauncherInstalledReVIctoryExe);
        UninstallButton.Visibility = installed && removable && RunnerService.LinkedExe(page) == null
            ? Visibility.Visible : Visibility.Collapsed;
        UninstallButton.IsEnabled = idle;

        // One status line (installed path and release, update checks, downloads), shown live.
        if (darner)
        {
            // Its page fills that line in once the page has been shown; until then a short line of our own stands in.
#if AVALONIA
            _legendBinding?.Dispose();
            _legendBinding = RunnerColorLegendText.Bind(TextBlock.TextProperty, new Avalonia.Data.Binding(nameof(TextBlock.Text))
            {
                Source = NvidiaStatusText,
                Converter = new FallbackText(Localizer.T(installed ? "Installed" : "Not installed yet. Click Install."))
            });
#else
            RunnerColorLegendText.SetBinding(TextBlock.TextProperty, new Binding(nameof(TextBlock.Text))
            {
                Source = NvidiaStatusText,
                Converter = new FallbackText(Localizer.T(installed ? "Installed: {0}" : "Not installed yet. Click Install.").Replace("{0}", exe))
            });
#endif
        }
        else
        {
            RunnerColorLegendText.Text = IsFoxHound(page) ? FoxHoundStatus : ReVIctoryStatus;   // replaces Darner's binding
        }
        // Only a real version is worth a line; "not installed" is already said above and "unknown" says nothing.
        var hasVersion = installed && !string.IsNullOrWhiteSpace(tag);
        VersionText.Text = hasVersion ? "Emulator version: " + tag : "";
        VersionText.Visibility = hasVersion ? Visibility.Visible : Visibility.Collapsed;
        PageRunnerEmptyText.Text = Localizer.T("Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more).");
        PlacePageConsoles();
        SyncActionDock(LaunchActionDock);
        if (IsMiniXs(page)) MiniXsApplyLaunchUi(installed, idle);
        else RuntimeButton.Visibility = Visibility.Collapsed;
        if (running) SetStatus("Running...", "Accent.Light");
        else if (busy) SetStatus("Working...", "Accent.Light");
        else if (installed) SetStatus("Installed", "Status.SuccessVivid");
        else SetStatus("Not installed", "Text.StatusIdle");
    }

    private void ApplySourceUninstallButton()
    {
        UninstallButton.Visibility = Selected is { } profile && _runners.IsInstalled(profile) && HasRemovableBuild(profile)
            ? Visibility.Visible : Visibility.Collapsed;
        UninstallButton.IsEnabled = !Progress.IsIndeterminate && _launchCts == null;
    }

    /// <summary>
    /// Primary button of a page runner: Install when it is not installed, else start it. FoxHound opens its own
    /// window; Darner and ReVIctory start here, with their console in the log area, and the same button stops them.
    /// </summary>
    private void PageRunnerPrimary(RunnerProfile p)
    {
        if (!PageRunnerInstalled(p)) { PageRunnerInstall(p); return; }
        if (IsFoxHound(p)) { FoxHoundOpen_Click(this, new RoutedEventArgs()); return; }
        if (PageRunnerRunning(p))
        {
            if (IsNvidiaProfile(p)) NvidiaStop_Click(this, new RoutedEventArgs());
            else ReVIctoryStop_Click(this, new RoutedEventArgs());
            return;
        }
        if (IsNvidiaProfile(p)) NvidiaFramegen_Click(this, new RoutedEventArgs());
        else if (IsMiniXs(p)) MiniXsPlay_Click(this, new RoutedEventArgs());
        else ReVIctoryPlay_Click(this, new RoutedEventArgs());
    }

    /// <summary>
    /// Install of a page runner: the menu with Install last and Install old. Darner's is on its page, which opens
    /// first. FoxHound's and ReVIctory's opens on Launch, under the button that was clicked: the primary button while
    /// nothing is installed, else Install in the dock.
    /// </summary>
    private void PageRunnerInstall(RunnerProfile p)
    {
        if (!RequireGamePaths()) return;
        // The menu opens under a button: wait until the page it is on is laid out.
        Dispatcher.BeginInvoke(DispatcherPriority.Loaded, () =>
        {
            if (IsNvidiaProfile(p)) { NvidiaInstall_Click(this, new RoutedEventArgs()); return; }
            if (!ReferenceEquals(Selected, p)) return;   // another card was picked meanwhile: its buttons are not this runner's
            var menu = IsFoxHound(p) ? FoxHoundInstallMenu : IsMiniXs(p) ? MiniXsInstallMenu : ReVIctoryInstallMenu;
            menu.PlacementTarget = IsMiniXs(p) ? MiniXsInstallButton : InstallButton.IsVisible ? InstallButton : LaunchButton;
            menu.IsOpen = true;
        });
    }

    /// <summary>
    /// The gear on a page runner's card. Darner: its page, where its settings are. FoxHound: its settings pop-up.
    /// ReVIctory has no settings: its card is selected and its options menu (the gear on the banner) opens.
    /// </summary>
    private void OpenPageRunnerSettings(RunnerProfile p)
    {
        if (IsNvidiaProfile(p)) { NvidiaGameSettings_Click(this, new RoutedEventArgs()); return; }   // Darner has no page: its gear opens Game Settings
        if (IsFoxHound(p)) { FoxHoundSettings_Click(this, new RoutedEventArgs()); return; }
        // MiniXS has no settings of its own: the game it plays is the Game Executable in Settings.
        if (IsMiniXs(p)) { ShowGameSettings(); return; }
        RunnerBox.SelectedItem = p;   // shows its banner, and the gear the menu opens beside
        Dispatcher.BeginInvoke(DispatcherPriority.Loaded, () =>
        {
            if (IsReVIctory(Selected) && RunnerGearButton.IsVisible) ReVIctoryGearMenu.IsOpen = true;
        });
    }

    /// <summary>Shows the bound text, or the fallback while that text is still empty.</summary>
    private sealed class FallbackText(string fallback) : IValueConverter
    {
        public object Convert(object value, Type t, object p, System.Globalization.CultureInfo c) =>
            value is string s && s.Trim().Length > 0 ? s : fallback;
        public object ConvertBack(object value, Type t, object p, System.Globalization.CultureInfo c) =>
#if AVALONIA
            Avalonia.Data.BindingOperations.DoNothing;
#else
            Binding.DoNothing;
#endif
    }

    private void NvidiaGameSettings_Click(object sender, RoutedEventArgs e)
    {
        LoadNvidiaSettings();
        ShowSettingsDialog(NvSettingsExpander, "Darner", "Game Settings");
    }

    private void FoxHoundSettings_Click(object sender, RoutedEventArgs e)
    {
        LoadFoxSettings();
        ShowSettingsDialog(FoxSettingsExpander, "FoxHound", "Settings");
    }

    /// <summary>Opens a page's settings in a pop-up, as CNF's Game Settings does: the expander's controls move into the
    /// window while it is open and go back when it closes, so their handlers and saving stay the same.</summary>
    private void ShowSettingsDialog(Expander host, string runner, string title)
    {
        if (host.Content is not UIElement content) return;
        host.Content = null;
        var scroller = new ScrollViewer
        {
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            Padding = new Thickness(0, 0, 8, 0), Content = content
        };
        var heading = new TextBlock
        {
            Text = title, FontFamily = (FontFamily)FindResource("Font.Display"),
            FontSize = (double)FindResource("Type.Subtitle"), FontWeight = FontWeights.SemiBold, Foreground = Themed("Text.Heading")
        };
        var subtitle = new TextBlock
        {
            Text = runner, FontSize = (double)FindResource("Type.Small"), Foreground = Themed("Text.Muted"), Margin = new Thickness(0, 2, 0, 16)
        };
        var close = new Button { Content = "Close", Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(22, 8, 22, 8), IsCancel = true };
        var win = NewDialog($"{runner}: {Localizer.T(title)}", 980, 800);
        win.MinWidth = 700;
        win.MinHeight = 460;
        var grid = new Grid { Margin = new Thickness(24, 20, 20, 20) };
        for (var i = 0; i < 4; i++)
            grid.RowDefinitions.Add(new RowDefinition { Height = i == 2 ? new GridLength(1, GridUnitType.Star) : GridLength.Auto });
        grid.Children.Add(heading);
        Grid.SetRow(subtitle, 1); grid.Children.Add(subtitle);
        Grid.SetRow(scroller, 2); grid.Children.Add(scroller);
        var bar = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 14, 0, 0) };
        bar.Children.Add(close);
        Grid.SetRow(bar, 3); grid.Children.Add(bar);
        win.Content = grid;
        close.Click += (_, _) => win.Close();
        win.Closed += (_, _) => { scroller.Content = null; host.Content = content; };
        win.ShowDialog();
    }

    /// <summary>The state pill on a runner page's banner (as on Launch and CNF): a short state, its colour in the dot.</summary>
    private static void SetPagePill(TextBlock pill, Ellipse dot, Ellipse lineDot,
                                    bool running, bool busy, bool installed)
    {
        var (text, key) = running ? ("Running...", "Accent.Light")
            : busy ? ("Working...", "Accent.Light")
            : installed ? ("Installed", "Status.SuccessVivid")
            : ("Not installed", "Text.StatusIdle");
        pill.Text = text;
        dot.SetResourceReference(Avalonia.Controls.Shapes.Shape.FillProperty, key);
        lineDot.SetResourceReference(Avalonia.Controls.Shapes.Shape.FillProperty, key);
    }

    private bool _checkingChannel;

    /// <summary>A failed check must not clear a pending update or restore the old card's buttons.</summary>
    private async void VodkaCheck_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is { } bogdy && IsBogdy(bogdy)) { await BogdyCheckAsync(); return; }
        if (Selected is not { } profile || !RunnerService.IsChannelRunner(profile)
            || _checkingChannel || Progress.IsIndeterminate || _launchCts != null) return;
        _checkingChannel = true;
        SyncGitCheckButton();
        try
        {
            var dir = RunnerService.SourceDir(profile);
            if (!RunnerService.HasSource(profile))
            {
                Log($"{profile.Name}: install the source before checking for updates.");
                return;
            }
            var state = VodkaSource.ReadState(dir);
            if (state.Channel != VodkaSource.Stable)
            {
                Log($"{profile.Name}: Check for updates looks at the Stable release only. The installed source is not Stable.");
                return;
            }
            var request = ++_refreshCounter;
            var status = await _runners.CheckForUpdateAsync(profile);
            if (request != _refreshCounter || Selected != profile || Progress.IsIndeterminate || _launchCts != null
                || dir != RunnerService.SourceDir(profile) || state != VodkaSource.ReadState(dir)) return;
            if (status is not (UpdateStatus.UpToDate or UpdateStatus.UpdateAvailable))
            {
                if (RunnerInstalled(profile)) SyncCardInstallState(profile, installed: true);
                SetStatus("Could not check for updates", "Text.StatusIdle");
                Log($"{profile.Name}: could not check for updates.");
                return;
            }
            var newer = status == UpdateStatus.UpdateAvailable;
            profile.HealthState = newer || VodkaBuildPending(profile) ? RunnerHealthState.UpdateAvailable
                : RunnerInstalled(profile) ? RunnerHealthState.UpToDate : RunnerHealthState.NotInstalled;
            if (newer) SetStatus("New update available", "Status.WarningVivid");
            else if (VodkaBuildPending(profile)) SetStatus("Source newer than build", "Status.WarningVivid");
            else SetStatus("Up to date", "Status.SuccessVivid");
            Log(newer ? $"{profile.Name}: a newer version is available. Use Update Source to update."
                : $"{profile.Name}: no update.");
            UpdateRunnerLegendAndButtons(profile);
            UpdateCnfCards();
        }
        catch (Exception ex) { Log("ERROR: " + ex.Message); }
        finally
        {
            _checkingChannel = false;
            SyncGitCheckButton();
        }
    }

    private static void SyncActionDock(Border dock)
    {
        var any = dock.Child is Panel panel && panel.Children.OfType<UIElement>().Any(c => c.Visibility == Visibility.Visible);
        dock.Visibility = any ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <summary>Check for updates on Launch: the runner's own check (the answer shows in the status line under the name).</summary>
    private void PageRunnerCheck_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is { IsPageRunner: false })
        {
            // A git runner: the same check as when its card is selected; the answer shows in the pill.
            // A Custom Runner also reads its GitHub releases again and compares the installed one with the latest.
            if (!Progress.IsIndeterminate && _launchCts == null)
                _ = Selected is { IsCustom: true } custom ? CheckCustomRunnerAsync(custom) : RefreshVersionAsync();
            return;
        }
        if (Selected is not { IsPageRunner: true } p) return;
        if (IsNvidiaProfile(p)) NvidiaCheck_Click(sender, e);
        else if (IsFoxHound(p)) FoxHoundCheck_Click(sender, e);
        else if (IsMiniXs(p)) MiniXsCheck_Click(sender, e);
        else ReVIctoryCheck_Click(sender, e);
    }

    /// <summary>Releases page on Launch: where the runner's releases are published.</summary>
    private void PageRunnerReleases_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { IsPageRunner: true } p) return;
        if (IsFoxHound(p)) { FoxHoundReleases_Click(sender, e); return; }
        if (!IsNvidiaProfile(p)) { ReVIctoryReleases_Click(sender, e); return; }
        NvidiaReleases_Click(sender, e);
    }

    /// <summary>Darner's releases page.</summary>
    private void NvidiaReleases_Click(object sender, RoutedEventArgs e)
    {
        try { AmericasLauncher.Services.ExternalLink.Open($"{NvidiaSite}/{NvidiaRepo}/releases"); } catch { }
    }

    // ---- Page runner consoles on Launch --------------------------------------------------------------------------

    private Border? _nvidiaConsoleHome;

    /// <summary>
    /// What the log area of Launch shows for a page runner. Darner's console (its log and input line) lives on its
    /// page: while Darner is selected on Launch, the same control is moved into Launch's log area, and it goes back
    /// when the page itself is shown, so nothing about the log or the input changes, only where it is drawn.
    /// ReVIctory's console is part of Launch and shows while ReVIctory is selected. FoxHound runs in its own window
    /// and has no log: a line says so.
    /// </summary>
    private void PlacePageConsoles()
    {
        if (PageRunnerConsoleHost == null || NvidiaConsole == null || ReVIctoryConsoleHost == null) return;
        _nvidiaConsoleHome ??= NvidiaConsole.Parent as Border;
        if (_nvidiaConsoleHome == null) return;

        var page = Selected is { IsPageRunner: true } sp ? sp : null;
        var darnerOnLaunch = LaunchView.Visibility == Visibility.Visible && page != null && IsNvidiaProfile(page);
        var moved = ReferenceEquals(NvidiaConsole.Parent, PageRunnerConsoleHost);
        if (darnerOnLaunch && !moved)
        {
            _nvidiaConsoleHome.Child = null;
            PageRunnerConsoleHost.Child = NvidiaConsole;
        }
        else if (!darnerOnLaunch && moved)
        {
            PageRunnerConsoleHost.Child = null;
            _nvidiaConsoleHome.Child = NvidiaConsole;
        }

        PageRunnerConsoleHost.Visibility = darnerOnLaunch ? Visibility.Visible : Visibility.Collapsed;
        ReVIctoryConsoleHost.Visibility = IsReVIctory(page) ? Visibility.Visible : Visibility.Collapsed;
        PageRunnerEmptyState.Visibility = IsFoxHound(page) ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <summary>Open page on Launch: Darner's own page.</summary>
    private void PageRunnerOpen_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } p) return;   // Darner has no page of its own: its buttons are on its card
    }

    // ---- Favourites ----------------------------------------------------------------------------------------------

    private void ToggleFavorite_Click(object sender, RoutedEventArgs e)
    {
        e.Handled = true;   // not a click on the card
        if (sender is not Button { Tag: RunnerProfile profile }) return;

        var nowFavorite = !_config.FavoriteRunnerIds.Contains(profile.Id, StringComparer.OrdinalIgnoreCase);
        _config.FavoriteRunnerIds.RemoveAll(x => SameId(x, profile.Id));
        if (nowFavorite) _config.FavoriteRunnerIds.Add(profile.Id);
        _configService.Save(_config);

        RebuildLaunchList();   // keeps the selection
        Dispatcher.BeginInvoke(DispatcherPriority.Loaded, () =>
        {
#if AVALONIA
            if (RunnerBox.ContainerFromItem(profile) is not { } container) return;
#else
            if (RunnerBox.ItemContainerGenerator.ContainerFromItem(profile) is not DependencyObject container) return;
#endif
            if (FindByName<Button>(container, "StarButton") is not { } star) return;
            star.Focus();   // the card was rebuilt: keep keyboard and controller focus on its star
            if (nowFavorite) PopStar(star);
        });
    }

#if AVALONIA
    private IDisposable? _legendBinding;
#endif

#if AVALONIA
    /// <summary>As on Larp Based: a click on a runner's card also looks for updates, also on the one already shown.</summary>
    private void RunnerBox_CardClicked(object? sender, PointerPressedEventArgs e)
    {
        if (e.ClickCount != 1 || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        Dispatcher.UIThread.Post(RunnerOpened, DispatcherPriority.Background);   // also the card already selected
        for (var d = e.Source as Visual; d != null && d != RunnerBox; d = Avalonia.VisualTree.VisualExtensions.GetVisualParent(d))
        {
            if (d is Button) return;   // the star and the card's other buttons
            if (d is ListBoxItem { DataContext: RunnerProfile { IsAddItem: false } profile })
            {
                var shown = profile == Selected;
                Dispatcher.UIThread.Post(() =>
                {
                    // Selecting a runner built from source already checks it; the others are checked here.
                    if (Selected == profile && (shown || profile.IsPageRunner)) ClickCheckForUpdates();
                }, DispatcherPriority.Background);
                return;
            }
        }
    }
#else
    /// <summary>As on Larp Based: a click on a runner's card also looks for updates, also on the one already shown.</summary>
    private void RunnerBox_CardClicked(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (e.ClickCount != 1) return;   // the second click of a double-click is not another request
        Dispatcher.BeginInvoke(RunnerOpened, DispatcherPriority.Background);   // also the card already selected
        for (var d = e.OriginalSource as DependencyObject; d != null && d != RunnerBox;
             d = d is Visual ? VisualTreeHelper.GetParent(d) : LogicalTreeHelper.GetParent(d))
        {
            if (d is Primitives.ButtonBase) return;   // the star and the card's other buttons
            if (d is ListBoxItem { DataContext: RunnerProfile { IsAddItem: false } profile })
            {
                var shown = profile == Selected;
                Dispatcher.BeginInvoke(() =>
                {
                    // Selecting a runner built from source already checks it; the others are checked here.
                    if (Selected == profile && (shown || profile.IsPageRunner)) ClickCheckForUpdates();
                }, DispatcherPriority.Background);
                return;
            }
        }
    }
#endif

    /// <summary>Presses the shown runner's own "Check for updates", only when the player could press it now.</summary>
    private void ClickCheckForUpdates()
    {
        if (Selected is not { } p) return;
        // Downloaded runners are looked up whether installed or not, as on Larp Based; never while one is working.
        if (p.IsPageRunner)
        {
            if (!PageRunnerBusy(p)) PageRunnerCheck_Click(this, new RoutedEventArgs());
            return;
        }
        var button = RunnerService.IsChannelRunner(p) || IsBogdy(p) ? VodkaCheckButton : PageRunnerCheckButton;
        if (button is { IsEnabled: true, Visibility: Visibility.Visible })
#if AVALONIA
            button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
#else
            button.RaiseEvent(new RoutedEventArgs(Primitives.ButtonBase.ClickEvent));
#endif
    }

    private string? _revealedRunnerId;

    /// <summary>The banner's words rise and fade in when another runner is shown, on Launch and on Larp Based alike
    /// (skipped when Windows animations are off).</summary>
    private static void RevealBannerText(FrameworkElement text)
    {
        if (!SystemParameters.ClientAreaAnimation) return;
        var shift = new TranslateTransform(0, 10);
        text.RenderTransform = shift;
#if AVALONIA
        Anim.Run(text, OpacityProperty, 0, 1, 220);
        Anim.Run(shift, TranslateTransform.YProperty, 10, 0, 220);
#else
        var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
        var time = TimeSpan.FromMilliseconds(220);
        text.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, time) { EasingFunction = ease });
        shift.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(10, 0, time) { EasingFunction = ease });
#endif
    }

    /// <summary>A short scale pop on the star that was just filled (skipped when Windows animations are off).</summary>
    private static void PopStar(FrameworkElement star)
    {
        if (!SystemParameters.ClientAreaAnimation) return;
#if AVALONIA
        var scale = new ScaleTransform(1, 1);
        star.RenderTransformOrigin = RelativePoint.Center;
        star.RenderTransform = scale;
        foreach (var axis in new[] { ScaleTransform.ScaleXProperty, ScaleTransform.ScaleYProperty })
            scale.SetValue(axis, 1.3);
        DispatcherTimer.RunOnce(() =>
        {
            scale.Transitions =
            [
                new Avalonia.Animation.DoubleTransition { Property = ScaleTransform.ScaleXProperty, Duration = TimeSpan.FromMilliseconds(110) },
                new Avalonia.Animation.DoubleTransition { Property = ScaleTransform.ScaleYProperty, Duration = TimeSpan.FromMilliseconds(110) }
            ];
            scale.ScaleX = scale.ScaleY = 1;
        }, TimeSpan.FromMilliseconds(90));
#else
        var scale = new ScaleTransform(1, 1);
        star.RenderTransformOrigin = new Point(0.5, 0.5);
        star.RenderTransform = scale;
        var pop = new DoubleAnimationUsingKeyFrames();
        pop.KeyFrames.Add(new EasingDoubleKeyFrame(1.0, KeyTime.FromTimeSpan(TimeSpan.Zero)));
        pop.KeyFrames.Add(new EasingDoubleKeyFrame(1.3, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(90)), new CubicEase { EasingMode = EasingMode.EaseOut }));
        pop.KeyFrames.Add(new EasingDoubleKeyFrame(1.0, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(200)), new CubicEase { EasingMode = EasingMode.EaseInOut }));
        scale.BeginAnimation(ScaleTransform.ScaleXProperty, pop);
        scale.BeginAnimation(ScaleTransform.ScaleYProperty, pop);
#endif
    }

    private static T? FindByName<T>(DependencyObject root, string name) where T : FrameworkElement
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            if (child is T fe && fe.Name == name) return fe;
            if (FindByName<T>(child, name) is { } found) return found;
        }
        return null;
    }
}
