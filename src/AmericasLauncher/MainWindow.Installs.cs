// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

// Where each runner is, shown under its own Play button: the location bar, using a copy that is already on the PC,
// searching the PC for copies, and dropping a folder onto the window.
public partial class MainWindow
{
    private enum SpotState { NotInstalled, SourceOnly, Installed, Linked, LinkBroken }

    /// <summary>One runner's place on disk and what can be done with it.</summary>
    private sealed record Spot(string RunnerId, string Name, string Folder, SpotState State, Action? Use, Action? Unlink,
        IReadOnlyList<(string Text, Action Run)> More);

    private Dictionary<string, string> RunnerRepositories() =>
        _profiles.Where(profile => !string.IsNullOrWhiteSpace(profile.GitUrl))
            .ToDictionary(profile => profile.Id, profile => profile.GitUrl);

    private bool InstallsBusy =>
        _switchingSaves || RunnerOperationInProgress || _cnfRunning || _darnerRunning || _darnerBusy
        || _reviRunning || _reviBusy || _mxRunning || _foxBusy || _vodkaMoving;

    private bool CanChangeInstall()
    {
        if (!InstallsBusy) return true;
        LocBox.Show("Wait for the current operation or game to finish before changing the folder.", "AmericasLauncher",
            MessageBoxButton.OK, MessageBoxImage.Information);
        return false;
    }

    // Txt (dialogs) has space under it; these lines sit close together.
    private static TextBlock Label(string text, double size, string color)
    {
        var block = Txt(text, size, color);
        block.Margin = new Thickness();
        return block;
    }

    private static TextBlock Bold(TextBlock block)
    {
        block.FontWeight = FontWeights.SemiBold;
        return block;
    }

    /// <summary>Folders the player brought: every delete and clean-up tool has to leave them alone.</summary>
    private IEnumerable<string> LinkedFolders() =>
        RunnerService.Linked.Values.Select(InstallFinder.RootOf)
            .Concat([MiniXsService.LinkedDir, FoxHoundFolderOverride, CnfFolderOverride, CnfCommunityFolderOverride,
                CnfAmdFolderOverride, _config.CnfTag == "manual" ? CnfDefaultFolder : "",
                _config.CnfCommunityTag == "manual" ? CnfCommunityDefaultFolder : "",
                _config.CnfAmdTag == "manual" ? CnfAmdDefaultFolder : ""])
            .Concat(_config.PlayerRunnerFolders).Where(f => !string.IsNullOrWhiteSpace(f));

    private void RememberPlayerRunnerFolder(string folder)
    {
        if (!_config.PlayerRunnerFolders.Contains(folder, StringComparer.OrdinalIgnoreCase))
            _config.PlayerRunnerFolders.Add(folder);
    }

    // ---- The location bar -----------------------------------------------------------------------------------------

    private void RefreshLocationBars()
    {
        if (LaunchLocationBar == null || CnfLocationBar == null || DarnerLocationBar == null) return;
        FillLocationBar(LaunchLocationBar, SelectedProfile is { } profile ? SpotOf(profile) : null);
        _cnfBarShown = null;
        RefreshCnfLocationBar();
        FillLocationBar(DarnerLocationBar, _runnerRegistry.FindProfile(RunnerIds.Darner) is { } darner ? SpotOf(darner) : null);
    }

    private (string, string, SpotState, int)? _cnfBarShown;

    /// <summary>The bar of the CNF page belongs to the version that is shown: it is filled again whenever that version,
    /// its folder or its state changes, and left alone otherwise, so an open menu stays open.</summary>
    private void RefreshCnfLocationBar()
    {
        if (CnfLocationBar == null) return;
        var spot = CnfSpot(CnfActive);
        var shown = (spot.RunnerId, spot.Folder, spot.State, spot.More.Count);
        if (shown == _cnfBarShown) return;
        FillLocationBar(CnfLocationBar, spot);
        _cnfBarShown = shown;
    }

