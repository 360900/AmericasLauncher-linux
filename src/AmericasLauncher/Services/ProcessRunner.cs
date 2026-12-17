// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;

namespace AmericasLauncher.Services;

public static class ProcessRunner
{
    /// <summary>
    /// A checkout the launcher made while it ran as administrator belongs to the Administrators group, and Git then
    /// refuses to work in it ("detected dubious ownership"). Returns the path to allow for this one process when
    /// <paramref name="directory"/> is a checkout owned by this user or by Administrators; null otherwise, so a
    /// folder another user made stays refused.
    /// </summary>
    private static string? OwnRepository(string? directory)
    {
        if (string.IsNullOrEmpty(directory)) return null;
        try
        {
            var folder = new DirectoryInfo(Path.GetFullPath(directory));
            var git = new DirectoryInfo(Path.Combine(folder.FullName, ".git"));
            if (!git.Exists) return null;
            using var identity = WindowsIdentity.GetCurrent();
            foreach (var part in new[] { folder, git })
            {
                if (part.GetAccessControl(AccessControlSections.Owner).GetOwner(typeof(SecurityIdentifier))
                        is not SecurityIdentifier owner
                    || !(owner.IsWellKnown(WellKnownSidType.BuiltinAdministratorsSid) || owner == identity.User))
                    return null;
            }
            return folder.FullName.TrimEnd('\\').Replace('\\', '/');
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            return null;
        }
    }

    /// <summary>
    /// Git must never ask for a login. GIT_TERMINAL_PROMPT=0 only stops the console prompt: Git Credential Manager
    /// (installed with Git for Windows) still opened a GitHub sign-in window when a repository was not found or
    /// private (for example a deleted runner or a mistyped Custom Runner URL), and signing in did nothing.
    /// Every runner here is a public repository, so no credentials are used at all.
    /// </summary>
    public static void NoGitPrompts(IDictionary<string, string?> env, string? workingDirectory = null)
    {
        env["GIT_TERMINAL_PROMPT"] = "0";        // no console prompt
        env["GCM_INTERACTIVE"] = "never";        // Git Credential Manager: no sign-in window
        env["GIT_ASKPASS"] = "echo";             // no askpass program either
        env["SSH_ASKPASS"] = "echo";
        // Keep explicitly supplied network overrides, including http.<url>.proxy. Do not enable
        // unrelated user settings such as URL rewrites, credential helpers or external commands.
        var keep = 0;
        if (env.TryGetValue("GIT_CONFIG_COUNT", out var raw) && int.TryParse(raw, out var count) && count <= env.Count)
        {
            for (var i = 0; i < count; i++)
            {
                if (!env.TryGetValue($"GIT_CONFIG_KEY_{i}", out var key) || key == null || !IsGitNetworkSetting(key)
                    || !env.TryGetValue($"GIT_CONFIG_VALUE_{i}", out var value) || value == null) continue;
                env[$"GIT_CONFIG_KEY_{keep}"] = key;
                env[$"GIT_CONFIG_VALUE_{keep}"] = value;
                keep++;
            }
        }
        env[$"GIT_CONFIG_KEY_{keep}"] = "credential.helper";
        env[$"GIT_CONFIG_VALUE_{keep}"] = "";
        keep++;
        // The settings below are the only ones Git reads here, so the user's own safe.directory never applies.
        if (OwnRepository(workingDirectory) is { } repository)
        {
            env[$"GIT_CONFIG_KEY_{keep}"] = "safe.directory";
            env[$"GIT_CONFIG_VALUE_{keep}"] = repository;
            keep++;
        }
        env["GIT_CONFIG_COUNT"] = keep.ToString(System.Globalization.CultureInfo.InvariantCulture);
        env["GIT_CONFIG_NOSYSTEM"] = "1";   // skips etc/gitconfig, where credential.helper=manager lives
        env["GIT_CONFIG_GLOBAL"] = EmptyGitConfigFile();   // in place of the user's ~/.gitconfig (git 2.32+)
    }

    /// <summary>
    /// An empty file for git to read in place of the user's ~/.gitconfig. The device name "NUL" did that on most
    /// PCs, but on some every git command stopped with "fatal: unable to access 'NUL': Invalid argument" before it
    /// did anything, so no source could be downloaded. A real file is read by every git. It is emptied again if
    /// something wrote to it, so a setting never carries over. "NUL" is only the answer when the file cannot be made.
    /// </summary>
    public static string EmptyGitConfigFile(string? folder = null)
    {
        folder ??= Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AmericasLauncher", "git");
        var file = Path.Combine(folder, "empty.gitconfig");
        try
        {
            var info = new FileInfo(file);
            if (!info.Exists || info.Length != 0)
            {
                Directory.CreateDirectory(folder);
                File.WriteAllBytes(file, []);
            }
            return file;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return "NUL";
        }
    }

