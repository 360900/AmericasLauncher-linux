// SPDX-License-Identifier: GPL-2.0-only
using System.Text.Json;

namespace AmericasLauncher.Models;

/// <summary>Tracks the files installed for one runner and the originals to restore on removal.</summary>
internal sealed class LeonidaManifest
{
    public required string RunnerId { get; init; }
    public string ExeDir { get; set; } = "";
    public string Tag { get; set; } = "";
    public List<FileEntry> Files { get; init; } = new();
    internal Dictionary<string, JsonElement>? Extra { get; init; }

    public sealed class FileEntry
    {
        public string Path { get; init; } = "";

        // A pre-existing file is never deleted, even if its backup is missing.
        public bool Existed { get; init; }
        public string? Backup { get; init; }
    }
}
