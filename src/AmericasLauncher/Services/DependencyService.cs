// SPDX-License-Identifier: GPL-2.0-only
using Microsoft.Win32;
using System.ComponentModel;
using System.IO;
using System.Net.Http;
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

public sealed class DependencyService
{
    /// <summary>
    /// Programs installed by winget change PATH in the registry, but not in this running process.
    /// Reload it so newly installed tools (git, cargo) can be found without restarting.
    /// </summary>
    public static void RefreshPath()
    {
        if (OperatingSystem.IsLinux()) { Tools.AddToPath(); return; }
        var machine = Environment.GetEnvironmentVariable("Path", EnvironmentVariableTarget.Machine) ?? "";
        var user = Environment.GetEnvironmentVariable("Path", EnvironmentVariableTarget.User) ?? "";
        var combined = Environment.ExpandEnvironmentVariables(machine + ";" + user);
        Environment.SetEnvironmentVariable("Path", combined, EnvironmentVariableTarget.Process);
    }

    public async Task<bool> IsInstalledAsync(Dependency d, CancellationToken ct = default)
    {
        if (OperatingSystem.IsLinux()) return Tools.IsInstalled(d);
        if (d.Check.StartsWith("command:", StringComparison.Ordinal))
        {
            var command = d.Check["command:".Length..];
            return await IsCommandAvailableAsync(command, ct);
        }

        if (d.Check == "vsbuildtools")
            return await HasVcToolsAsync(ct);

        return false;
    }

