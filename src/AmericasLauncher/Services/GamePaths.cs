// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Reflection.PortableExecutable;

namespace AmericasLauncher.Services;

internal static class GamePaths
{
    internal const string ChooseGameExe = "In Settings, select the game's .exe file inside the Game Folder.";
    internal const string NotThe64BitGame = "That .exe is a 32-bit program, not the game. In Settings, select game_scarlett_master.exe inside the Game Folder.";

    internal static bool GameExeExists(string? exe) =>
        !string.IsNullOrWhiteSpace(exe) && Path.IsPathFullyQualified(exe)
        && Path.GetExtension(exe).Equals(".exe", StringComparison.OrdinalIgnoreCase) && File.Exists(exe);

    // Compare the validated configuration snapshot with the current setting after launch preparation.
    internal static bool SameExecutableSelection(string configuredExe, string? currentExe) =>
        string.Equals(configuredExe, currentExe, StringComparison.OrdinalIgnoreCase);

    // Players have picked the launcher or a runner as the game; the runner then only says it has no function table.
    private static readonly string[] NotTheGame =
        { "AmericasLauncher.exe", "vodka.exe", "vodka-launcher.exe", "darner.exe", "victory.exe", "larp.exe", "MiniXS.exe", "foxhound.exe" };

    internal const string RunnerAsGame =
        "Game Exe is the launcher or a runner, not the game. In Settings, select the game's own .exe (usually game_scarlett_master.exe).";

    // The game is a 64-bit image and the runners load nothing else (Vodka: "expected PE32+, found Pe32"), so a
    // 32-bit installer or tool is the wrong file. Only a header that clearly says so is refused.
    internal static bool Is32BitProgram(string exe)
    {
        try
        {
            using var file = new FileStream(exe, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var pe = new PEReader(file);   // reads the headers only, however large the game is
            return pe.PEHeaders.PEHeader is { Magic: PEMagic.PE32 };
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or BadImageFormatException)
        {
            return false;
        }
    }

    // Compare complete path segments. A sibling such as "Game backup" is not inside "Game".
    internal static bool InsideGameFolder(string folder, string exe)
    {
        if (string.IsNullOrWhiteSpace(folder) || !Path.IsPathFullyQualified(folder)) return false;
        var relative = Path.GetRelativePath(folder, exe);
        return !Path.IsPathRooted(relative) && relative != ".." && !relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal);
    }

    internal static string? Problem(string folder, string exe)
    {
        if (string.IsNullOrWhiteSpace(folder) && string.IsNullOrWhiteSpace(exe))
            return "Game Folder and Game Exe are not selected. Please select them in Settings.";
        if (string.IsNullOrWhiteSpace(folder) || !Path.IsPathFullyQualified(folder) || !Directory.Exists(folder))
            return "In Settings, select the folder containing your game files.";
        if (!GameExeExists(exe) || !InsideGameFolder(folder, exe)) return ChooseGameExe;
        if (NotTheGame.Contains(Path.GetFileName(exe), StringComparer.OrdinalIgnoreCase)) return RunnerAsGame;
        return Is32BitProgram(exe) ? NotThe64BitGame : null;
    }
}
