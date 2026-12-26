// SPDX-License-Identifier: GPL-2.0-only
using System.Text.Json;
using AmericasLauncher.Models;
using static AmericasLauncher.Models.RunnerIds;

namespace AmericasLauncher.Services;

// Translate old IDs at the point where files and command lines enter the launcher.
// A legacy shortcut can outlive any number of successful settings migrations.
internal static partial class RunnerIdMigration
{
    private static readonly Dictionary<string, string> LegacyIds = new(StringComparer.OrdinalIgnoreCase)
    {
        ["nvidia"] = Darner,
        ["cnf:original"] = CnfOriginal,
        ["cnf:community"] = CnfCommunity,
        ["cnf:amd"] = CnfAmd,
        ["cnf:gimzzy"] = CnfGimzzy,
        ["cnf:lmb"] = Lmb
    };

    // Preserve user-defined IDs, including their spelling.
    internal static string FromStorage(string? id)
    {
        if (id == null) return "";
        if (LegacyIds.TryGetValue(id, out var current)) return current;
        return BuiltInRunners.Find(id)?.Id ?? id;
    }

    // A hand-added profile can be called "Community". Prefer its registered ID
    // for both Steam and --play. Without that profile old CNF shortcuts still work.
    internal static string FromShortcut(string? id, IReadOnlyList<RunnerProfile>? profiles = null)
    {
        if (profiles?.FirstOrDefault(profile => string.Equals(profile.Id, id, StringComparison.OrdinalIgnoreCase)
            && RunnerRegistry.IsProfileId(profile.Id)) is { } registered)
            return registered.Id;

        return id?.ToLowerInvariant() switch
        {
            "original-cnf" => CnfOriginal,
            "larpcity" or "community" => CnfCommunity,
            "larp-amd" => CnfAmd,
            "gimzzy" => CnfGimzzy,
            _ => FromStorage(id)
        };
    }

    // Only CNF-specific fields used enum names. A profile called "amd" elsewhere is unrelated.
    private static string FromCnfSetting(string? id) => id?.ToLowerInvariant() switch
    {
        "original" => CnfOriginal,
        "community" => CnfCommunity,
        "amd" => CnfAmd,
        "gimzzy" => CnfGimzzy,
        _ => FromStorage(id)
    };