    /// <summary>rustup's folder (CARGO_HOME\bin or %USERPROFILE%\.cargo\bin). rustup and cargo live here.</summary>
    public static string CargoBinDir
    {
        get
        {
            var cargoHome = Environment.GetEnvironmentVariable("CARGO_HOME");
            return string.IsNullOrWhiteSpace(cargoHome)
                ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".cargo", "bin")
                : Path.Combine(cargoHome, "bin");
        }
    }

    public static async Task<bool> IsCommandAvailableAsync(string command, CancellationToken ct = default)
    {
        if (OperatingSystem.IsLinux()) return Tools.Find(Path.GetFileNameWithoutExtension(command)) != null;   // "git.exe" is "git"
        if (GitInstallation.IsGit(command)) return await GitInstallation.FindAsync(ct) != null;

        var code = await ProcessRunner.RunAsync("where.exe", command, null, _ => { }, ct);
        if (code == 0) return true;

        // winget can install rustup and find it "already installed" while its folder is not on this process's PATH
        // yet (a fresh install does not change PATH for the running launcher). Use it from its own folder then.
        try
        {
            var bin = CargoBinDir;
            if (!File.Exists(Path.Combine(bin, command + ".exe"))) return false;
            AddToProcessPath(bin);
            return true;
        }
        catch { return false; }
    }

    private static void AddToProcessPath(string dir)
    {
        var path = Environment.GetEnvironmentVariable("Path", EnvironmentVariableTarget.Process) ?? "";
        Environment.SetEnvironmentVariable("Path", RustupInstallation.WithOnPath(path, dir), EnvironmentVariableTarget.Process);
    }

    private static string VsInstallerDir => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Microsoft Visual Studio", "Installer");

    private static async Task<List<string>> VswhereAsync(string args, CancellationToken ct)
    {
        var vswhere = Path.Combine(VsInstallerDir, "vswhere.exe");
        var lines = new List<string>();
        if (!File.Exists(vswhere)) return lines;
        await ProcessRunner.RunAsync(vswhere, args, null, s => { lock (lines) lines.Add(s.Trim()); }, ct);
        lock (lines) return lines.Where(l => l.Length > 0).ToList();
    }

    /// <summary>True when the MSVC C++ compiler tools are present, however they were installed.</summary>
    private static async Task<bool> HasVcToolsAsync(CancellationToken ct)
    {
        // 1) The official component check.
        if ((await VswhereAsync(
                "-products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath", ct)).Count > 0)
            return true;

        // 2) Look for the linker itself, in case the component id differs or the install is unusual.
        if ((await VswhereAsync("-products * -find VC\\Tools\\MSVC\\**\\bin\\Hostx64\\x64\\link.exe", ct)).Count > 0)
            return true;

        // 3) Last resort: scan the usual folders directly (vswhere may be missing or outdated).
        foreach (var pf in new[]
                 {
                     Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                     Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles)
                 })
        {
            try
            {
                var root = Path.Combine(pf, "Microsoft Visual Studio");
                if (!Directory.Exists(root)) continue;
                foreach (var edition in Directory.EnumerateDirectories(root))
                foreach (var sku in Directory.EnumerateDirectories(edition))
                {
                    var msvc = Path.Combine(sku, "VC", "Tools", "MSVC");
                    if (Directory.Exists(msvc) &&
                        Directory.EnumerateFiles(msvc, "link.exe", SearchOption.AllDirectories).Any())
                        return true;
                }
            }
            catch { /* ignore inaccessible folders */ }
        }

        return false;
    }

    /// <summary>
    /// A Visual Studio / Build Tools install exists but has no C++ tools (for example it was installed without the
    /// "Desktop development with C++" workload). winget then says "already installed" and changes nothing,
    /// so add the workload with the Visual Studio Installer instead. Shows the normal Windows permission prompt.
    /// </summary>
    private static Task<bool> AddVcWorkloadAsync(Action<string> log, CancellationToken ct) =>
        ModifyVsAsync("--add Microsoft.VisualStudio.Workload.VCTools --includeRecommended",
            "Visual Studio is installed, but without the C++ tools. Adding the \"Desktop development with C++\" workload",
            log, ct);

    /// <summary>Runs "Visual Studio Installer modify" with the Windows permission prompt. True when the installer ran.</summary>
    private static async Task<bool> ModifyVsAsync(string addArgs, string what, Action<string> log, CancellationToken ct)
    {
        var paths = await VswhereAsync("-products * -prerelease -latest -property installationPath", ct);
        var setup = Path.Combine(VsInstallerDir, "setup.exe");
        if (paths.Count == 0 || !File.Exists(setup)) return false;

        log($"[..] {what} — accept the Windows permission prompt and wait...");
        try
        {
            var psi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = setup,
                Arguments = $"modify --installPath \"{paths[0]}\" {addArgs} --passive --norestart --wait",
                UseShellExecute = true,
                Verb = "runas"
            };
            using var proc = System.Diagnostics.Process.Start(psi);
            if (proc == null) return false;
            await proc.WaitForExitAsync(ct);
            log($"[..] Visual Studio Installer finished (exit code {proc.ExitCode}).");
            return true;
        }
        catch (Win32Exception)
        {
            log("[!!] The permission prompt was cancelled.");
            return false;
        }
    }

    /// <summary>
    /// Root of the Windows 10/11 SDK, the folder that holds Lib, Include and bin. The Windows SDK is installed into
    /// the registered KitsRoot10, which is not always "Windows Kits\10": some PCs have "Windows Kits\10-2" or a folder
    /// on another drive. That value is used when it is there, else the default folder.
    /// </summary>
    public static string WindowsKitsRoot()
    {
        // Same lookups, in the same order, as VsDevCmd's winsdk.bat, which sets the SDK paths for vcvars64.bat:
        // the launcher and the build then agree on where the SDK is.
        var lookups = new[]
        {
            (RegistryHive.LocalMachine, RegistryView.Registry32),
            (RegistryHive.CurrentUser, RegistryView.Registry32),
            (RegistryHive.LocalMachine, RegistryView.Registry64),
            (RegistryHive.CurrentUser, RegistryView.Registry64)
        };
        foreach (var (hive, view) in lookups)
        {
            using var baseKey = RegistryKey.OpenBaseKey(hive, view);
            using var roots = baseKey.OpenSubKey(@"SOFTWARE\Microsoft\Windows Kits\Installed Roots");
            if (roots?.GetValue("KitsRoot10") is string root && Directory.Exists(root))
                return root.TrimEnd('\\');
        }
        return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Windows Kits", "10");
    }

    /// <summary>
    /// True when a Windows 10/11 SDK with the x64 libraries (kernel32.lib) is installed. Without it the Rust
    /// linker fails with "link.exe failed: exit code: 1181" (LNK1181: cannot open input file 'kernel32.lib').
    /// </summary>
    public static bool HasWindowsSdk()
    {
        try
        {
            var kits = Path.Combine(WindowsKitsRoot(), "Lib");
            return Directory.Exists(kits) && Directory.EnumerateDirectories(kits)
                .Any(v => File.Exists(Path.Combine(v, "um", "x64", "kernel32.lib")));
        }
        catch { return false; }
    }

    /// <summary>Makes sure the Windows SDK is installed (Build Tools installed by hand often lack it). True if present afterwards.</summary>
    public static async Task<bool> EnsureWindowsSdkAsync(Action<string> log, CancellationToken ct)
    {
        if (HasWindowsSdk()) return true;

        log("[..] The Windows SDK is missing (the linker needs kernel32.lib). Installing it...");
        await ModifyVsAsync("--add Microsoft.VisualStudio.Component.Windows11SDK.22621 --includeRecommended",
            "Adding the Windows SDK to Visual Studio Build Tools", log, ct);

        if (!HasWindowsSdk())
        {
            // No Visual Studio installer to modify: install the stand-alone SDK.
            try
            {
                await ProcessRunner.RunAsync("winget",
                    "install --id Microsoft.WindowsSDK.10.0.22621 --exact --accept-package-agreements --accept-source-agreements --silent",
                    null, Filter(log), ct);
            }
            catch (Win32Exception) { /* winget missing */ }
        }

        if (HasWindowsSdk()) { log("[ok] Windows SDK installed."); return true; }

        log("[!!] The Windows SDK could not be installed automatically. Open the Visual Studio Installer, click Modify on " +
            "Build Tools and tick \"Windows 11 SDK\" (or \"Windows 10 SDK\") under Desktop development with C++, then try again.");
        return false;
    }

    internal static async Task<VodkaToolset?> FindVodkaToolsetAsync(CancellationToken ct)
    {
        var roots = await VswhereAsync("-products * -prerelease -property installationPath", ct);
        foreach (var folder in new[] { Environment.SpecialFolder.ProgramFiles, Environment.SpecialFolder.ProgramFilesX86 })
        {
            var vs = Path.Combine(Environment.GetFolderPath(folder), "Microsoft Visual Studio");
            try
            {
                if (Directory.Exists(vs))
                    roots.AddRange(Directory.EnumerateDirectories(vs).SelectMany(Directory.EnumerateDirectories));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
        return VodkaToolset.Find(roots);
    }

    /// <summary>Path of vcvars64.bat of the newest Visual Studio / Build Tools install (any year or edition), or null.</summary>
    public static async Task<string?> FindVcvars64Async(CancellationToken ct)
    {
        foreach (var root in await VswhereAsync("-products * -prerelease -latest -property installationPath", ct))
        {
            var bat = Path.Combine(root, "VC", "Auxiliary", "Build", "vcvars64.bat");
            if (File.Exists(bat)) return bat;
        }
        return null;
    }

    /// <summary>Prepare a fallback even if vcvars64.bat exists. It can return without setting LIB (#796).</summary>
    internal static MsvcEnvironment? FindMsvcEnvironment(string? vcvars, string? selectedToolset = null)
    {
        static IEnumerable<string> Installations(string? script)
        {
            // Prefer the installation found by vswhere, including a non-default install drive.
            if (script != null && Directory.GetParent(script)?.Parent?.Parent?.Parent is { } edition)
                yield return edition.FullName;

            foreach (var folder in new[] { Environment.SpecialFolder.ProgramFiles, Environment.SpecialFolder.ProgramFilesX86 })
            {
                var pf = Environment.GetFolderPath(folder);
                if (string.IsNullOrEmpty(pf)) continue;
                var vs = Path.Combine(pf, "Microsoft Visual Studio");
                if (!Directory.Exists(vs)) continue;
                foreach (var year in Directory.EnumerateDirectories(vs))
                foreach (var sku in Directory.EnumerateDirectories(year))
                    yield return sku;
            }
        }

        try { return MsvcEnvironment.Find(WindowsKitsRoot(), Installations(vcvars), selectedToolset); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException
            or System.Security.SecurityException) { return null; }
    }

    /// <summary>Installs the dependency with winget if it is missing. Returns true if it is available afterwards.</summary>
    public async Task<bool> EnsureAsync(Dependency d, Action<string> log, CancellationToken ct = default)
    {
        if (OperatingSystem.IsLinux()) return await Tools.EnsureAsync(d, log, ct);
        if (d.Check == "command:rustup")
        {
            string? Find() => RustupInstallation.Find(CargoBinDir, Environment.GetEnvironmentVariable("PATH"));
            if (!await RustupInstallation.EnsureAsync(
                    Find,
                    () => InstallWithWingetAsync(d, log, ct),
                    () => InstallRustupDirectAsync(log, ct),
                    RefreshPath,
                    exe => ProcessRunner.RunAsync(exe, "--version", null, _ => { }, ct,
                        new Dictionary<string, string?> { ["RUSTUP_AUTO_INSTALL"] = "0" }), log))
                return false;
            // rustc is started by name later (AgilityService): its folder must be on this process's PATH, also when
            // the player's PATH does not list it.
            if (Path.GetDirectoryName(Find()) is { Length: > 0 } rustupDir) AddToProcessPath(rustupDir);
            return true;
        }

        if (await IsInstalledAsync(d, ct))
        {
            log($"[ok] {d.Name} is already installed.");
            return true;
        }

        await InstallWithWingetAsync(d, log, ct);
        RefreshPath();

        if (!await IsInstalledAsync(d, ct) && d.Check == "vsbuildtools")
        {
            await AddVcWorkloadAsync(log, ct);
            RefreshPath();
        }

        if (await IsInstalledAsync(d, ct))
        {
            log($"[ok] {d.Name} installed.");
            return true;
        }

        log($"[!!] {d.Name} could not be verified after installation. " +
            "If the installer finished, close and reopen the launcher, then try again. " +
            (d.Check == "vsbuildtools"
                ? "Open the Visual Studio Installer, click Modify on your Build Tools and tick \"Desktop development with C++\"."
                : ""));
        return false;
    }

    private static async Task<int> InstallWithWingetAsync(Dependency d, Action<string> log, CancellationToken ct)
    {
        log($"[..] Installing {d.Name} with winget. A Windows permission prompt may appear and this can take a while.");

        var args = $"install --id {d.WingetId} --exact --accept-package-agreements --accept-source-agreements";
        args += string.IsNullOrWhiteSpace(d.WingetOverride)
            ? " --silent"
            : $" --override \"{d.WingetOverride}\"";

        try
        {
            return await ProcessRunner.RunAsync("winget", args, null, Filter(log), ct);
        }
        catch (Win32Exception)
        {
            throw new InvalidOperationException(
                "winget was not found. Install or update 'App Installer' from the Microsoft Store, then try again.");
        }
    }

    /// <summary>
    /// Installs rustup with rustup-init.exe from rust-lang.org (no default toolchain: the repository's
    /// rust-toolchain.toml or the build commands install the one they need). Installs into %USERPROFILE%\.cargo.
    /// </summary>
    private static async Task InstallRustupDirectAsync(Action<string> log, CancellationToken ct)
    {
        log("[..] rustup is still missing. Downloading rustup-init from rust-lang.org and installing it directly...");
        var dir = Path.Combine(Path.GetTempPath(), "AmericasLauncher-rustup");
        Directory.CreateDirectory(dir);
        var exe = Path.Combine(dir, "rustup-init.exe");
        try
        {
            using var http = new HttpClient();
            const string url = "https://static.rust-lang.org/rustup/dist/x86_64-pc-windows-msvc/rustup-init.exe";
            var bytes = await http.GetByteArrayAsync(url, ct);
            // rust-lang.org publishes the file's SHA-256 beside it: nothing else is run.
            var listed = (await http.GetStringAsync(url + ".sha256", ct)).Split(' ', '*', '\r', '\n')[0];
            if (!listed.Equals(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)), StringComparison.OrdinalIgnoreCase))
            {
                log("[!!] rustup-init.exe does not match the SHA-256 rust-lang.org lists. It was not run.");
                return;
            }
            await File.WriteAllBytesAsync(exe, bytes, ct);
        }
        catch (Exception e) when (e is HttpRequestException or IOException)
        {
            log($"[!!] Could not download rustup-init: {e.Message}");
            return;
        }

        var code = await ProcessRunner.RunAsync(exe, "-y --profile minimal --default-toolchain none", dir, Filter(log), ct);
        if (code != 0) log($"[!!] rustup-init finished with exit code {code} (0x{code:X8}).");
    }

    // winget prints spinners and progress bars; keep only lines with readable text.
    private static Action<string> Filter(Action<string> log) => line =>
    {
        var text = line.Trim();
        if (text.Length > 1 && text.Any(char.IsLetterOrDigit)) log(text);
    };
}
