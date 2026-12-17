// SPDX-License-Identifier: GPL-2.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>One key of the game's settings.ini, with the comment above it as its description and its "Values:" list.</summary>
public sealed record LmbSetting(string Section, string Key, string Description, string[] Values, string Value, int Line);

/// <summary>
/// Reads and writes the LMB game's data\7952987A\settings.ini. The file's own comments describe each key and list its
/// values, so the dialog can offer exactly those values. Writing changes only the value text of the keys that changed.
/// </summary>
public static class LmbSettingsFile
{
    private static readonly Regex Assignment = new(@"^\s*([A-Za-z_][A-Za-z0-9_]*)\s*=\s*(.*?)\s*$", RegexOptions.CultureInvariant);
    private static readonly Regex ValuesList = new(@"Values:\s*(.+?)\.(?:\s|$)", RegexOptions.CultureInvariant);
    private static readonly Regex SectionHeader = new(@"^\s*\[([^\]]+)\]\s*$", RegexOptions.CultureInvariant);

    public static string Path => System.IO.Path.Combine(LmbService.Root, "data", "7952987A", "settings.ini");

    public static List<LmbSetting> Read(string path)
    {
        var lines = File.ReadAllLines(path, Encoding.UTF8);
        var result = new List<LmbSetting>();
        var comment = new StringBuilder();
        var section = "";
        for (var i = 0; i < lines.Length; i++)
        {
            var line = lines[i];
            var trimmed = line.Trim();
            if (trimmed.StartsWith(';'))
            {
                comment.Append(trimmed.TrimStart(';').Trim()).Append(' ');
                continue;
            }
            var header = SectionHeader.Match(line);
            if (header.Success)
            {
                section = header.Groups[1].Value;
                comment.Clear();
                continue;
            }
            var assign = Assignment.Match(line);
            if (assign.Success)
            {
                var text = comment.ToString().Trim();
                var values = ValuesList.Match(text) is { Success: true } v
                    ? v.Groups[1].Value.Split(',').Select(x => x.Trim()).Where(x => x.Length > 0).ToArray()
                    : Array.Empty<string>();
                var description = ValuesList.IsMatch(text) ? ValuesList.Replace(text, "").Trim() : text;
                result.Add(new LmbSetting(section, assign.Groups[1].Value, description, values, assign.Groups[2].Value, i));
            }
            comment.Clear();
        }
        return result;
    }

    /// <summary>Writes the new values of the given keys. Everything else in the file is kept as it is.</summary>
    public static void Write(string path, IEnumerable<(LmbSetting Setting, string Value)> changes)
    {
        var lines = File.ReadAllLines(path, Encoding.UTF8);
        foreach (var (setting, value) in changes)
        {
            if (setting.Line < 0 || setting.Line >= lines.Length) continue;
            var match = Assignment.Match(lines[setting.Line]);
            if (!match.Success || match.Groups[1].Value != setting.Key) continue;
            lines[setting.Line] = $"{setting.Key} = {value}";
        }
        File.WriteAllLines(path, lines, new UTF8Encoding(false));
    }
}
