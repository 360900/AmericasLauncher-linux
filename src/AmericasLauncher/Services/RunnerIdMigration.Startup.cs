// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

internal sealed record RunnerStartup(AppConfig Config, LaunchOptionsStore LaunchOptions);

internal static partial class RunnerIdMigration
{
    // Called once by App before it creates the main window. Each file is checked
    // independently because a user can restore an older copy of any one of them.
    internal static RunnerStartup Run(string root, List<RunnerProfile> profiles, string[] args)
    {
        var configPath = Path.Combine(root, "config.json");
        var config = ConfigService.Load(configPath, out var original);
        NormalizeProfiles(profiles);
        if (Apply(config, profiles)) SaveConfig(configPath, config, original);
        NormalizeShortcuts(args, profiles);

        var launchOptions = LaunchOptionsStore.Load(Path.Combine(root, "launch-options.json"));

        var shared = Path.Combine(root, "shared-saves");
        var backups = Path.Combine(root, "save-backups");
        Update(Path.Combine(shared, "sharing.json"), SharedMembers, shared);
        Update(Path.Combine(backups, "shared", "index.json"), BackupWriters, shared);
        Update(Path.Combine(backups, "index.json"), BackupWriters);
        return new RunnerStartup(config, launchOptions);
    }

    private static void NormalizeShortcuts(string[] args, IReadOnlyList<RunnerProfile> profiles)
    {
        for (var i = 0; i + 1 < args.Length; i++)
        {
            if (args[i].Trim().ToLowerInvariant() is not ("--play" or "-play" or "/play")) continue;
            i++;
            args[i] = FromShortcut(args[i].Trim(), profiles);
        }
    }

    // runners.json ships with the launcher. Resolve older profiles in memory
    // without modifying the list, its shipped baseline or the user's backup.
    private static void NormalizeProfiles(List<RunnerProfile> profiles)
    {
        var ids = profiles.Select(profile => profile.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var profile in profiles.ToArray())
        {
            // Keep the original spelling in the warning. A legacy CNF key must
            // never turn into a live profile for the corresponding built-in card.
            if (!RunnerRegistry.IsProfileId(profile.Id)) continue;
            var id = FromStorage(profile.Id);
            if (!id.Equals(profile.Id, StringComparison.OrdinalIgnoreCase) && !ids.Add(id))
            {
                profiles.Remove(profile);
                continue;
            }

            profile.Id = id;
        }
    }

    internal static void SaveConfig(string path, AppConfig config, string? original)
    {
        try
        {
            // A recovered backup has no primary file. Never overwrite the backup itself.
            if (original == null ? !File.Exists(path) : File.ReadAllText(path) == original)
                ConfigService.SaveOrThrow(path, config);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // The window still receives the migrated settings if the file is read-only.
            Trace.WriteLine(ex);
        }
    }

    // Leave malformed files to the owning service's normal recovery path. Only
    // acquire the game lock when shared metadata actually needs to change.
    private static void Update(string path, Func<string, string?> migrate, string? sharedRoot = null)
    {
        if (!File.Exists(path)) return;
        try
        {
            FolderTransfer.CheckPath(path);
            var original = File.ReadAllText(path);
            var updated = migrate(original);
            if (updated == null) return;

            using var gate = sharedRoot == null ? null : new SharedSaves(sharedRoot).Lock();
            if (File.ReadAllText(path) == original && ConfigService.TryWrite(path, updated, replace: true)) return;
            Trace.WriteLine($"Could not update runner IDs in {path}.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or ArgumentException)
        {
            Trace.WriteLine(ex);
        }
    }

    private static readonly JsonSerializerOptions Indented = new() { WriteIndented = true };

    // Change only the runner keys. Rebuilding the document from RunnerLaunchOptions
    // would drop fields written by other versions of the launcher.
    internal static void SaveLaunchOptions(string path, string original, Dictionary<string, JsonElement> entries)
    {
        try
        {
            FolderTransfer.CheckPath(path);
            if (File.ReadAllText(path) != original) return;
            var options = new JsonDocumentOptions { AllowTrailingCommas = true, CommentHandling = JsonCommentHandling.Skip };
            var root = JsonNode.Parse(original, documentOptions: options)!.AsObject();
            root["runners"] = JsonSerializer.SerializeToNode(entries);
            if (!ConfigService.TryWrite(path, root.ToJsonString(Indented), replace: true))
                Trace.WriteLine($"Could not update runner IDs in {path}.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or ArgumentException)
        {
            Trace.WriteLine(ex);
        }
    }

    // Only touch IDs in known member and writer records. Folder paths, slot
    // identities and the transaction ID of a pending restore must stay intact.
    private static string? SharedMembers(string text)
    {
        if (JsonNode.Parse(text) is not JsonObject state) return null;
        var changed = UpdateId(state["StartedFrom"]);
        foreach (var field in new[] { "Runners", "Previous" })
            if (state[field] is JsonArray members)
                foreach (var member in members) changed |= UpdateId(member);
        changed |= UpdateOrigins(state["Origins"]);
        if (state["Restoring"] is JsonObject restore) changed |= UpdateOrigins(restore["Origins"]);
        return changed ? state.ToJsonString(Indented) : null;
    }

    private static bool UpdateOrigins(JsonNode? node)
    {
        if (node is not JsonObject origins) return false;
        var changed = false;
        foreach (var entry in origins) changed |= UpdateId(entry.Value);
        return changed;
    }

    private static string? BackupWriters(string text)
    {
        if (JsonNode.Parse(text) is not JsonArray entries) return null;
        var changed = false;
        foreach (var entry in entries.OfType<JsonObject>())
            if (entry["SharedSlots"] is JsonArray slots)
                foreach (var slot in slots.OfType<JsonObject>()) changed |= UpdateId(slot["WrittenBy"]);
        return changed ? entries.ToJsonString(Indented) : null;
    }

    private static bool UpdateId(JsonNode? node)
    {
        if (node is not JsonObject record || record["Id"] is not JsonValue value ||
            !value.TryGetValue<string>(out var id)) return false;
        var current = FromStorage(id);
        if (id == current) return false;
        record["Id"] = current;
        return true;
    }
}
