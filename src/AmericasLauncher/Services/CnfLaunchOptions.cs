// SPDX-License-Identifier: GPL-2.0-only
using System.Globalization;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// Reads the options.ini a larp-based package (Larpcity, Larp-AMD, Gimzzy) keeps beside series-x.cmd: the launch options its
/// scripts read at each start. Each key has a comment in plain words that names its values ("Frames a second the game aims
/// for: 30, 40, 60." or "on or off."), but no "; Values:" line like settings.ini, so the values are taken from those words.
/// When no list of values can be read, or the comment allows a value of the user's own ("a number lower than ..."), the
/// option is shown as a field that also takes any value. Keys differ between packages and versions: every key is shown.
/// </summary>
internal static class CnfLaunchOptions
{
    internal sealed record Option(string Key, string Label, string Hint, string Value, string[] Choices, bool FreeForm);

    public static List<Option> Read(string text)
    {
        // Last assignment wins, as in the package's launch.ps1. Only top-level keys: the file has no sections.
        var options = new Dictionary<string, Option>(StringComparer.OrdinalIgnoreCase);
        var order = new List<string>();
        foreach (var row in CnfIni.Rows(text))
        {
            if (row.Section.Length > 0) continue;
            options.TryGetValue(row.Key, out var earlier);
            // A repeated key without a comment of its own keeps the earlier one's.
            var hint = row.Comment.Length == 0 && earlier != null ? earlier.Hint : row.Comment;
            var (choices, freeForm) = Values(hint);
            var all = choices.ToList();
            if (row.Value.Length > 0 && !all.Contains(row.Value, StringComparer.OrdinalIgnoreCase)) all.Add(row.Value);
            // A repeated key keeps its first spelling (and place); its last value wins.
            var key = earlier?.Key ?? row.Key;
            if (earlier == null) order.Add(row.Key);
            options[row.Key] = new Option(key, Label(key), hint, row.Value, all.ToArray(), freeForm || choices.Count == 0);
        }
        return order.Select(k => options[k]).ToList();
    }

    /// <summary>"stream_budget" -> "Stream budget"; "fsr_fg_version" -> "FSR FG version".</summary>
    public static string Label(string key)
    {
        var words = key.Split('_', StringSplitOptions.RemoveEmptyEntries).Select(w =>
            w is "fsr" or "fg" or "dlss" or "hdr" or "rt" or "vram" or "gpu" or "cpu" or "fps" ? w.ToUpperInvariant() : w).ToList();
        if (words.Count == 0) return key;
        if (words[0].Length > 0 && char.IsLower(words[0][0])) words[0] = char.ToUpperInvariant(words[0][0]) + words[0][1..];
        return string.Join(" ", words);
    }

    private static readonly Regex Parenthetical = new(@"\([^()]*\)", RegexOptions.Compiled);
    private static readonly Regex Word = new(@"^[A-Za-z0-9][A-Za-z0-9.\-]{0,15}$", RegexOptions.Compiled);
    private static readonly Regex Range = new(@"^(\d+) to (\d+)$", RegexOptions.Compiled);
    private static readonly Regex Described = new(@"^(a|an|any|one|some)\s", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    // "shader hashes separated by commas", "a number of milliseconds": the user types it.
    private static readonly Regex TypedValue = new(@"\b(hash|hashes|number|numbers|path|folder|milliseconds)\b", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    private static readonly Regex Hash = new(@"^[0-9a-f]{12,}$", RegexOptions.Compiled);

    /// <summary>The values a comment names, and whether it also allows one of the user's own. Empty when none can be read.</summary>
    public static (List<string> Choices, bool FreeForm) Values(string comment)
    {
        // Drop the explanations in brackets, then try each place a list can start: after a colon, and each sentence.
        var text = Parenthetical.Replace(Parenthetical.Replace(comment, " "), " ");
        text = Regex.Replace(text, @"\s+", " ").Trim();
        var candidates = new List<string>();
        for (var colon = text.IndexOf(": ", StringComparison.Ordinal); colon >= 0; colon = text.IndexOf(": ", colon + 2, StringComparison.Ordinal))
            candidates.Add(text[(colon + 2)..]);
        candidates.AddRange(Regex.Split(text, @"\.\s+(?=[A-Za-z])"));
        foreach (var candidate in candidates)
            if (List(FirstSentence(candidate)) is { } found) return found;
        return ([], false);
    }

    private static string FirstSentence(string text)
    {
        var end = Regex.Match(text, @"\.(\s|$)");
        return (end.Success ? text[..end.Index] : text).Trim();
    }

    // "default, or 5 to 8" / "30, 40, 60 to fix it here" / "on or off" / "default, or a number lower than ...".
    private static (List<string>, bool)? List(string sentence)
    {
        var parts = Regex.Split(sentence, @"\s*,\s*(?:or\s+)?|\s+or\s+").Select(p => p.Trim()).Where(p => p.Length > 0).ToList();
        if (parts.Count < 2) return null;
        var values = new List<string>();
        var freeForm = false;
        for (var i = 0; i < parts.Count; i++)
        {
            var part = parts[i];
            if (Range.Match(part) is { Success: true } range)
            {
                if (!int.TryParse(range.Groups[1].Value, out var first) || !int.TryParse(range.Groups[2].Value, out var last)
                    || last < first || last - first > 64) return null;
                values.AddRange(Enumerable.Range(first, last - first + 1).Select(n => n.ToString(CultureInfo.InvariantCulture)));
            }
            else if (Described.IsMatch(part) || Hash.IsMatch(part)) freeForm = true;
            else if (Word.IsMatch(part)) values.Add(part);
            else if (part.Equals("separated by commas", StringComparison.OrdinalIgnoreCase)) continue;
            else if (part.Contains(' ') && TypedValue.IsMatch(part)) freeForm = true;
            // The last value may run into the sentence: "60 to fix it here". Only a number is taken from it.
            else if (i == parts.Count - 1 && Regex.Match(part, @"^(\d+(?:\.\d+)?)\s") is { Success: true } lead) values.Add(lead.Groups[1].Value);
            else return null;
        }
        if (values.Count == 0) return null;
        return (values.Distinct(StringComparer.OrdinalIgnoreCase).ToList(), freeForm);
    }
}
