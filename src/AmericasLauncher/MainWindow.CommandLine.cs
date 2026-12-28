// SPDX-License-Identifier: GPL-3.0-only
#if !AVALONIA
using System.Windows;
using System.Windows.Threading;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

// Start a runner from a shortcut (issue #600), for example a non-Steam game in Steam for Remote Play:
//
//   AmericasLauncher.exe --play cnf-community --console x --exit-on-close
//
//   --play <runner>    Use quickplay for the runner saved on Home, lmb for Larp More Better, or a profile ID
//                      such as vodka, vodka-rdna, sandbar, victory-bogdy, custom, custom2, custom3, darner,
//                      foxhound, revictory or minixs. Old shortcuts can still use nvidia for Darner.
//                      CNF shortcuts accept cnf-original, cnf-community (larpcity), cnf-amd (larp-amd)
//                      and cnf-gimzzy (gimzzy).
//   --console s|x      Choose Series S or Series X for this launch only. Applies to CNF (except Gimzzy),
//                      LMB, Vodka, Vodka-RDNA and Project-Kovak. The saved console stays unchanged.
//   --exit-on-close    Close the launcher when the game has exited, so Steam sees the session end (CNF and the
//                      runners on the Launch list; Darner, FoxHound and ReVIctory are started and the launcher stays).
//   --update           Update before starting the game. If the download or build fails, cancel the launch.
//                      Vodka updates an installed release to the latest stable Windows ZIP. If the player
//                      still uses a local build, launch it unchanged. The first release install is manual.
//                      Vodka-RDNA and Project-Kovak download the newest source on the installed channel
//                      (Stable or Experimental) and rebuild when it differs from the last successful build.
//                      A version pinned with Select Version and a linked executable both launch as they are.
//                      Other runners ignore this flag.
//   --minimized        Start the launcher minimized. Only how it starts: nothing brings it back up by itself.
//   --tray             Start the launcher hidden, with an icon in the notification area (MainWindow.Tray.cs).
//                      Both also work without --play.
//   --close-on-start   Close when the runner reports that the game has started. For Larp More Better, wait for
//                      game detection because larp-launcher.exe starts before the game. Runners without a start
//                      notification ignore this flag. When supported, it takes precedence over --exit-on-close.
//                      A guarded Vodka session (default saves, MainWindow.xaml.cs) does not hold the launcher open:
//                      the game keeps writing its own saves, and the save lease ends with the launcher's process,
//                      as when the launcher is closed by other means. A save operation still running does hold it.
//
// It does what the Play button does (S/X in menu_style.ini, HDR, monitor placement, Before you launch ...), so a
// shortcut keeps working after Move CNF folder.
public partial class MainWindow
{
    private string? _argPlay;
    private string? _argConsole;
    private bool _argExitOnClose;
    private bool _argUpdate;
    private bool _argCloseOnStart;
    private bool _argGameStarted;
    /// <summary>Set once --close-on-start closes the launcher: the guarded session's close check lets it through.</summary>
    private bool _closingOnStart;

