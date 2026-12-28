// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

internal sealed class LeonidaManifestStore(string root)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    private sealed class LeonidaManifestDto
    {
        public required string Runner { get; init; }
        public required string ExeDir { get; init; }
        public string Tag { get; init; } = "";
        public required List<LeonidaManifest.FileEntry> Files { get; init; }

        // Updating a mod preserves additional fields written by other launcher versions.
        [JsonExtensionData] public Dictionary<string, JsonElement>? Extra { get; set; }
    }

    // The first six runners use fixed names in both the filename and the Runner
    // field. Renaming a card leaves those names intact. Other runners use their
    // ID in Runner and a runner-{id}.json filename.
    private (string Path, string Owner) ResolveRecord(string runnerId)
    {
        var runner = BuiltInRunners.Find(runnerId) ?? throw new ArgumentException("Unknown runner.", nameof(runnerId));
        var name = runner.Id switch
        {
            RunnerIds.Vodka => "Vodka",
            RunnerIds.VodkaRdna => "Vodka-RDNA",
            RunnerIds.Bogdy => "VIctory - Bogdy",
            RunnerIds.CnfCommunity => "Larpcity (Community)",
            RunnerIds.Lmb => "Larp More Better",
            RunnerIds.CnfAmd => "Larp-AMD",
            _ => null
        };

        // One underscore per character, including spaces around a dash.
        // For example, older launchers look for VIctory___Bogdy.json.
        var stem = name == null ? $"runner-{runner.Id}"
            : string.Concat(name.Select(c => char.IsLetterOrDigit(c) ? c : '_'));
        return (Path.Combine(root, "leonida", stem + ".json"), name ?? runner.Id);
    }

    public bool Exists(string runnerId) => File.Exists(ResolveRecord(runnerId).Path);

    public void CheckWritable(string runnerId) => ModInstallRecords.CheckWritable(ResolveRecord(runnerId).Path);

    public LeonidaManifest? Load(string runnerId)
    {
        var (path, owner) = ResolveRecord(runnerId);
        if (!File.Exists(path)) return null;
        try
        {
            FolderTransfer.CheckPath(path);
            var record = JsonSerializer.Deserialize<LeonidaManifestDto>(File.ReadAllText(path));

            // Delete uses the paths inside the manifest. Checking its owner
            // protects another runner's files if the manifest was renamed.
            if (record == null || record.Runner != owner || record.Files == null ||
                string.IsNullOrWhiteSpace(record.ExeDir)) return null;

            return new LeonidaManifest
            {
                RunnerId = runnerId,
                ExeDir = record.ExeDir,
                Tag = record.Tag,
                Files = record.Files,
                Extra = record.Extra
            };
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return null;
        }
    }

    public void Save(LeonidaManifest manifest)
    {
        var (path, owner) = ResolveRecord(manifest.RunnerId);
        ModInstallRecords.CheckWritable(path);
        var record = new LeonidaManifestDto
        {
            Runner = owner,
            ExeDir = manifest.ExeDir,
            Tag = manifest.Tag,
            Files = manifest.Files,
            Extra = manifest.Extra
        };
        if (!ConfigService.TryWrite(path, JsonSerializer.Serialize(record, JsonOptions), File.Exists(path)))
            throw new IOException($"Could not save the Leonida Exchange installation record at {path}.");
    }

    public void Delete(string runnerId)
    {
        var path = ResolveRecord(runnerId).Path;
        ModInstallRecords.CheckWritable(path);
        File.Delete(path);
    }
}
