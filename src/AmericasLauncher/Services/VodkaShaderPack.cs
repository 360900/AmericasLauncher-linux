// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// Installs VODKA's shader-replace pack from the build (target\shader-replace) beside vodka.exe.
/// The game only reads replacements, never caches them, so a new pack does not invalidate the translation
/// cache (the cache lives outside the build folder and is keyed by the translator).
/// Rules, following VODKA's own release script (scripts/build-release.ps1):
///  - allowlist: only <16 hex>.<compute|pixel|vertex|mesh>.<dxil|views|interface|cbvs|srvs|tsrvs|tuavs> is copied;
///  - shaders listed in RETIRED (crates\larp-gpu\src\retired_shaders.rs) are not copied;
///  - nvidia-od\191ecaed66eea3b1.compute.dxil (the Blackwell shadow variant) is always copied; the game reads it only on RTX 50;
///  - a .vodka-build folder marks the pack as a build-tree pack, as VODKA's own build does;
///  - every copy is checked against the SHA-256 of its source before the pack is switched;
///  - files of the previous pack that the new one does not have are moved to a quarantine folder, not deleted;
///  - the previous pack is kept until the new one is in place, and comes back if the switch fails.
/// </summary>
internal static class VodkaShaderPack
{
    private static readonly Regex Allowed = new(
        @"^[0-9a-f]{16}\.(compute|pixel|vertex|mesh)\.(dxil|views|interface|cbvs|srvs|tsrvs|tuavs)$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private const string PackName = "shader-replace";
    private const string ManifestName = "shader-replace.sha256";
    private const string ShadowFolder = "nvidia-od";
    private const string ShadowName = "191ecaed66eea3b1.compute.dxil";
    private const string RetiredFile = @"crates\larp-gpu\src\retired_shaders.rs";

    /// <summary>
    /// Copies <paramref name="sourceDir"/> into <paramref name="outputDir"/>\shader-replace. Returns false (and keeps
    /// the previous pack in place) when anything fails. <paramref name="repoDir"/> is the VODKA checkout (for the RETIRED list).
    /// </summary>
    internal static bool Install(string sourceDir, string outputDir, string repoDir, Action<string> log)
    {
        if (!Directory.Exists(sourceDir))
        {
            log(@"[!!] The build did not produce target\shader-replace. The previous shader pack stays in place.");
            return false;
        }

        HashSet<string> retired;
        var retiredFile = Path.Combine(repoDir, RetiredFile);
        if (!File.Exists(retiredFile))
        {
            // Older sources (for example Vodka-RDNA) predate the retired list: nothing is retired there, so every
            // replacement shader the build wrote is copied, as those sources always did.
            retired = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            log("[..] This source has no retired shader list; all replacement shaders are copied.");
        }
        else
        try
        {
            retired = RetiredStems(retiredFile);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log("[!!] Cannot read the retired shader list: " + ex.Message + " The previous shader pack stays in place.");
            return false;
        }

        var files = new List<(string Source, string Relative)>();
        var skippedRetired = 0;
        var others = 0;
        foreach (var file in Directory.EnumerateFiles(sourceDir))
        {
            var name = Path.GetFileName(file);
            if (!Allowed.IsMatch(name))
            {
                others++;
                continue;
            }
            if (retired.Contains(Stem(name)))
            {
                skippedRetired++;
                continue;
            }
            files.Add((file, name));
        }

        var shadow = Path.Combine(sourceDir, ShadowFolder, ShadowName);
        var hasShadow = File.Exists(shadow);
        if (hasShadow) files.Add((shadow, Path.Combine(ShadowFolder, ShadowName)));
        else log($@"[!!] {ShadowFolder}\{ShadowName} is missing. RTX 50 cards will skip the shadow replacement.");

        if (files.Count == 0)
        {
            log(@"[!!] target\shader-replace has no shader files. The previous shader pack stays in place.");
            return false;
        }

        var staging = Path.Combine(outputDir, PackName + ".new");
        var current = Path.Combine(outputDir, PackName);
        var previous = Path.Combine(outputDir, PackName + ".old");
        try
        {
            Directory.CreateDirectory(outputDir);
            if (Directory.Exists(staging)) Directory.Delete(staging, true);
            Directory.CreateDirectory(staging);
            Directory.CreateDirectory(Path.Combine(staging, ".vodka-build"));

            // 1. Copy every allowed file and check it against its source.
            var lines = new List<string>();
            foreach (var (source, relative) in files)
            {
                var target = Path.Combine(staging, relative);
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                File.Copy(source, target, overwrite: true);
                var hash = Sha256(target);
                if (hash != Sha256(source)) throw new IOException($"{relative} does not match its source after the copy.");
                lines.Add($"{hash}  {relative}");
            }

            // 2. Switch the packs. The previous one is kept until the new one is in place.
            if (Directory.Exists(previous)) Directory.Delete(previous, true);
            if (Directory.Exists(current)) Directory.Move(current, previous);
            try
            {
                Directory.Move(staging, current);
            }
            catch
            {
                if (!Directory.Exists(current) && Directory.Exists(previous)) Directory.Move(previous, current);
                throw;
            }

            // 3. Quarantine what the new pack no longer has, then drop the previous pack.
            var names = files.Select(f => f.Relative).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var quarantine = Path.Combine(outputDir, PackName + "-quarantine", DateTime.Now.ToString("yyyyMMdd-HHmmss"));
            var quarantined = 0;
            if (Directory.Exists(previous))
            {
                foreach (var old in Directory.EnumerateFiles(previous, "*", SearchOption.AllDirectories))
                {
                    var relative = Path.GetRelativePath(previous, old);
                    if (names.Contains(relative)) continue;
                    var dest = Path.Combine(quarantine, relative);
                    Directory.CreateDirectory(Path.GetDirectoryName(dest)!);
                    File.Move(old, dest, overwrite: true);
                    quarantined++;
                }
                Directory.Delete(previous, true);
            }

            // 4. Record the fingerprint next to the pack and check the installed files against it.
            File.WriteAllLines(Path.Combine(outputDir, ManifestName), lines);
            if (Verify(outputDir) is { } problem)
            {
                log("[!!] " + problem);
                return false;
            }

            var sidecars = files.Count(f => Regex.IsMatch(f.Relative, @"\.(cbvs|srvs|tsrvs|tuavs)$", RegexOptions.IgnoreCase));
            log($"[ok] Shader pack installed: {files.Count} files ({sidecars} promoted sidecars" +
                (hasShadow ? ", Blackwell shadow variant included" : "") + ")." +
                (skippedRetired > 0 ? $" {skippedRetired} retired shader(s) left out." : "") +
                (others > 0 ? $" {others} other file(s) in target\\shader-replace were not copied." : "") +
                (quarantined > 0 ? $" {quarantined} file(s) of the previous pack moved to {quarantine}." : ""));
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log("[!!] Shader pack not installed: " + ex.Message + " The previous pack stays in place.");
            try { if (Directory.Exists(staging)) Directory.Delete(staging, true); } catch { /* best effort */ }
            return false;
        }
    }

    /// <summary>Checks the installed pack against the fingerprint written by <see cref="Install"/>. Null when it matches.</summary>
    internal static string? Verify(string outputDir)
    {
        var manifest = Path.Combine(outputDir, ManifestName);
        var pack = Path.Combine(outputDir, PackName);
        if (!File.Exists(manifest)) return "No shader pack fingerprint next to vodka.exe.";
        foreach (var line in File.ReadAllLines(manifest))
        {
            var parts = line.Split("  ", 2);
            if (parts.Length != 2) return "Malformed shader pack fingerprint.";
            var path = Path.Combine(pack, parts[1]);
            if (!File.Exists(path)) return $"Shader file missing: {parts[1]}.";
            if (Sha256(path) != parts[0]) return $"Shader file does not match its fingerprint: {parts[1]}.";
        }
        return null;
    }

    /// <summary>The "hash.stage" part of a shader file name, e.g. "adc5c689b0552cc2.mesh".</summary>
    private static string Stem(string fileName) => string.Join('.', fileName.Split('.').Take(2)).ToLowerInvariant();

    /// <summary>The RETIRED list of retired_shaders.rs as "hash.stage" names. Throws when the list is not found.</summary>
    private static HashSet<string> RetiredStems(string file)
    {
        var text = Regex.Replace(File.ReadAllText(file), @"//.*$", "", RegexOptions.Multiline);
        var block = Regex.Match(text, @"const RETIRED:\s*&\[&str\]\s*=\s*&\[(.*?)\];", RegexOptions.Singleline);
        if (!block.Success) throw new IOException("RETIRED list not found in retired_shaders.rs.");
        return Regex.Matches(block.Groups[1].Value, "\"([0-9a-f]{16}\\.(?:compute|pixel|vertex|mesh))\"")
            .Select(m => m.Groups[1].Value.ToLowerInvariant())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    private static string Sha256(string path)
    {
        using var stream = File.OpenRead(path);
        return Convert.ToHexString(SHA256.HashData(stream));
    }
}
