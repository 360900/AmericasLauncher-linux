// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Services;

/// <summary>Decides whether the running launcher is so far behind that the player is warned about it.</summary>
public static class LauncherAge
{
    /// <summary>
    /// True when the newest release is two or more feature releases ahead (3.0 → 3.2), or a whole major version.
    /// One release behind, or only patches behind, is normal and only shows the usual update mark.
    /// </summary>
    public static bool IsVeryOld(string? current, string? latest)
    {
        if (!TryRead(current, out var mine) || !TryRead(latest, out var newest)) return false;
        return newest.Major > mine.Major || (newest.Major == mine.Major && newest.Minor - mine.Minor >= 2);
    }

    private static bool TryRead(string? tag, out Version version) =>
        Version.TryParse(tag?.Trim().TrimStart('v', 'V'), out version!);
}