    private Spot SpotOf(RunnerProfile profile)
    {
        var definition = profile.Definition;
        if (definition.Cnf is { } runner) return CnfSpot(runner);
        if (definition.Id == RunnerIds.Tequila) return TequilaSpot();
        if (definition.ExistingInstallation.Kind == ExistingInstallationKind.Folder)
        {
            var page = GetPageRunnerActions(profile);
            return FolderSpot(profile, page, page.Folders!);
        }

        var installed = _runners.IsInstalled(profile);
        if (definition.ExistingInstallation.Kind == ExistingInstallationKind.None)
            return new Spot(profile.Id, profile.DisplayName, RunnerService.RunDir(profile),
                installed ? SpotState.Installed : SpotState.NotInstalled, null, null, []);

        // A linked executable belongs to the player. Unlinking only removes its path.
        var link = RunnerService.LinkedExe(profile);
        var folder = link == null && definition.DefaultInstallationMethod == InstallationKind.GitHubRelease
            ? RunnerService.ReleaseDir(profile) : RunnerService.RunDir(profile);
        var state = InstallationState(installed, link != null);
        if (state == SpotState.NotInstalled && RunnerService.HasSource(profile)) state = SpotState.SourceOnly;
        return new Spot(profile.Id, profile.DisplayName, folder, state,
            () => Pick(profile.Id, profile.DisplayName, link ?? ""),
            link != null ? () => SetLinkedRunner(profile, null) : null,
            GetDataFolderActions(profile));
    }

    private static SpotState InstallationState(bool installed, bool linked)
    {
        if (linked) return installed ? SpotState.Linked : SpotState.LinkBroken;
        return installed ? SpotState.Installed : SpotState.NotInstalled;
    }

    private Spot FolderSpot(RunnerProfile profile, PageRunnerActions page, RunnerFolderActions folders)
    {
        var installed = page.IsInstalled();
        var linked = folders.IsLinked?.Invoke() == true;
        var more = folders.ExtraActions?.Invoke() ?? [];
        if (installed && !linked) more.Insert(0, (folders.MoveLabel, folders.Move));
        return new Spot(profile.Id, profile.DisplayName, folders.GetFolder(), InstallationState(installed, linked),
            () => Pick(profile.Id, profile.DisplayName, folders.GetFolder()), linked ? folders.Unlink : null, more);
    }

    private Spot CnfSpot(CnfRunner runner)
    {
        var folder = CnfFolderFor(runner);
        var installed = CnfFilesPresentIn(folder);
        var state = installed ? SpotState.Installed : SpotState.NotInstalled;
        var id = RunnerRegistry.CnfId(runner);
        // Gimzzy reads its files from one fixed folder. There is nothing to choose.
        if (RunnerRegistry.GetCnfDefinition(runner).ExistingInstallation.Kind == ExistingInstallationKind.None)
            return new Spot(id, CnfDisplayName(runner), folder, state, null, null, []);

        var more = new List<(string, Action)>();
        if (installed) more.Add(("Move folder…", () =>
        {
            if (TryOpenCnfCard(runner)) CnfMoveFolder_Click(this, new RoutedEventArgs());
        }));
        if (!folder.Equals(CnfDefaultFolderOf(runner), StringComparison.OrdinalIgnoreCase))
            more.Add(("Use the launcher's own folder", () => ResetCnfFolder(runner)));
        var name = CnfDisplayName(runner);
        return new Spot(id, name, folder, state, () => Pick(id, name, folder), null, more);
    }

    /// <summary>Vodka keeps saves, cache and mods apart from the runner: that folder has its own entries.</summary>
    private List<(string, Action)> GetDataFolderActions(RunnerProfile profile)
    {
        if (RunnerService.SeparateDataRoot(profile) is not { } root) return [];
        // Only Vodka supports moving its data folder. The other runners keep a fixed path.
        if (profile.Definition.Id != RunnerIds.Vodka) return [("Open saves and mods folder", () => Reveal(root))];
        var more = new List<(string, Action)>
        {
            ("Open saves and mods folder", () => Reveal(RunnerService.VodkaRootDirectory)),
            ("Use another saves folder…", AddVodkaFolder),
            ("Move runner folder…", MoveVodkaFolder),
        };
        if (!string.IsNullOrWhiteSpace(RunnerService.VodkaRoot)) more.Add(("Reset saves folder", ResetVodkaFolder));
        return more;
    }

