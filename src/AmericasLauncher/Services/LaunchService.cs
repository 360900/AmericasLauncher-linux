// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

public sealed class LaunchService
{
    // Vodka takes 16:10 sizes directly. Its native ultrawide mode instead reads the monitor's dimensions.
    internal static void ApplyVodkaResolution(Dictionary<string, string?> env, string resolution, string prefix = "LARP_")
    {
        if (resolution == "default" || env.ContainsKey(prefix + "RESOLUTION")) return;
        if (resolution == "ultrawide") env.TryAdd(prefix + "ULTRAWIDE", "1");
        else env[prefix + "RESOLUTION"] = resolution;
    }

    // Vodka's runtime downloads go beside the executable, including for a local build
    // or an unpacked release without a marker. Presets can use either path spelling.
    // User launch options are merged afterwards and keep their own {sourceDir} semantics.
    internal static string? ResolvePresetValue(RunnerProfile profile, string value, string runDir, string workDir)
    {
        if (!value.StartsWith("{sourceDir}", StringComparison.OrdinalIgnoreCase)) return value;
        var vodka = profile.Definition.Id == RunnerIds.Vodka;
        if (!vodka && RunnerService.LinkedExe(profile) == null) return value;

        var path = value.Replace(@"{sourceDir}\target\release", workDir, StringComparison.OrdinalIgnoreCase)
                        .Replace("{sourceDir}", vodka ? workDir : runDir, StringComparison.OrdinalIgnoreCase);
        // The presets are written with Windows separators, and the game under Proton wants a Windows path.
        var local = OperatingSystem.IsLinux() ? path.Replace('\\', '/') : path;
        return File.Exists(local) || Directory.Exists(local) ? Proton.WinPath(local) : null;
    }

