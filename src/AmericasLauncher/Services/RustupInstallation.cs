// SPDX-License-Identifier: GPL-2.0-only
using System.ComponentModel;
using System.IO;

namespace AmericasLauncher.Services;

internal static class RustupInstallation
{
    // Match RunnerService's preference for Cargo's bin folder. Never probe a copy
    // found only in the current directory by where.exe.
    internal static string? Find(string cargoBin, string? path)
    {
        foreach (var entry in (path ?? "").Split(';').Prepend(cargoBin))
        {
            var dir = entry.Trim().Trim('"');
            if (!Path.IsPathFullyQualified(dir)) continue;
            var exe = Path.Combine(dir, "rustup.exe");
            if (File.Exists(exe)) return exe;
        }
        return null;
    }

    // PATH with dir in front, or unchanged when it is already listed.
    internal static string WithOnPath(string path, string dir) =>
        path.Split(';').Any(p => string.Equals(p.Trim().Trim('"').TrimEnd('\\'), dir.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase))
            ? path
            : dir + ";" + path;

    internal static async Task<bool> EnsureAsync(Func<string?> find, Func<Task<int>> winget,
        Func<Task> installDirect, Action refreshPath, Func<string, Task<int>> probe, Action<string> log)
    {
        var exe = find();
        if (exe == null)
        {
            var code = await winget();
            if (code != 0)
                log($"[!] WinGet returned {code} (0x{code:X8}) while installing rustup. Checking availability.");
            refreshPath();
            exe = find();
            // WinGet can have a package registration with no files left on disk.
            if (exe == null)
            {
                await installDirect();
                refreshPath();
                exe = find();
            }
        }

        if (exe == null)
        {
            log("[!!] Could not find rustup.exe after installation.");
            return false;
        }

        // A repository may install its pinned toolchain on the first build.
        // Verify the manager itself without requiring a default toolchain.
        try
        {
            var code = await probe(exe);
            if (code != 0)
            {
                log($"[!!] rustup --version failed with exit code {code}. Repair rustup and retry.");
                return false;
            }
        }
        catch (Win32Exception ex)
        {
            log($"[!!] Could not start rustup: {ex.Message}");
            return false;
        }

        log("[ok] rustup is available.");
        return true;
    }
}
