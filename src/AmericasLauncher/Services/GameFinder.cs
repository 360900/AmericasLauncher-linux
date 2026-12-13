// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Reflection.PortableExecutable;

namespace AmericasLauncher.Services;

/// <summary>Finds the game on the PC by its exe. It only reads file names and that exe's header.</summary>
internal static class GameFinder
{
    internal const string ExeName = "game_scarlett_master.exe";

    /// <summary>The game's exe in <paramref name="folder"/> or its game subfolder, or null.</summary>
    internal static string? ExeIn(string folder) =>
        new[] { Named(folder), Named(Path.Combine(folder, "game")) }.FirstOrDefault(IsGame);

    // Dumps name the file in either case, which only matters on Linux.
    private static string Named(string folder)
    {
        var exe = Path.Combine(folder, ExeName);
        if (OperatingSystem.IsWindows() || File.Exists(exe)) return exe;
        try
        {
            return Directory.EnumerateFiles(folder)
                .FirstOrDefault(f => Path.GetFileName(f).Equals(ExeName, StringComparison.OrdinalIgnoreCase)) ?? exe;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return exe; }
    }

    /// <summary>A 64-bit program of that name: a placeholder or a cut-off copy is not offered.</summary>
    private static bool IsGame(string exe)
    {
        try
        {
            if (!File.Exists(exe)) return false;
            using var file = new FileStream(exe, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var pe = new PEReader(file);   // headers only, however large the game is
            return pe.PEHeaders is { PEHeader.Magic: PEMagic.PE32Plus, CoffHeader.Machine: Machine.Amd64 };
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or BadImageFormatException)
        {
            return false;
        }
    }

    /// <summary>Every copy of the game under <paramref name="roots"/>, the ones nearest the top first.</summary>
    internal static IReadOnlyList<string> Search(IEnumerable<string> roots, CancellationToken ct)
    {
        var found = new List<string>();
        // One level deeper than the runner search: game folders are often nested under a publisher or library folder.
        InstallFinder.Walk(roots, dir =>
        {
            var exe = Named(dir);
            if (!IsGame(exe)) return false;
            found.Add(exe);
            return true;
        }, null, ct, maxDepth: 6);
        return found;
    }
}