    private void FillLocationBar(Border host, Spot? spot)
    {
        // Gimzzy with nothing installed has neither a folder to show nor one to choose.
        if (spot == null || spot is { Use: null, State: SpotState.NotInstalled })
        {
            host.Visibility = Visibility.Collapsed;
            return;
        }
        host.Visibility = Visibility.Visible;

        var (glyph, tint, caption, detail) = spot.State switch
        {
            SpotState.Linked => ("", "Accent.Light", "Using your copy", spot.Folder),
            SpotState.LinkBroken => ("", "Status.Attention", "Your copy is no longer there", spot.Folder),
            SpotState.Installed => ("", "Text.Secondary", "Installed in", spot.Folder),
            SpotState.SourceOnly => ("", "Text.Secondary", "Source downloaded, not built", spot.Folder),
            _ => ("", "Accent.Light", "Already have it?", "Use the copy on your PC instead of downloading it again.")
        };

        var iconGlyph = ThemeBrushes.Bind(new TextBlock
        {
            Text = glyph, FontFamily = (FontFamily)FindResource("Font.Icon"), FontSize = 16,
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
        }, TextBlock.ForegroundProperty, tint);
        var icon = ThemeBrushes.Bind(new Border
        {
            Width = 36, Height = 36, CornerRadius = new CornerRadius(10),
            Margin = new Thickness(0, 0, 12, 0), VerticalAlignment = VerticalAlignment.Center,
            Child = iconGlyph
        }, Border.BackgroundProperty, "Surface.Elevated");
        var text = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 12, 0) };
        text.Children.Add(ThemeBrushes.Bind(Label(Localizer.T(caption), 12, "Text.Tertiary"), TextBlock.ForegroundProperty, "Text.Tertiary"));
        if (spot.State == SpotState.NotInstalled) text.Children.Add(ThemeBrushes.Bind(Label(Localizer.T(detail), 13, "Text.Primary"), TextBlock.ForegroundProperty, "Text.Primary"));
        else text.Children.Add(new Controls.PathChip { Text = detail, Margin = new Thickness(0, 4, 0, 0) });

        var actions = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };
        Button Action(string label, string icon16, Action run, bool accent = false)
        {
            var b = new Button { Content = Localizer.T(label), Tag = icon16, Style = (Style)FindResource("DockButton") };
            if (accent)
            {
                b.SetResourceReference(Control.BackgroundProperty, "Accent.Blue");
                b.SetResourceReference(Control.ForegroundProperty, "Text.OnAccent");
            }
            b.Click += (_, _) => run();
            actions.Children.Add(b);
            return b;
        }

        var missing = spot.State is SpotState.NotInstalled or SpotState.LinkBroken;
        if (missing && spot.Use != null)
        {
            Action("Find it for me", "", () => ShowFindInstalls(spot.RunnerId), accent: true);
            Action("Choose folder", "", spot.Use);
        }
        else if (Directory.Exists(spot.Folder))
            Action("Open", "", () => Reveal(spot.Folder));

        var menu = new List<(string Text, Action Run)>();
        if (!missing && spot.Use != null)
        {
            menu.Add(("Use a different copy…", spot.Use));
            menu.Add(("Search this PC…", () => ShowFindInstalls(spot.RunnerId)));
        }
        if (spot.Unlink != null) menu.Add(("Stop using this copy", spot.Unlink));
        menu.AddRange(spot.More);
        Popup? popup = null;
        if (menu.Count > 0)
        {
            var more = Action("Manage", "\uE712", () => { });
            var items = new StackPanel { MinWidth = 220 };
#if AVALONIA
            popup = new Popup { PlacementTarget = more, Placement = PlacementMode.Bottom, IsLightDismissEnabled = true };
#else
            popup = new Popup { PlacementTarget = more, Placement = PlacementMode.Bottom, StaysOpen = false, AllowsTransparency = true };
#endif
            foreach (var (label, run) in menu)
            {
                var item = new Button { Content = Localizer.T(label), Style = (Style)FindResource("MenuItemButton") };
                item.Click += (_, _) => { popup.IsOpen = false; run(); };
                items.Children.Add(item);
            }
            popup.Child = new Border { Style = (Style)FindResource("MenuSurface"), Child = items };
            more.Click += (_, _) => popup.IsOpen = true;
        }

        var grid = new Grid();
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(text, 1);
        Grid.SetColumn(actions, 2);
        grid.Children.Add(icon);
        grid.Children.Add(text);
        grid.Children.Add(actions);
        if (popup != null) grid.Children.Add(popup);

        // In a narrow window the buttons move under the text instead of squeezing it into a column.
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.SizeChanged += (_, e) =>
        {
            var narrow = e.NewSize.Width < 560;
            Grid.SetRow(actions, narrow ? 1 : 0);
            Grid.SetColumn(actions, narrow ? 1 : 2);
            Grid.SetColumnSpan(actions, narrow ? 2 : 1);
            actions.Margin = new Thickness(narrow ? -10 : 0, narrow ? 4 : 0, 0, 0);
        };
        host.Child = grid;
    }

    private static void Reveal(string folder)
    {
        if (Directory.Exists(folder)) OpenFolder(folder);
        else LocBox.Show("That folder is gone.", "AmericasLauncher", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    // ---- Using a copy that is already there ------------------------------------------------------------------------

    /// <summary>The player picks a folder for one runner; the runner's files must be in it (or one level below).</summary>
    private void Pick(string runnerId, string name, string current)
    {
        var isCnf = RunnerRegistry.CnfFromId(runnerId) != null;
        if (!CanChangeInstall() || (isCnf && !CanChangeCnfFolder())) return;
        var start = Directory.Exists(current) ? current : Path.GetDirectoryName(current) ?? "";
        var title = isCnf ? "Choose the CNF-Larp folder" : string.Format(Localizer.T("Choose the folder that has {0}"), name);
        var folder = PickFolder(title, start);
        if (folder == null) return;
        switch (_installationMatcher.SelectFolder(runnerId, folder, RunnerRepositories()))
        {
            case FolderSelection.Match match:
                _ = Adopt(match.Install);
                break;
            case FolderSelection.Destination destination:
                if (_installationMatcher.CanUseDestination(runnerId, destination.Folder))
                    UseRunnerFolder(runnerId, destination.Folder);
                break;
            case FolderSelection.ChooseProgram choice:
                if (ChooseProgram(name, choice.Programs) is { } exe)
                    _ = Adopt(new FoundInstall(runnerId, InstallFinder.RootOf(exe), exe));
                break;
            case FolderSelection.Incompatible:
                LocBox.Show(string.Format(Localizer.T("The build in this folder cannot be used with {0}. Choose another folder."), name),
                    name, MessageBoxButton.OK, MessageBoxImage.Warning);
                break;
            case FolderSelection.NotFound:
                var reason = isCnf
                    ? Localizer.T(@"Choose the CNF-Larp folder containing bin\larp.exe and either series-s.cmd or series-x.cmd.")
                    : string.Format(Localizer.T("{0} is not in that folder. Pick the folder that holds its .exe."), name);
                LocBox.Show(reason, name, MessageBoxButton.OK, MessageBoxImage.Warning);
                break;
        }
    }

    /// <summary>
    /// A custom runner's .exe can have a name the launcher does not expect: the player confirms the only one, or picks
    /// one of several. Null when cancelled.
    /// </summary>
    private string? ChooseProgram(string name, IReadOnlyList<string> programs)
    {
        if (programs is [var only])
            return LocBox.Show(string.Format(Localizer.T("Use this folder for {0}?"), name) + "\n\n" + only, name,
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes ? only : null;
        var dialog = new OpenFileDialog
        {
            Title = name, Filter = "*.exe|*.exe", InitialDirectory = Path.GetDirectoryName(programs[0])
        };
        return dialog.ShowDialog(this) == true ? dialog.FileName : null;
    }

    /// <summary>Makes the launcher run the install. Nothing on disk is changed (CNF-Larp asks before a rename).</summary>
    private async Task<bool> Adopt(FoundInstall found)
    {
        if (!CanChangeInstall()) return false;
        if (found.RunnerId == null)
        {
            if (ChooseInstallRunner(found) is not { } slot) return false;
            found = found with { RunnerId = slot };
        }
        if (!_installationMatcher.CanAdopt(found)) return false;
        if (RunnerRegistry.CnfFromId(found.RunnerId) is { } runner)
        {
            // CNF setup writes to the selected card's console.
            if (!TryOpenCnfCard(runner) || !await AdoptCnfFolder(found.Folder)) return false;
            RefreshLocationBars();
            return true;
        }

        if (_runnerRegistry.FindProfile(found.RunnerId) is not { } profile) return false;
        if (profile.Definition.ExistingInstallation.Kind == ExistingInstallationKind.Folder)
            return UseRunnerFolder(profile.Definition.Id, found.Folder);
        SetLinkedRunner(profile, found.Exe);
        return true;
    }

    private bool UseRunnerFolder(string runnerId, string folder)
    {
        if (!CanChangeInstall() || !_pageRunnerActions.TryGetValue(runnerId, out var page) || page.Folders == null)
            return false;
        page.Folders.Use(folder);
        RefreshLocationBars();
        return true;
    }

    private void SetLinkedRunner(RunnerProfile profile, string? exe)
    {
        if (!CanChangeInstall()) return;
        if (exe == null) RunnerService.Linked.Remove(profile.Id);
        else RunnerService.Linked[profile.Id] = exe;
        _config.LinkedRunners = new Dictionary<string, string>(RunnerService.Linked);
        _configService.Save(_config);

        var installed = _runners.IsInstalled(profile);
        profile.HealthState = installed ? RunnerHealthState.Installed : RunnerHealthState.NotInstalled;
        if (SelectedProfile?.Id == profile.Id)
        {
            UpdateRunnerLegendAndButtons(profile);
            _ = RefreshVersionAsync();
        }
        if (QuickPlayProfile == profile)
        {
            _quickPlayUpdateReady = false;
            OneClickStatusText.Text = "";
            UpdateOneClickState();
        }
        LoadLaunchOptionsEditor();
        _ = CheckAllRunnersHealthAsync();
        RefreshLocationBars();
    }

    /// <summary>The player's own copy is run as it is: the download, build and update actions do not apply to it.</summary>
    private void HideLinkedActions(RunnerProfile? profile)
    {
        if (profile == null || RunnerService.LinkedExe(profile) == null) return;
        InstallButton.Visibility = Visibility.Collapsed;
        UpdateSourceButton.Visibility = Visibility.Collapsed;
        RunnerCheckButton.Visibility = Visibility.Collapsed;
        VodkaBuildDot.Visibility = Visibility.Collapsed;
        VersionText.Visibility = Visibility.Collapsed;   // the launcher cannot tell which version a copy is
        SyncActionDock(LaunchActionDock);   // nothing left in it: the dock itself goes
    }

    /// <summary>Ask the player to identify a build shared by several runners.</summary>
    private string? ChooseInstallRunner(FoundInstall found)
    {
        var win = NewDialog(Localizer.T("Which runner is this?"), 520, 420);
        win.SizeToContent = SizeToContent.Height;
        string? chosen = null;
        var stack = new StackPanel();
        var isCnf = found.IsCnf;
        if (isCnf && InstallFinder.Describe(found.Folder) is { Length: > 0 } build)
            stack.Children.Add(Bold(Label(build, 14, "Text.Heading")));
        var note = Label(isCnf
            ? Localizer.T("The launcher does not know this build. Choose the page that should run it. Install or Update on that page would replace its files, and the launcher asks before it does.")
            : Localizer.T("Choose the runner that should use this executable."), 13, "Text.Secondary");
        note.Margin = new Thickness(0, 6, 0, 14);
        stack.Children.Add(note);
        foreach (var id in _installationMatcher.Choices(found))
        {
            var button = new Button
            {
                Content = _runnerRegistry.DisplayName(id), Style = (Style)FindResource("SecondaryButton"),
                HorizontalContentAlignment = HorizontalAlignment.Left, Padding = new Thickness(14, 9, 14, 9), Margin = new Thickness(0, 0, 0, 6)
            };
            button.Click += (_, _) => { chosen = id; win.Close(); };
            stack.Children.Add(button);
        }
        var cancel = new Button { Content = Localizer.T("Cancel"), Style = (Style)FindResource("SecondaryButton"), MinWidth = 96, IsCancel = true };
        win.Content = DialogLayout(new UIElement[] { stack }, cancel);
        win.ShowDialog();
        return chosen;
    }

    // ---- Search this PC -------------------------------------------------------------------------------------------

    private string InstallName(FoundInstall install)
    {
        if (install.RunnerId != null) return _runnerRegistry.DisplayName(install.RunnerId);
        if (install.IsCnf) return Localizer.T("Larp build (not recognised)");
        return Path.GetFileName(install.Exe).Equals("victory.exe", StringComparison.OrdinalIgnoreCase)
            ? Localizer.T("VIctory build (not recognised)") : Path.GetFileName(install.Exe);
    }

    private bool InUse(FoundInstall install)
    {
        if (install.RunnerId == null)
            return _installationMatcher.Choices(install).Any(id => InUse(install with { RunnerId = id }));

        if (RunnerRegistry.CnfFromId(install.RunnerId) is { } runner)
            return Path.TrimEndingDirectorySeparator(CnfFolderFor(runner)).Equals(
                Path.TrimEndingDirectorySeparator(install.Folder), StringComparison.OrdinalIgnoreCase);

        // A checkout can hold both a standalone executable and a target/release build.
        // Compare the actual file so linking one does not hide the other.
        if (_runnerRegistry.FindProfile(install.RunnerId) is not { } profile) return false;
        var current = _pageRunnerActions.TryGetValue(profile.Id, out var page)
            ? page.GetExecutablePath() : RunnerService.ExePath(profile);
        return current.Equals(install.Exe, StringComparison.OrdinalIgnoreCase);
    }

    private string UnsupportedInstallMessage(FoundInstall install)
    {
        if (install.RunnerId == RunnerIds.Bogdy)
            return string.Format(Localizer.T("{0} was detected. To use this runner, install it from its card on Launch Game. External folders are not supported."),
                InstallName(install));

        return Localizer.T("None of the configured runners can use this build.");
    }

    /// <summary>Searches the fixed drives and lists what is found as it is found. <paramref name="first"/> is shown on top.</summary>
    private void ShowFindInstalls(string? first = null)
    {
        if (!CanChangeInstall()) return;
        var win = NewDialog(Localizer.T("Installs on this PC"), 680, 520);
        var status = Label(Localizer.T("Searching your drives…"), 13, "Text.Secondary");
        status.TextWrapping = TextWrapping.NoWrap;
        status.TextTrimming = TextTrimming.CharacterEllipsis;
        var bar = new ProgressBar { IsIndeterminate = true, Height = 4, Margin = new Thickness(0, 8, 0, 0) };
        var list = new StackPanel();
        var seen = new HashSet<(string, string)>();
        var repositories = RunnerRepositories();

        void Add(FoundInstall install)
        {
            install = _installationMatcher.Resolve(install, first);
            if (!seen.Add((install.RunnerId ?? "", install.Exe.ToUpperInvariant()))) return;
            var info = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 12, 0) };
            info.Children.Add(Bold(Label(InstallName(install), 14, "Text.Heading")));
            var where = Label(install.Folder, 12, "Text.Tertiary");
            where.FlowDirection = FlowDirection.LeftToRight;
            where.TextWrapping = TextWrapping.NoWrap;
            where.TextTrimming = TextTrimming.CharacterEllipsis;
            where.ToolTip = install.Folder;
            info.Children.Add(where);
            var isCnf = install.IsCnf;
            if (isCnf && InstallFinder.Describe(install.Folder) is { Length: > 0 } build)
            {
                var says = Label(build, 12, "Text.Secondary");
                says.TextWrapping = TextWrapping.NoWrap;
                says.TextTrimming = TextTrimming.CharacterEllipsis;
                says.ToolTip = build;
                says.FlowDirection = FlowDirection.LeftToRight;
                info.Children.Add(says);
            }

            var used = InUse(install);
            var unsupported = !used && !_installationMatcher.CanAdopt(install);
            if (unsupported)
            {
                var explanation = Label(UnsupportedInstallMessage(install), 12, "Text.Secondary");
                explanation.TextWrapping = TextWrapping.Wrap;
                info.Children.Add(explanation);
            }
            var use = new Button
            {
                Content = Localizer.T(used ? "In use" : "Use this"), IsEnabled = !used && !unsupported, MinWidth = 96,
                Style = (Style)FindResource("SecondaryButton"), VerticalAlignment = VerticalAlignment.Center
            };
            use.Click += async (_, _) =>
            {
                // CNF-Larp asks questions and runs its setup on its own page: the search closes first.
                if (isCnf)
                {
                    win.Close();
                    await Adopt(install);
                    return;
                }
                if (!await Adopt(install)) return;
                use.Content = Localizer.T("In use");
                use.IsEnabled = false;
            };
            var row = new DockPanel();
            DockPanel.SetDock(use, Dock.Right);
            row.Children.Add(use);
            row.Children.Add(info);
            var card = new Border
            {
                Child = row, Background = Themed("Surface.Card"), CornerRadius = new CornerRadius(10),
                Padding = new Thickness(14, 10, 12, 10), Margin = new Thickness(0, 0, 0, 8)
            };
            if (install.RunnerId == first) list.Children.Insert(0, card);
            else list.Children.Add(card);
        }

        var head = new StackPanel();
        head.Margin = new Thickness(0, 0, 0, 14);
        head.Children.Add(status);
        head.Children.Add(bar);
        var body = new DockPanel();
        DockPanel.SetDock(head, Dock.Top);
        body.Children.Add(head);
        body.Children.Add(new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = list });

        var close = new Button { Content = Localizer.T("Close"), Style = (Style)FindResource("SecondaryButton"), MinWidth = 96, IsCancel = true };
        close.Click += (_, _) => win.Close();
        win.Content = DialogLayout(body, close);

        var cts = new CancellationTokenSource();
        win.Closed += (_, _) => cts.Cancel();
        win.Loaded += async (_, _) =>
        {
            var roots = InstallFinder.DefaultRoots();
            try
            {
                await Task.Run(() => _installationMatcher.Finder.Search(roots, repositories,
                    f => win.Dispatcher.BeginInvoke(() => Add(f)),
                    dir => win.Dispatcher.BeginInvoke(() => status.Text = Localizer.T("Searching") + " " + dir),
                    cts.Token), cts.Token);
            }
            catch (OperationCanceledException) { return; }
            // Queued results are added before this: the count is then complete.
            await win.Dispatcher.InvokeAsync(() =>
            {
                bar.Visibility = Visibility.Collapsed;
                status.Text = list.Children.Count > 0
                    ? Localizer.T("Search finished.")
                    : Localizer.T("Nothing found. Drag the runner's folder onto the launcher instead.");
#if AVALONIA
            }, DispatcherPriority.Background);
#else
            }, System.Windows.Threading.DispatcherPriority.ContextIdle);
