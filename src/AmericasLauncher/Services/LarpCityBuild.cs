// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

internal static class LarpCityBuild
{
    // The same release tag is used for all platforms. Read the installed build,
    // never the selected download or a GPU detected on a multi-adapter system.
    internal static string? InstalledPlatform(string folder)
    {
        try
        {
            var file = new FileInfo(Path.Combine(folder, "BUILD.txt"));
            if (!file.Exists || file.Length > 64 * 1024 || (file.Attributes & FileAttributes.ReparsePoint) != 0) return null;
            var first = File.ReadLines(file.FullName).FirstOrDefault() ?? "";
            bool Has(string token) => Regex.IsMatch(first, @"\b" + token + @"\b",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            if (Has("Linux")) return Has("Windows") ? null : "Linux";
            return (Has("NVIDIA"), Has("AMD"), Has("Arc")) switch
            {
                (true, false, false) => "Windows-Nvidia",
                (false, true, false) => "Windows-AMD",
                (false, false, true) => "Windows-Arc",
                _ => null
            };
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return null; }
    }

    internal static bool CanUpdate(string folder, string platform)
    {
        var installed = InstalledPlatform(folder);
        if (installed == null || !installed.Equals(platform, StringComparison.OrdinalIgnoreCase)) return false;
        if (installed == "Linux") return true;
        var bin = Path.Combine(folder, "bin");
        if (!File.Exists(Path.Combine(bin, "larp.exe"))) return false;
        if (installed != "Windows-Nvidia") return true;
        try
        {
            foreach (var name in new[] { "dlss", "fsr", "D3D12" })
            {
                var dir = Path.Combine(bin, name);
                if (!Directory.Exists(dir) || !Directory.EnumerateFiles(dir, "*.dll").Any()) return false;
            }
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return false; }
    }
}
