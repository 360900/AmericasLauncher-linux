// SPDX-License-Identifier: GPL-2.0-only
using System.IO;

namespace AmericasLauncher.Services;

/// <summary>BUILD_AMD.ps1 publishes a separate directory for every successful build, including its shaders.</summary>
internal static class BogdyBuild
{
    public static string? OutputDirectory(string line)
    {
        if (line.StartsWith("BUILT=", StringComparison.Ordinal)) return line["BUILT=".Length..].Trim();
        if (line.StartsWith("APPLICATION_BUILD=", StringComparison.Ordinal)) return line["APPLICATION_BUILD=".Length..].Trim();
        return null;
    }

    // Only accept this build's reported directory directly under build\artifacts. An old timestamped build
    // (or the old target\release\victory.exe) must never make a failed or incomplete build look successful.
    public static string? RelativeExe(string source, string? output)
    {
        if (string.IsNullOrWhiteSpace(output) || !Path.IsPathFullyQualified(output)) return null;
        try
        {
            var artifacts = new DirectoryInfo(Path.Combine(source, "build", "artifacts"));
            var folder = new DirectoryInfo(Path.TrimEndingDirectorySeparator(output));
            if (!artifacts.FullName.Equals(folder.Parent?.FullName, StringComparison.OrdinalIgnoreCase)) return null;
            var exe = new FileInfo(Path.Combine(folder.FullName, "victory-amd.exe"));
            if (!exe.Exists || exe.Attributes.HasFlag(FileAttributes.ReparsePoint)
                || folder.Attributes.HasFlag(FileAttributes.ReparsePoint)
                || artifacts.Attributes.HasFlag(FileAttributes.ReparsePoint)
                || artifacts.Parent!.Attributes.HasFlag(FileAttributes.ReparsePoint)) return null;
            return Path.GetRelativePath(source, exe.FullName);
        }
        catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException or NotSupportedException)
        {
            return null;
        }
    }

    public static string PlayArguments(string script, string executable, string gameExe) =>
        $"-NoProfile -NonInteractive -ExecutionPolicy Bypass -File \"{script}\" -Executable \"{executable}\" " +
        $"-GameDirectory \"{Path.Combine(Path.GetDirectoryName(gameExe)!, ".")}\"";
}
