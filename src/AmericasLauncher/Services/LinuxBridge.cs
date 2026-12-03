// SPDX-License-Identifier: GPL-2.0-only
// Linux (Bazzite) mode: when the launcher runs under Wine/Proton, the "Linux - Bazzite (corgi)" runner does its
// work through ~/americas-bridge.sh on the Linux side (git, distrobox build, run-nvidia.sh), started with
// Wine's "start.exe /unix". Nothing is built or run on the Windows side for that runner.
using System.Diagnostics;
using System.IO;
using Microsoft.Win32;
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

public static class LinuxBridge
{
    public const string RunnerId = "bazzite";

    public static bool IsLinuxRunner(RunnerProfile p) =>
        string.Equals(p.Id, RunnerId, StringComparison.OrdinalIgnoreCase);

    /// <summary>True when the launcher runs under Wine (Proton included).</summary>
    public static bool IsWine { get; } = DetectWine();

    private static bool DetectWine()
    {
        try
        {
            using var key = Registry.LocalMachine.OpenSubKey(@"Software\Wine");
            return key != null;
        }
        catch { return false; }
    }

    /// <summary>The Linux home folder, e.g. /home/Nogy (Wine passes HOME through; WINEHOMEDIR as a fallback).</summary>
    public static string UnixHome
    {
        get
        {
            var home = Environment.GetEnvironmentVariable("HOME");
            if (!string.IsNullOrWhiteSpace(home) && home.StartsWith('/')) return home.TrimEnd('/');
            var wh = Environment.GetEnvironmentVariable("WINEHOMEDIR") ?? "";   // \??\Z:\home\Nogy
            var i = wh.IndexOf(@"Z:\", StringComparison.OrdinalIgnoreCase);
            if (i >= 0) return wh[(i + 2)..].Replace('\\', '/').TrimEnd('/');
            return "/home/" + Environment.UserName;
        }
    }

    /// <summary>A Linux path as Windows sees it through Wine's Z: drive.</summary>
    public static string ToWindows(string unixPath) => @"Z:" + unixPath.Replace('/', '\\');

    public static string BridgeScript => UnixHome + "/americas-bridge.sh";
    public static string SourceDirWindows => ToWindows(UnixHome + "/victory-brayan");

    public static bool HasBridge => File.Exists(ToWindows(BridgeScript));

    private const string WorkDir = "/tmp/americas-bridge";

    /// <summary>
    /// Runs one action of the Linux helper and streams its output to <paramref name="log"/>.
    /// Returns the helper's exit code (-1 if it could not be started).
    /// </summary>
    public static async Task<int> RunAsync(string action, Action<string> log, CancellationToken ct = default,
        string? extra = null)
    {
        if (!HasBridge)
        {
            log($"[!!] {BridgeScript} is missing. Install the Linux helper first (see README-linux.md).");
            return -1;
        }

        var id = $"{action}-{Guid.NewGuid():N}";
        var unixLog = $"{WorkDir}/{id}.log";
        var unixDone = $"{WorkDir}/{id}.done";
        var winDir = ToWindows(WorkDir);
        Directory.CreateDirectory(winDir);
        File.WriteAllText(ToWindows(unixLog), "");

        if (!Start(action, unixLog, unixDone, extra))
        {
            log("[!!] Wine could not start the Linux helper (start.exe /unix).");
            return -1;
        }

        var doneWin = ToWindows(unixDone);
        try
        {
            using var fs = new FileStream(ToWindows(unixLog), FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var reader = new StreamReader(fs);
            while (true)
            {
                var line = await reader.ReadLineAsync(ct);
                if (line != null) { log(line); continue; }
                if (File.Exists(doneWin))
                {
                    while ((line = await reader.ReadLineAsync(ct)) != null) log(line);
                    break;
                }
                await Task.Delay(250, ct);
            }
            var text = (await File.ReadAllTextAsync(doneWin, ct)).Trim();
            return int.TryParse(text, out var code) ? code : -1;
        }
        finally
        {
            try { File.Delete(ToWindows(unixLog)); File.Delete(doneWin); } catch { }
        }
    }

    /// <summary>Runs an action and returns its output instead of logging it.</summary>
    public static async Task<(int Code, string Output)> CaptureAsync(string action, CancellationToken ct = default)
    {
        var lines = new List<string>();
        var code = await RunAsync(action, s => { lock (lines) lines.Add(s); }, ct);
        lock (lines) return (code, string.Join("\n", lines));
    }

    /// <summary>Starts an action without waiting for it (used to stop the game).</summary>
    public static void Fire(string action)
    {
        if (!HasBridge) return;
        Directory.CreateDirectory(ToWindows(WorkDir));
        var id = $"{action}-{Guid.NewGuid():N}";
        Start(action, $"{WorkDir}/{id}.log", $"{WorkDir}/{id}.done", null);
    }

    private static bool Start(string action, string unixLog, string unixDone, string? extra)
    {
        var psi = new ProcessStartInfo
        {
            FileName = "start.exe",
            UseShellExecute = false,
            CreateNoWindow = true,
        };
        foreach (var a in new[] { "/unix", "/bin/bash", BridgeScript, action, unixLog, unixDone })
            psi.ArgumentList.Add(a);
        if (!string.IsNullOrEmpty(extra)) psi.ArgumentList.Add(extra);
        try
        {
            using var p = Process.Start(psi);
            return p != null;
        }
        catch { return false; }
    }

    /// <summary>
    /// A Windows process that stays alive while the game runs on the Linux side (until the "play" action's
    /// done file appears), so the launcher's Play / Stop Game button and "game exited" logic keep working.
    /// </summary>
    public static Process StartPlayWatcher(string doneUnix)
    {
        var psi = new ProcessStartInfo
        {
            FileName = Environment.ProcessPath ?? Path.Combine(AppContext.BaseDirectory, "AmericasLauncher.exe"),
            UseShellExecute = false,
            CreateNoWindow = true,
        };
        psi.ArgumentList.Add("--wait-file");
        psi.ArgumentList.Add(ToWindows(doneUnix));
        return new Process { StartInfo = psi, EnableRaisingEvents = true };
    }

    /// <summary>Starts the game on the Linux side; returns the done file to watch.</summary>
    public static string StartPlay(string extra)
    {
        Directory.CreateDirectory(ToWindows(WorkDir));
        var id = $"play-{Guid.NewGuid():N}";
        var unixLog = $"{WorkDir}/{id}.log";
        var unixDone = $"{WorkDir}/{id}.done";
        File.WriteAllText(ToWindows(unixLog), "");
        if (!Start("play", unixLog, unixDone, extra))
            throw new InvalidOperationException("Wine could not start the Linux helper (start.exe /unix).");
        PlayLogUnix = unixLog;
        return unixDone;
    }

    public static string? PlayLogUnix { get; private set; }
}
