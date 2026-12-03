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
                    if (!CrossTools.All(t => Find(t) != null) && !await InstallPackagesAsync(["clang", "lld", "llvm"], log, ct)) return false;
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
        log($"[!!] {name} could not be verified after installation.");
        return false;
    }

    private static readonly (string Tool, string Install)[] PackageManagers =
    [
        ("pacman", "pacman -S --needed --noconfirm"),
        ("apt-get", "apt-get install -y"),
        ("dnf", "dnf install -y"),
        ("zypper", "zypper --non-interactive install"),
    ];

    private static async Task<bool> InstallPackagesAsync(string[] packages, Action<string> log, CancellationToken ct)
    {
        var manager = PackageManagers.FirstOrDefault(m => Find(m.Tool) != null);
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
            await File.WriteAllBytesAsync(init, await http.GetByteArrayAsync(
                $"https://static.rust-lang.org/rustup/dist/{arch}-unknown-linux-gnu/rustup-init", ct), ct);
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
        await using var gz = new GZipStream(await http.GetStreamAsync(url, ct), CompressionMode.Decompress);
        await using var tar = new TarReader(gz);
        while (await tar.GetNextEntryAsync(cancellationToken: ct) is { } entry)
        {
            if (Path.GetFileName(entry.Name) != "cargo-xwin" || entry.EntryType is not (TarEntryType.RegularFile or TarEntryType.V7RegularFile)) continue;
            var path = Path.Combine(Bin, "cargo-xwin");
            await entry.ExtractToFileAsync(path, overwrite: true, ct);
            if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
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
    /// A runner's Windows build command as a Linux one: the msvc toolchain becomes the host toolchain with the msvc
    /// target added, and "cargo build" becomes "cargo xwin build --target x86_64-pc-windows-msvc".
    /// </summary>
    public static string BuildCommand(string command)
    {
        var rustup = RustupInstallRegex().Match(command);
        if (rustup.Success)
            return $"rustup toolchain install {rustup.Groups[1].Value}{rustup.Groups[2].Value} && rustup target add {Target} --toolchain {rustup.Groups[1].Value}";
        var cargo = CargoBuildRegex().Match(command);
        if (!cargo.Success) return command;
        var toolchain = cargo.Groups[1].Success ? cargo.Groups[1].Value : null;
        var targetAdd = $"rustup target add {Target}" + (toolchain != null ? $" --toolchain {toolchain}" : "");
        return $"{targetAdd} && cargo {(toolchain != null ? "+" + toolchain + " " : "")}xwin build --target {Target}{cargo.Groups[2].Value}";
    }

    /// <summary>
    /// Extra build environment. C code in some runners calls functions it never declares, which MSVC allows and
    /// clang-cl rejects. (The hyphenated name: cargo-xwin overwrites the underscore one.)
    /// </summary>
    public static Dictionary<string, string?> BuildEnv()
    {
        const string cflags = "CFLAGS_x86_64-pc-windows-msvc";
        return new() { [cflags] = ((Environment.GetEnvironmentVariable(cflags) ?? "") + " -Wno-implicit-function-declaration").Trim() };
    }

    [GeneratedRegex(@"^\s*rustup\s+toolchain\s+install\s+([\w.\-]+?)-x86_64-pc-windows-msvc\b(.*)$")]
    private static partial Regex RustupInstallRegex();

    [GeneratedRegex(@"^\s*cargo\s+(?:\+([\w.\-]+?)(?:-x86_64-pc-windows-msvc)?\s+)?build\b(.*)$")]
    private static partial Regex CargoBuildRegex();
}
