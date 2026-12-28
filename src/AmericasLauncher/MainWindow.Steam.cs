using System.IO;
#if !AVALONIA
using System.Windows;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

// Settings > Steam. "Add your runner to steam" writes a non-Steam shortcut that starts this launcher. Whichever runner
// the launcher starts (vodka.exe, larp.exe, ...) is then a child of that shortcut, so the Steam overlay applies to it.
//
// "Play in Steam starts" picks what that shortcut does:
//   - Americas Launcher only: the launcher opens as usual (no launch options). Its name is the game name when "Show game
//     name in Steam" is on; otherwise it is "Americas Launcher".
//   - a runner: launch options --play <id> [--console s|x] [--close-on-start | --exit-on-close] [--tray]
//     (MainWindow.CommandLine.cs; switches on the page: tray and exit-on-close on by default, close-on-start off and,
//     when on, exit-on-close greyed out), so Play in
//     Steam starts the game. Its name is "<game name> - (<runner>)", as the Desktop shortcut's; its icon and library art (cover, wide capsule,
//     hero) are made from the game's own xbs_logo / xbs_splash images. Each runner gets its own shortcut, and the
//     launcher-only one is kept.
//   - a runner, with "Steam starts the runner itself" on (#972): the shortcut is the runner's own exe (vodka.exe ...)
//     with the command line Play would pass, as Add a Non-Steam Game makes it. Steam then starts the game process
//     itself, so its overlay and game recording reach it. The launcher is not involved in that start: environment
//     variables, the save guard and Before you launch are skipped, and the message after adding names the variables
//     left out. Only runners Play starts through LaunchService offer it (not CNF, LMB, Bogdy or dedicated pages).
public partial class MainWindow
{
    private const string SteamLauncherName = "Americas Launcher";

    // A null card starts the launcher without choosing a runner.
    private sealed record SteamRunnerChoice(RunnerCard? Card)
    {
        public string Id => Card?.RunnerId ?? "";
        public override string ToString() => Card?.Title ?? "Americas Launcher only";
    }

    private bool _steamFilling;

    /// <summary>The name Steam shows for the shortcut.</summary>
    private string SteamShortcutName()
    {
        var game = (_config.SteamGameName ?? "").Trim();
        return _config.SteamShowGameName && game.Length > 0 ? game : SteamLauncherName;
    }