    private static bool IsGitNetworkSetting(string key) =>
        key.StartsWith("http.", StringComparison.OrdinalIgnoreCase)
        && key[(key.LastIndexOf('.') + 1)..].ToLowerInvariant() is "proxy" or "sslcainfo" or "sslcapath" or "proxysslcainfo" or "proxysslcapath";

    /// <summary>
    /// A PATH entry with a stray quote mark (a lone <c>"</c> entry, or <c>C:\Program Files\NVIDIA Corporation\NVIDIA
    /// NvDLISR"</c> as some installers write it) breaks every batch file that reads PATH: vcvars64.bat then stops with
    /// exit code 255 before it prints anything, so a build failed at its first line with no reason given (issue #693).
    /// A quote is never part of a folder name, so the quotes are taken out of PATH for the processes the launcher
    /// starts. The user's own PATH in Windows is not changed.
    /// </summary>
    public static void CleanPath(IDictionary<string, string?> env)
    {
        var key = env.Keys.FirstOrDefault(k => string.Equals(k, "PATH", StringComparison.OrdinalIgnoreCase));
        if (key == null || env[key] is not { } path || !path.Contains('"')) return;
        env[key] = CleanPathValue(path);
    }

    /// <summary>PATH without quote marks and without the entries that are left empty.</summary>
    public static string CleanPathValue(string path) =>
        string.Join(';', path.Split(';').Select(entry => entry.Replace("\"", "").Trim()).Where(entry => entry.Length > 0));

    /// <summary>How many PATH entries of this process have a quote mark (0 when PATH is fine).</summary>
    public static int QuotedPathEntries() =>
        (Environment.GetEnvironmentVariable("PATH") ?? "").Split(';').Count(entry => entry.Contains('"'));

    /// <summary>
    /// Runs a console process hidden and forwards every output line to <paramref name="log"/>.
    /// <paramref name="log"/> may be called from background threads.
    /// </summary>
    public static async Task<int> RunAsync(
        string fileName, string arguments, string? workingDirectory,
        Action<string> log, CancellationToken ct = default,
        IReadOnlyDictionary<string, string?>? environment = null)
    {
        if (GitInstallation.IsGit(fileName))
        {
            var git = await GitInstallation.FindAsync(ct);
            if (git == null)
            {
                log("[!!] Git is unavailable. Install Git for Windows and try again.");
                return -1;
            }
            fileName = git;
        }
        var psi = new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = arguments,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        if (!string.IsNullOrEmpty(workingDirectory)) psi.WorkingDirectory = workingDirectory;
        if (environment != null) LaunchOptionsService.Apply(psi.Environment, environment);
        NoGitPrompts(psi.Environment, workingDirectory);
        CleanPath(psi.Environment);   // last, so a PATH passed in or set by launch options is cleaned too

        using var process = new Process { StartInfo = psi };
        process.OutputDataReceived += (_, e) => { if (e.Data != null) log(e.Data); };
        process.ErrorDataReceived += (_, e) => { if (e.Data != null) log(e.Data); };

        process.Start();
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();
        try
        {
            await process.WaitForExitAsync(ct);
        }
        catch (OperationCanceledException)
        {
            try { process.Kill(entireProcessTree: true); } catch { /* already exited */ }
            throw;
        }
        return process.ExitCode;
    }

