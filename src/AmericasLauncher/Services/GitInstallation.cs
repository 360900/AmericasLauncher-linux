// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using Microsoft.Win32;

namespace AmericasLauncher.Services;

internal static class GitInstallation
{
    // Windows only: elsewhere "git" is simply the one on PATH.
    internal static bool IsGit(string command) => OperatingSystem.IsWindows() &&
        (command.Equals("git", StringComparison.OrdinalIgnoreCase) ||
         command.Equals("git.exe", StringComparison.OrdinalIgnoreCase));

    // Use the same executable for the card, the dependency check and git operations. An installer
    // can finish while the launcher is open, so don't cache a missing or removed installation.
    internal static Task<string?> FindAsync(CancellationToken ct) => Task.Run(
        () => Find(Environment.GetEnvironmentVariable("PATH"), InstallRoots()), ct);

    internal static string? Find(string? path, IEnumerable<string> roots)
    {
        foreach (var entry in (path ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            var dir = entry.Trim().Trim('"');
            if (!Path.IsPathFullyQualified(dir)) continue;
            var file = Path.Combine(dir, "git.exe");
            if (File.Exists(file)) return file;
        }
        foreach (var root in roots)
        {
            if (!Path.IsPathFullyQualified(root)) continue;
            foreach (var subdir in new[] { "cmd", "bin" })
            {
                var file = Path.Combine(root, subdir, "git.exe");
                if (File.Exists(file)) return file;
            }
        }
        return null;
    }

    private static IEnumerable<string> InstallRoots()
    {
        foreach (var hive in new[] { Registry.CurrentUser, Registry.LocalMachine })
        {
            string? location;
            try
            {
                using var key = hive.OpenSubKey(@"SOFTWARE\GitForWindows");
                location = key?.GetValue("InstallPath") as string;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.SecurityException)
            {
                continue;
            }
            if (!string.IsNullOrWhiteSpace(location)) yield return location;
        }
        yield return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Git");
        yield return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Git");
        yield return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "Git");
    }
}
