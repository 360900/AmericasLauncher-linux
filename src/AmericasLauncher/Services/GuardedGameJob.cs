// SPDX-License-Identifier: GPL-2.0-only
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
#if !AVALONIA
using Microsoft.Win32.SafeHandles;
using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.Security;
using Windows.Win32.System.Console;
using Windows.Win32.System.JobObjects;
using Windows.Win32.System.Threading;
#endif

namespace AmericasLauncher.Services;

/// <summary>Tracks the guarded command wrapper, Vodka, and any in-game relaunches.</summary>
internal sealed class GuardedGameJob : IDisposable
{
#if AVALONIA
    private Process? _process;
    internal StreamWriter? Input { get; private set; }
    private volatile bool _writerMayBeRunning;
    internal bool CanRelease => !_writerMayBeRunning;

    internal Process Start(ProcessStartInfo start)
    {
        var process = new Process { StartInfo = start };
        if (!process.Start())
        {
            process.Dispose();
            throw new InvalidOperationException("Failed to start the process.");
        }
        _process = process;
        if (start.RedirectStandardInput)
            Input = process.StandardInput;
        _writerMayBeRunning = true;
        return process;
    }

    internal async Task WaitForExitAsync()
    {
        if (_process != null)
        {
            try { await _process.WaitForExitAsync().ConfigureAwait(false); }
            catch (InvalidOperationException) { }
        }
        _writerMayBeRunning = false;
    }

    internal void Stop()
    {
        try { _process?.Kill(entireProcessTree: true); }
        catch (InvalidOperationException) { }
        catch (Win32Exception) { }
    }

    public void Dispose()
    {
        try { Input?.Dispose(); }
        catch (IOException) { }
    }
#else
    private SafeFileHandle? _job;
    internal StreamWriter? Input { get; private set; }
    private volatile bool _writerMayBeRunning;
    internal bool CanRelease => !_writerMayBeRunning;

    internal unsafe Process Start(ProcessStartInfo start)
    {
        _job = PInvoke.CreateJobObject(null, (string)null!);
        if (_job.IsInvalid) throw new Win32Exception();

        var inherit = new SECURITY_ATTRIBUTES { nLength = (uint)sizeof(SECURITY_ATTRIBUTES), bInheritHandle = true };
        if (!PInvoke.CreatePipe(out var readPipe, out var writePipe, inherit, 0))
            throw new Win32Exception();
        using (readPipe)
        {
            try
            {
                if (!PInvoke.SetHandleInformation(writePipe, (uint)HANDLE_FLAGS.HANDLE_FLAG_INHERIT, 0))
                    throw new Win32Exception();

                var info = new STARTUPINFOW
                {
                    cb = (uint)sizeof(STARTUPINFOW),
                    dwFlags = STARTUPINFOW_FLAGS.STARTF_USESTDHANDLES,
                    hStdInput = new HANDLE(readPipe.DangerousGetHandle()),
                    hStdOutput = PInvoke.GetStdHandle(STD_HANDLE.STD_OUTPUT_HANDLE),
                    hStdError = PInvoke.GetStdHandle(STD_HANDLE.STD_ERROR_HANDLE)
                };
                var executable = start.FileName.Trim();
                if (!executable.StartsWith('"') || !executable.EndsWith('"')) executable = '"' + executable + '"';
                Span<char> command = (executable + " " + start.Arguments + '\0').ToCharArray();
                var environment = string.Join('\0', start.Environment.OrderBy(pair => pair.Key, StringComparer.OrdinalIgnoreCase)
                    .Select(pair => pair.Key + "=" + pair.Value)) + "\0\0";
                var flags = PROCESS_CREATION_FLAGS.CREATE_SUSPENDED | PROCESS_CREATION_FLAGS.CREATE_UNICODE_ENVIRONMENT;
                if (start.CreateNoWindow) flags |= PROCESS_CREATION_FLAGS.CREATE_NO_WINDOW;

                fixed (char* block = environment)
                {
                    if (!PInvoke.CreateProcess(null!, ref command, null, null, true, flags, block,
                            start.WorkingDirectory, info, out var child))
                        throw new Win32Exception();

                    using var processHandle = new SafeFileHandle(child.hProcess, ownsHandle: true);
                    using var thread = new SafeFileHandle(child.hThread, ownsHandle: true);
                    Process? process = null;
                    try
                    {
                        // The wrapper cannot start a descendant before assignment succeeds.
                        if (!PInvoke.AssignProcessToJobObject(_job, processHandle)) throw new Win32Exception();
                        process = Process.GetProcessById((int)child.dwProcessId);
                        _ = process.SafeHandle; // Keep the original process identity even after the wrapper exits.
                        Input = new StreamWriter(new FileStream(writePipe, FileAccess.Write), Console.InputEncoding)
                        {
                            AutoFlush = true
                        };
                        if (PInvoke.ResumeThread(thread) == uint.MaxValue) throw new Win32Exception();
                        _writerMayBeRunning = true;
                        return process;
                    }
                    catch (Exception startError)
                    {
                        // A failed start never resumed the wrapper. Report if
                        // Windows also refuses to remove that suspended process.
                        var cleanupError = PInvoke.TerminateProcess(processHandle, 1) ? null : new Win32Exception();
                        process?.Dispose();
                        if (cleanupError != null)
                            throw new IOException("Could not remove the suspended launcher process.", new AggregateException(startError, cleanupError));
                        throw;
                    }
                }
            }
            catch
            {
                writePipe.Dispose();
                throw;
            }
        }
    }

    private unsafe bool IsEmpty()
    {
        JOBOBJECT_BASIC_ACCOUNTING_INFORMATION info;
        return PInvoke.QueryInformationJobObject(_job!, JOBOBJECTINFOCLASS.JobObjectBasicAccountingInformation,
            new Span<byte>(&info, sizeof(JOBOBJECT_BASIC_ACCOUNTING_INFORMATION))) && info.ActiveProcesses == 0;
    }

    internal async Task WaitForExitAsync()
    {
        // A failed query is not proof of exit. Keep the writer lock while retrying.
        while (!IsEmpty()) await Task.Delay(200).ConfigureAwait(false);
        _writerMayBeRunning = false;
    }

    internal void Stop()
    {
        if (_job != null && !PInvoke.TerminateJobObject(_job, 1) && !IsEmpty())
            throw new Win32Exception();
    }

    public void Dispose()
    {
        try { Input?.Dispose(); }
        catch (IOException) { /* The child closed its pipe. */ }
        finally { _job?.Dispose(); }
    }
#endif
}
