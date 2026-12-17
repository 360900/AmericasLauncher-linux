// SPDX-License-Identifier: GPL-3.0-only
using System.Diagnostics;
using System.Globalization;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using ;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;
#if !AVALONIA
using Windows.Win32;
using Windows.Win32.System.Power;
#endif

namespace AmericasLauncher;

// Play time (issue #740): how long each runner has run, counted from Play until the game has exited. The time is saved
// every minute while a runner runs, so a crash or a closed launcher loses at most a minute. A gap longer than two
// minutes between two counts (the PC slept) is counted as two minutes, so sleep never adds hours.
public partial class MainWindow
{
    private readonly Dictionary<string, PlayRun> _playRuns = new(StringComparer.OrdinalIgnoreCase);
    private DispatcherTimer? _playTimer;
#if !AVALONIA
    private EXECUTION_STATE _beforePlay;
#endif
    private static readonly TimeSpan PlayTick = TimeSpan.FromMinutes(1);

    /// <summary>The key a CNF version's play time is saved under.</summary>
    private static string PlayKey(CnfRunner runner) => "cnf:" + runner.ToString().ToLowerInvariant();

    /// <summary>Starts counting for a runner. <paramref name="name"/> is shown on Home.</summary>
    private void PlayTimeStart(string key, string name)
    {
#if !AVALONIA   // Linux holds its idle inhibit where the game is started (LaunchService)
        // Windows does not always count gamepad input as activity. This request belongs to the
        // dispatcher thread and lasts only while it is tracking a game. Leave the power plan alone.
        if (_playRuns.Count == 0)
            _beforePlay = PInvoke.SetThreadExecutionState(EXECUTION_STATE.ES_CONTINUOUS |
                EXECUTION_STATE.ES_DISPLAY_REQUIRED | EXECUTION_STATE.ES_SYSTEM_REQUIRED);
#endif
        var now = Stopwatch.GetTimestamp();
        _playRuns.TryAdd(key, new PlayRun(name, now));
        PlayTimeCount(key, now);
        UpdatePlayTimeViews();
        SessionStarted(key);
        if (_playTimer == null)
        {
            _playTimer = new DispatcherTimer { Interval = PlayTick };
            _playTimer.Tick += (_, _) => PlayTimeCheckpoint();
        }
        _playTimer.Start();
    }

    /// <summary>Stops counting and saves. Returns a line for the log, or null when nothing was being counted.</summary>
    private string? PlayTimeStop(string key)
    {
        if (!_playRuns.TryGetValue(key, out var run)) return null;
        var now = Stopwatch.GetTimestamp();
        PlayTimeCount(key, now);
        _playRuns.Remove(key);
        _gameEnded[key] = Stopwatch.GetTimestamp();
        EndSharedPlay(key);
        if (_playRuns.Count == 0) StopPlayTracking();
        SavePlayTime();
        SessionEnded(key);
        SaveBackupAfterGame();   // the game's last save is backed up a few seconds later (MainWindow.SaveBackup.cs)
        var total = _config.PlayTime.TryGetValue(key, out var entry) ? entry.Seconds : 0;
        return $"Played {FormatPlayTime(run.Seconds)} this time, {FormatPlayTime(total)} in all.";
    }

    private void StopPlayTracking()
    {
        _playTimer?.Stop();
#if !AVALONIA
        if (_beforePlay == 0) return;
        PInvoke.SetThreadExecutionState(_beforePlay | EXECUTION_STATE.ES_CONTINUOUS);
        _beforePlay = 0;
#endif
    }

    /// <summary>Adds the time since the last count to the runner's total (a long gap counts as two minutes).</summary>
    private void PlayTimeCount(string key, long now)
    {
        if (!_playRuns.TryGetValue(key, out var run)) return;
        if (!_config.PlayTime.TryGetValue(key, out var entry) || entry == null)
            _config.PlayTime[key] = entry = new PlayTimeEntry();
        entry.Seconds += run.Count(now);
        entry.Name = run.Name;
        entry.LastPlayed = DateTime.Now;
    }

    /// <summary>Every minute while a runner runs, and when the launcher closes: the time so far is saved.</summary>
    private void PlayTimeCheckpoint()
    {
        if (_playRuns.Count == 0) return;
        var now = Stopwatch.GetTimestamp();
        foreach (var key in _playRuns.Keys.ToList()) PlayTimeCount(key, now);
        SavePlayTime();
    }

    private void SavePlayTime()
    {
        try { _configService.Save(_config); } catch { /* the next checkpoint tries again */ }
        UpdatePlayTimeViews();
    }

    /// <summary>"3 h 25 min", "25 min" or "less than a minute", in the current language.</summary>
    private static string FormatPlayTime(long seconds)
    {
        var minutes = seconds / 60;
        var hours = minutes / 60;
        minutes %= 60;
        var text = hours > 0 && minutes > 0
            ? string.Format(CultureInfo.InvariantCulture, "{0} h {1} min", hours, minutes)
            : hours > 0
                ? string.Format(CultureInfo.InvariantCulture, "{0} h", hours)
                : minutes > 0
                    ? string.Format(CultureInfo.InvariantCulture, "{0} min", minutes)
                    : "less than a minute";
        return text;
    }

    /// <summary>The play time line on the Launch page (selected runner) and the Play time card on Home.</summary>
    private void UpdatePlayTimeViews()
    {
        if (PlayTimeText != null)
        {
            var key = Selected?.Id;
            PlayTimeText.Text = key != null && _config.PlayTime.TryGetValue(key, out var e) && e is { Seconds: > 0 }
                ? Localizer.T($"Played: {FormatPlayTime(e.Seconds)}")
                : "";
            PlayTimeText.Visibility = PlayTimeText.Text.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        if (PlayTimeList == null) return;
        PlayTimeList.Children.Clear();
        var entries = _config.PlayTime.Where(p => p.Value != null && (p.Value.Seconds > 0 || _playRuns.ContainsKey(p.Key)))
            .OrderByDescending(p => p.Value.Seconds).ToList();
        PlayTimeEmptyText.Visibility = entries.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        PlayTimeTotalText.Text = entries.Count == 0
            ? ""
            : Localizer.T($"In all: {FormatPlayTime(entries.Sum(p => p.Value.Seconds))}");
        foreach (var (key, entry) in entries)
        {
            var row = new Grid { Margin = new Thickness(0, 10, 0, 0) };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var running = _playRuns.ContainsKey(key);
            var name = new TextBlock
            {
                Text = string.IsNullOrWhiteSpace(entry.Name) ? key : entry.Name,
                FontWeight = FontWeights.SemiBold,
                TextTrimming = TextTrimming.CharacterEllipsis,
                VerticalAlignment = VerticalAlignment.Center
            };
            name.SetResourceReference(TextBlock.ForegroundProperty, "Text.Heading");
            var last = entry.LastPlayed is { } when
                ? Localizer.T(running ? "Running now" : $"Last played {when.ToString("d", CultureInfo.CurrentCulture)}")
                : "";
            var time = new TextBlock
            {
                Text = Localizer.T(FormatPlayTime(entry.Seconds)) + (last.Length > 0 ? "  ·  " + last : ""),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(16, 0, 0, 0)
            };
            time.SetResourceReference(TextBlock.ForegroundProperty, "Text.BodyMuted");
            Grid.SetColumn(time, 1);
            row.Children.Add(name);
            row.Children.Add(time);
            PlayTimeList.Children.Add(row);
        }
    }
}
