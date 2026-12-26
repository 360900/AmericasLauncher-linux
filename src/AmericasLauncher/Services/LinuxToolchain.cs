// SPDX-License-Identifier: GPL-2.0-only
using System.Formats.Tar;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.RegularExpressions;
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

/// <summary>
/// Linux: finds and installs the tools that build the Windows runners (git, rustup, clang/lld, cargo-xwin),
/// and turns the runners' Windows build commands into cargo-xwin ones.
/// </summary>
public static partial class Tools
{
    public const string Target = "x86_64-pc-windows-msvc";

    private static string Home => Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

    public static string CargoBin => Path.Combine(
        Environment.GetEnvironmentVariable("CARGO_HOME") is { Length: > 0 } cargoHome ? cargoHome : Path.Combine(Home, ".cargo"), "bin");

    /// <summary>Tools the launcher downloaded itself.</summary>
    public static string Bin => Path.Combine(Paths.Root, "tools", "bin");

    /// <summary>Debian/Ubuntu keep clang-cl, lld-link and llvm-lib unversioned only here.</summary>
    private static string? LlvmBin => Directory.Exists("/usr/lib")
        ? Directory.GetDirectories("/usr/lib", "llvm-*").Select(d => Path.Combine(d, "bin"))
            .Where(Directory.Exists).OrderByDescending(d => int.TryParse(Regex.Match(d, @"llvm-(\d+)").Groups[1].Value, out var v) ? v : 0)
            .FirstOrDefault()
        : null;

    /// <summary>rustup's and the launcher's tool folders first on PATH, LLVM's last (like a fresh login after installing).</summary>
    public static void AddToPath()
    {
        var parts = (Environment.GetEnvironmentVariable("PATH") ?? "/usr/local/bin:/usr/bin:/bin").Split(':').ToList();
        parts.RemoveAll(p => p == CargoBin || p == Bin);
        parts.InsertRange(0, [CargoBin, Bin]);
        if (LlvmBin is { } llvm && !parts.Contains(llvm)) parts.Add(llvm);
        Environment.SetEnvironmentVariable("PATH", string.Join(':', parts));
    }

    public static string? Find(string name)
    {
        AddToPath();
        return Environment.GetEnvironmentVariable("PATH")!.Split(':', StringSplitOptions.RemoveEmptyEntries)
            .Select(dir => Path.Combine(dir, name))
            .FirstOrDefault(f => File.Exists(f) && (OperatingSystem.IsWindows() || (File.GetUnixFileMode(f) & UnixFileMode.UserExecute) != 0));
    }

