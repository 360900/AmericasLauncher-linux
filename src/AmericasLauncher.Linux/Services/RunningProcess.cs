// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;

namespace AmericasLauncher.Services;

/// <summary>Linux stand-in for the Windows RunningProcess: tracks a found game process by pid.</summary>
internal sealed class RunningProcess : IDisposable
{
    private Process? _process;
    private readonly int _pid;

    private RunningProcess(Process process, int pid, string path)
    {
        _process = process;
        _pid = pid;
        Path = path;
    }

    public string Path { get; }

    public static RunningProcess? Open(int pid)
    {
        try
        {
            var process = Process.GetProcessById(pid);
            string? path = null;
            try
            {
                var info = new FileInfo(System.IO.Path.Combine("/proc", pid.ToString(), "exe"));
                if (info.ResolveLinkTarget(true) is { } target) path = target.FullName;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            if (string.IsNullOrEmpty(path))
            {
                try { path = process.MainModule?.FileName; } catch { }
            }
            return new RunningProcess(process, pid, path ?? "");
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            return null;
        }
    }

    public bool HasExited
    {
        get
        {
            try { return _process == null || _process.HasExited; }
            catch { return true; }
        }
    }

    public bool Terminate()
    {
        try
        {
            if (_process is { HasExited: false }) _process.Kill(entireProcessTree: true);
            return true;
        }
        catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception or NotSupportedException)
        {
            return false;
        }
    }

    public void Dispose()
    {
        _process?.Dispose();
        _process = null;
    }
}