#endif
        };
        win.ShowDialog();
        cts.Dispose();
    }

    // ---- Drop a folder on the window ------------------------------------------------------------------------------

#if !AVALONIA   // Linux: MainWindow.Drop.Linux.cs
    private static string? DroppedFolder(DragEventArgs e)
    {
        if (e.Data.GetData(DataFormats.FileDrop) is not string[] { Length: 1 } items) return null;
        return Directory.Exists(items[0]) ? items[0]
            : items[0].EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ? Path.GetDirectoryName(items[0]) : null;
    }

    private void Window_DragOver(object sender, DragEventArgs e)
    {
        var folder = DroppedFolder(e);
        e.Effects = folder == null || InstallsBusy ? DragDropEffects.None : DragDropEffects.Link;
        e.Handled = true;
        DropOverlay.Visibility = e.Effects == DragDropEffects.None ? Visibility.Collapsed : Visibility.Visible;
    }

    private void Window_DragLeave(object sender, DragEventArgs e) => DropOverlay.Visibility = Visibility.Collapsed;

    private void Window_Drop(object sender, DragEventArgs e)
    {
        DropOverlay.Visibility = Visibility.Collapsed;
        if (DroppedFolder(e) is not { } folder) return;
        e.Handled = true;
        // Let the drag finish before any message opens.
        Dispatcher.BeginInvoke(() => _ = OfferFolder(folder));
    }
