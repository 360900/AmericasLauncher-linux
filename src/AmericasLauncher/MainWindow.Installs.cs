// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using Primitives;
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
        _profiles.Where(p => !string.IsNullOrWhiteSpace(p.GitUrl)).ToDictionary(p => p.Id, p => p.GitUrl);

    private bool InstallsBusy =>
        _switchingSaves || _launchCts != null || Progress.IsIndeterminate || _cnfRunning || _nvidiaRunning || _nvidiaBusy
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
        if (LaunchLocationBar == null || CnfLocationBar == null || NvidiaLocationBar == null) return;
        FillLocationBar(LaunchLocationBar, Selected is { } p && p.Id != RunnerProfile.AddCustomItemId ? SpotOf(p) : null);
        _cnfBarShown = null;
        RefreshCnfLocationBar();
        FillLocationBar(NvidiaLocationBar, DarnerSpot());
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

    private Spot SpotOf(RunnerProfile p)
    {
        if (IsNvidiaProfile(p)) return DarnerSpot();
        if (IsFoxHound(p))
            return FolderSpot("foxhound", "FoxHound", FoxHoundRoot, FoxHoundInstalled,
                () => Pick("foxhound", "FoxHound", FoxHoundRoot), MoveFoxHoundFolder);
        if (IsReVIctory(p))
            return FolderSpot("revictory", "ReVIctory", _config.ReVIctoryFolder, ReVIctoryInstalled,
                () => Pick("revictory", "ReVIctory", _config.ReVIctoryFolder),
                () => MoveRunnerExe(_config.ReVIctoryFolder, "victory.exe", (folder, moved) =>
                {
                    var owned = moved && OwnsRunnerExecutable(ReVIctoryExe, _config.LauncherInstalledReVIctoryExe);
                var playerCopy = IsPlayerRunnerPath(_config.ReVIctoryFolder);
                    _config.ReVIctoryFolder = folder;
                    _config.LauncherInstalledReVIctoryExe = owned ? ReVIctoryExe : "";
                    if (moved && playerCopy) RememberPlayerRunnerFolder(folder);
                }));
        if (IsMiniXs(p))
        {
            var linked = MiniXsService.LinkedDir != "";
            var state = linked ? MiniXsService.IsInstalled ? SpotState.Linked : SpotState.LinkBroken
                : MiniXsService.IsInstalled ? SpotState.Installed : SpotState.NotInstalled;
            return new Spot("minixs", "MiniXS", MiniXsService.Dir, state, () => Pick("minixs", "MiniXS", MiniXsService.Dir),
                linked ? () => UseMiniXsFolder("") : null,
                linked || !MiniXsService.IsInstalled ? [] : [("Move folder…", MoveMiniXsFolder)]);
        }

        // VIctory - Bogdy is a package in its own folder: nothing is built from source.
        if (IsBogdy(p))
            return new Spot(p.Id, p.Name, BogdyPackage.Root,
                File.Exists(BogdyPackage.ExePath) ? SpotState.Installed : SpotState.NotInstalled, null, null, []);

        // Runners built from source. The player's own copy is only run: never built, updated or deleted.
        var link = RunnerService.LinkedExe(p);
        var spot = new Spot(p.Id, p.Name,
            link != null ? InstallFinder.RootOf(link) : RunnerService.SourceDir(p),
            link != null ? File.Exists(link) ? SpotState.Linked : SpotState.LinkBroken
                : _runners.IsInstalled(p) ? SpotState.Installed
                // Downloaded but not built is not installed, and must not be called that.
                : RunnerService.HasSource(p) ? SpotState.SourceOnly : SpotState.NotInstalled,
            () => Pick(p.Id, p.Name, link ?? ""),
            link != null ? () => SetLinkedRunner(p, null) : null,
            IsVodka(p) ? VodkaDataActions(p) : []);
        return spot;
    }

    /// <summary>A runner that is one folder the player can choose (FoxHound, ReVIctory, Darner).</summary>
    private Spot FolderSpot(string id, string name, string folder, bool installed, Action use, Action move) =>
        new(id, name, folder, installed ? SpotState.Installed : SpotState.NotInstalled, use, null,
            installed ? [("Move…", move)] : []);

    private Spot DarnerSpot()
    {
        var spot = FolderSpot("nvidia", "Darner", _config.NvidiaFolder, NvidiaInstalled,
            () => Pick("nvidia", "Darner", _config.NvidiaFolder),
            () => MoveRunnerExe(_config.NvidiaFolder, "darner.exe", (folder, moved) =>
            {
                var owned = moved && OwnsRunnerExecutable(NvidiaExe, _config.LauncherInstalledDarnerExe);
                var playerCopy = IsPlayerRunnerPath(_config.NvidiaFolder);
                _config.NvidiaFolder = folder;
                _config.LauncherInstalledDarnerExe = owned ? NvidiaExe : "";
                if (moved && playerCopy) RememberPlayerRunnerFolder(folder);
            }));
        var home = VictoryHome();
        var more = spot.More.ToList();
        if (DarnerDataHome() is { } data && Directory.Exists(data)) more.Add(("Open saves folder", () => Reveal(data)));
        if (Directory.Exists(Path.Combine(home, "mods"))) more.Add(("Open mods folder", () => Reveal(Path.Combine(home, "mods"))));
        return spot with { More = more };
    }

    private Spot CnfSpot(CnfRunner runner)
    {
        var folder = CnfFolderFor(runner);
        var installed = CnfFilesPresentIn(folder);
        var state = installed ? SpotState.Installed : SpotState.NotInstalled;
        // Gimzzy reads its files from one fixed folder: there is nothing to choose.
        if (runner == CnfRunner.Gimzzy) return new Spot("cnf-gimzzy", CnfDisplayName(runner), folder, state, null, null, []);

        var id = runner == CnfRunner.Community ? InstallFinder.CnfCommunity
            : runner == CnfRunner.Amd ? InstallFinder.CnfAmd : InstallFinder.CnfOriginal;
        var more = new List<(string, Action)>();
        if (installed) more.Add(("Move folder…", () => CnfMoveFolder_Click(this, new RoutedEventArgs())));
        if (!folder.Equals(CnfDefaultFolderOf(runner), StringComparison.OrdinalIgnoreCase))
            more.Add(("Use the launcher's own folder", () => ResetCnfFolder(runner)));
        return new Spot(id, CnfDisplayName(runner), folder, state, () => CnfCheckFolder_Click(this, new RoutedEventArgs()), null, more);
    }

    /// <summary>Vodka keeps saves, cache and mods apart from the runner: that folder has its own entries.</summary>
    private List<(string, Action)> VodkaDataActions(RunnerProfile profile)
    {
        // Vodka-RDNA keeps its saves in its own folder (not the one the Vodka folder buttons change).
        var root = RunnerService.VodkaRootFor(profile);
        if (profile.Id is "vodka-rdna" or "kovak") return [("Open saves and mods folder", () => Reveal(root))];
        var more = new List<(string, Action)>
        {
            ("Open saves and mods folder", () => Reveal(RunnerService.VodkaRootDirectory)),
            ("Use another saves folder…", AddVodkaFolder),
            ("Move saves, cache and mods…", MoveVodkaFolder),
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
            popup = new Popup { PlacementTarget = more, Placement = PlacementMode.Bottom, IsLightDismissEnabled = true };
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
        if (!CanChangeInstall()) return;
        var start = Directory.Exists(current) ? current : Path.GetDirectoryName(current) ?? "";
        var folder = PickFolder(string.Format(Localizer.T("Choose the folder that has {0}"), name), start);
        if (folder == null) return;
        var found = InstallFinder.Find(runnerId, folder, RunnerRepositories());
        if (found != null) _ = Adopt(found);
        // Darner and ReVIctory download their exe into the chosen folder: an empty folder is a valid choice there.
        else if (runnerId is "nvidia" or "revictory" or "foxhound") _ = Adopt(new FoundInstall(runnerId, folder, ""));
        else
            LocBox.Show(string.Format(Localizer.T("{0} is not in that folder. Pick the folder that holds its .exe."), name),
                name, MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    /// <summary>Makes the launcher run the install. Nothing on disk is changed (CNF-Larp asks before a rename).</summary>
    private async Task<bool> Adopt(FoundInstall found)
    {
        if (!CanChangeInstall()) return false;
        if (found.RunnerId == InstallFinder.CnfOwn)
        {
            if (ChooseCnfSlot(found.Folder) is not { } slot) return false;
            found = found with { RunnerId = slot };
        }
        if (found.RunnerId == InstallFinder.VictoryOwn)
        {
            if (ChooseVictorySlot(found) is not { } slot) return false;
            found = found with { RunnerId = slot };
        }
        switch (found.RunnerId)
        {
            case InstallFinder.CnfOriginal or InstallFinder.CnfCommunity or InstallFinder.CnfAmd:
                var runner = found.RunnerId == InstallFinder.CnfCommunity ? CnfRunner.Community
                    : found.RunnerId == InstallFinder.CnfAmd ? CnfRunner.Amd : CnfRunner.Original;
                // Its setup (configure.cmd) writes into the CNF log: show that page.
                CnfNavButton.IsChecked = true;
                ShowCnfRunner(runner);
                if (CnfActive != runner || !await AdoptCnfFolder(found.Folder)) return false;
                break;
            case "nvidia":
                RememberPlayerRunnerFolder(found.Folder);
                _config.LauncherInstalledDarnerExe = "";
                _config.NvidiaFolder = found.Folder;
                _configService.Save(_config);
                UpdateNvidiaState();
                break;
            case "foxhound":
                RememberPlayerRunnerFolder(found.Folder);
                FoxHoundFolderOverride = _config.FoxHoundFolder = found.Folder;
                _configService.Save(_config);
                UpdateFoxHoundState();
                break;
            case "revictory":
                RememberPlayerRunnerFolder(found.Folder);
                _config.LauncherInstalledReVIctoryExe = "";
                _config.ReVIctoryFolder = found.Folder;
                _configService.Save(_config);
                UpdateReVIctoryState();
                break;
            case "minixs":
                UseMiniXsFolder(found.Folder);
                break;
            default:
                if (_profiles.FirstOrDefault(p => p.Id == found.RunnerId) is not { } profile) return false;
                SetLinkedRunner(profile, found.Exe);
                break;
        }
        RefreshLocationBars();
        return true;
    }

    private void UseMiniXsFolder(string folder)
    {
        MiniXsService.LinkedDir = _config.MiniXsLinkedDir = folder;
        _configService.Save(_config);
        SyncPageRunnerStates();
        _ = RefreshMiniXsPageAsync();
        RefreshLocationBars();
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
        if (Selected?.Id == profile.Id)
        {
            UpdateRunnerLegendAndButtons(profile);
            _ = RefreshVersionAsync();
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
        VodkaCheckButton.Visibility = Visibility.Collapsed;
        PageRunnerCheckButton.Visibility = Visibility.Collapsed;
        VodkaBuildDot.Visibility = Visibility.Collapsed;
        VersionText.Visibility = Visibility.Collapsed;   // the launcher cannot tell which version a copy is
        SyncActionDock(LaunchActionDock);   // nothing left in it: the dock itself goes
    }

    /// <summary>Which of the three CNF runners should run a build the launcher does not know. Null when cancelled.</summary>
    private string? ChooseCnfSlot(string folder)
    {
        var win = NewDialog(Localizer.T("Which runner is this?"), 520, 420);
        win.SizeToContent = SizeToContent.Height;
        string? chosen = null;
        var stack = new StackPanel();
        var build = InstallFinder.Describe(folder);
        if (build.Length > 0) stack.Children.Add(Bold(Label(build, 14, "Text.Heading")));
        var note = Label(Localizer.T("The launcher does not know this build. Choose the page that should run it. Install or Update on that page would replace its files, and the launcher asks before it does."), 13, "Text.Secondary");
        note.Margin = new Thickness(0, 6, 0, 14);
        stack.Children.Add(note);
        foreach (var (id, runner) in new[] { (InstallFinder.CnfAmd, CnfRunner.Amd), (InstallFinder.CnfCommunity, CnfRunner.Community), (InstallFinder.CnfOriginal, CnfRunner.Original) })
        {
            var button = new Button
            {
                Content = CnfDisplayName(runner), Style = (Style)FindResource("SecondaryButton"),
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

    /// <summary>Which runner a victory.exe of unknown origin belongs to. Null when cancelled.</summary>
    private string? ChooseVictorySlot(FoundInstall found)
    {
        var win = NewDialog(Localizer.T("Which runner is this?"), 520, 420);
        win.SizeToContent = SizeToContent.Height;
        string? chosen = null;
        var stack = new StackPanel();
        var note = Label(Localizer.T("This victory.exe does not say which runner it is. Choose the runner that should use it."), 13, "Text.Secondary");
        note.Margin = new Thickness(0, 0, 0, 14);
        stack.Children.Add(note);
        foreach (var id in InstallFinder.VictorySlots(found))
        {
            var button = new Button
            {
                Content = InstallName(id), Style = (Style)FindResource("SecondaryButton"),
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

    private string InstallName(string id) => id switch
    {
        InstallFinder.CnfOriginal => CnfDisplayName(CnfRunner.Original),
        InstallFinder.CnfCommunity => CnfDisplayName(CnfRunner.Community),
        InstallFinder.CnfAmd => CnfDisplayName(CnfRunner.Amd),
        InstallFinder.CnfOwn => Localizer.T("Larp build (not recognised)"),
        InstallFinder.VictoryOwn => Localizer.T("VIctory build (not recognised)"),
        "nvidia" => "Darner",
        "foxhound" => "FoxHound",
        "revictory" => "ReVIctory",
        "minixs" => "MiniXS",
        _ => _profiles.FirstOrDefault(p => p.Id == id)?.Name ?? id
    };

    private bool InUse(FoundInstall f)
    {
        if (f.RunnerId == InstallFinder.CnfOwn)
            return new[] { InstallFinder.CnfOriginal, InstallFinder.CnfCommunity, InstallFinder.CnfAmd }
                .Any(id => InUse(f with { RunnerId = id }));
        if (f.RunnerId == InstallFinder.VictoryOwn)
            return InstallFinder.VictorySlots(f).Any(id => InUse(f with { RunnerId = id }));
        var current = f.RunnerId switch
        {
            InstallFinder.CnfOriginal => CnfFolderFor(CnfRunner.Original),
            InstallFinder.CnfCommunity => CnfFolderFor(CnfRunner.Community),
            InstallFinder.CnfAmd => CnfFolderFor(CnfRunner.Amd),
            "nvidia" => _config.NvidiaFolder,
            "foxhound" => FoxHoundRoot,
            "revictory" => _config.ReVIctoryFolder,
            "minixs" => MiniXsService.Dir,
            _ => _profiles.FirstOrDefault(p => p.Id == f.RunnerId) is { } p
                ? InstallFinder.RootOf(RunnerService.ExePath(p)) : ""
        };
        return string.Equals(Path.TrimEndingDirectorySeparator(current), Path.TrimEndingDirectorySeparator(f.Folder),
            StringComparison.OrdinalIgnoreCase);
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

        void Add(FoundInstall f)
        {
            // The search was opened for one of the runners this could be: offer it as that one.
            if (f.RunnerId == InstallFinder.VictoryOwn && first != null && InstallFinder.VictorySlots(f).Contains(first))
                f = f with { RunnerId = first };
            if (!seen.Add((f.RunnerId, f.Folder.ToUpperInvariant()))) return;
            var info = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 12, 0) };
            info.Children.Add(Bold(Label(InstallName(f.RunnerId), 14, "Text.Heading")));
            var where = Label(f.Folder, 12, "Text.Tertiary");
            where.FlowDirection = FlowDirection.LeftToRight;
            where.TextWrapping = TextWrapping.NoWrap;
            where.TextTrimming = TextTrimming.CharacterEllipsis;
            where.ToolTip = f.Folder;
            info.Children.Add(where);
            if (f.RunnerId.StartsWith("cnf-", StringComparison.Ordinal) && InstallFinder.Describe(f.Folder) is { Length: > 0 } build)
            {
                var says = Label(build, 12, "Text.Secondary");
                says.TextWrapping = TextWrapping.NoWrap;
                says.TextTrimming = TextTrimming.CharacterEllipsis;
                says.ToolTip = build;
                says.FlowDirection = FlowDirection.LeftToRight;
                info.Children.Add(says);
            }

            var used = InUse(f);
            var use = new Button
            {
                Content = Localizer.T(used ? "In use" : "Use this"), IsEnabled = !used, MinWidth = 96,
                Style = (Style)FindResource("SecondaryButton"), VerticalAlignment = VerticalAlignment.Center
            };
            use.Click += async (_, _) =>
            {
                // CNF-Larp asks questions and runs its setup on its own page: the search closes first.
                if (f.RunnerId.StartsWith("cnf-", StringComparison.Ordinal))
                {
                    win.Close();
                    await Adopt(f);
                    return;
                }
                if (!await Adopt(f)) return;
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
            if (f.RunnerId == first) list.Children.Insert(0, card);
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
                await Task.Run(() => InstallFinder.Search(roots, repositories,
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
            }, DispatcherPriority.ContextIdle);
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
        var found = InstallFinder.Identify(folder, repositories);
        // target\release was dropped: look from the checkout.
        if (found.Count == 0) found = InstallFinder.Identify(InstallFinder.RootOf(Path.Combine(folder, "x")), repositories);
        foreach (var install in found)
        {
            // An unrecognised build has its own question.
            if (install.RunnerId is InstallFinder.CnfOwn or InstallFinder.VictoryOwn) { await Adopt(install); return; }
            var answer = LocBox.Show(string.Format(Localizer.T("Use this folder for {0}?"), InstallName(install.RunnerId)) + "\n\n" + install.Folder,
                "AmericasLauncher", found.Count > 1 ? MessageBoxButton.YesNoCancel : MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (answer == MessageBoxResult.Yes) { await Adopt(install); return; }
            if (answer == MessageBoxResult.Cancel) return;
        }
        if (found.Count == 0)
            LocBox.Show("No runner was found in that folder. Drop the folder that holds the runner's .exe.",
                "AmericasLauncher", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
