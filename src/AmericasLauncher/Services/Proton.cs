// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.Formats.Tar;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// Linux: the Windows runners (.exe) run through umu-run (Proton) in the launcher's own prefix.
/// Every member is a no-op on Windows.
/// </summary>
public static class Proton
{
    private static readonly SemaphoreSlim DownloadLock = new(1, 1);

    private static string UmuDir => Path.Combine(Paths.Root, "tools", "umu");
    private static string BundledUmu => Path.Combine(UmuDir, "umu", "umu-run");

    /// <summary>umu-run from PATH, else the copy the launcher downloaded, else null.</summary>
    public static string? UmuRun => Tools.Find("umu-run") ?? (File.Exists(BundledUmu) ? BundledUmu : null);

    private static string DxcDir => Path.Combine(Paths.Root, "tools", "dxc");
    private static bool HasDxc => File.Exists(Path.Combine(DxcDir, "dxcompiler.dll"));
    private static bool _dxcFailed;   // tried once this session; Wrap does not retry every start

    // Microsoft's d3dcompiler_47.dll (64-bit), as Mozilla's fxc2 redistributes it; pinned by commit and SHA-256.
    private const string D3dCompilerUrl =
        "https://raw.githubusercontent.com/mozilla/fxc2/9aba9b11079303d5577e0e3eb455f4d00f3b5946/dll/d3dcompiler_47.dll";
    private const string D3dCompilerSha256 = "4432bbd1a390874f3f0a503d45cc48d346abc3a8c0213c289f4b615bf0ee84f3";
    private static string D3dCompilerFile => Path.Combine(Paths.Root, "tools", "d3dcompiler", "d3dcompiler_47.dll");
    private static bool HasD3dCompiler => File.Exists(D3dCompilerFile);
    private static bool _d3dCompilerFailed;
    private static string System32 => Path.Combine(Paths.Prefix, "drive_c", "windows", "system32");
    private static bool Ready => UmuRun != null && Directory.Exists(System32) && (HasDxc || _dxcFailed) && (HasD3dCompiler || _d3dCompilerFailed);

    /// <summary>Gets what Wrap needs: umu-run, the prefix and DXC in it. Throws when umu-run or the prefix is missing.</summary>
    public static async Task EnsureAsync(Action<string> log, CancellationToken ct = default)
    {
        if (!OperatingSystem.IsLinux()) return;
        await EnsureDxcAsync(log, ct);
        await EnsureD3dCompilerAsync(log, ct);
        if (!await EnsureUmuAsync(log, ct))
            throw new InvalidOperationException("umu-run was not found and could not be downloaded. Install umu-launcher (and python3) with your package manager.");
        if (!Directory.Exists(System32))
        {
            log("[..] Setting up the Proton prefix (first start only; it also downloads GE-Proton if it is missing, about 600 MB)...");
            var psi = new ProcessStartInfo(UmuRun!) { UseShellExecute = false };
            psi.ArgumentList.Add("");   // umu-run "": create the prefix, run nothing
            SetEnv(psi);
            using var p = Process.Start(psi)!;
            await p.WaitForExitAsync(ct);
            if (!Directory.Exists(System32))
                throw new InvalidOperationException($"the Proton prefix was not created in {Paths.Prefix} (umu-run exit code {p.ExitCode}). Check the free disk space and the network, then try again.");
            log("[ok] Proton prefix ready.");
        }
        InstallDxc();
        InstallD3dCompiler();
    }

    /// <summary>Copies DXC into the prefix's system32: the runners load it by name from there.</summary>
    private static void InstallDxc()
    {
        if (!HasDxc || !Directory.Exists(System32)) return;
        try
        {
            foreach (var dll in new[] { "dxcompiler.dll", "dxil.dll" })
            {
                var src = Path.Combine(DxcDir, dll);
                var dst = Path.Combine(System32, dll);
                if (!File.Exists(dst) || new FileInfo(dst).Length != new FileInfo(src).Length) File.Copy(src, dst, true);
            }
        }
        catch (IOException) { /* in use by a running runner: the copy there works */ }
    }

    /// <summary>Copies Microsoft's d3dcompiler_47.dll into the prefix's system32 (SetEnv makes Wine load it instead of its own).</summary>
    private static void InstallD3dCompiler()
    {
        if (!HasD3dCompiler || !Directory.Exists(System32)) return;
        try
        {
            var dst = Path.Combine(System32, "d3dcompiler_47.dll");
            if (!File.Exists(dst) || new FileInfo(dst).Length != new FileInfo(D3dCompilerFile).Length) File.Copy(D3dCompilerFile, dst, true);
        }
        catch (IOException) { /* in use by a running runner: the copy there works */ }
    }

