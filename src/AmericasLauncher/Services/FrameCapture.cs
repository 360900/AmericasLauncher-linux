// SPDX-License-Identifier: GPL-3.0-only
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;

namespace AmericasLauncher.Services;

/// <summary>Optional timed captures using a PresentMon console executable chosen for this run.</summary>
internal static class FrameCapture
{
    internal sealed record Target(string Label, string Path, int Pid, DateTime Started)
    {
        public override string ToString() => $"{Label}  ·  PID {Pid}";
    }

    // The runner may be a child of cmd or PowerShell. Never measure that shell or
    // decide that an unrelated process with a matching executable name is the game.
    internal static List<Target> Find(string label, string path)
    {
        var targets = new List<Target>();
        if (!Path.IsPathFullyQualified(path) || !File.Exists(path)) return targets;
        foreach (var process in Process.GetProcessesByName(Path.GetFileNameWithoutExtension(path)))
        {
            using (process)
            {
                try
                {
                    if (string.Equals(process.MainModule?.FileName, path, StringComparison.OrdinalIgnoreCase))
                        targets.Add(new(label, path, process.Id, process.StartTime.ToUniversalTime()));
                }
                catch (Exception ex) when (ex is Win32Exception or InvalidOperationException or NotSupportedException)
                { /* Exited or unreadable. */ }
            }
        }
        return targets;
    }

    internal static bool IsCurrent(Target target) => Find(target.Label, target.Path).Contains(target);

    internal static ProcessStartInfo Command(string tool, int pid, int duration, string session, bool stop = false)
    {
        if (!Path.IsPathFullyQualified(tool) ||
            !Path.GetFileName(tool).StartsWith("PresentMon", StringComparison.OrdinalIgnoreCase) ||
            !Path.GetExtension(tool).Equals(".exe", StringComparison.OrdinalIgnoreCase) ||
            pid <= 0 || duration is < 10 or > 600)
            throw new ArgumentException();
        var info = new ProcessStartInfo
        {
            FileName = tool, UseShellExecute = false, CreateNoWindow = true,
            WorkingDirectory = Path.GetDirectoryName(tool)!,
            RedirectStandardOutput = true, RedirectStandardError = true
        };
        info.ArgumentList.Add("--session_name");
        info.ArgumentList.Add(session);
        if (stop) info.ArgumentList.Add("--terminate_existing_session");
        else
        {
            string[] args = ["--process_id", pid.ToString(CultureInfo.InvariantCulture),
                "--delay", "5", "--timed", duration.ToString(CultureInfo.InvariantCulture),
                "--terminate_after_timed", "--terminate_on_proc_exit", "--no_track_input",
                "--no_console_stats", "--output_stdout", "--v1_metrics"];
            foreach (var arg in args) info.ArgumentList.Add(arg);
        }
        return info;
    }

    internal static async Task<FrameReport> RunAsync(string tool, Target target, int duration, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        var session = "AmericasLauncher-" + Guid.NewGuid().ToString("N");
        var start = Command(tool, target.Pid, duration, session);
        // The optional stop command must refer to exactly the same executable.
        using var held = File.Open(tool, FileMode.Open, FileAccess.Read, FileShare.Read);
        if (!IsCurrent(target)) throw new InvalidOperationException();
        using var process = Process.Start(start) ?? throw new InvalidOperationException();
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(token);
        limit.CancelAfter(TimeSpan.FromSeconds(duration + 25));
        try
        {
            var drain = process.StandardError.BaseStream.CopyToAsync(Stream.Null, limit.Token);
            using var data = new MemoryStream();
            var buffer = new byte[32768];
            int n;
            while ((n = await process.StandardOutput.BaseStream.ReadAsync(buffer, limit.Token)) > 0)
            {
                if (data.Length + n > FrameReport.MaxCsvBytes) throw new InvalidDataException();
                data.Write(buffer, 0, n);
            }
            await process.WaitForExitAsync(limit.Token);
            await drain;
            if (process.ExitCode != 0) throw new InvalidOperationException();
            data.Position = 0;
            using var reader = new StreamReader(data, Encoding.UTF8, true);
            var report = await Task.Run(() => FrameReport.Read(reader, target.Pid, token), token);
            // An early game exit must not silently produce a short benchmark.
            if (report.Seconds < duration * 0.95 || report.Seconds > duration * 1.05)
                throw new InvalidDataException();
            return report;
        }
        finally
        {
            if (!process.HasExited)
            {
                // Target only the unique session started above. The game and any
                // concurrent PresentMon instances belong to the player.
                try
                {
                    using var stop = Process.Start(Command(tool, target.Pid, duration, session, stop: true));
                    using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(4));
                    if (stop != null)
                    {
                        try { await stop.WaitForExitAsync(timeout.Token); }
                        finally { if (!stop.HasExited) stop.Kill(); }
                    }
                    await process.WaitForExitAsync(timeout.Token);
                }
                catch (Exception ex) when (ex is OperationCanceledException or Win32Exception or InvalidOperationException) { }
                if (!process.HasExited) process.Kill();
            }
        }
    }
}