#endif

    private async Task OfferFolder(string folder)
    {
        if (!CanChangeInstall()) return;
        var repositories = RunnerRepositories();
        var found = _installationMatcher.Finder.Identify(InstallFinder.InstallRoot(folder), repositories);
        // A folder may contain several runners. Offer usable copies first so the
        // player does not have to dismiss warnings for unrelated files.
        var unused = found.Select(install => _installationMatcher.Resolve(install))
            .Where(install => !InUse(install)).ToList();
        var choices = unused.Where(_installationMatcher.CanAdopt).ToList();
        if (choices.Count == 0)
        {
            string reason;
            if (found.Count == 0)
                reason = Localizer.T("No runner was found in that folder. Drop the folder that holds the runner's .exe.");
            else if (unused.Count == 0)
                reason = Localizer.T("The launcher is already using this folder.") + "\n\n" + folder;
            else
                reason = string.Join("\n\n", unused.Select(UnsupportedInstallMessage).Distinct());

            LocBox.Show(reason, "AmericasLauncher", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        foreach (var install in choices)
        {
            if (install.RunnerId == null) { await Adopt(install); return; }
            var answer = LocBox.Show(string.Format(Localizer.T("Use this folder for {0}?"), InstallName(install)) + "\n\n" + install.Folder,
                "AmericasLauncher", choices.Count > 1 ? MessageBoxButton.YesNoCancel : MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (answer == MessageBoxResult.Yes) { await Adopt(install); return; }
            if (answer == MessageBoxResult.Cancel) return;
        }
    }
}