    internal static HttpClient Http()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromMinutes(10) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd($"AmericasLauncher/{LauncherUpdateService.CurrentVersionString}");
        return client;
    }

    /// <summary>The download link of the first asset of a GitHub repo's latest release whose name matches.</summary>
    internal static async Task<string> LatestAssetUrlAsync(HttpClient http, string repo, Func<string, bool> match, CancellationToken ct)
    {
        using var release = JsonDocument.Parse(await http.GetStringAsync($"https://api.github.com/repos/{repo}/releases/latest", ct));
        return release.RootElement.GetProperty("assets").EnumerateArray()
            .Where(a => match(a.GetProperty("name").GetString() ?? ""))
            .Select(a => a.GetProperty("browser_download_url").GetString())
            .FirstOrDefault(u => u != null)
            ?? throw new InvalidOperationException($"The latest {repo} release has no download for this computer.");
    }

    private static readonly string[] CrossTools = ["clang-cl", "lld-link", "llvm-lib"];

    /// <summary>The Linux stand-in for the "vsbuildtools" dependency: LLVM's MSVC-style tools and cargo-xwin.</summary>
    public static bool HasCrossTools => CrossTools.All(t => Find(t) != null) && Find("cargo-xwin") != null;

    public static bool IsInstalled(Dependency d) => d.Check switch
    {
        "vsbuildtools" => HasCrossTools,
        _ when d.Check.StartsWith("command:", StringComparison.Ordinal) => Find(d.Check["command:".Length..]) != null,
        _ => false
    };

    /// <summary>Installs a missing dependency: system packages through pkexec, rustup and cargo-xwin into the home folder.</summary>
    public static async Task<bool> EnsureAsync(Dependency d, Action<string> log, CancellationToken ct)
    {
        var name = d.Check == "vsbuildtools" ? "Windows cross-compile tools (clang, lld, llvm, cargo-xwin)" : d.Name;
        if (IsInstalled(d))
        {
            log($"[ok] {name} is already installed.");
            return true;
        }
        try
        {
            switch (d.Check)
            {
                case "command:rustup":
                    await InstallRustupAsync(log, ct);
                    break;
                case "vsbuildtools":
                    if (!CrossTools.All(t => Find(t) != null) && !await InstallPackagesAsync(CrossPackages, log, ct)) return false;
                    if (Find("cargo-xwin") == null) await InstallCargoXwinAsync(log, ct);
                    break;
                default:
                    if (!await InstallPackagesAsync([d.Check["command:".Length..]], log, ct)) return false;
                    break;
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            log($"[!!] Installing {name} failed: {ex.Message}");
        }
        if (IsInstalled(d))
        {
            log($"[ok] {name} installed.");
            return true;
        }
        var missing = d.Check == "vsbuildtools"
            ? $" Not found: {string.Join(", ", CrossTools.Append("cargo-xwin").Where(t => Find(t) == null))}."
            : "";
        log($"[!!] {name} could not be verified after installation.{missing}");
        return false;
    }

    private static readonly (string Tool, string Install)[] PackageManagers =
    [
        ("pacman", "pacman -S --needed --noconfirm"),
        ("apt-get", "apt-get install -y"),
        ("dnf", "dnf install -y"),
        ("zypper", "zypper --non-interactive install"),
    ];

    private static (string Tool, string Install) PackageManager => PackageManagers.FirstOrDefault(m => Find(m.Tool) != null);

    /// <summary>The packages that hold clang-cl, lld-link and llvm-lib. Debian and Ubuntu ship clang-cl in clang-tools.</summary>
    private static string[] CrossPackages => PackageManager.Tool == "apt-get"
        ? ["clang", "clang-tools", "lld", "llvm"]
        : ["clang", "lld", "llvm"];

    private static async Task<bool> InstallPackagesAsync(string[] packages, Action<string> log, CancellationToken ct)
    {
        var manager = PackageManager;
        var immutable = File.Exists("/run/ostree-booted") || Find("steamos-readonly") != null;
        if (manager.Tool == null || immutable || Find("pkexec") == null)
        {
            log($"[!!] Install these packages with your system's package manager, then try again: {string.Join(' ', packages)}" +
                (immutable ? " (on an immutable system, for example in a Distrobox or with rpm-ostree)." : "."));
            return false;
        }
        var command = $"{manager.Install} {string.Join(' ', packages)}";
        log($"[..] Installing {string.Join(", ", packages)}: {command}. A password prompt will appear.");
        var code = await ProcessRunner.RunAsync("pkexec", command, null, log, ct);
        if (code != 0) log($"[!!] The package install failed (exit code {code}). Run it in a terminal: sudo {command}");
        return code == 0;
    }

    private static async Task InstallRustupAsync(Action<string> log, CancellationToken ct)
    {
        log("[..] Downloading rustup (Rust's installer) into your home folder.");
        var arch = RuntimeInformation.OSArchitecture == Architecture.Arm64 ? "aarch64" : "x86_64";
        var init = Path.Combine(Path.GetTempPath(), "rustup-init");
        using (var http = Http())
        {
            var url = $"https://static.rust-lang.org/rustup/dist/{arch}-unknown-linux-gnu/rustup-init";
            var bytes = await http.GetByteArrayAsync(url, ct);
            // rust-lang.org publishes the file's SHA-256 beside it: nothing else is run.
            var listed = (await http.GetStringAsync(url + ".sha256", ct)).Split(' ', '*', '\r', '\n')[0];
            if (!listed.Equals(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)), StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("rustup-init does not match the SHA-256 rust-lang.org lists. It was not run.");
            await File.WriteAllBytesAsync(init, bytes, ct);
        }
        if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(init, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        try { await ProcessRunner.RunAsync(init, "-y --no-modify-path --profile minimal --default-toolchain none", null, log, ct); }
        finally { File.Delete(init); }
    }

    private static async Task InstallCargoXwinAsync(Action<string> log, CancellationToken ct)
    {
        log("[..] Downloading cargo-xwin (builds Windows programs on Linux).");
        var arch = RuntimeInformation.OSArchitecture == Architecture.Arm64 ? "aarch64" : "x86_64";
        using var http = Http();
        var url = await LatestAssetUrlAsync(http, "rust-cross/cargo-xwin", n => n.EndsWith($".{arch}-unknown-linux-musl.tar.gz", StringComparison.Ordinal), ct);
        Directory.CreateDirectory(Bin);
        await using var gz = new GZipStream(await DownloadCheck.DownloadAsync(http, url, ct), CompressionMode.Decompress);
        await using var tar = new TarReader(gz);
        while (await tar.GetNextEntryAsync(cancellationToken: ct) is { } entry)
        {
            if (Path.GetFileName(entry.Name) != "cargo-xwin" || entry.EntryType is not (TarEntryType.RegularFile or TarEntryType.V7RegularFile)) continue;
            var path = Path.Combine(Bin, "cargo-xwin");
            await entry.ExtractToFileAsync(path, overwrite: true, ct);
            if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        }
    }

    /// <summary>Microsoft's Linux dxc, downloaded by the launcher: some runners compile their shaders with it while building.</summary>
    private static string DxcDir => Path.Combine(Paths.Root, "tools", "dxc-linux");

    /// <summary>dxc from PATH, else the copy the launcher downloaded, else null.</summary>
    public static string? Dxc => Find("dxc") ?? (File.Exists(Path.Combine(DxcDir, "bin", "dxc")) ? Path.Combine(DxcDir, "bin", "dxc") : null);

    /// <summary>Downloads dxc unless one is installed. A failure is logged and the build goes on: most runners do not need it.</summary>
    public static async Task EnsureDxcAsync(Action<string> log, CancellationToken ct)
    {
        if (Dxc != null) return;
        const string help = "A runner that compiles shaders while building (VODKA) needs it: install your system's DirectXShaderCompiler package.";
        if (RuntimeInformation.OSArchitecture != Architecture.X64)
        {
            log($"[!!] dxc (Microsoft's shader compiler) is only published for x86-64. {help}");
            return;
        }
        log("[..] Downloading dxc (Microsoft's shader compiler, used by runners that compile shaders while building).");
        var tmp = DxcDir + ".tmp";
        try
        {
            using var http = Http();
            var url = await LatestAssetUrlAsync(http, "microsoft/DirectXShaderCompiler",
                n => n.StartsWith("linux_dxc_", StringComparison.Ordinal) && n.EndsWith(".tar.gz", StringComparison.Ordinal), ct);
            if (Directory.Exists(tmp)) Directory.Delete(tmp, true);
            Directory.CreateDirectory(tmp);
            await using (var gz = new GZipStream(await DownloadCheck.DownloadAsync(http, url, ct), CompressionMode.Decompress))
                await TarFile.ExtractToDirectoryAsync(gz, tmp, overwriteFiles: true, ct);
            if (Directory.Exists(DxcDir)) Directory.Delete(DxcDir, true);
            Directory.Move(tmp, DxcDir);
            log("[ok] dxc downloaded.");
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            log($"[!!] Could not download dxc: {ex.Message} {help}");
        }
        finally
        {
            if (Directory.Exists(tmp)) Directory.Delete(tmp, true);
        }
    }

    /// <summary>The built exe: cargo-xwin builds into target/&lt;triple&gt;/release instead of target/release.</summary>
    public static string ExePath(string exe)
    {
        exe = exe.Replace('\\', '/');
        return exe.StartsWith("target/release/", StringComparison.OrdinalIgnoreCase)
            ? $"target/{Target}/release/" + exe["target/release/".Length..]
            : exe;
    }

    /// <summary>
    /// A Custom Runner's program is named by its crate, not victory.exe: when the expected exe is missing, the only
    /// exe next to it is the one cargo built. Null when there is none or there are several.
    /// </summary>
    public static string? SoleExe(string expected) =>
        Path.GetDirectoryName(expected) is { } dir && Directory.Exists(dir) && Directory.GetFiles(dir, "*.exe") is [var only] ? only : null;

    /// <summary>
    /// A runner's Windows build command as a Linux one: the msvc toolchain becomes the host toolchain with the msvc
    /// target added, and "cargo build" becomes "cargo xwin build --target x86_64-pc-windows-msvc".
    /// </summary>
    public static string BuildCommand(string command)
    {
        // The two cmd lines runners.json uses to copy a folder next to the exe.
        if (IfNotExistMkdirRegex().Match(command) is { Success: true } mkdir)
            return $"mkdir -p \"{ExePath(mkdir.Groups[1].Value)}\"";
        if (XcopyRegex().Match(command) is { Success: true } copy)
        {
            var to = ExePath(copy.Groups[2].Value);
            return $"mkdir -p \"{to}\" && cp -r \"{ExePath(copy.Groups[1].Value)}/.\" \"{to}/\"";
        }
        var rustup = RustupInstallRegex().Match(command);
        if (rustup.Success)
            return $"rustup toolchain install {rustup.Groups[1].Value}{rustup.Groups[2].Value} && rustup target add {Target} --toolchain {rustup.Groups[1].Value}";
        var cargo = CargoBuildRegex().Match(command);
        if (!cargo.Success) return command;
        var toolchain = cargo.Groups[1].Success ? cargo.Groups[1].Value : null;
        var rest = cargo.Groups[2].Value;
        var targetAdd = $"rustup target add {Target}" + (toolchain != null ? $" --toolchain {toolchain}" : "");
        var targetFlag = rest.Contains("--target", StringComparison.Ordinal) ? "" : $" --target {Target}";
        return $"{targetAdd} && cargo {(toolchain != null ? "+" + toolchain + " " : "")}xwin build{targetFlag}{rest}";
    }

    /// <summary>
    /// Extra build environment. C code in some runners calls functions it never declares, which MSVC allows and
    /// clang-cl rejects. (The hyphenated name: cargo-xwin overwrites the underscore one.) DXC names the shader compiler
    /// for the runners whose build script calls it.
    /// </summary>
    public static Dictionary<string, string?> BuildEnv()
    {
        const string cflags = "CFLAGS_x86_64-pc-windows-msvc";
        var env = new Dictionary<string, string?>
        {
            [cflags] = ((Environment.GetEnvironmentVariable(cflags) ?? "") + " -Wno-implicit-function-declaration").Trim()
        };
        if (Environment.GetEnvironmentVariable("DXC") == null && Dxc is { } dxc) env["DXC"] = dxc;
        return env;
    }

    [GeneratedRegex(@"^\s*rustup\s+toolchain\s+install\s+([\w.\-]+?)-x86_64-pc-windows-msvc\b(.*)$")]
    private static partial Regex RustupInstallRegex();

    [GeneratedRegex(@"^\s*cargo\s+(?:\+([\w.\-]+?)(?:-x86_64-pc-windows-msvc)?\s+)?build\b(.*)$")]
    private static partial Regex CargoBuildRegex();

    /// <summary>The variable a cmd <c>set "NAME=value"</c> line sets, or null for any other command.</summary>
    public static (string Name, string Value)? SetVariable(string command) =>
        SetRegex().Match(command) is { Success: true } set ? (set.Groups[1].Value, set.Groups[2].Value) : null;

    [GeneratedRegex(@"^\s*set\s+""(\w+)=(.*)""\s*$")]
    private static partial Regex SetRegex();

    [GeneratedRegex(@"^\s*if\s+not\s+exist\s+""[^""]+""\s+mkdir\s+""([^""]+)""\s*$")]
    private static partial Regex IfNotExistMkdirRegex();

    [GeneratedRegex(@"^\s*xcopy\s+""([^""]+)""\s+""([^""]+)""[^""]*$")]
    private static partial Regex XcopyRegex();
}
