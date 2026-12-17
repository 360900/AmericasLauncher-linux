using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading.Tasks;

namespace AmericasLauncher.Services;

/// <summary>
/// Runtime files of a runner (Data\runtimes.json, built into the exe): each file's path inside the runner's
/// folder and the SHA-256 of the exact version the runner needs. A file counts as downloaded only when it exists
/// and its SHA-256 matches; a different version with the same name does not count.
/// </summary>
public static class RuntimeCheck
{
    /// <summary>One file. Component is the runtime it belongs to (DLSS, Streamline, FSR, XeSS, ...), also the Vodka download key.</summary>
    public sealed record RuntimeFile(string Component, string Path, string Sha256);
    public sealed record RuntimeSet(string Runner, List<RuntimeFile> Files);
    public sealed record ComponentResult(string Name, int Ok, int Total);
    public sealed record RuntimeResult(List<ComponentResult> Components)
    {
        public int Ok => Components.Sum(c => c.Ok);
        public int Total => Components.Sum(c => c.Total);
    }

    private static readonly ConcurrentDictionary<string, (long Length, long Ticks, bool Ok)> _cache = new();

    /// <summary>The manifest from the exe; empty when it cannot be read.</summary>
    public static Dictionary<string, RuntimeSet> Manifest()
    {
        try
        {
            using var stream = typeof(RuntimeCheck).Assembly.GetManifestResourceStream("Data/runtimes.json");
            if (stream == null) return new();
            var list = JsonSerializer.Deserialize<List<RuntimeSet>>(stream, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            // The list is written with Windows separators.
            list = list?.Select(s => s with { Files = s.Files.Select(f => f with { Path = f.Path.Replace('\\', Path.DirectorySeparatorChar) }).ToList() }).ToList();
            return (list ?? new()).ToDictionary(s => s.Runner, StringComparer.OrdinalIgnoreCase);
        }
        catch (Exception e) when (e is IOException or JsonException or NotSupportedException) { return new(); }
    }

    /// <summary>Checks every file of the set under root, grouped by component. A file counts only when its SHA-256 matches.</summary>
    public static async Task<RuntimeResult> VerifyAsync(RuntimeSet set, string root)
    {
        var results = new List<ComponentResult>();
        // DLSS 5 Neural Rendering has two builds in the manifest; only the one this PC uses counts.
        foreach (var group in set.Files
                     .Where(f => f.Component != DlssNeuralRendering.Key || DlssNeuralRendering.Applies(f.Path))
                     .GroupBy(f => f.Component))
        {
            int ok = 0;
            foreach (var file in group)
                if (await MatchesAsync(Path.Combine(root, file.Path), file.Sha256)) ok++;
            results.Add(new ComponentResult(group.Key, ok, group.Count()));
        }
        return new RuntimeResult(results);
    }

    private static async Task<bool> MatchesAsync(string full, string expected)
    {
        var info = new FileInfo(full);
        if (!info.Exists) return false;
        var key = full + "|" + expected;
        if (_cache.TryGetValue(key, out var hit) && hit.Length == info.Length && hit.Ticks == info.LastWriteTimeUtc.Ticks)
            return hit.Ok;
        bool ok;
        try
        {
            await using var fs = File.OpenRead(full);
            var hash = Convert.ToHexString(await SHA256.HashDataAsync(fs));
            ok = string.Equals(hash, expected, StringComparison.OrdinalIgnoreCase);
        }
        catch (IOException) { return false; }
        _cache[key] = (info.Length, info.LastWriteTimeUtc.Ticks, ok);
        return ok;
    }
}
