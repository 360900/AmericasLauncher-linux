// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

public sealed class LaunchService
{
    /// <summary>
    /// Starts the game with the runner's recommended settings for <paramref name="gpu"/> ("amd" or "nvidia"), under the
    /// user's own launch options (which win over the recommended ones).
    /// <paramref name="onExited"/> is called (possibly from a background thread) when the game process exits.
    /// </summary>
    public async Task<Process> Launch(
        RunnerProfile p, string gameFolder, string gameExe, Action<string> log,
        Action? onExited = null, CancellationToken ct = default,
        RunnerLaunchOptions? options = null, string consoleMode = "x", string gpu = "amd", bool useRecommended = true,
        IReadOnlyDictionary<string, string>? extraEnv = null)
    {
        var exe = RunnerService.ExePath(p);
        if (!File.Exists(exe)) throw new FileNotFoundException($"{p.Name} is not installed yet.", exe);
        if (!Directory.Exists(gameFolder)) throw new DirectoryNotFoundException("Game folder not found: " + gameFolder);
        if (!File.Exists(gameExe)) throw new FileNotFoundException("Game exe not found.", gameExe);

        var workDir = Path.GetDirectoryName(exe)!;

        // Windows 10: the runner needs the D3D12 Agility SDK (AgilityService).
        if (AgilityService.Needed)
        {
            if (AgilityService.HasExports(exe))
                await AgilityService.EnsureRuntimeAsync(exe, log, ct);
            else
                log("WARNING: Windows 10 and this runner was built without the D3D12 Agility SDK: it will likely fail " +
                    "with \"the device supports SM 0x65 only\". Press Install / Update (or Build) to build it again.");
        }

        // The runner's recommended settings for the chosen graphics card, with the user's own launch options on top.
        // Disabled when GPU is "off" or for Darner (manages its own settings).
        var applyRecommended = useRecommended && gpu != "off" && !string.Equals(p.Id, "nvidia", StringComparison.OrdinalIgnoreCase);
        var preset = applyRecommended ? p.PresetFor(gpu) : null;
        var userOptions = options;
        var merged = new RunnerLaunchOptions();
        if (preset != null)
        {
            foreach (var e in preset.Env) merged.Env[e.Name] = e.Value;
            merged.ExtraArgs = preset.Args ?? "";
        }
        if (options != null)
        {
            foreach (var (name, value) in options.Env) merged.Env[name] = value;
            if (!string.IsNullOrWhiteSpace(options.ExtraArgs))
                merged.ExtraArgs = (merged.ExtraArgs + " " + options.ExtraArgs).Trim();
        }
        options = merged;

        var env = LaunchOptionsService.ResolveEnv(options, RunnerService.SourceDir(p), gameFolder, gameExe, log);
        if (!env.ContainsKey("VICTORY_NO_WATCHDOG"))
            env["VICTORY_NO_WATCHDOG"] = "1";
        if (!string.IsNullOrWhiteSpace(RunnerService.CustomCacheRoot) && !env.ContainsKey("VICTORY_CACHE_DIR"))
            env["VICTORY_CACHE_DIR"] = RunnerService.CustomCacheRoot;
        if (preset != null)
            log($"Recommended settings: {p.Name} / {(gpu == "nvidia" ? "Nvidia" : "AMD")} ({preset.Env.Count} variable(s)" +
                (string.IsNullOrWhiteSpace(preset.Args) ? "" : $", arguments: {preset.Args}") + ")");
        else if (!useRecommended)
            log("Recommended settings are turned off (Settings).");
        if (userOptions is { IsEmpty: false })
            log($"Your launch options for {p.Name}: {userOptions.Env.Count} environment variable(s)" +
                (string.IsNullOrWhiteSpace(userOptions.ExtraArgs) ? "" : $", extra arguments: {userOptions.ExtraArgs.Trim()}"));

        // Start the game itself.
        // The game's output goes straight into a log file (cmd redirects it), NOT through a pipe owned by the launcher.
        // With a pipe, a slow reader (the launcher's UI) fills the small pipe buffer and the game's logging threads
        // block inside victory.exe. A file never blocks the game, and the game also survives the launcher closing.
        ct.ThrowIfCancellationRequested();
        var args = FormatArgs(LaunchOptionsService.ComposeArgs(p.LaunchArgs, options), gameFolder, gameExe, p.IsNativeLinux);
        var envConsole = (p.UsesConsoleEnv && consoleMode != "off")
            ? (consoleMode == "s" ? "lockhart" : "anaconda")
            : null;
        if (p.SupportsConsole && !p.UsesConsoleEnv && !p.IsNativeLinux && consoleMode != "off")
            args += consoleMode == "s" ? " --console series-s" : " --console series-x";
        if (p.SupportsConsole)
            log($"Console: {(consoleMode == "off" ? "OFF" : consoleMode == "s" ? "Xbox Series S" : "Xbox Series X")}");
        log($"> {args}");

        Directory.CreateDirectory(Path.GetDirectoryName(GameLogPath)!);
        try { File.WriteAllText(GameLogPath, ""); } catch { /* the old log is still locked: append to it */ }

        var psi = new ProcessStartInfo
        {
            FileName = Environment.GetEnvironmentVariable("ComSpec") ?? "cmd.exe",
            Arguments = "/d /c \"\"%AL_EXE%\" %AL_ARGS% >>\"%AL_LOG%\" 2>&1\"",
            WorkingDirectory = workDir,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = true   // the Launch log's input box writes to the game
        };
        LaunchOptionsService.Apply(psi.Environment, env);
        foreach (var (k, v) in extraEnv ?? new Dictionary<string, string>()) psi.Environment[k] = v;
        if (File.Exists(DarnerRestartFile)) File.Delete(DarnerRestartFile);   // a stale request
        psi.Environment["AL_EXE"] = exe;
        psi.Environment["AL_ARGS"] = args;
        psi.Environment["AL_LOG"] = GameLogPath;
        if (OperatingSystem.IsLinux() && p.IsNativeLinux)
        {
            // A native Linux runner starts its own program (it runs the game through its own Proton setup).
            // The game folder and console go in as GAME and CONSOLE; sh does the redirect that cmd does on Windows.
            psi.Environment["GAME"] = gameFolder.TrimEnd('/');
            if (consoleMode != "off") psi.Environment["CONSOLE"] = consoleMode == "s" ? "series-s" : "series-x";
            psi.FileName = "/bin/sh";
            psi.Arguments = "";
            psi.ArgumentList.Add("-c");
            psi.ArgumentList.Add("exec \"$0\" \"$@\" >>\"$AL_LOG\" 2>&1");
            psi.ArgumentList.Add(Path.Combine(RunnerService.SourceDir(p), p.Launch));
            foreach (var a in Proton.SplitArgs(args)) psi.ArgumentList.Add(a);
            psi.WorkingDirectory = RunnerService.SourceDir(p);
        }
        else if (OperatingSystem.IsLinux())
        {
            // umu-run (Proton) runs the exe; sh does the redirect that cmd does on Windows.
            if (!await Proton.EnsureAsync(log, ct)) throw new InvalidOperationException("umu-run is needed to run the runner.");
            if (string.Equals(p.Id, "nvidia", StringComparison.OrdinalIgnoreCase)) await DarnerSdks.EnsureAsync(log, ct);
            psi.FileName = exe;
            psi.Arguments = args;
            Proton.Wrap(psi, log);
            psi.ArgumentList.Insert(0, psi.FileName);
            psi.ArgumentList.Insert(0, "exec \"$0\" \"$@\" >>\"$AL_LOG\" 2>&1");
            psi.ArgumentList.Insert(0, "-c");
            psi.FileName = "/bin/sh";
        }
        if (envConsole != null) psi.Environment["XCL_DEVICE_TYPE"] = envConsole;

#if AVALONIA
        var awake = await IdleInhibit.HoldAsync("A game is running", log);
#else
        IDisposable? awake = null;
#endif
        var process = new Process { StartInfo = psi, EnableRaisingEvents = true };
        var tailDone = new CancellationTokenSource();
        Task? tail = null;
        process.Exited += (_, _) =>
        {
            awake?.Dispose();
            try
            {
                tailDone.Cancel();
                tail?.Wait(2000);
                log($"Process exited with code {process.ExitCode}.");
                Proton.MemoryLimitHit(psi, log);
            }
            catch { /* ignore if window already closed */ }

            try { onExited?.Invoke(); }
            catch { /* ignore if window already closed */ }
        };

        if (!process.Start())
        {
            awake?.Dispose();
            process.Dispose();
            throw new InvalidOperationException("Failed to start the process.");
        }

        tail = Task.Run(() => TailAsync(GameLogPath, log, tailDone.Token));
        return process;
    }