    // SeenNewTags also holds section names. Only these three runner badges used bare keys.
    // A prefixed key such as "runner:gimzzy" can belong to a user-defined profile.
    private static string FromNewTag(string key)
    {
        const string prefix = "runner:";
        if (key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            return prefix + FromStorage(key[prefix.Length..]);

        return key switch
        {
            "vodka" => prefix + Vodka,
            "vodkardna" => prefix + VodkaRdna,
            "gimzzy" => prefix + CnfGimzzy,
            _ => key
        };
    }

    // Mod and save pickers used display labels as keys. Keep these aliases scoped
    // to those pickers so a label cannot take over a custom profile or shortcut.
    internal static string FromLabel(string? label) => label?.ToLowerInvariant() switch
    {
        "cnf" or "original cnf" => CnfOriginal,
        "community cnf-larp" or "larpcity (community)" or "larpcity" => CnfCommunity,
        "larp-amd" => CnfAmd,
        "larp more better" => Lmb,
        "project-kovak" => Kovak,
        "victory - bogdy" => Bogdy,
        "victory" => "victory", // Shared folder for the VIctory-based runners.
        _ => FromCnfSetting(label)
    };

    // Return true only if a normal config save is needed. A second load of the
    // same settings must not rotate the backup or count the user's history twice.
    internal static bool Apply(AppConfig config, IReadOnlyList<RunnerProfile>? profiles = null)
    {
        var changed = false;
        string Migrate(string id, Func<string, string> normalize)
        {
            var current = normalize(id);
            changed |= current != id;
            return current;
        }

        // Old launchers also used the runner's name in these two property names.
        if (config.AdditionalSettings?.Remove("NvidiaFolder", out var folder) == true)
        {
            if (string.IsNullOrEmpty(config.DarnerFolder) && folder.ValueKind == JsonValueKind.String)
                config.DarnerFolder = folder.GetString()!;
            changed = true;
        }
        if (config.AdditionalSettings?.Remove("NvidiaTag", out var tag) == true)
        {
            if (string.IsNullOrEmpty(config.DarnerTag) && tag.ValueKind == JsonValueKind.String)
                config.DarnerTag = tag.GetString()!;
            changed = true;
        }

        config.SelectedRunnerId = Migrate(config.SelectedRunnerId, FromStorage);
        config.OneClickRunnerId = Migrate(config.OneClickRunnerId, FromStorage);
        config.SteamRunnerId = Migrate(config.SteamRunnerId, id => FromShortcut(id, profiles));
        config.CnfSelected = Migrate(config.CnfSelected, FromCnfSetting);
        config.VimpRunner = Migrate(config.VimpRunner, FromLabel);

        changed |= NormalizeList(config.FavoriteRunnerIds, FromStorage);
        changed |= NormalizeList(config.DismissedFirstLaunchNotices, FromStorage);
        changed |= NormalizeList(config.AddedCustomRunners, FromStorage);
        changed |= NormalizeList(config.CnfConfigurePending, FromCnfSetting);
        changed |= NormalizeList(config.SeenNewTags, FromNewTag);

        changed |= NormalizeKeys(config.CustomRunnerNames);
        changed |= NormalizeKeys(config.LinkedRunners);
        changed |= NormalizeKeys(config.SeriesS);
        changed |= NormalizeKeys(config.ConsoleMode);
        changed |= NormalizeKeys(config.Resolution);
        changed |= NormalizeKeys(config.RunnerGpu);
        changed |= NormalizeKeys(config.InstalledVersions);
        changed |= NormalizeKeys(config.AutoSaveInstalled, FromLabel);
        changed |= NormalizeKeys(config.WorldSmithInstalled, FromLabel);
        changed |= NormalizeKeys(config.AchievementsInstalled, FromLabel);
        changed |= NormalizeKeys(config.RadioInstalled, FromLabel);

        // Each launcher version incremented its own counters. Combine both histories once.
        changed |= NormalizeKeys(config.GameStarts, merge: (current, older) =>
            (int)Math.Clamp((long)current + older, 0, int.MaxValue));
        changed |= NormalizeKeys(config.PlayTime, merge: MergePlayTime);
        return changed;
    }

    private static bool NormalizeList(List<string>? ids, Func<string, string> normalize)
    {
        if (ids == null) return false;
        var normalized = ids.Where(id => !string.IsNullOrWhiteSpace(id)).Select(normalize).Distinct().ToList();
        if (ids.SequenceEqual(normalized)) return false;
        ids.Clear();
        ids.AddRange(normalized);
        return true;
    }

    internal static bool NormalizeKeys<T>(Dictionary<string, T>? entries, Func<string, string>? normalize = null,
        Func<T, T, T>? merge = null)
    {
        if (entries == null) return false;
        normalize ??= FromStorage;

        // Fix casing before aliases so "DARNER" takes precedence over "nvidia"
        // even when the legacy key appears first in the file.
        var changes = entries.Keys.Select(key => (Key: key, Id: normalize(key)))
            .Where(item => item.Key != item.Id)
            .OrderByDescending(item => item.Key.Equals(item.Id, StringComparison.OrdinalIgnoreCase))
            .ToArray();
        foreach (var (key, id) in changes)
        {
            var value = entries[key];
            entries.Remove(key);
            if (!entries.TryAdd(id, value) && merge != null) entries[id] = merge(entries[id], value);
        }
        return changes.Length != 0;
    }

    private static PlayTimeEntry MergePlayTime(PlayTimeEntry current, PlayTimeEntry older)
    {
        if (older == null) return current;
        if (current == null) return older;
        var seconds = Math.Max(0, current.Seconds);
        current.Seconds = seconds + Math.Clamp(older.Seconds, 0, long.MaxValue - seconds);
        if (older.LastPlayed is { } date && (current.LastPlayed == null || date > current.LastPlayed))
        {
            current.LastPlayed = date;
            if (!string.IsNullOrWhiteSpace(older.Name)) current.Name = older.Name;
        }
        if (string.IsNullOrWhiteSpace(current.Name)) current.Name = older.Name;
        return current;
    }
}
