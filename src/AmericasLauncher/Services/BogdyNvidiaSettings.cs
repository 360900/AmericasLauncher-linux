// SPDX-License-Identifier: GPL-2.0-only
using System.Text.Json;

namespace AmericasLauncher.Services;

/// <summary>
/// The Nvidia engine describes its own settings: "bogdy-cli settings --scope all --json" prints one "setting" line per
/// setting, and "settings get" ends with a "settings" object holding the current values.
/// </summary>
internal static class BogdyNvidiaSettings
{
    public const string ConsoleKey = "console_request";

    public sealed record Setting(string Key, string Label, IReadOnlyList<string> Choices, IReadOnlyList<string> Names);

    public static IReadOnlyList<Setting> Catalogue(IEnumerable<string> lines)
    {
        var list = new List<Setting>();
        foreach (var root in Objects(lines))
        {
            if (Text(root, "event") != "setting") continue;
            var item = root.TryGetProperty("setting", out var inner) && inner.ValueKind == JsonValueKind.Object ? inner : root;
            var key = Text(item, "key");
            if (key.Length == 0) continue;
            var label = Text(item, "label");
            list.Add(new Setting(key, label.Length == 0 ? key : label, Array(item, "choices"), Array(item, "names")));
        }
        return list;
    }

    public static IReadOnlyDictionary<string, string> Values(IEnumerable<string> lines)
    {
        var values = new Dictionary<string, string>();
        foreach (var root in Objects(lines))
            if (root.TryGetProperty("settings", out var settings) && settings.ValueKind == JsonValueKind.Object)
                foreach (var value in settings.EnumerateObject())
                    values[value.Name] = Scalar(value.Value);
        return values;
    }

    /// <summary>The console_request choice that means Series S or Series X, or null when the engine offers neither.</summary>
    public static string? ConsoleChoice(Setting setting, bool seriesX)
    {
        var letter = seriesX ? "x" : "s";
        bool Means(string text)
        {
            var plain = new string(text.ToLowerInvariant().Where(char.IsLetterOrDigit).ToArray());
            return plain == letter || plain.EndsWith("series" + letter, StringComparison.Ordinal);
        }
        for (var i = 0; i < setting.Choices.Count; i++)
            if (Means(setting.Choices[i]) || (i < setting.Names.Count && Means(setting.Names[i])))
                return setting.Choices[i];
        return null;
    }

    private static IEnumerable<JsonElement> Objects(IEnumerable<string> lines)
    {
        foreach (var line in lines)
        {
            if (!line.StartsWith('{')) continue;
            JsonElement root;
            try
            {
                using var doc = JsonDocument.Parse(line);
                root = doc.RootElement.Clone();
            }
            catch (JsonException) { continue; }
            yield return root;
        }
    }

    private static string Scalar(JsonElement value) =>
        value.ValueKind == JsonValueKind.String ? value.GetString() ?? "" : value.GetRawText();

    private static string Text(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";

    private static IReadOnlyList<string> Array(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Array
            ? v.EnumerateArray().Select(Scalar).ToList() : [];
}
