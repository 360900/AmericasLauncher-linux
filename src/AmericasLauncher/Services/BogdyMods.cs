// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;

namespace AmericasLauncher.Services;

/// <summary>
/// Mods for VIctory - Bogdy, placed by how each one works:
/// - a zip keeps its own layout: a mods\ folder inside the zip goes to %LOCALAPPDATA%\VIctoryBogdy\mods, anything else
///   goes beside victory-amd.exe (plugins). The data folder is never written by a mod.
/// - a loose .asi is a plugin and goes beside victory-amd.exe; a loose .dll is a mod and goes into mods\.
/// Existing files of the same name are replaced (an update); nothing else is deleted.
/// </summary>
internal static class BogdyMods
{
    private const string ModsFolder = "mods";
    private const string DataFolder = "data";

    public static IReadOnlyList<string> Install(string file)
    {
        var root = Path.GetFullPath(BogdyPackage.Root);
        if (!File.Exists(BogdyPackage.ExePath)) throw new IOException("Install VIctory - Bogdy first.");
        var ext = Path.GetExtension(file).ToLowerInvariant();
        return ext switch
        {
            ".zip" => InstallZip(file, root),
            ".asi" => [CopyLoose(file, root, "")],
            ".dll" => [CopyLoose(file, root, ModsFolder)],
            _ => throw new IOException("Choose a .zip, .dll or .asi file."),
        };
    }

    private static List<string> InstallZip(string file, string root)
    {
        var written = new List<string>();
        using var zip = ZipFile.OpenRead(file);
        foreach (var entry in zip.Entries)
        {
            if (entry.FullName.EndsWith('/') || entry.FullName.EndsWith('\\')) continue;
            var rel = SafeRelative(entry.FullName);
            if (rel.Split('/')[0].Equals(DataFolder, StringComparison.OrdinalIgnoreCase)) continue;   // the player's saves and settings
            var target = Resolve(root, rel);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            entry.ExtractToFile(target, overwrite: true);
            written.Add(rel);
        }
        if (written.Count == 0) throw new IOException("The zip has no files for VIctory - Bogdy.");
        return written;
    }

    private static string CopyLoose(string file, string root, string subFolder)
    {
        var name = Path.GetFileName(file);
        var rel = subFolder.Length == 0 ? name : subFolder + "/" + name;
        var target = Resolve(root, rel);
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        File.Copy(file, target, overwrite: true);
        return rel;
    }

    /// <summary>A relative path of the zip entry, refused when it leaves the game folder.</summary>
    private static string SafeRelative(string entryName)
    {
        var rel = entryName.Replace('\\', '/').TrimStart('/');
        if (rel.Length == 0 || Path.IsPathRooted(rel) || rel.Split('/').Any(part => part is ".." or "."))
            throw new IOException("The zip has a path outside the game folder: " + entryName);
        return rel;
    }

    private static string Resolve(string root, string rel)
    {
        var target = Path.GetFullPath(Path.Combine(root, rel.Replace('/', Path.DirectorySeparatorChar)));
        if (!target.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            throw new IOException("Refused a path outside the game folder: " + rel);
        for (var part = new FileInfo(target).Directory; part != null && part.FullName.Length >= root.Length; part = part.Parent)
            if (part.Exists && (part.Attributes & FileAttributes.ReparsePoint) != 0)
                throw new IOException("Cannot install through a linked folder: " + part.FullName);
        return target;
    }
}
