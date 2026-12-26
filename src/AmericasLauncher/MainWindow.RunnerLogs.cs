// SPDX-License-Identifier: GPL-2.0-only
#if !AVALONIA
using System.Windows;
using System.Windows.Threading;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

public partial class MainWindow
{
    private readonly RunnerLogService _runnerLogs = new();

    // Switching cards changes which log the shared console reads. Background tasks keep writing
    // to the log they captured at startup, and SessionLogBox stays bound to the running game.
    private void BindRunnerConsole(RunnerCard card)
    {
        var logKey = card.EmbeddedLogKey;
        RunnerConsole.Visibility = logKey == null ? Visibility.Collapsed : Visibility.Visible;
        RunnerConsole.BindLog(logKey == null ? null : _runnerLogs.Get(logKey));

        // An external window can have a runner-specific tip in place of the log.
        // Clear it on every switch, including switches between two external windows.
        var consoleTip = logKey == null && _pageRunnerActions.TryGetValue(card.Definition.Id, out var actions)
            ? actions.ConsoleTip : null;
        PageRunnerEmptyText.Text = consoleTip == null ? "" : Localizer.T(consoleTip);
        PageRunnerEmptyState.Visibility = consoleTip == null ? Visibility.Collapsed : Visibility.Visible;
    }

    private void StartLogTimer()
    {
        RunnerConsole.SendRequested += SendRunnerInput;
        RunnerConsole.ExportRequested += ExportLog;

#if AVALONIA
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(50) };
#else
        var timer = new DispatcherTimer(DispatcherPriority.Background) { Interval = TimeSpan.FromMilliseconds(50) };
#endif
        timer.Tick += (_, _) =>
        {
            // Each visible view reads independently, even when the session and card share the same log.
            var busy = RunnerConsole.RefreshLog();
            busy |= SessionLogBox.RefreshLog();
            var interval = TimeSpan.FromMilliseconds(busy ? 50 : 250);
            if (timer.Interval != interval) timer.Interval = interval;
        };
        timer.Start();
        Closed += (_, _) => timer.Stop();
    }

    private void SendRunnerInput(string key, string text)
    {
        // CNF prompts accept an empty line to select the default. LMB ignores it.
        if (key == RunnerIds.Lmb && string.IsNullOrWhiteSpace(text)) return;
        var log = _runnerLogs.WriterFor(key);
        log($"> {text}");
        if (!TrySendRunnerInput(key, text)) log("(Nothing is running that can receive this.)");
    }

    private bool TrySendRunnerInput(string key, string text)
    {
        if (key == RunnerIds.Lmb) return LmbProcess.SendLine(text);
        var send = key switch
        {
            RunnerIds.Darner => _darnerSend,
            RunnerIds.ReVictory => _reviSend,
            RunnerIds.Coroq => _coroqSend,
            // Configure locks the CNF card. During play the user can browse other cards.
            _ when SessionCnf(key) is { } cnf => cnf == (_cnfPlaying ?? CnfActive) ? _cnfSend : null,
            _ => _launchProfile?.Id == key ? _sendLogInput : null
        };
        if (send == null) return false;
        send(text);
        return true;
    }
}