    private static string DarnerRestartFile => Path.Combine(Paths.GameLocalAppData, "darner", "darner-restart.txt");

    /// <summary>
    /// Linux: the variables of the restart Darner's F1 menu asked for (it cannot start itself again under Proton),
    /// or null if it asked for none.
    /// </summary>
    public static Dictionary<string, string>? TakeDarnerRestart()
    {
        if (!OperatingSystem.IsLinux() || !File.Exists(DarnerRestartFile)) return null;
        var vars = File.ReadAllLines(DarnerRestartFile).Select(l => l.Split('=', 2)).Where(kv => kv.Length == 2)
            .ToDictionary(kv => kv[0].Trim(), kv => kv[1].Trim());
        File.Delete(DarnerRestartFile);
        return vars;
    }

    public static string GameLogPath => Path.Combine(Paths.Root, "logs", "game.log");

    /// <summary>Follows the game's log file and passes new lines to <paramref name="log"/>. Drains what is left when cancelled.</summary>
    private static async Task TailAsync(string path, Action<string> log, CancellationToken stop)
    {
        try
        {
            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var reader = new StreamReader(fs);
            while (true)
            {
                var line = await reader.ReadLineAsync();
                if (line != null) { log(line); continue; }
                if (stop.IsCancellationRequested) break;
                try { await Task.Delay(250, stop); } catch (OperationCanceledException) { }
            }
        }
        catch { /* the log is only a convenience; never affect the game */ }
    }

    private static string FormatArgs(string template, string gameFolder, string gameExe, bool native = false) =>
        template
            .Replace("{gameFolder}", native ? gameFolder.TrimEnd('/') : Proton.WinPath(gameFolder.TrimEnd('\\', '/')))
            .Replace("{gameExe}", native ? gameExe : Proton.WinPath(gameExe));
}
