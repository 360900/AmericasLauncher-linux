// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using Microsoft.Win32.SafeHandles;
using Windows.Win32;
using Windows.Win32.System.Threading;

namespace AmericasLauncher.Services;

/// <summary>
/// A process that was found running, read through the limited rights only. Some games refuse the full access
/// <see cref="Process.MainModule"/> and <see cref="Process.HasExited"/> ask for, and would look like they are not there.
/// The handle is held, so another process that later gets the same id is never taken for it.
/// </summary>
internal sealed class RunningProcess : IDisposable
{
    private const uint StillActive = 259;
    private readonly SafeFileHandle _handle;
    private readonly bool _canTerminate;

    private RunningProcess(SafeFileHandle handle, bool canTerminate, string path)
    {
        _handle = handle;
        _canTerminate = canTerminate;
        Path = path;
    }

    /// <summary>The full path of the exe.</summary>
    public string Path { get; }

    /// <summary>Null when the process is gone or Windows gives no access at all.</summary>
    public static RunningProcess? Open(int pid)
    {
        const PROCESS_ACCESS_RIGHTS query = PROCESS_ACCESS_RIGHTS.PROCESS_QUERY_LIMITED_INFORMATION;
        var canTerminate = true;
        var handle = PInvoke.OpenProcess_SafeHandle(query | PROCESS_ACCESS_RIGHTS.PROCESS_TERMINATE, false, (uint)pid);
        if (handle.IsInvalid)
        {
            handle.Dispose();
            canTerminate = false;
            handle = PInvoke.OpenProcess_SafeHandle(query, false, (uint)pid);
        }
        if (!handle.IsInvalid)
        {
            Span<char> buffer = new char[32768];
            var length = (uint)buffer.Length;
            if (PInvoke.QueryFullProcessImageName(handle, PROCESS_NAME_FORMAT.PROCESS_NAME_WIN32, buffer, ref length))
                return new RunningProcess(handle, canTerminate, new string(buffer[..(int)length]));
        }
        handle.Dispose();
        return null;
    }

    public bool HasExited => !PInvoke.GetExitCodeProcess(_handle, out var code) || code != StillActive;

    /// <summary>Asks Windows to end the process. False when it may not.</summary>
    public bool Terminate() => _canTerminate && PInvoke.TerminateProcess(_handle, 1);

    public void Dispose() => _handle.Dispose();
}