    private void SteamAddRunner_Click(object sender, RoutedEventArgs e)
    {
        var steam = SteamShortcuts.SteamDir();
        if (steam == null)
        {
            LocBox.Show("Steam was not found on this computer (no SteamPath in the registry).",
                "Add to Steam", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (SteamShortcuts.IsRunning())
        {
            LocBox.Show("Close Steam first, then try again. Steam rewrites its shortcut file while it runs, so the change would be lost.",
                "Add to Steam", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var exe = LauncherUpdateService.LauncherPath;
        if (string.IsNullOrWhiteSpace(exe))
        {
            LocBox.Show("Could not determine the launcher executable path.",
                "Add to Steam", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        var dir = Path.GetDirectoryName(exe) ?? "";

        var choice = SteamRunnerBox.SelectedItem as SteamRunnerChoice;
        string name, options, icon = "";
        var notes = new List<string>();
        if (_config.SteamDirect && DirectProfile(choice?.Card) is { } direct)
        {
            if (DirectShortcutProblem(direct) is { } problem)
            {
                LocBox.Show(problem, "Add to Steam", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var console = direct.Supports(RunnerCapability.ConsolePicker) ? (_config.SteamConsole == "s" ? "s" : "x") : "off";
            var plan = LaunchService.PlanDirectStart(direct, _config.GameFolder, Path.GetFullPath(_config.GameExe),
                _launchStore.Get(direct.Id), console, SelectedGpu, _config.UseRecommended, ResolutionFor(direct));
            exe = plan.Exe;
            dir = plan.WorkDir;
            name = $"{ShortcutGameName()} - ({choice!.Card!.Title}, direct)";
            options = plan.Args;
            icon = ShortcutIcon(_runnerLogs.WriterFor(direct.Id)) ?? "";
            _runnerLogs.WriterFor(direct.Id)($"Steam: the shortcut starts \"{exe}\" {options}");
            if (plan.LostEnv.Count > 0)
                notes.Add("Steam starts the runner without the launcher, so these environment variables are not set: "
                    + string.Join(", ", plan.LostEnv) + ".");
        }
        else if (choice?.Card is not { } card)
        {
            // The launcher alone, as before: no launch options; the runner is picked or started inside it.
            name = SteamShortcutName();
            options = "";
        }
        else
        {
            name = $"{ShortcutGameName()} - ({card.Title})";
            var console = _config.SteamConsole == "s" ? "s" : "x";
            options = PlayShortcutArguments(card, SteamLauncherOptions(card), console,
                _config.SteamCloseOnStart, _config.SteamExitOnClose, _config.SteamTray);
            icon = ShortcutIcon(_runnerLogs.WriterFor(card.RunnerId)) ?? "";
        }
        var result = SteamShortcuts.AddShortcut(steam, "\"" + exe + "\"", "\"" + dir + "\"", name, options, icon);

        var lines = new List<string>();
        if (result.Added > 0) lines.Add($"Added \"{name}\" to {result.Added} Steam account(s).");
        if (result.Updated > 0) lines.Add($"Updated \"{name}\" in {result.Updated} Steam account(s).");
        if (result.Added == 0 && result.Updated == 0 && result.Errors.Count == 0) lines.Add("No Steam account folder was found.");
        lines.AddRange(result.Errors);
        if (result.Added > 0 || result.Updated > 0) lines.AddRange(notes);
        if (choice is { Id.Length: > 0 } && result.ConfigDirs.Count > 0)
        {
            var art = WriteSteamArt(result.AppId, result.ConfigDirs, _runnerLogs.WriterFor(choice.Id));
            if (art != null) lines.Add(art);
        }
        if (result.Added > 0 || result.Updated > 0) lines.Add("Start Steam again to see it in your library.");
        LocBox.Show(string.Join(Environment.NewLine, lines), "Add to Steam",
            MessageBoxButton.OK, result.Errors.Count > 0 ? MessageBoxImage.Warning : MessageBoxImage.Information);
    }

    /// <summary>
    /// Steam's library images for the shortcut, cut from the game's splash: cover (600x900), wide capsule (920x430) and
    /// hero (1920x620), in each account's config\grid named by the shortcut's app id. A problem line, or null when done.
    /// </summary>
    private string? WriteSteamArt(uint appId, List<string> configDirs, Action<string> log)
    {
        var splash = ShortcutService.FindGameSplash(GameImageFolders());
        if (splash == null)
        {
            log("Steam: the game's xbs_splash.png was not found; no library art.");
            return "The game's splash image was not found, so Steam shows its own library art.";
        }
        var made = 0;
        foreach (var config in configDirs)
        {
            var grid = Path.Combine(config, "grid");
            try
            {
                ShortcutService.WriteCover(splash, Path.Combine(grid, $"{appId}p.png"), 600, 900);
                ShortcutService.WriteCover(splash, Path.Combine(grid, $"{appId}.png"), 920, 430);
                ShortcutService.WriteCover(splash, Path.Combine(grid, $"{appId}_hero.png"), 1920, 620);
                made++;
                log($"Steam: library art written to {grid} ({appId}).");
            }
            catch (Exception ex)
            {
                log($"[!!] Steam: library art not written to {grid}: {ex.Message}");
            }
        }
        return made == configDirs.Count ? null : "The library art could not be written for every account (see the log).";
    }

    /// <summary>The runner a direct shortcut can start: one Play starts through LaunchService. Null for the others.</summary>
    private RunnerProfile? DirectProfile(RunnerCard? card) =>
        card?.Profile is { } profile && card.Cnf == null && !card.IsLmb && !IsBogdy(profile) && DedicatedActionsFor(profile) == null
            ? profile : null;

    /// <summary>Why a direct shortcut cannot be made now (runner not installed, no game set), or null.</summary>
    private string? DirectShortcutProblem(RunnerProfile profile)
    {
        if (!RunnerInstalled(profile) || !File.Exists(RunnerService.ExePath(profile)))
            return $"{profile.DisplayName} is not installed. Install it in the launcher first.";
        if (GamePathProblem() is { } problem) return problem;
        return null;
    }

    private void SteamDirect_Changed(object sender, RoutedEventArgs e)
    {
        if (SteamDirectToggle == null) return;
        SteamUpdateLabels();
        if (_steamFilling || _config is null) return;
        var direct = SteamDirectToggle.IsChecked == true;
        if (_config.SteamDirect == direct) return;
        _config.SteamDirect = direct;
        _configService.Save(_config);
    }

    // ---- Play in Steam starts ------------------------------------------------------------------------------------

    // At startup only resolve the saved ID. Opening the picker later checks
    // installed cards and keeps the saved choice if its files are temporarily missing.
    private List<SteamRunnerChoice> SteamRunnerChoices(bool installedOnly)
    {
        var list = new List<SteamRunnerChoice> { new(Card: null) };
        foreach (var card in _runnerRegistry.SteamCards(_config.AddedCustomRunners))
        {
            if (installedOnly ? !CardInstalled(card) : !SameId(card.RunnerId, _config.SteamRunnerId)) continue;
            list.Add(new(card));
        }
        return list;
    }

    /// <summary>Fills the list and selects the saved choice. At start only the saved one is listed (no install checks yet).</summary>
    private void FillSteamRunnerBox(bool installedOnly)
    {
        if (SteamRunnerBox == null || _config == null) return;
        _steamFilling = true;
        try
        {
            var choices = SteamRunnerChoices(installedOnly);
            if (choices.All(c => !SameId(c.Id, _config.SteamRunnerId)))
                choices.AddRange(SteamRunnerChoices(installedOnly: false).Where(c => SameId(c.Id, _config.SteamRunnerId)));
            SteamRunnerBox.ItemsSource = choices;
            SteamRunnerBox.SelectedItem = choices.FirstOrDefault(c => SameId(c.Id, _config.SteamRunnerId)) ?? choices[0];
            SteamConsoleBox.SelectedIndex = _config.SteamConsole == "s" ? 1 : 0;
            SteamTrayToggle.IsChecked = _config.SteamTray;
            SteamExitOnCloseToggle.IsChecked = _config.SteamExitOnClose;
            SteamCloseOnStartToggle.IsChecked = _config.SteamCloseOnStart;
            SteamDirectToggle.IsChecked = _config.SteamDirect;
        }
        finally { _steamFilling = false; }
        SteamUpdateRunnerRows();
    }

    private void SteamRunnerBox_DropDownOpened(object? sender, EventArgs e) => FillSteamRunnerBox(installedOnly: true);

    private void SteamRunner_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (_steamFilling || _config is null || SteamRunnerBox.SelectedItem is not SteamRunnerChoice choice) return;
        SteamUpdateRunnerRows();
        if (_config.SteamRunnerId == choice.Id) return;
        _config.SteamRunnerId = choice.Id;
        _configService.Save(_config);
    }

    private void SteamConsole_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (_steamFilling || _config is null || SteamConsoleBox == null) return;
        var console = SteamConsoleBox.SelectedIndex == 1 ? "s" : "x";
        if (_config.SteamConsole == console) return;
        _config.SteamConsole = console;
        _configService.Save(_config);
    }

    /// <summary>Start in the tray, Close once the game has started, and Close when the game exits.</summary>
    private void SteamSwitch_Changed(object sender, RoutedEventArgs e)
    {
        if (SteamTrayToggle == null || SteamExitOnCloseToggle == null || SteamCloseOnStartToggle == null) return;
        SteamUpdateLabels();
        if (_steamFilling || _config is null) return;
        var tray = SteamTrayToggle.IsChecked == true;
        var exit = SteamExitOnCloseToggle.IsChecked == true;
        var closeOnStart = SteamCloseOnStartToggle.IsChecked == true;
        if (_config.SteamTray == tray && _config.SteamExitOnClose == exit && _config.SteamCloseOnStart == closeOnStart) return;
        _config.SteamTray = tray;
        _config.SteamExitOnClose = exit;
        _config.SteamCloseOnStart = closeOnStart;
        _configService.Save(_config);
    }

    // Steam has always offered --exit-on-close for every runner, including those
    // whose Desktop shortcuts hide it. Passing the flag does not guarantee that
    // the runner reports when the game exits.
    internal static LauncherOptions SteamLauncherOptions(RunnerCard card) =>
        card.Definition.LauncherOptions with { CanCloseOnExit = true };

    private void SteamUpdateRunnerRows()
    {
        if (SteamConsoleRow == null || SteamTrayRow == null || SteamExitOnCloseRow == null || SteamCloseOnStartRow == null
            || SteamDirectRow == null) return;
        var card = (SteamRunnerBox?.SelectedItem as SteamRunnerChoice)?.Card;
        var canDirect = DirectProfile(card) != null;
        // A direct shortcut does not start the launcher, so its tray and close switches do not apply.
        var direct = canDirect && SteamDirectToggle?.IsChecked == true;
        var options = card == null || direct ? null : SteamLauncherOptions(card);
        SteamDirectRow.Visibility = canDirect ? Visibility.Visible : Visibility.Collapsed;
        SteamConsoleRow.Visibility = card?.AcceptsConsoleArgument == true ? Visibility.Visible : Visibility.Collapsed;
        SteamTrayRow.Visibility = card != null && !direct ? Visibility.Visible : Visibility.Collapsed;
        SteamCloseOnStartRow.Visibility = options?.CanCloseOnStart == true ? Visibility.Visible : Visibility.Collapsed;
        SteamExitOnCloseRow.Visibility = options?.CanCloseOnExit == true ? Visibility.Visible : Visibility.Collapsed;
        if (SteamExitOnCloseToggle != null)
            SteamExitOnCloseToggle.IsEnabled = options?.CanCloseOnStart != true || SteamCloseOnStartToggle?.IsChecked != true;
    }

    /// <summary>The switches show ON or OFF in their text (the XAML text is only the start value).</summary>
    private void SteamUpdateLabels()
    {
        if (SteamShowGameNameToggle == null) return;
        SteamShowGameNameToggle.Content = SteamShowGameNameToggle.IsChecked == true ? "Show game name in Steam: ON" : "Show game name in Steam: OFF";
        if (SteamDirectToggle != null)
            SteamDirectToggle.Content = SteamDirectToggle.IsChecked == true
                ? "Steam starts the runner itself (Steam overlay and recording): ON"
                : "Steam starts the runner itself (Steam overlay and recording): OFF";
        if (SteamTrayToggle != null)
            SteamTrayToggle.Content = SteamTrayToggle.IsChecked == true ? "Start the launcher in the tray: ON" : "Start the launcher in the tray: OFF";
        if (SteamCloseOnStartToggle != null)
            SteamCloseOnStartToggle.Content = SteamCloseOnStartToggle.IsChecked == true
                ? "Close the launcher once the game has started: ON" : "Close the launcher once the game has started: OFF";
        if (SteamExitOnCloseToggle != null)
        {
            SteamExitOnCloseToggle.Content = SteamExitOnCloseToggle.IsChecked == true
                ? "Close the launcher when the game exits: ON" : "Close the launcher when the game exits: OFF";
        }
        SteamUpdateRunnerRows();   // closing once the game has started leaves nothing to close when it exits
    }

    private void SteamShowGameName_Changed(object sender, RoutedEventArgs e)
    {
        if (_config is null) return;
        var enabled = SteamShowGameNameToggle.IsChecked == true;
        SteamUpdateLabels();
        if (_config.SteamShowGameName == enabled) return;
        _config.SteamShowGameName = enabled;
        _configService.Save(_config);
    }

    private void SteamGameName_Changed(object sender, TextChangedEventArgs e)
    {
        if (_config is null || SteamGameNameBox is null) return;
        var text = SteamGameNameBox.Text.Trim();
        if (_config.SteamGameName == text) return;
        _config.SteamGameName = text;
        _configService.Save(_config);
    }
}