    /// <summary>
    /// Microsoft's d3dcompiler_47.dll. Runners compile some of their own shaders from HLSL at run time with D3DCompile;
    /// Wine's compiler rejects parts of them (ReVIctory's indirect-draw argument clamp: "E5017 ... Unhandled attribute
    /// 'allow_uav_condition'"), and the runner then drops every indirect draw: the menus show, the 3D world stays black.
    /// </summary>
    private static async Task EnsureD3dCompilerAsync(Action<string> log, CancellationToken ct)
    {
        if (HasD3dCompiler || _d3dCompilerFailed) return;
        await DownloadLock.WaitAsync(ct);
        var tmp = D3dCompilerFile + ".part";
        try
        {
            if (HasD3dCompiler) return;
            log("[..] Downloading Microsoft's d3dcompiler_47 (shader compiler some runners need under Proton)...");
            Directory.CreateDirectory(Path.GetDirectoryName(D3dCompilerFile)!);
            using var http = Tools.Http();
            var bytes = await http.GetByteArrayAsync(D3dCompilerUrl, ct);
            var hash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)).ToLowerInvariant();
            if (hash != D3dCompilerSha256) throw new InvalidDataException($"SHA-256 mismatch ({hash})");
            await File.WriteAllBytesAsync(tmp, bytes, ct);
            File.Move(tmp, D3dCompilerFile, true);
            log("[ok] d3dcompiler_47 downloaded.");
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _d3dCompilerFailed = true;
            log("[!!] Could not download d3dcompiler_47, so some runners may show a black 3D world: " + ex.Message);
        }
        finally
        {
            try { if (File.Exists(tmp)) File.Delete(tmp); } catch (IOException) { }
            DownloadLock.Release();
        }
    }

    /// <summary>
    /// Microsoft's DXC (dxcompiler.dll, dxil.dll). Windows compiles some runner shaders with its own d3dcompiler_47;
    /// Wine's cannot, so the runners fall back to DXC (without it Darner shows a black screen).
    /// </summary>
    private static async Task EnsureDxcAsync(Action<string> log, CancellationToken ct)
    {
        if (HasDxc || _dxcFailed) return;
        await DownloadLock.WaitAsync(ct);
        var tmp = DxcDir + ".tmp";
        try
        {
            if (HasDxc) return;
            log("[..] Downloading DXC (Microsoft's shader compiler, needed under Proton)...");
            using var http = Tools.Http();
            var url = await Tools.LatestAssetUrlAsync(http, "microsoft/DirectXShaderCompiler",
                n => n.StartsWith("dxc_", StringComparison.Ordinal) && n.EndsWith(".zip", StringComparison.Ordinal), ct);
            if (Directory.Exists(tmp)) Directory.Delete(tmp, true);
            Directory.CreateDirectory(tmp);
            var file = Path.Combine(tmp, "dxc.zip");
            await using (var src = await DownloadCheck.DownloadAsync(http, url, ct))
            await using (var dst = File.Create(file))
                await src.CopyToAsync(dst, ct);
            using (var zip = ZipFile.OpenRead(file))
                foreach (var dll in new[] { "dxcompiler.dll", "dxil.dll" })
                    // entry names use backslashes
                    zip.Entries.First(e => e.FullName.Replace('\\', '/') == "bin/x64/" + dll).ExtractToFile(Path.Combine(tmp, dll));
            File.Delete(file);
            if (Directory.Exists(DxcDir)) Directory.Delete(DxcDir, true);
            Directory.Move(tmp, DxcDir);
            log("[ok] DXC downloaded.");
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _dxcFailed = true;
            log("[!!] Could not download DXC, so some runners may show a black screen: " + ex.Message);
        }
        finally
        {
            try { if (Directory.Exists(tmp)) Directory.Delete(tmp, true); } catch (IOException) { }
            DownloadLock.Release();
        }
    }

    /// <summary>Downloads the umu-launcher zipapp when no umu-run is installed. Returns false if that failed.</summary>
    private static async Task<bool> EnsureUmuAsync(Action<string> log, CancellationToken ct)
    {
        if (UmuRun != null) return true;
        await DownloadLock.WaitAsync(ct);
        try
        {
            if (UmuRun != null) return true;
            if (Tools.Find("python3") == null)
            {
                log("[!!] umu-run (runs Windows programs with Proton) needs python3. Install python3 or umu-launcher with your package manager.");
                return false;
            }
            log("[..] Downloading umu-launcher (runs the runners with Proton)...");
            using var http = Tools.Http();
            var url = await Tools.LatestAssetUrlAsync(http, "Open-Wine-Components/umu-launcher", n => n.EndsWith("-zipapp.tar", StringComparison.Ordinal), ct);
            var tmp = UmuDir + ".tmp";
            if (Directory.Exists(tmp)) Directory.Delete(tmp, true);
            Directory.CreateDirectory(tmp);
            await using (var tar = await DownloadCheck.DownloadAsync(http, url, ct))
                await TarFile.ExtractToDirectoryAsync(tar, tmp, overwriteFiles: true, ct);
            if (Directory.Exists(UmuDir)) Directory.Delete(UmuDir, true);
            Directory.Move(tmp, UmuDir);
            log("[ok] umu-launcher downloaded. The first start also downloads GE-Proton (about 600 MB), so it takes a while.");
            return UmuRun != null;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            log("[!!] Could not download umu-launcher: " + ex.Message);
            return false;
        }
        finally { DownloadLock.Release(); }
    }

    /// <summary>The path as a Windows program in the prefix sees it (Z: is the Linux root).</summary>
    public static string WinPath(string path) =>
        OperatingSystem.IsLinux() && Path.IsPathRooted(path) ? "Z:" + Path.GetFullPath(path).Replace('/', '\\') : path;

    /// <summary>
    /// Rewrites a start of a .exe into a start through umu-run (Linux only; anything else is returned unchanged).
    /// Shell-execute is turned off, since the .exe is run, not opened.
    /// </summary>
    public static ProcessStartInfo Wrap(ProcessStartInfo psi, Action<string>? log = null)
    {
        if (!OperatingSystem.IsLinux() || !psi.FileName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) return psi;
        // Callers await EnsureAsync first: waiting for it here would block the UI thread it needs.
        if (!Ready) throw new InvalidOperationException("Proton is not set up: start again to set it up.");
        InstallDxc();
        InstallD3dCompiler();
        var umu = UmuRun!;

        var exe = psi.FileName;
        var args = new List<string> { exe };
        args.AddRange(psi.ArgumentList.Count > 0 ? psi.ArgumentList : SplitArgs(psi.Arguments));
        psi.UseShellExecute = false;
        psi.FileName = umu;
        psi.Arguments = "";
        psi.ArgumentList.Clear();
        foreach (var a in args) psi.ArgumentList.Add(a);
        if (string.IsNullOrEmpty(psi.WorkingDirectory)) psi.WorkingDirectory = Path.GetDirectoryName(exe);

        SetEnv(psi);
        psi.ArgumentList[0] = AsWindowsProgram(psi, exe);
        UseLocalLoaders(psi, Path.GetDirectoryName(exe)!);
        LimitMemory(psi, log);
        return psi;
    }

    /// <summary>
    /// The exe as umu-run gets it: a Windows path. Given a Linux path, Proton starts the program through its umu.exe
    /// helper, which hands on no standard handles, so nothing the runner prints reaches the log. umu takes the folder
    /// to share with its container from a Linux path only, so it is set here.
    /// </summary>
    public static string AsWindowsProgram(ProcessStartInfo psi, string exe)
    {
        if (!Path.IsPathRooted(exe)) return exe;
        psi.Environment.TryAdd("STEAM_COMPAT_INSTALL_PATH", Path.GetDirectoryName(exe));
        return WinPath(exe);
    }

    /// <summary>
    /// Mod loaders beside the exe (xinput1_4.dll for Kerosene and VISE, dxgi.dll or version.dll for Menyoo): Windows
    /// takes them first, Wine takes its own unless told "native". A choice already in WINEDLLOVERRIDES is kept.
    /// </summary>
    public static void UseLocalLoaders(ProcessStartInfo psi, string exeDir)
    {
        if (!Directory.Exists(exeDir)) return;
        var overrides = psi.Environment.TryGetValue("WINEDLLOVERRIDES", out var o) && !string.IsNullOrEmpty(o) ? o
            : Environment.GetEnvironmentVariable("WINEDLLOVERRIDES") ?? "";
        var names = Directory.EnumerateFiles(exeDir).Select(f => Path.GetFileName(f).ToLowerInvariant()).ToHashSet();
        foreach (var name in new[] { "xinput1_4", "dxgi", "version" })
            if (names.Contains(name + ".dll") && !overrides.Contains(name, StringComparison.OrdinalIgnoreCase))
                overrides += (overrides.Length > 0 ? ";" : "") + name + "=n,b";
        if (overrides.Length > 0) psi.Environment["WINEDLLOVERRIDES"] = overrides;
    }

    /// <summary>
    /// Runs the start in a systemd scope whose RAM is the RAM available now less AL_KEEP_FREE_MB (4096; 0: no limit):
    /// past it the runner swaps, as Windows uses its page file, and the rest of the system keeps its RAM.
    /// Nothing changes without systemd-run or a user session that takes the scope.
    /// </summary>
    /// <remarks>Needs the arguments in ArgumentList.</remarks>
    public static void LimitMemory(ProcessStartInfo psi, Action<string>? log)
    {
        var keep = psi.Environment.TryGetValue("AL_KEEP_FREE_MB", out var set) && int.TryParse(set, out var mb) ? mb : 4096;
        if (keep <= 0 || Tools.Find("systemd-run") is not { } run || AvailableMb() is not { } available) return;
        var limit = Math.Max(available - keep, 1024);
        string[] scope = ["--user", "--scope", "--quiet", "-p", $"MemoryMax={limit}M", "--"];
        if (!Runs(run, [.. scope, "true"])) return;
        psi.ArgumentList.Insert(0, psi.FileName);
        for (var i = scope.Length - 1; i >= 0; i--) psi.ArgumentList.Insert(0, scope[i]);
        // Named, so MemoryLimitHit can ask systemd how it ended.
        psi.ArgumentList.Insert(0, $"{ScopeArg}{Environment.ProcessId}-{Interlocked.Increment(ref _scopes)}");
        psi.FileName = run;
        log?.Invoke($"Memory limit for this start: {limit / 1024.0:0.0} GB of RAM ({available / 1024.0:0.0} GB are free); past it the game uses swap.");
    }

    private const string ScopeArg = "--unit=americas-launcher-";
    private static int _scopes;

    /// <summary>After a start LimitMemory capped: logs when the limit stopped it (RAM and swap used up), and clears the scope.</summary>
    public static void MemoryLimitHit(ProcessStartInfo psi, Action<string>? log)
    {
        if (psi.ArgumentList.FirstOrDefault(a => a.StartsWith(ScopeArg, StringComparison.Ordinal)) is not { } arg
            || Tools.Find("systemctl") is not { } ctl) return;
        var unit = arg["--unit=".Length..] + ".scope";
        try
        {
            using var p = Process.Start(new ProcessStartInfo(ctl, ["--user", "show", "-p", "Result", "--value", unit]) { RedirectStandardOutput = true })!;
            var result = p.StandardOutput.ReadToEnd().Trim();
            p.WaitForExit(5000);
            if (result == "oom-kill")
                log?.Invoke("[!!] The game was stopped: it used up the memory limit of this start and the swap. Close other programs " +
                    "or add swap, then try again (AL_KEEP_FREE_MB in the launch options sets how much RAM stays free; 0: no limit).");
        }
        catch (Exception ex) when (ex is IOException or System.ComponentModel.Win32Exception)
        {
            // Only the report is lost; the game has already ended.
        }
        Runs(ctl, ["--user", "reset-failed", unit]);
    }

    /// <summary>MemAvailable of /proc/meminfo in MB, or null if it cannot be read.</summary>
    private static int? AvailableMb()
    {
        try
        {
            var line = File.ReadLines("/proc/meminfo").First(l => l.StartsWith("MemAvailable:", StringComparison.Ordinal));
            return (int)(long.Parse(line.Split(' ', StringSplitOptions.RemoveEmptyEntries)[1]) / 1024);
        }
        catch (Exception) { return null; }
    }

    /// <summary>Whether the program ends with exit code 0 within 5 s.</summary>
    private static bool Runs(string program, string[] args)
    {
        try
        {
            using var p = Process.Start(new ProcessStartInfo(program, args) { UseShellExecute = false, RedirectStandardError = true })!;
            if (p.WaitForExit(5000)) return p.ExitCode == 0;
            p.Kill(true);
        }
        catch (Exception) { }
        return false;
    }

    /// <summary>The environment every start in the launcher's prefix gets.</summary>
    private static string ShaderCache(string name) => Path.Combine(Paths.Root, "cache", name);

    private static void SetEnv(ProcessStartInfo psi)
    {
        Directory.CreateDirectory(Paths.Prefix);
        Directory.CreateDirectory(ShaderCache("nvidia"));
        Directory.CreateDirectory(ShaderCache("vkd3d"));
        var env = psi.Environment;
        env["WINEPREFIX"] = Paths.Prefix;
        env.TryAdd("GAMEID", "umu-default");
        // umu downloads and updates it. UMU-Proton 11.0-2e crashes NVIDIA's shader compiler in Darner.
        env.TryAdd("PROTONPATH", "GE-Proton");
        env.TryAdd("STORE", "none");
        // Known fixes for these runners on NVIDIA (GPU hangs and faults in vkd3d-proton) and DLSS.
        if (HasNvidia)
        {
            env.TryAdd("PROTON_ENABLE_NVAPI", "1");
            env.TryAdd("VKD3D_DISABLE_EXTENSIONS", "VK_NV_raw_access_chains");
            // Stops a GPU hang on an RTX 4090; on RTX 50 cards it brings Xid 13/109 within minutes (Darner's docs/linux-proton.md).
            if (!NvidiaRtx50) env.TryAdd("VKD3D_CONFIG", "no_descriptor_heap");
            // Steam sets NVIDIA's shader disk cache for its own games, umu does not: without it every start
            // compiles every pipeline again. A size of 4 GiB or more is read as 0.
            env.TryAdd("__GL_SHADER_DISK_CACHE", "1");
            env.TryAdd("__GL_SHADER_DISK_CACHE_PATH", ShaderCache("nvidia"));
            env.TryAdd("__GL_SHADER_DISK_CACHE_SIZE", uint.MaxValue.ToString());
            env.TryAdd("__GL_SHADER_DISK_CACHE_SKIP_CLEANUP", "1");
        }
        env.TryAdd("VKD3D_SHADER_CACHE_PATH", ShaderCache("vkd3d"));
        // Microsoft's d3dcompiler_47 (InstallD3dCompiler) before Wine's built-in one.
        if (HasD3dCompiler)
        {
            var overrides = env.TryGetValue("WINEDLLOVERRIDES", out var o) && !string.IsNullOrEmpty(o) ? o : Environment.GetEnvironmentVariable("WINEDLLOVERRIDES");
            if (overrides == null || !overrides.Contains("d3dcompiler_47", StringComparison.OrdinalIgnoreCase))
                env["WINEDLLOVERRIDES"] = string.IsNullOrEmpty(overrides) ? "d3dcompiler_47=n" : overrides + ";d3dcompiler_47=n";
        }
        // Without hidraw, DualShock 4 / DualSense pads show up as XInput pads (Valve's list, as in Proton's own script).
        env.TryAdd("PROTON_DISABLE_HIDRAW", "0x054C/0x05C4,0x054C/0x09CC,0x054C/0x0BA0,0x054C/0x0CE6,0x054C/0x0DF2");
    }

    public static bool HasNvidia => Directory.Exists("/proc/driver/nvidia");

    private static bool NvidiaRtx50 => Directory.Exists("/proc/driver/nvidia/gpus") && Directory.EnumerateDirectories("/proc/driver/nvidia/gpus").Any(d =>
    {
        try { return Regex.IsMatch(File.ReadAllText(Path.Combine(d, "information")), @"^Model:.*(RTX 50\d0|Blackwell)", RegexOptions.Multiline); }
        catch (IOException) { return false; }
    });

    /// <summary>Linux: running Windows processes started from <paramref name="exePath"/>. The caller disposes them.</summary>
    public static List<Process> FindExeProcesses(string exePath)
    {
        var win = WinPath(exePath);
        var found = new List<Process>();
        foreach (var proc in Process.GetProcesses())
        {
            try
            {
                var first = File.ReadAllText($"/proc/{proc.Id}/cmdline").Split('\0')[0];
                if (string.Equals(first, win, StringComparison.OrdinalIgnoreCase) || first == exePath)
                {
                    found.Add(proc);
                    continue;
                }
            }
            catch { /* exited, or not ours */ }
            proc.Dispose();
        }
        return found;
    }

    /// <summary>Splits a Windows command line into arguments (CommandLineToArgvW rules).</summary>
    public static List<string> SplitArgs(string commandLine)
    {
        var args = new List<string>();
        var sb = new StringBuilder();
        bool quoted = false, any = false;
        for (var i = 0; i < commandLine.Length; i++)
        {
            var c = commandLine[i];
            if (c == '\\')
            {
                var n = 0;
                while (i < commandLine.Length && commandLine[i] == '\\') { n++; i++; }
                if (i < commandLine.Length && commandLine[i] == '"')
                {
                    sb.Append('\\', n / 2);
                    if (n % 2 == 1) sb.Append('"'); else { quoted = !quoted; any = true; }
                }
                else { sb.Append('\\', n); i--; }
            }
            else if (c == '"') { quoted = !quoted; any = true; }
            else if (char.IsWhiteSpace(c) && !quoted)
            {
                if (sb.Length > 0 || any) args.Add(sb.ToString());
                sb.Clear();
                any = false;
            }
            else sb.Append(c);
        }
        if (sb.Length > 0 || any) args.Add(sb.ToString());
        return args;
    }
}
