// SPDX-License-Identifier: GPL-2.0-only
using System.Collections.Concurrent;
using System.Text;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// Launcher language. The interface text is written in English in XAML and in code; this class
/// swaps it for the translation on screen: <see cref="T"/> translates one string, and <see cref="ApplyAll"/> walks every open
/// window and translates the text it finds (it keeps the English original, so switching back restores it). While a translation is
/// on, a timer repeats the walk so text that code sets later is translated too. Logs and release notes stay in English.
/// </summary>
public static partial class Localizer
{
    public const string English = "en";
    public const string Thai = "th";
    public const string Russian = "ru";
    public const string Ukrainian = "uk";
    public const string Romanian = "ro";
    public const string Spanish = "es";
    public const string Italian = "it";
    public const string French = "fr";
    public const string Turkish = "tr";
    public const string Polish = "pl";
    public const string Portuguese = "pt";
    public const string Persian = "fa";
    public const string Arabic = "ar";
    public const string SimplifiedChinese = "zh-Hans";
    public const string TraditionalChinese = "zh-Hant";
    public const string Catalan = "ca";
    public const string Galician = "gl";
    public const string German = "de";
    public const string Dutch = "nl";
    public const string SimplifiedChineseRegion = "zh-CN";

    /// <summary>True while a language other than English is on.</summary>
    public static bool Translating => Language != English;

    public static bool RightToLeft => Language is Persian or Arabic;

    /// <summary>The language tag of the window while a right-to-left language is on (shaping, line breaking and fonts).</summary>
    private static string RightToLeftTag => Language == Arabic ? "ar" : "fa-IR";

    public static string Language { get; private set; } = English;

    // ---------------------------------------------------------------- translation

    private static readonly Dictionary<string, string> Exact = new(StringComparer.OrdinalIgnoreCase);
    private static readonly List<(Regex Pattern, string Target, int Specificity)> Patterns = new();
    private static readonly ConcurrentDictionary<string, string> Cache = new();
    private static readonly Regex Placeholder = new(@"\{(n?)(\d)\}", RegexOptions.CultureInvariant);
    private static string _loadedFor = "";

    // The translation table of the selected language, read again when the language changes.
    private static void Load()
    {
        if (_loadedFor == Language) return;
        _loadedFor = Language;
        Exact.Clear();
        Patterns.Clear();
        Cache.Clear();
        var data = Language switch
        {
            Spanish => EsData,
            Thai => ThData,
            Ukrainian => UkData,
            Romanian => RoData,
            Italian => ItData,
            French => FrData,
            Turkish => TrData,
            Polish => PlData,
            Portuguese => PtData,
            Persian => FaData,
            Arabic => ArData,
            SimplifiedChinese => ZhData,
            TraditionalChinese => ZhHantData,
            Catalan => CaData,
            Galician => GlData,
            German => DeData,
            Dutch => NlData,
            _ => RuData
        };
        foreach (var raw in data.Split('\n'))
        {
            var line = raw.TrimEnd('\r');
            if (line.Length == 0 || line[0] == '#') continue;
            var at = line.IndexOf(" ||| ", StringComparison.Ordinal);
            if (at < 0) continue;
            Add(line[..at], line[(at + 5)..]);
        }
        // A shorter pattern such as "Installed: {0}" must not swallow a longer
        // message that also includes an update, a version, or a warning.
        if (Language is Persian or Arabic or Thai or Ukrainian or Romanian or TraditionalChinese or Catalan or Galician)
            Patterns.Sort((left, right) => right.Specificity.CompareTo(left.Specificity));
#if AVALONIA
        // The Linux pages name fewer runners in their "Works with" lines.
        foreach (var (key, value) in Exact.Where(e => e.Key.Contains("Works with:")).ToList())
            Exact.TryAdd(Models.RunnerRegistry.WithoutUnoffered(key), Models.RunnerRegistry.WithoutUnoffered(value));
#endif
    }

