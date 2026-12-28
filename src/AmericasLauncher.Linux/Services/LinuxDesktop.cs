// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Text;

namespace AmericasLauncher.Services;

/// <summary>The launcher's place in a Linux desktop: application menu and desktop entries, and removing the launcher.</summary>
internal static class LinuxDesktop
{
    /// <summary>Marks an entry the launcher wrote, so that nothing else is ever rewritten or removed.</summary>
    private const string Mark = "X-AmericasLauncher=true";

    public static string DataHome
    {
        get
        {
            var data = Environment.GetEnvironmentVariable("XDG_DATA_HOME");
            return !string.IsNullOrEmpty(data) && Path.IsPathRooted(data) ? data
                : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".local", "share");
        }
    }

    public static string MenuFolder => Path.Combine(DataHome, "applications");

    public static string DesktopFolder =>
        Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory, Environment.SpecialFolderOption.DoNotVerify);

    public static string MenuEntry => Path.Combine(MenuFolder, "americas-launcher.desktop");

    public static string IconFile => Path.Combine(DataHome, "icons", "hicolor", "256x256", "apps", "americas-launcher.png");

    /// <summary>A value of type "string" in a desktop entry: one line, with backslashes escaped.</summary>
    private static string Value(string text) => text.Replace("\\", "\\\\").Replace("\r", " ").Replace("\n", " ");

    /// <summary>One argument of an Exec line, quoted as the Desktop Entry Specification says.</summary>
    public static string Quote(string argument)
    {
        var quoted = new StringBuilder("\"");
        foreach (var c in argument)
        {
            if (c == '\\') quoted.Append(@"\\\\");
            else if (c is '"' or '`' or '$') quoted.Append(@"\\").Append(c);
            else if (c == '%') quoted.Append("%%");
            else quoted.Append(c);
        }
        return quoted.Append('"').ToString();
    }

    /// <summary>Writes an entry that starts <paramref name="exe"/> with <paramref name="arguments"/>.</summary>
    public static void Write(string file, string name, string comment, string exe, string arguments, string icon)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllLines(file,
        [
            "[Desktop Entry]",
            "Type=Application",
            $"Name={Value(name)}",
            $"Comment={Value(comment)}",
            // A menu hides an entry whose program is gone, and the launcher knows its own entries by this line.
            $"TryExec={Value(exe)}",
            arguments.Length > 0 ? $"Exec={Quote(exe)} {arguments}" : $"Exec={Quote(exe)}",
            $"Icon={Value(icon)}",
            "Terminal=false",
            "Categories=Game;",
            Mark
        ]);
        // A desktop only starts an entry in the Desktop folder that is marked executable.
        if (!OperatingSystem.IsWindows())
            File.SetUnixFileMode(file, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute
                | UnixFileMode.GroupRead | UnixFileMode.GroupExecute | UnixFileMode.OtherRead | UnixFileMode.OtherExecute);
    }

    private static string[] Lines(string file)
    {
        try { return File.Exists(file) ? File.ReadAllLines(file) : []; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return []; }
    }

    private static bool StartsThis(string file, string exe)
    {
        var lines = Lines(file);
        return lines.Contains(Mark) && lines.Contains($"TryExec={Value(exe)}");
    }

    public static bool InMenu(string exe) => StartsThis(MenuEntry, exe);

    public static void AddToMenu(string exe) =>
        Write(MenuEntry, "Americas Launcher", "Install, build and launch the community runners", exe, "", IconFile);

    public static void RemoveFromMenu()
    {
        if (Lines(MenuEntry).Contains(Mark)) File.Delete(MenuEntry);
    }

    /// <summary>A moved or renamed launcher leaves a dead menu entry behind: point it at this one.</summary>
    public static void RepairMenuEntry(string exe)
    {
        var lines = Lines(MenuEntry);
        if (!lines.Contains(Mark)) return;
        var target = lines.FirstOrDefault(l => l.StartsWith("TryExec=", StringComparison.Ordinal))?[8..].Replace("\\\\", "\\");
        if (target != null && target != exe && !File.Exists(target)) AddToMenu(exe);
    }

    /// <summary>The menu entry and shortcuts that start this launcher. Another copy's entries are not listed.</summary>
    public static List<string> EntriesFor(string exe) =>
        new[] { MenuFolder, DesktopFolder }
            .Where(folder => folder.Length > 0 && Directory.Exists(folder))
            .SelectMany(folder => Directory.EnumerateFiles(folder, "*.desktop"))
            .Where(file => StartsThis(file, exe))
            .ToList();

    /// <summary>Why the launcher's data folder must not be deleted, or null when it may.</summary>
    /// <param name="keep">Files and folders of the player's that must survive: the game, above all.</param>
    public static string? DataProblem(string root, params string?[] keep)
    {
        var folder = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root));
        if (folder == "/" || !File.Exists(Path.Combine(folder, "config.json")))
            return $"{folder} does not look like the launcher's data folder.";
        bool Holds(string path) => (Path.TrimEndingDirectorySeparator(Path.GetFullPath(path)) + "/")
            .StartsWith(folder + "/", StringComparison.Ordinal);
        if (Holds(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)))
            return $"{folder} holds your home folder.";
        var held = keep.FirstOrDefault(path => !string.IsNullOrWhiteSpace(path) && Holds(path));
        return held == null ? null : $"{folder} holds {held}.";
    }

    /// <summary>
    /// What the .tar.gz unpacks beside the program, and what the launcher writes there from it. Only these names are
    /// removed: the program may have been moved into a folder of the player's own.
    /// </summary>
    private static readonly string[] Shipped =
        ["Data/runners.json", "Data/runners.json.shipped", "assets/lmb/get-runtimes.ps1"];

    /// <summary>
    /// Removes the menu entry and shortcuts, then <paramref name="data"/>, then <paramref name="program"/>. Both may be
    /// null to keep them. Links inside the data folder (a Proton prefix links the whole disk) are removed, not followed.
    /// </summary>
    /// <param name="unpacked">The program came from the .tar.gz, so the files that shipped beside it go too.</param>
    public static void Uninstall(string exe, string? program, string? data, bool unpacked)
    {
        foreach (var entry in EntriesFor(exe)) File.Delete(entry);
        if (!File.Exists(MenuEntry) && File.Exists(IconFile)) File.Delete(IconFile);   // another copy's entry uses it
        if (data != null) Directory.Delete(data, recursive: true);
        if (program == null) return;
        File.Delete(program);
        if (!unpacked) return;
        var folder = Path.GetDirectoryName(program)!;
        foreach (var name in Shipped)
        {
            var file = Path.Combine(folder, name);
            if (File.Exists(file)) File.Delete(file);
        }
        foreach (var name in new[] { "assets/lmb", "assets", "Data" }) DeleteIfEmpty(Path.Combine(folder, name));
        // The .tar.gz unpacks into a folder of its own; take it too once nothing else is in it.
        if (Path.GetFileName(folder).StartsWith("AmericasLauncher-", StringComparison.Ordinal)) DeleteIfEmpty(folder);
    }

    private static void DeleteIfEmpty(string folder)
    {
        if (Directory.Exists(folder) && !Directory.EnumerateFileSystemEntries(folder).Any()) Directory.Delete(folder);
    }
}