    /// <summary>
    /// Starts the game with the runner's recommended settings for <paramref name="gpu"/> ("amd" or "nvidia"), under the
    /// user's own launch options (which win over the recommended ones).
    /// <paramref name="onExited"/> is called (possibly from a background thread) when the game process exits.
    /// </summary>
    internal async Task<Process> Launch(
        RunnerProfile profile, string gameFolder, string gameExe, Action<string> log,
        Action? onExited = null, CancellationToken ct = default,
        RunnerLaunchOptions? options = null, string consoleMode = "x", string gpu = "amd", bool useRecommended = true,
        string resolution = "default", Action<RunProblem>? onProblem = null, GuardedGameJob? guarded = null,
        IReadOnlyDictionary<string, string>? extraEnv = null)
    {
        // A Custom Runner that runs its installed release does not use its source folder.
        if (!RunnerService.UsesRelease(profile) && await RunnerService.CustomSourceProblemAsync(profile, ct) is { } problem)
            throw new InvalidOperationException(problem);
        var exe = RunnerService.ExePath(profile);
        if (!File.Exists(exe)) throw new FileNotFoundException($"{profile.DisplayName} is not installed yet.", exe);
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

        var runDir = RunnerService.RunDir(profile);
        var userOptions = options;
        options = MergeOptions(profile, options, gpu, useRecommended, runDir, workDir, out var preset);

        var env = LaunchOptionsService.ResolveEnv(options, runDir, gameFolder, gameExe, log);
        var prefix = profile.Definition.EnvironmentPrefix;
        if (prefix != null)
        {
            ApplyVodkaResolution(env, resolution, prefix);
            // A rebuild can replace everything beside the executable. Point the runner at the
            // same persistent cache, data and mods folders that the launcher manages. Vodka and
            // Vodka-RDNA read LARP_* variables, Project-Kovak reads KOVAK_*. TryAdd preserves
            // any paths already supplied by a preset or the player's launch options.
            if (RunnerService.SeparateDataRoot(profile) is { } root)
            {
                env.TryAdd(prefix + "CACHE_DIR", Path.Combine(root, "cache"));
                if (!env.ContainsKey(prefix + "DATA_DIR"))
                    env[prefix + "DATA_DIR"] = RunnerService.VodkaDataRootFor(profile);
            }
            if (RunnerService.SeparateModsFolder(profile) is { } mods)
                env.TryAdd(prefix + "MODS_DIR", mods);
            if (profile.Definition.LaunchOptions == LaunchOptionFormat.Larp)
            {
                env.TryAdd("LARP_DSTORAGE_CACHE_GB", "256");
                env.TryAdd("LARP_LAZY_PIPELINES", "0");
                UseLocalVodkaShaders(workDir, env, log);
            }
        }
        if ((Paths.IsPortable || !string.IsNullOrWhiteSpace(RunnerService.CustomCacheRoot)) && !env.ContainsKey("VICTORY_CACHE_DIR"))
            env["VICTORY_CACHE_DIR"] = RunnerService.PipelineCacheDir;
        if (preset != null)
            log($"Recommended settings: {(gpu == "nvidia" ? "Nvidia" : gpu == "amd" ? "AMD" : "any card")} ({preset.Env.Count} variable(s)" +
                (string.IsNullOrWhiteSpace(preset.Args) ? "" : $", arguments: {preset.Args}") + ")");
        else if (!useRecommended)
            log("Recommended settings are turned off (Settings).");
        if (userOptions is { IsEmpty: false })
            log($"Your launch options: {userOptions.Env.Count} environment variable(s)" +
                (string.IsNullOrWhiteSpace(userOptions.ExtraArgs) ? "" : $", extra arguments: {userOptions.ExtraArgs.Trim()}"));

        // Start the game itself.
        // The game's output goes straight into a log file (cmd redirects it), NOT through a pipe owned by the launcher.
        // With a pipe, a slow reader (the launcher's UI) fills the small pipe buffer and the game's logging threads
        // block inside victory.exe. A file never blocks the game, and the game also survives the launcher closing.
        ct.ThrowIfCancellationRequested();
        var args = CommandLine(profile, options, gameFolder, gameExe, consoleMode, out var skipIntro);
        var envConsole = ConsoleEnvValue(profile, consoleMode);
        if (profile.SupportsConsole)
            log($"Console: {(consoleMode == "off" ? "OFF" : consoleMode == "s" ? "Xbox Series S" : "Xbox Series X")}");
        // Project-Kovak takes the skip only as a game argument after "--" (its CLI has no environment switch).
        if (skipIntro && profile.Definition.LaunchOptions == LaunchOptionFormat.Larp) env["LARP_SKIP_INTRO"] = "1";
        // Not a variable of the game: it only says which of the two programs to start.
        env.Remove(VodkaContinuedNative.OptionName);
        if (VodkaContinuedNative.IsChosen(profile, options))
        {
            (exe, args) = VodkaContinuedNative.Start(workDir, gameExe, options.ExtraArgs, consoleMode,
                HardwareDetect.Current.Gpu.VendorId == 0x10DE, env);
            log("Native PC renderer (experimental). The first start prepares shaders and can take a long time.");
        }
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
        if (OperatingSystem.IsLinux() && profile.IsNativeLinux)
        {
            // A native Linux runner starts its own program (it runs the game through its own Proton setup).
            // The game folder and console go in as GAME and CONSOLE; sh does the redirect that cmd does on Windows.
            psi.Environment["GAME"] = gameFolder.TrimEnd('/');
            if (consoleMode != "off") psi.Environment["CONSOLE"] = consoleMode == "s" ? "series-s" : "series-x";
            psi.FileName = "/bin/sh";
            psi.Arguments = "";
            psi.ArgumentList.Add("-c");
            psi.ArgumentList.Add("exec \"$0\" \"$@\" >>\"$AL_LOG\" 2>&1");
            psi.ArgumentList.Add(Path.Combine(RunnerService.SourceDir(profile), profile.Launch));
            foreach (var a in Proton.SplitArgs(args)) psi.ArgumentList.Add(a);
            psi.WorkingDirectory = RunnerService.SourceDir(profile);
        }
        else if (OperatingSystem.IsLinux())
        {
            // umu-run (Proton) runs the exe; sh does the redirect that cmd does on Windows.
            await Proton.EnsureAsync(log, ct);
            if (string.Equals(profile.Id, "nvidia", StringComparison.OrdinalIgnoreCase)) await DarnerSdks.EnsureAsync(log, ct);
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
        onExited = (Action)(() => awake?.Dispose()) + onExited;
#endif

        if (guarded != null) ct.ThrowIfCancellationRequested();
        Process process;
        try
        {
            process = guarded?.Start(psi) ?? StartProcess(psi);
        }
        catch
        {
#if AVALONIA
            awake?.Dispose();
#endif
            throw;
        }

        // A runner can exit before its first log read. Drain its last error before reporting the exit.
        var diagnosis = new RunDiagnosis(gameExe);
        _ = Task.Run(() => FollowGameAsync(process, diagnosis, log, onExited, onProblem, ct, guarded));
        return process;
    }

    private static Process StartProcess(ProcessStartInfo psi)
    {
        var process = new Process { StartInfo = psi };
        try
        {
            if (!process.Start()) throw new InvalidOperationException("Failed to start the process.");
            return process;
        }
        catch
        {
            process.Dispose();
            throw;
        }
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

    private static async Task FollowGameAsync(Process process, RunDiagnosis diagnosis, Action<string> log,
        Action? onExited, Action<RunProblem>? onProblem, CancellationToken stopped, GuardedGameJob? guarded)
    {
        using var stop = new CancellationTokenSource();
        var tail = TailAsync(GameLogPath, line =>
        {
            log(line);
            diagnosis.Watch(line);
        }, stop.Token);
        if (guarded != null) await guarded.WaitForExitAsync();
        try
        {
            await process.WaitForExitAsync();
            stop.Cancel();
            try { await tail.WaitAsync(TimeSpan.FromSeconds(2)); }
            catch (TimeoutException) { /* a busy log reader must not keep the launcher locked */ }
            log($"Process exited with code {process.ExitCode}.");
            Proton.MemoryLimitHit(process.StartInfo, log);
            // A game the player stopped is not a failure.
            if (!stopped.IsCancellationRequested && diagnosis.Finish(process.ExitCode) is { } problem)
                onProblem?.Invoke(problem);
        }
        catch { /* the launcher or process was closed */ }
        finally
        {
            stop.Cancel();
            try { onExited?.Invoke(); }
            catch { /* the window is closing */ }
        }
    }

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

    // A manual Cargo build can leave the replacement shaders in target\shader-replace. Vodka looks
    // beside the exe and two levels above it, so a target\release build misses that folder (#693).
    private static void UseLocalVodkaShaders(string workDir, IDictionary<string, string?> env, Action<string> log)
    {
        const string key = "LARP_SHADER_REPLACE";
        if (env.ContainsKey(key) || !string.IsNullOrEmpty(Environment.GetEnvironmentVariable(key))) return;
        var target = Directory.GetParent(workDir);
        if (target?.Parent == null || !target.Name.Equals("target", StringComparison.OrdinalIgnoreCase)) return;
        const string name = "shader-replace";
        var fallback = Path.Combine(target.FullName, name);
        if (Directory.Exists(Path.Combine(workDir, name)) || Directory.Exists(Path.Combine(target.Parent.FullName, name))
            || !Directory.Exists(fallback)) return;
        try
        {
            if (!Directory.EnumerateFiles(fallback, "*.dxil").Any()) return;
            env[key] = fallback;
            log("Using replacement shaders from " + fallback);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log("Could not check replacement shaders: " + ex.Message);
        }
    }

    /// <summary>
    /// The runner's recommended settings for the chosen graphics card, with the user's own launch options on top.
    /// Disabled when GPU is "off" or for Darner (manages its own settings).
    /// </summary>
    internal static RunnerLaunchOptions MergeOptions(RunnerProfile profile, RunnerLaunchOptions? options, string gpu,
        bool useRecommended, string runDir, string workDir, out RecommendedPreset? preset)
    {
        var applyRecommended = useRecommended && gpu != "off" && profile.Definition.Id != RunnerIds.Darner;
        preset = applyRecommended ? profile.PresetFor(gpu) : null;
        var merged = new RunnerLaunchOptions();
        if (preset != null)
        {
            foreach (var setting in preset.Env)
            {
                if (ResolvePresetValue(profile, setting.Value, runDir, workDir) is { } value)
                    merged.Env[setting.Name] = value;
            }
            merged.ExtraArgs = preset.Args ?? "";
        }
        if (options != null)
        {
            foreach (var (name, value) in options.Env) merged.Env[name] = value;
            if (!string.IsNullOrWhiteSpace(options.ExtraArgs))
                merged.ExtraArgs = (merged.ExtraArgs + " " + options.ExtraArgs).Trim();
        }
        return merged;
    }

    /// <summary>
    /// The runner's command line (without the exe): its launch arguments, the user's extra arguments and the console.
    /// <paramref name="skipIntro"/> is true when the game receives -skipToIIS after "--".
    /// </summary>
    internal static string CommandLine(RunnerProfile profile, RunnerLaunchOptions options, string gameFolder, string gameExe,
        string consoleMode, out bool skipIntro)
    {
        var args = FormatArgs(LaunchOptionsService.ComposeArgs(profile.LaunchArgs, options), gameFolder, gameExe, profile.IsNativeLinux);
        var addConsole = profile.SupportsConsole && !profile.UsesConsoleEnv && !profile.IsNativeLinux && consoleMode != "off";
        // A --console already in the launch options wins: a runner refuses to start when it gets two.
        addConsole &= !LaunchWords(args).TakeWhile(word => word != "--")
            .Any(word => word == "--console" || word.StartsWith("--console=", StringComparison.Ordinal));
        var console = consoleMode == "s" ? "--console series-s" : "--console series-x";
        skipIntro = false;
        if (profile.Definition.LaunchOptions == LaunchOptionFormat.Default)
            return addConsole ? args + " " + console : args;

        // The first standalone "--" separates the runner's arguments from the game's.
        // Keep --console on the runner side and give the game one -skipToIIS, even if
        // the saved options already contain a separator.
        var runner = new List<string>();
        var game = new List<string>();
        bool separated = false, gameHasSkip = false;
        foreach (string word in LaunchWords(args))
        {
            if (!separated && word is ("--" or "\"--\""))
            {
                separated = true;
                continue;
            }
            if (word is "-skipToIIS" or "\"-skipToIIS\"")
            {
                skipIntro = true;
                if (!separated || gameHasSkip) continue;
                gameHasSkip = true;
            }
            (separated ? game : runner).Add(word);
        }
        if (!skipIntro && !addConsole) return args;
        if (addConsole) runner.Add(console);
        if (separated || skipIntro) runner.Add("--");
        if (skipIntro && !gameHasSkip) game.Add("-skipToIIS");
        return string.Join(' ', runner.Concat(game));
    }

    // Retain the original spelling and spacing inside quoted paths and option values.
    // A double quote after an odd number of backslashes is literal.
    private static IEnumerable<string> LaunchWords(string args)
    {
        int i = 0;
        while (i < args.Length)
        {
            if (args[i] is ' ' or '\t') { i++; continue; }
            int start = i, slashes = 0;
            bool quoted = false;
            while (i < args.Length && (quoted || args[i] is not (' ' or '\t')))
            {
                var c = args[i++];
                if (c == '"' && slashes % 2 == 0) quoted = !quoted;
                slashes = c == '\\' ? slashes + 1 : 0;
            }
            yield return args[start..i];
        }
    }

    /// <summary>XCL reads the console from XCL_DEVICE_TYPE; null for the other runners or when the console is off.</summary>
    internal static string? ConsoleEnvValue(RunnerProfile profile, string consoleMode) =>
        profile.UsesConsoleEnv && consoleMode != "off" ? (consoleMode == "s" ? "lockhart" : "anaconda") : null;

    /// <summary>What a shortcut that starts the runner itself (not the launcher) runs: Settings > Steam (#972).</summary>
    /// <param name="Exe">The runner's executable.</param>
    /// <param name="WorkDir">Its folder, the working directory the launcher also uses.</param>
    /// <param name="Args">The same command line Play passes.</param>
    /// <param name="LostEnv">Environment variables Play would set. A shortcut cannot set them, so the runner starts without them.</param>
    internal sealed record DirectStart(string Exe, string WorkDir, string Args, List<string> LostEnv);

    /// <summary>
    /// The runner's own command line, as Play would build it now, for a shortcut that starts the runner directly. The
    /// launcher's preparation (environment variables, the save guard, the Agility SDK check, Before you launch ...) does
    /// not happen on such a start: <see cref="DirectStart.LostEnv"/> names the variables that are left out.
    /// </summary>
    internal static DirectStart PlanDirectStart(RunnerProfile profile, string gameFolder, string gameExe,
        RunnerLaunchOptions? options, string consoleMode, string gpu, bool useRecommended, string resolution)
    {
        var exe = RunnerService.ExePath(profile);
        var workDir = Path.GetDirectoryName(exe) ?? "";
        var runDir = RunnerService.RunDir(profile);
        var merged = MergeOptions(profile, options, gpu, useRecommended, runDir, workDir, out _);
        var args = CommandLine(profile, merged, gameFolder, gameExe, consoleMode, out var skipIntro);

        var lost = LaunchOptionsService.ResolveEnv(merged, runDir, gameFolder, gameExe, _ => { })
            .Where(pair => pair.Value != null).Select(pair => pair.Key).ToList();
        if (profile.Definition.EnvironmentPrefix is { } prefix)
        {
            var resolutionEnv = new Dictionary<string, string?>();
            ApplyVodkaResolution(resolutionEnv, resolution, prefix);
            lost.AddRange(resolutionEnv.Keys);
            if (RunnerService.SeparateDataRoot(profile) != null) lost.AddRange(new[] { prefix + "CACHE_DIR", prefix + "DATA_DIR" });
            if (RunnerService.SeparateModsFolder(profile) != null) lost.Add(prefix + "MODS_DIR");
            if (profile.Definition.LaunchOptions == LaunchOptionFormat.Larp)
                lost.AddRange(new[] { "LARP_DSTORAGE_CACHE_GB", "LARP_LAZY_PIPELINES" });
        }
        if (Paths.IsPortable || !string.IsNullOrWhiteSpace(RunnerService.CustomCacheRoot)) lost.Add("VICTORY_CACHE_DIR");
        if (skipIntro && profile.Definition.LaunchOptions == LaunchOptionFormat.Larp) lost.Add("LARP_SKIP_INTRO");
        if (ConsoleEnvValue(profile, consoleMode) != null) lost.Add("XCL_DEVICE_TYPE");
        return new DirectStart(exe, workDir, args, lost.Distinct(StringComparer.OrdinalIgnoreCase).ToList());
    }

    private static string FormatArgs(string template, string gameFolder, string gameExe, bool native = false) =>
        template
            .Replace("{gameFolder}", native ? gameFolder.TrimEnd('/') : Proton.WinPath(gameFolder.TrimEnd('\\', '/')))
            .Replace("{gameExe}", native ? gameExe : Proton.WinPath(gameExe));
}