    /// <summary>Reads --play, --console, --exit-on-close, --update, --minimized, --tray and --close-on-start. Unknown arguments (the updater's own) are left alone.</summary>
    private void ReadCommandLine(string[] args)
    {
        for (var i = 0; i < args.Length; i++)
        {
            var arg = args[i].Trim().ToLowerInvariant();
            string? Next() => i + 1 < args.Length ? args[++i].Trim() : null;
            if (arg is "--play" or "-play" or "/play") _argPlay = Next();
            else if (arg is "--console" or "-console" or "/console") _argConsole = Next()?.ToLowerInvariant() switch
            {
                "x" or "series-x" or "seriesx" => "x",
                "s" or "series-s" or "seriess" => "s",
                "ps5p" or "ps5-pro" => "ps5p",
                "hepc" or "high-end-pc" => "hepc",
                "low8" or "low-spec" => "low8",
                _ => null
            };
            else if (arg is "--exit-on-close" or "-exit-on-close" or "/exit-on-close") _argExitOnClose = true;
            else if (arg is "--update" or "-update" or "/update") _argUpdate = true;
            else if (arg is "--minimized" or "-minimized" or "/minimized") _argMinimized = true;   // MainWindow.Tray.cs
            else if (arg is "--tray" or "-tray" or "/tray") _argTray = true;
            else if (arg is "--close-on-start" or "-close-on-start" or "/close-on-start") _argCloseOnStart = true;
        }
        if (_argPlay != null)
            Loaded += (_, _) => Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, PlayFromCommandLine);
    }

    /// <summary>A start from a shortcut: the self-update waits for the next normal start, so the game starts now.</summary>
    private bool StartedToPlay => _argPlay != null;

    private Action<string>? _commandLineLog;

    private async void PlayFromCommandLine()
    {
        var id = _argPlay!;
        var startMessage = $"Started with --play {id}" + (_argConsole != null ? $" --console {_argConsole}" : "") + (_argExitOnClose ? " --exit-on-close" : "")
            + (_argUpdate ? " --update" : "") + (_argCloseOnStart ? " --close-on-start" : "") + ".";

        if (id.Equals(ReservedRunnerIds.QuickPlay, StringComparison.OrdinalIgnoreCase))
        {
            if (QuickPlayCard is not { } card)
            {
                CommandLineProblem("Quick Play is not set up yet. Set it up on Home first.");
                return;
            }
            id = card.RunnerId;
        }
        _commandLineLog = _runnerLogs.WriterFor(id);
        _commandLineLog(startMessage);
        if (RunnerRegistry.FindBuiltInDefinition(id) == RunnerRegistry.Lmb) { await PlayLmbFromCommandLineAsync(); return; }

        if (RunnerRegistry.CnfFromId(id) is { } cnf)
        {
            if (!TryOpenCnfCard(cnf))
            {
                CommandLineProblem($"Could not select {CnfDisplayName(cnf)}.");
                return;
            }
            if (!CnfInstalled) { CommandLineProblem($"{CnfDisplayName(cnf)} is not installed. Install it in the launcher first."); return; }
            _argGameStarted = true;
            if (cnf == CnfRunner.Gimzzy || _argConsole == null) CnfPlay_Click(this, new RoutedEventArgs());
            else if (_argConsole == "x") CnfPlayX_Click(this, new RoutedEventArgs());
            else CnfPlayS_Click(this, new RoutedEventArgs());
            if (!_cnfRunning) _argGameStarted = false;   // Play did not start (busy, a missing .cmd ...): stay open
            return;
        }

        var profile = _runnerRegistry.FindProfile(id);
        if (profile == null)
        {
            CommandLineProblem($"There is no runner called '{id}'. Use cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay or a runner's id (vodka, sandbar, ...).");
            return;
        }
        if (!RunnerInstalled(profile)) { CommandLineProblem($"{profile.DisplayName} is not installed. Install it in the launcher first."); return; }

        if (!TryShowRunnerProfile(profile))
        {
            CommandLineProblem($"Could not select {profile.DisplayName}. Open its card in the launcher and try again.");
            return;
        }
        if (DedicatedActionsFor(profile) != null)
        {
            InvokePageRunnerPrimaryAction(profile);
            return;
        }
        if (_argUpdate && !await UpdateFromCommandLineAsync(profile))
        {
            CommandLineProblem($"{profile.DisplayName} could not be updated. Check the messages in the launcher.");
            return;
        }
        if (SelectedProfile != profile && !TryShowRunnerProfile(profile))
        {
            CommandLineProblem($"Could not select {profile.DisplayName}. Open its card in the launcher and try again.");
            return;
        }
        _argGameStarted = true;
        Launch_Click(this, new RoutedEventArgs());
        if (_launchCts == null) _argGameStarted = false;   // Launch did not start (Cancel in Before you launch ...): stay open
    }

    /// <summary>
    /// Return true when the shortcut may start the game. A missing UpdateBeforePlay action
    /// means the installer needs a choice from the user or has no automatic update step.
    /// </summary>
    private async Task<bool> UpdateFromCommandLineAsync(RunnerProfile profile)
    {
        var installer = InstallerForUpdate(profile);
        if (installer == null)
        {
            _runnerLogs.Get(profile.Id).Write("--update: Skipped. Using a linked executable.");
            return true;
        }
        return installer.UpdateBeforePlay == null || await installer.UpdateBeforePlay();
    }

    private async Task<bool> UpdateSourceChannelBeforePlayAsync(RunnerProfile profile)
    {
        var log = _runnerLogs.WriterFor(profile.Id);
        var channel = VodkaSource.ReadState(RunnerService.SourceDir(profile)).Channel;
        if (channel == "") channel = VodkaSource.Stable;   // a source from before the channel was saved
        if (channel == VodkaSource.Version)
        {
            log("--update: Skipped. Launching the pinned version.");
            return true;
        }
        SetBusy(true);
        bool sourceUpdated;
        try
        {
            sourceUpdated = await _runners.UpdateVodkaSourceAsync(profile, channel, log);
            await RefreshVersionAsync();
        }
        catch (Exception ex)
        {
            log("ERROR: " + ex.Message);
            sourceUpdated = false;
        }
        finally
        {
            SetBusy(false);
        }
        if (!sourceUpdated) return false;
        if (!HasUnbuiltChannelChanges(profile) && _runners.IsInstalled(profile))
        {
            log("--update: Up to date.");
            return true;
        }
        return RequireGamePaths() && await BuildRunnerAsync(profile);
    }

    /// <summary>The console for this start: --console wins over the saved choice, without changing it.</summary>
    private string? CommandLineConsoleFor(RunnerProfile profile) =>
        _argGameStarted && _argConsole != null && profile.Supports(RunnerCapability.ConsoleArgument) ? _argConsole : null;

    private void CommandLineProblem(string message)
    {
        _commandLineLog?.Invoke("[!!] " + message);
        LocBox.Show(message, "Americas Launcher", MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    /// <summary>With --close-on-start, the launcher closes once the game it started from the shortcut is running.</summary>
    private void CommandLineGameRunning()
    {
        if (!_argGameStarted || !_argCloseOnStart) return;
        _argGameStarted = false;   // nothing waits for the game's end any more
        _closingOnStart = true;
        _commandLineLog?.Invoke(_guardedGame != null
            ? "--close-on-start: the game is running, so the launcher closes. The game keeps writing its own saves."
            : "--close-on-start: the game is running, so the launcher closes.");
        Dispatcher.BeginInvoke(DispatcherPriority.Background, Close);
    }

    /// <summary>With --exit-on-close, the launcher closes once the game it started from the shortcut has exited.</summary>
    private void CommandLineGameEnded()
    {
        if (!_argGameStarted) return;
        _argGameStarted = false;
        if (_argExitOnClose) Dispatcher.BeginInvoke(DispatcherPriority.Background, Close);
    }
}