    private static void Add(string english, string translation)
    {
        if (!Placeholder.IsMatch(english))
        {
            Exact[english] = translation;
            return;
        }
        var sb = new StringBuilder("^");
        var pos = 0;
        foreach (Match m in Placeholder.Matches(english))
        {
            sb.Append(Regex.Escape(english[pos..m.Index]));
            sb.Append(m.Groups[1].Length > 0 ? $"(?<g{m.Groups[2].Value}>\\d+)" : $"(?<g{m.Groups[2].Value}>.+?)");
            pos = m.Index + m.Length;
        }
        sb.Append(Regex.Escape(english[pos..])).Append('$');
        Patterns.Add((new Regex(sb.ToString(), RegexOptions.Singleline | RegexOptions.CultureInvariant), translation,
            Placeholder.Replace(english, "").Length));
    }

    /// <summary>The text in the current language (the text itself when it has no translation or the language is English).</summary>
    public static string T(string text)
    {
        if (!Translating || string.IsNullOrEmpty(text)) return text;
        Load();
        if (Cache.Count > 4000) Cache.Clear();
        return Cache.GetOrAdd(text, Translate);
    }

    private static string Translate(string s)
    {
        if (Exact.TryGetValue(s, out var exact)) return MatchCase(s, exact);

        // The same text with spaces around it.
        var trimmed = s.Trim();
        if (trimmed.Length > 0 && trimmed.Length != s.Length)
        {
            var inner = Translate(trimmed);
            if (inner != trimmed)
            {
                var start = s.Length - s.TrimStart().Length;
                return s[..start] + inner + s[(start + trimmed.Length)..];
            }
        }

        foreach (var (pattern, target, _) in Patterns)
        {
            var m = pattern.Match(s);
            if (!m.Success) continue;
            return Placeholder.Replace(target, p =>
            {
                var g = m.Groups["g" + p.Groups[2].Value];
                if (!g.Success) return p.Value;
                var value = Translate(g.Value);
                // Keep paths, version numbers and other inserted values in their own
                // bidirectional context when they appear in right-to-left sentences.
                return RightToLeft ? "\u2068" + value + "\u2069" : value;
            });
        }

        // A text of several lines: each line on its own.
        if (s.Contains('\n'))
        {
            var lines = s.Split('\n');
            var changed = false;
            for (var i = 0; i < lines.Length; i++)
            {
                var line = lines[i];
                var cr = line.EndsWith('\r');
                var core = cr ? line[..^1] : line;
                if (core.Length == 0) continue;
                var t = Translate(core);
                if (t == core) continue;
                lines[i] = cr ? t + "\r" : t;
                changed = true;
            }
            if (changed) return string.Join("\n", lines);
        }
        return s;
    }

    // Text that was all capitals in English (a label shown in capitals) stays in capitals.
    private static string MatchCase(string source, string translation)
    {
        var hasLetter = false;
        foreach (var c in source)
        {
            if (char.IsLower(c)) return translation;
            if (char.IsUpper(c)) hasLetter = true;
        }
        return hasLetter ? translation.ToUpperInvariant() : translation;
    }

    private static Dictionary<string, string>? _toEnglish;

    // Every translated text of the translation tables, mapped to its English original (exact entries only).
    private static string ToEnglish(string text)
    {
        if (_toEnglish == null)
        {
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var data in new[] { RuData, UkData, RoData, EsData, FrData, TrData, PlData, PtData, ZhData, ItData, FaData, ArData, ThData, ZhHantData, CaData, GlData, DeData, NlData })
                foreach (var raw in data.Split('\n'))
                {
                    var line = raw.TrimEnd('\r');
                    if (line.Length == 0 || line[0] == '#') continue;
                    var at = line.IndexOf(" ||| ", StringComparison.Ordinal);
                    if (at < 0) continue;
                    var english = line[..at].Trim();
                    var translated = line[(at + 5)..].Trim();
                    if (english.Length == 0 || translated.Length == 0 || Placeholder.IsMatch(english)) continue;
                    map.TryAdd(translated, english);
                }
            _toEnglish = map;
        }
        var core = text.Trim();
        if (core.Length == 0 || !_toEnglish.TryGetValue(core, out var original)) return text;
        var lead = text.Length - text.TrimStart().Length;
        var trail = text.Length - text.TrimEnd().Length;
        return text[..lead] + original + text[(text.Length - trail)..];
    }
}
