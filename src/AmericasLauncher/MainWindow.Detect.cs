// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
#if !AVALONIA
using System.Windows.Controls;
using ;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

// Finds a running game the launcher is not following: one left running when the launcher was closed and opened again,
// or one started outside it. A game is a process with a window whose exe is one of the runners' own exes. A found game
// is tracked like one the launcher started (play time, running screen, no second start), except that its log and input
// belong to whoever started it and cannot be picked up.
public partial class MainWindow
{
    private sealed record GameExe(string Key, string Name, string Exe);

    private readonly Dictionary<string, RunningProcess> _detected = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, long> _gameEnded = new(StringComparer.OrdinalIgnoreCase);
    private static readonly TimeSpan DetectTick = TimeSpan.FromSeconds(3);
    private static readonly TimeSpan EndGrace = TimeSpan.FromSeconds(6);   // a stopped game takes a moment to go
    private DispatcherTimer? _detectTimer;
    private bool _detecting;

    private void StartGameDetection()
    {
        if (_detectTimer != null) return;
        // The launch button swaps between Play and Stop as runners are picked: the lock follows it.
#if AVALONIA
        LaunchButton.PropertyChanged += (_, e) => { if (e.Property == ContentControl.ContentProperty) UpdatePlayLocks(); };
#else
        System.ComponentModel.DependencyPropertyDescriptor.FromProperty(ContentControl.ContentProperty, typeof(Button))
            .AddValueChanged(LaunchButton, (_, _) => UpdatePlayLocks());
#endif
        _detectTimer = new DispatcherTimer { Interval = DetectTick };
        _detectTimer.Tick += async (_, _) => await DetectGamesAsync();
        _detectTimer.Start();
        _ = DetectGamesAsync();
    }

    /// <summary>The exe each runner's game runs as.</summary>
    private List<GameExe> KnownGameExes()
    {
        var known = new List<GameExe>();
        void Add(string key, string name, Func<string> exe)
        {
            try
            {
                if (exe() is { Length: > 0 } path) known.Add(new GameExe(key, name, Path.GetFullPath(path)));
            }
            catch { /* a folder or release record that cannot be read: that runner is not watched */ }
        }
        Add("nvidia", "Darner", () => NvidiaExe);
        Add("revictory", "ReVIctory", () => ReVIctoryExe);
        foreach (var cnf in Enum.GetValues<CnfRunner>())
            Add(PlayKey(cnf), CnfDisplayName(cnf), () => Path.Combine(CnfFolderFor(cnf), "bin", "larp.exe"));
        foreach (var profile in _profiles.Where(p => !p.IsPageRunner))   // Vodka and others are not all on the Launch list
            Add(profile.Id, DiscordBuildName(profile), () => RunnerService.ExePath(profile));
        return known;
    }

    /// <summary>Running processes with a window whose exe is a runner's. The caller disposes them.</summary>
    private static List<(GameExe Game, RunningProcess Process, DateTime Started)> FindGames(List<GameExe> known)
    {
        var found = new List<(GameExe Game, RunningProcess Process, DateTime Started)>();
        foreach (var group in known.GroupBy(k => Path.GetFileNameWithoutExtension(k.Exe), StringComparer.OrdinalIgnoreCase))
            foreach (var process in Process.GetProcessesByName(group.Key))
                using (process)
                {
                    try
                    {
                        // A window: console tools run from the same exe (a settings command, a driver profile) have none.
                        if (process.MainWindowHandle == IntPtr.Zero || RunningProcess.Open(process.Id) is not { } running) continue;
                        var game = group.FirstOrDefault(k => string.Equals(k.Exe, running.Path, StringComparison.OrdinalIgnoreCase));
                        if (game == null || found.Any(f => f.Game.Key == game.Key)) { running.Dispose(); continue; }
                        var started = DateTime.UtcNow;
                        try { started = process.StartTime.ToUniversalTime(); }
                        catch { /* counted from now */ }
                        found.Add((game, running, started));
                    }
                    catch { /* it has just exited */ }
                }
        return found;
    }

    private async Task DetectGamesAsync()
    {
        if (_detecting) return;
        _detecting = true;
        try
        {
            EndDetectedGames();
            var known = KnownGameExes();
            var found = await Task.Run(() => FindGames(known));
            // Exes of the games the launcher itself started: their processes are already followed.
            var own = known.Where(k => _playRuns.ContainsKey(k.Key) && !_detected.ContainsKey(k.Key))
                .Select(k => k.Exe).ToHashSet(StringComparer.OrdinalIgnoreCase);
            foreach (var (game, process, started) in found)
            {
                var justEnded = _gameEnded.TryGetValue(game.Key, out var at) && Stopwatch.GetElapsedTime(at) < EndGrace;
                if (_playRuns.ContainsKey(game.Key) || own.Contains(game.Exe) || justEnded || process.HasExited) process.Dispose();
                else AdoptGame(game, process, started);
            }
        }
        catch { /* the next tick looks again */ }
        finally { _detecting = false; }
    }

    private void AdoptGame(GameExe game, RunningProcess process, DateTime started)
    {
        _detected[game.Key] = process;
        DiscordRpcService.SetBuild(game.Name);
        PlayTimeStart(game.Key, game.Name);
        // The clock shows how long the game has been up, not how long the launcher has known.
        var index = _sessions.FindIndex(s => s.Key == game.Key);
        if (index >= 0) _sessions[index] = (game.Key, started);
        UpdateSessionClock();
    }

    private void EndDetectedGames()
    {
        foreach (var (key, process) in _detected.ToList())
        {
            if (!process.HasExited) continue;
            _detected.Remove(key);
            process.Dispose();
            PlayTimeStop(key);
            if (_playRuns.Count == 0) DiscordRpcService.ClearBuild();
        }
    }

    /// <summary>Stop game for a game the launcher did not start. False when it could not be closed.</summary>
    private bool StopDetectedGame(string key)
    {
        if (!_detected.TryGetValue(key, out var process)) return false;
        process.Terminate();
        for (var i = 0; i < 30 && !process.HasExited; i++) Thread.Sleep(100);
        var gone = process.HasExited;
        EndDetectedGames();
        return gone;
    }

    /// <summary>One game at a time: true, and the running screen is brought back, when a game is already running.</summary>
    private bool BlockedByRunningGame()
    {
        if (_sessions.Count == 0) return false;
        _sessionLeft = false;
        ShowSession(_sessions[^1].Key);
        SessionStatusText.Text = Localizer.T("Stop the running game before starting another one.");
        return true;
    }
}