    /// <summary>
    /// Runs a console process hidden and returns its stdout as a string (stderr is discarded).
    /// Returns an empty string on non-zero exit or error.
    /// </summary>
    public static async Task<string> RunAndCaptureAsync(
        string fileName, string arguments, string? workingDirectory,
        CancellationToken ct = default)
    {
        if (GitInstallation.IsGit(fileName))
        {
            var git = await GitInstallation.FindAsync(ct);
            if (git == null) return string.Empty;
            fileName = git;
        }
        var psi = new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = arguments,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        if (!string.IsNullOrEmpty(workingDirectory)) psi.WorkingDirectory = workingDirectory;
        NoGitPrompts(psi.Environment, workingDirectory);
        CleanPath(psi.Environment);

        try
        {
            using var process = new Process { StartInfo = psi };
            var sb = new StringBuilder();
            process.OutputDataReceived += (_, e) => { if (e.Data != null) sb.AppendLine(e.Data); };
            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
            await process.WaitForExitAsync(ct);
            return process.ExitCode == 0 ? sb.ToString() : string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }

    /// <summary>
    /// Runs a console process hidden with redirected stdin, stdout, and stderr.
    /// Calls <paramref name="setInputSender"/> with a line-sending delegate while running, and null when done.
    /// Output is read as characters, not lines: a progress bar that only redraws one line with carriage
    /// returns (curl's <c>--progress-bar</c>) shows up in the log as it moves (at most about once a second).
    /// With <paramref name="closeInput"/> the process's input is closed right away: a <c>pause</c> or a prompt
    /// then returns at once instead of waiting for a key nobody can press.
    /// <paramref name="argumentList"/> is used in place of <paramref name="arguments"/> when given. With
    /// <paramref name="limitMemory"/> a start that is not a .exe gets the memory limit a .exe gets (Linux).
    /// </summary>
    public static async Task<int> RunInteractiveAsync(
        string fileName, string arguments, string? workingDirectory,
        Action<string> log, Action<Action<string>?> setInputSender,
        CancellationToken ct = default,
        IReadOnlyDictionary<string, string?>? environment = null,
        bool closeInput = false,
        Action<string>? partial = null,
        IEnumerable<string>? argumentList = null,
        bool limitMemory = false)
    {
        var psi = new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = arguments,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        if (!string.IsNullOrEmpty(workingDirectory)) psi.WorkingDirectory = workingDirectory;
        foreach (var a in argumentList ?? []) psi.ArgumentList.Add(a);
        if (environment != null) LaunchOptionsService.Apply(psi.Environment, environment);
        NoGitPrompts(psi.Environment, workingDirectory);
        if (fileName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) await Proton.EnsureAsync(log, ct);
        else if (limitMemory && OperatingSystem.IsLinux()) Proton.LimitMemory(psi, log);
        CleanPath(psi.Environment);   // last, so a PATH passed in or set by launch options is cleaned too

        using var process = new Process { StartInfo = Proton.Wrap(psi, log) };
        process.Start();

        var pumps = new[]
        {
            Task.Run(() => PumpAsync(process.StandardOutput, log, partial)),
            Task.Run(() => PumpAsync(process.StandardError, log))
        };

        if (closeInput)
        {
            try { process.StandardInput.Close(); } catch { /* process may have exited */ }
        }
        else
        {
            setInputSender(text =>
            {
                try
                {
                    if (!process.HasExited)
                    {
                        process.StandardInput.WriteLine(text);
                        process.StandardInput.Flush();
                    }
                }
                catch { /* process may have exited */ }
            });
        }

        try
        {
            await process.WaitForExitAsync(ct);
            await Task.WhenAny(Task.WhenAll(pumps), Task.Delay(2000, CancellationToken.None));   // drain what is left
        }
        catch (OperationCanceledException)
        {
            try { process.Kill(entireProcessTree: true); } catch { /* already exited */ }
            throw;
        }
        finally
        {
            if (!closeInput) setInputSender(null);
        }
        Proton.MemoryLimitHit(psi, log);
        return process.ExitCode;
    }

    /// <summary>
    /// Reads a process's output and passes it to <paramref name="log"/>: a line break ends a line;
    /// a lone carriage return (a progress bar redrawing itself) is shown at most about once a second.
    /// </summary>
    private static async Task PumpAsync(StreamReader reader, Action<string> log, Action<string>? partial = null)
    {
        var line = new StringBuilder();
        var buffer = new char[1024];
        var lastProgress = DateTime.MinValue;
        var lastShown = "";
        var pendingCr = false;

        // curl's bar looks like "######      45.3%": shown as "download: 45.3%".
        static string Tidy(string text, out string plain)
        {
            text = text.Trim();
            plain = TerminalText.StripControlSequences(text).Trim();
            var m = System.Text.RegularExpressions.Regex.Match(plain, @"^#+\s*([0-9.]+)%$");
            return m.Success ? $"download: {m.Groups[1].Value}%" : text;
        }

        void Progress()
        {
            var text = Tidy(line.ToString(), out var plain);
            line.Clear();
            if (plain.Length == 0 || plain == lastShown) return;
            if (DateTime.UtcNow - lastProgress < TimeSpan.FromSeconds(1)) return;
            lastProgress = DateTime.UtcNow;
            lastShown = plain;
            log("    " + text);
        }

        void EndLine()
        {
            log(Tidy(line.ToString(), out _));
            line.Clear();
            lastShown = "";
        }

        try
        {
            int read;
            while ((read = await reader.ReadAsync(buffer, 0, buffer.Length)) > 0)
            {
                for (var i = 0; i < read; i++)
                {
                    var c = buffer[i];
                    if (pendingCr)
                    {
                        pendingCr = false;
                        if (c == '\n') { EndLine(); continue; }   // "\r\n" is one ordinary line break
                        Progress();                               // a lone "\r": the line is being redrawn
                    }
                    if (c == '\r') pendingCr = true;
                    else if (c == '\n') EndLine();
                    else line.Append(c);
                }
                if (partial != null && line.Length > 0) partial(line.ToString());
            }
            if (line.Length > 0) log(Tidy(line.ToString(), out _));
        }
        catch { /* the process ended */ }
    }
}
