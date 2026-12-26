// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// The lmb.toml values Americas Launcher sets: the DLC switches in [addons] (the game reads them at start, so a change
/// applies on the next start), and the game folder in [meta] (the launcher's own game_dir, which Play uses to find the game).
/// </summary>
public static class LmbToml
{
    public const string UltimateEdition = "ultimate_edition";
    public const string ViceCityPack = "vice_city_pack";
    public const string GameDir = "game_dir";

    private static string FilePath => Path.Combine(LmbService.Root, "lmb.toml");

    public static bool Read(string key)
    {
        if (!File.Exists(FilePath)) return false;
        var rx = new Regex(@"^\s*" + key + @"\s*=\s*(true|false)\b");
        foreach (var line in File.ReadAllLines(FilePath))
        {
            var m = rx.Match(line);
            if (m.Success) return m.Groups[1].Value == "true";
        }
        return false;
    }

    public static void WriteAddon(string key, bool value) => Set("addons", key, value ? "true" : "false");

    /// <summary>Sets meta.game_dir to a folder, written the way the launcher writes it (backslashes escaped).</summary>
    public static void WriteGameDir(string folder) => Set("meta", GameDir, "\"" + folder.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"");

    /// <summary>Replaces the line of one key in a section, or adds it at the end of that section (creating the section if needed).</summary>
    private static void Set(string section, string key, string valueText)
    {
        var lines = File.Exists(FilePath) ? File.ReadAllLines(FilePath).ToList() : new List<string>();
        var rx = new Regex(@"^\s*" + key + @"\s*=");
        var text = $"{key} = {valueText}";
        var header = "[" + section + "]";
        var at = lines.FindIndex(l => rx.IsMatch(l));
        if (at >= 0)
        {
            lines[at] = text;
        }
        else
        {
            var sec = lines.FindIndex(l => l.Trim() == header);
            if (sec >= 0)
            {
                var next = lines.FindIndex(sec + 1, l => l.TrimStart().StartsWith("["));
                lines.Insert(next < 0 ? lines.Count : next, text);
            }
            else
            {
                if (lines.Count > 0 && lines[^1].Trim().Length > 0) lines.Add("");
                lines.Add(header);
                lines.Add(text);
            }
        }
        File.WriteAllLines(FilePath, lines);
    }
}
