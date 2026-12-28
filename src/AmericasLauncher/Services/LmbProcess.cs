// SPDX-License-Identifier: GPL-2.0-only
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace AmericasLauncher.Services;

/// <summary>
/// Runs an LMB .cmd script with no console window. Its output goes to the launcher log line by line, and a
/// "Press any key" prompt (pause) is answered by the launcher, so the script ends like it would in a window.
/// The running process's input is kept, so the log box can send text to it.
/// </summary>
public static class LmbProcess
{
    private static Process? _running;

    /// <summary>True while a script is running and takes log input.</summary>
    public static bool IsRunning => _running is { HasExited: false };

    /// <summary>Sends one line to the running script's input. Returns false when nothing is running.</summary>
    public static bool SendLine(string text)
    {
        var proc = _running;
        if (proc is not { HasExited: false }) return false;
        proc.StandardInput.WriteLine(text);
        proc.StandardInput.Flush();
        return true;
    }

    /// <summary>
    /// Runs the script with the given arguments and returns its exit code. <paramref name="pauseMessage"/> is logged
    /// once when the script reaches its pause, right before the launcher presses a key for it.
    /// </summary>
    public static Task<int> RunAsync(string script, string arguments, string workDir, Action<string> log, string? pauseMessage) =>
        RunProcessAsync(new ProcessStartInfo("cmd.exe", $"/d /c chcp 65001>nul & call \"{script}\" {arguments}")
        {
            WorkingDirectory = workDir,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
        }, log, pauseMessage);

    /// <summary>
    /// Runs an exe directly, with each argument passed as it is (JSON with quotes included). Used for larp-launcher.exe,
    /// whose --hardware value is JSON that a cmd script would break.
    /// </summary>
    public static Task<int> RunExeAsync(string exe, IReadOnlyList<string> arguments, string workDir, Action<string> log, string? pauseMessage)
    {
        var psi = new ProcessStartInfo(exe)
        {
            WorkingDirectory = workDir,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
        };
        foreach (var argument in arguments) psi.ArgumentList.Add(argument);
        return RunProcessAsync(psi, log, pauseMessage);
    }

    private static async Task<int> RunProcessAsync(ProcessStartInfo psi, Action<string> log, string? pauseMessage)
    {
        if (IsRunning) throw new InvalidOperationException("Another LMB step is still running.");
        using var proc = Process.Start(psi) ?? throw new InvalidOperationException("The script did not start.");
        _running = proc;
        try
        {
            var stdout = Pump(proc, proc.StandardOutput, log, pauseMessage);
            var stderr = Pump(proc, proc.StandardError, log, pauseMessage);
            await Task.WhenAll(stdout, stderr);
            await Task.Run(proc.WaitForExit);
            return proc.ExitCode;
        }
        finally
        {
            if (ReferenceEquals(_running, proc)) _running = null;
        }
    }

    /// <summary>Reads a stream character by character, so a prompt without a line end (Press any key...) still shows.</summary>
    private static async Task Pump(Process proc, StreamReader reader, Action<string> log, string? pauseMessage)
    {
        var line = new StringBuilder();
        var buffer = new char[256];
        while (true)
        {
            var n = await reader.ReadAsync(buffer, 0, buffer.Length);
            if (n == 0) break;
            for (var i = 0; i < n; i++)
            {
                var c = buffer[i];
                if (c == '\r') continue;
                if (c == '\n')
                {
                    log(line.ToString());
                    line.Clear();
                    continue;
                }
                line.Append(c);
                // pause prints "Press any key to continue . . ." and then waits, so the wait starts after the dots
                if (IsPausePrompt(line))
                {
                    log(line.ToString());
                    line.Clear();
                    if (pauseMessage != null) log(pauseMessage);
                    AnswerPause(proc);
                }
            }
        }
        if (line.Length > 0) log(line.ToString());
    }

    private static bool IsPausePrompt(StringBuilder line) =>
        line.ToString().Contains("Press any key", StringComparison.OrdinalIgnoreCase) &&
        line.ToString().TrimEnd().EndsWith(". . .", StringComparison.Ordinal);

    private static void AnswerPause(Process proc)
    {
        try
        {
            proc.StandardInput.WriteLine();
            proc.StandardInput.Flush();
        }
        catch (IOException) { }
    }
}
