// SPDX-License-Identifier: GPL-2.0-only
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

/// <summary>Reads the English "; Values: ..." annotations emitted by LarpCity's settings/file.rs.</summary>
internal static class CnfIni
{
    /// <param name="Comment">The comment lines just above the key, joined with spaces.</param>
    internal sealed record Row(string Section, string Key, string Value, CnfSetting? Setting, string Comment = "");

    private static bool Entry(string line, out string key, out string value)
    {
        var content = line.Split(';', '#')[0];
        var eq = content.IndexOf('=');
        key = eq < 0 ? "" : content[..eq].Trim();
        value = eq < 0 ? "" : content[(eq + 1)..].Trim();
        return key.Length > 0;
    }

    public static IEnumerable<Row> Rows(string text)
    {
        string section = "";
        var comments = new List<string>();
        using var reader = new StringReader(text);
        while (reader.ReadLine() is { } line)
        {
            var t = line.Trim();
            if (t.StartsWith(';') || t.StartsWith('#'))
            {
                comments.Add(t[1..].Trim());
                continue;
            }
            if (t.StartsWith('[') && t.EndsWith(']')) section = t[1..^1].Trim();
            else if (Entry(t, out var key, out var value))
                yield return new Row(section, key, value, Definition(key, comments), string.Join(" ", comments));
            comments.Clear();
        }
    }

    private static CnfSetting? Definition(string key, List<string> comments)
    {
        const string marker = "Values: ";
        var annotation = comments.FindLast(c => c.StartsWith(marker, StringComparison.Ordinal));
        if (annotation == null) return null;
        var choices = annotation[marker.Length..].Split(". ", 2)[0].TrimEnd('.').Split(", ", StringSplitOptions.TrimEntries);
        if (choices.Length == 0 || !choices[0].StartsWith("default", StringComparison.Ordinal)) return null;
        var values = new List<(string Value, string Text)> { ("default", choices[0]) };
        var freeForm = false;
        foreach (var choice in choices.Skip(1))
        {
            // A described value ("a folder's path", "any number") is not a token to write: the user types it.
            if (Regex.IsMatch(choice, @"^(a|an|any) [a-z]", RegexOptions.IgnoreCase))
            {
                freeForm = true;
                continue;
            }
            var range = Regex.Match(choice, @"^(-?\d+) to (-?\d+)$");
            if (range.Success)
            {
                if (!int.TryParse(range.Groups[1].Value, out var first) || !int.TryParse(range.Groups[2].Value, out var last)
                    || last < first || (long)last - first > 512) return null;
                foreach (var n in Enumerable.Range(first, last - first + 1))
                {
                    var number = n.ToString(CultureInfo.InvariantCulture);
                    values.Add((number, number));
                }
            }
            else if (choice.Length > 0) values.Add((choice, choice));
        }
        var label = comments[0].Split(". ", 2)[0].TrimEnd('.');
        return new CnfSetting(key, label, string.Join(" ", comments), values.ToArray(), freeForm);
    }

    // Re-read before editing. Keep comments, other sections, BOM, newlines, and the runner's last-key-wins rule.
    public static void Save(string file, string section, string key, string value, string? expected, StringComparison keyComparison = StringComparison.Ordinal,
        Action? beforeReplace = null) => Update(file, text => SetValue(text, section, key, value, expected, keyComparison), beforeReplace);

    public static void Update(string file, Func<string, string> transform, Action? beforeReplace = null)
    {
        // Serialize edits from launcher windows. The runner itself writes by rename.
        using var mutex = new Mutex(false, @"Local\AmericasLauncher.CnfSettings");
        try { if (!mutex.WaitOne(TimeSpan.FromSeconds(1))) throw new IOException("Settings are being saved by another window."); }
        catch (AbandonedMutexException) { }
        try
        {
            Encoding encoding = new UTF8Encoding(false, throwOnInvalidBytes: true);
            var text = "";
            try
            {
                using var reader = new StreamReader(file, encoding, detectEncodingFromByteOrderMarks: true);
                text = reader.ReadToEnd();
                encoding = reader.CurrentEncoding;
            }
            catch (FileNotFoundException) { }
            var updated = transform(text);
            if (updated == text) return;
            var temp = file + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                File.WriteAllText(temp, updated, encoding);
                beforeReplace?.Invoke();
                File.Move(temp, file, overwrite: true);
            }
            finally { File.Delete(temp); }
        }
        finally { mutex.ReleaseMutex(); }
    }

    internal static string ReplaceFlatValues(string text, Dictionary<string, string?> changes)
    {
        var newline = text.Contains("\r\n") ? "\r\n" : "\n";
        var lines = new List<string>();
        var written = new HashSet<string>(changes.Comparer);
        foreach (var line in text.Replace("\r\n", "\n").Split('\n'))
        {
            var comment = line.IndexOfAny([';', '#']);
            var code = comment < 0 ? line : line[..comment];
            var eq = code.IndexOf('=');
            var key = eq < 0 ? "" : code[..eq].Trim();
            if (!changes.TryGetValue(key, out var replacement)) { lines.Add(line); continue; }
            if (replacement != null && written.Add(key))
                lines.Add(code[..(eq + 1)] + " " + replacement + (comment < 0 ? "" : " " + line[comment..]));
            else if (comment >= 0) lines.Add(line[comment..]);
        }
        var insert = lines.Count;
        while (insert > 0 && string.IsNullOrWhiteSpace(lines[insert - 1])) insert--;
        lines.InsertRange(insert, changes.Where(p => p.Value != null && !written.Contains(p.Key)).Select(p => p.Key + " = " + p.Value));
        return string.Join(newline, lines);
    }

    private static string SetValue(string text, string section, string key, string value, string? expected, StringComparison keyComparison)
    {
        if (value.IndexOfAny(['\r', '\n', ';', '#']) >= 0) throw new ArgumentException("The value contains an INI delimiter.");
        var stored = Rows(text).LastOrDefault(r => r.Section == section && r.Key.Equals(key, keyComparison))?.Value;
        if (stored != expected) throw new IOException("The setting changed on disk. Reopen the settings and try again.");
        var newline = text.Contains("\r\n") ? "\r\n" : "\n";
        var lines = text.Replace("\r\n", "\n").Split('\n').ToList();
        string current = "";
        int match = -1, insert = section.Length == 0 ? 0 : -1;
        for (var i = 0; i < lines.Count; i++)
        {
            var t = lines[i].Trim();
            if (t.StartsWith('[') && t.EndsWith(']')) current = t[1..^1].Trim();
            if (current != section || t.Length == 0) continue;
            insert = i + 1;
            if (Entry(t, out var k, out _) && k.Equals(key, keyComparison)) match = i;
        }
        if (match >= 0)
        {
            var line = lines[match];
            var start = line.IndexOf('=') + 1;
            var end = line.IndexOfAny([';', '#'], start);
            if (end < 0) end = line.Length;
            while (start < end && char.IsWhiteSpace(line[start])) start++;
            while (end > start && char.IsWhiteSpace(line[end - 1])) end--;
            lines[match] = line[..start] + value + line[end..];
        }
        else
        {
            if (insert < 0)
            {
                insert = lines.Count;
                lines.Insert(insert++, "[" + section + "]");
            }
            lines.Insert(insert, key + " = " + value);
        }
        return string.Join(newline, lines);
    }
}
