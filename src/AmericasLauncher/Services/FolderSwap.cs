// SPDX-License-Identifier: GPL-2.0-only
using System.IO;

namespace AmericasLauncher.Services;

/// <summary>Puts a finished folder in place of another one, so that a failure never leaves neither of the two.</summary>
public static class FolderSwap
{
    /// <summary>
    /// Moves <paramref name="ready"/> to <paramref name="target"/>. The folder that is at the target is moved aside first
    /// (to the target's name plus <paramref name="asideSuffix"/>) and moved back when the new one cannot be put there.
    /// With <paramref name="keepAside"/> the old folder stays under that name; otherwise it is deleted at the end.
    /// Both folders must be on the same drive.
    /// </summary>
    public static void Replace(string ready, string target, string asideSuffix, bool keepAside)
    {
        if (!Directory.Exists(ready)) throw new DirectoryNotFoundException("Missing replacement folder: " + ready);
        if (!Directory.Exists(target))
        {
            Directory.Move(ready, target);
            return;
        }
        // Don't discard the previous backup until both renames succeed. A locked file
        // anywhere in the incoming tree can still make the second rename fail.
        var temporary = target + asideSuffix + "." + Guid.NewGuid().ToString("N");
        var aside = keepAside ? target + asideSuffix : temporary;
        var hadBackup = keepAside && Directory.Exists(aside);
        if (hadBackup)
        {
            if ((File.GetAttributes(aside) & FileAttributes.ReparsePoint) != 0)
                throw new IOException("Cannot replace a linked backup folder: " + aside);
            Directory.Move(aside, temporary);
        }
        var moved = false;
        try
        {
            Directory.Move(target, aside);
            moved = true;
            Directory.Move(ready, target);
        }
        catch (Exception error)
        {
            try
            {
                if (moved) Directory.Move(aside, target);
                if (hadBackup) Directory.Move(temporary, aside);
            }
            catch (Exception restore) when (restore is IOException or UnauthorizedAccessException)
            {
                throw new IOException("Could not restore all folders. Keep the recovery files at " + aside +
                    (hadBackup ? " and " + temporary : ""), new AggregateException(error, restore));
            }
            throw;
        }
        if (keepAside && !hadBackup) return;
        try { RunnerService.DeleteDirectorySafe(temporary); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* the new folder is in place; the old copy stays */ }
    }
}
