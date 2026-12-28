// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// Installs VODKA's shader-replace pack from the build (target\shader-replace) beside vodka.exe.
/// RDNA releases with a Shaders component get their pack from scripts\get-runtimes.ps1 instead.
/// The game only reads replacements, never caches them, so a new pack does not invalidate the translation
/// cache (the cache lives outside the build folder and is keyed by the translator).
/// Local packs follow VODKA's release script (scripts/build-release.ps1):
///  - allowlist: only <16 hex>.<compute|pixel|vertex|mesh>.<dxil|views|interface|cbvs|srvs|tsrvs|tuavs> is copied;
///  - shaders listed in RETIRED (crates\larp-gpu\src\retired_shaders.rs, or inline in
///    crates\larp-gpu\src\shader_replace.rs for legacy RDNA) are not copied;
///  - regular VODKA copies nvidia-od\191ecaed66eea3b1.compute.dxil (the Blackwell shadow variant);
///    the game reads it only on RTX 50;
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
    private const string RuntimeManifestName = "shader-pack-manifest.json";
    private const string ShadowFolder = "nvidia-od";
    private const string ShadowName = "191ecaed66eea3b1.compute.dxil";
    private const string RetiredFile = @"crates\larp-gpu\src\retired_shaders.rs";

    internal static async Task<bool> InstallRdnaAsync(string source, string output, Action<string> log, CancellationToken ct)
    {
        var script = Path.Combine(source, "scripts", "get-runtimes.ps1");
        DirectoryInfo? stage = null;
        try
        {
            var scriptText = await File.ReadAllTextAsync(script, ct);

            // Modern RDNA builds only a subset locally. Never use it to recover from a failed download.
            var useScript = RuntimeScript.Unknown(scriptText, ["Shaders"]).Length == 0;
            var switchingInstaller = useScript
                ? File.Exists(Path.Combine(output, ManifestName)) ||
                  Directory.Exists(Path.Combine(output, PackName, ".vodka-build"))
                : File.Exists(Path.Combine(output, RuntimeManifestName));

            // get-runtimes.ps1 replaces files one at a time. A failed upgrade must not mix two packs.
            // Only stage a change of installer so normal builds can reuse the script's verified manifest.
            if (switchingInstaller)
                stage = Directory.CreateDirectory(Path.Combine(output, ".rdna-" + Guid.NewGuid().ToString("N")));

            var destination = stage?.FullName ?? output;
            var installed = useScript
                ? await RuntimeScript.RunAsync(script, source, destination, ["Shaders"], log, ct)
                : await Task.Run(() => InstallLegacyRdna(source, destination, log, ct), ct);
            if (!installed || stage == null) return installed;

            ct.ThrowIfCancellationRequested();
            SwitchRdnaPack(stage.FullName, output, log);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log("[!!] Could not install replacement shaders: " + ex.Message);
            return false;
        }
        finally
        {
            try { stage?.Delete(recursive: true); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                log("[!!] Could not remove the temporary shader folder: " + ex.Message);
            }
        }
    }

    private static void SwitchRdnaPack(string stage, string output, Action<string> log)
    {
        // Keep the backup outside stage: the caller always deletes stage, even if recovery fails.
        var backup = stage + ".previous";
        Directory.CreateDirectory(backup);
        var undo = new Stack<Action>();

        // Keep the pack and its installer's manifest together, including when a move fails halfway.
        void MovePack(string from, string to)
        {
            foreach (var name in new[] { ManifestName, RuntimeManifestName })
            {
                var source = Path.Combine(from, name);
                var destination = Path.Combine(to, name);
                if (!File.Exists(source)) continue;
                File.Move(source, destination);
                undo.Push(() => File.Move(destination, source));
            }

            var pack = Path.Combine(from, PackName);
            var target = Path.Combine(to, PackName);
            if (from == output && !Directory.Exists(pack)) return;
            Directory.Move(pack, target);
            undo.Push(() => Directory.Move(target, pack));
        }

        try
        {
            MovePack(output, backup);
            MovePack(stage, output);
        }
        catch
        {
            while (undo.TryPop(out var restore)) restore();
            Directory.Delete(backup);
            throw;
        }

        log($"[ok] Installed replacement shaders in {output}.");
        try
        {
            QuarantineRemovedFiles(Path.Combine(backup, PackName), output, log);
            Directory.Delete(backup, recursive: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log($"[!!] Could not finish cleaning up the previous shader pack in {backup}: {ex.Message}");
        }
    }

    // v0.5.5-rdna.1 builds the pack with Cargo. Derive the expected files from this checkout,
    // since target\shader-replace can still contain files from another version.
    private static bool InstallLegacyRdna(string source, string output, Action<string> log, CancellationToken ct)
    {
        var retiredFile = Path.Combine(source, RetiredFile);
        if (!File.Exists(retiredFile))
            retiredFile = Path.Combine(source, @"crates\larp-gpu\src\shader_replace.rs");
        var retired = RetiredStems(retiredFile);

        // As in build.rs, changing a shared include invalidates every compiled replacement.
        var shaders = Path.Combine(source, "shaders");
        var newestInclude = Directory.EnumerateFiles(shaders, "*", SearchOption.AllDirectories)
            .Where(path => Path.GetExtension(path) is ".hlsli" or ".h")
            .Select(File.GetLastWriteTimeUtc)
            .DefaultIfEmpty().Max();
        var build = Path.Combine(source, "target", PackName);
        var files = new List<(string Source, string Relative)>();
        var compiledCount = 0;
        foreach (var input in Directory.EnumerateFiles(Path.Combine(shaders, "replace")))
        {
            ct.ThrowIfCancellationRequested();
            var extension = Path.GetExtension(input);
            if (extension is not (".hlsl" or ".views" or ".interface")) continue;

            var name = Path.GetFileName(input);
            if (extension == ".hlsl") name = Path.ChangeExtension(name, ".dxil");
            if (!Allowed.IsMatch(name)) throw new IOException($"Unexpected shader name: {name}");
            if (retired.Contains(Stem(name))) continue;

            var file = new FileInfo(Path.Combine(build, name));
            if (!file.Exists) throw new IOException($"Missing {name}. Rebuild Vodka-RDNA.");
            if (extension == ".hlsl")
            {
                // The legacy release script requires at least the 32-byte DXIL container header.
                var stale = file.LastWriteTimeUtc < newestInclude || file.LastWriteTimeUtc < File.GetLastWriteTimeUtc(input);
                if (file.Length < 32 || stale)
                    throw new IOException($"Incomplete or outdated {name}. Rebuild Vodka-RDNA.");
                compiledCount++;
            }
            else if (Sha256(input) != Sha256(file.FullName))
            {
                throw new IOException($"Outdated shader metadata in {name}. Rebuild Vodka-RDNA.");
            }
            files.Add((file.FullName, name));
        }

        // A checkout with only RDNA's single local replacement cannot supply a full pack.
        if (compiledCount <= 1) throw new IOException("The local Vodka-RDNA shader pack is incomplete.");
        ct.ThrowIfCancellationRequested();
        return InstallFiles(files, output, log);
    }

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
            // Older VODKA sources predate retired_shaders.rs. With no exclusions to apply,
            // copy every replacement shader the build wrote that matches the release allowlist.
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

        return InstallFiles(files, outputDir, log, hasShadow, skippedRetired, others);
    }

    private static bool InstallFiles(List<(string Source, string Relative)> files, string outputDir,
        Action<string> log, bool hasShadow = false, int skippedRetired = 0, int others = 0)
    {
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
            QuarantineRemovedFiles(previous, outputDir, log);
            if (Directory.Exists(previous)) Directory.Delete(previous, recursive: true);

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
                (others > 0 ? $" {others} other file(s) in target\\shader-replace were not copied." : ""));
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log("[!!] Shader pack not installed: " + ex.Message + " The previous pack stays in place.");
            try { if (Directory.Exists(staging)) Directory.Delete(staging, true); } catch { /* best effort */ }
            return false;
        }
    }

    private static void QuarantineRemovedFiles(string previous, string outputDir, Action<string> log)
    {
        if (!Directory.Exists(previous)) return;

        var current = Path.Combine(outputDir, PackName);
        var quarantine = Path.Combine(outputDir, PackName + "-quarantine", DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"));
        var count = 0;
        foreach (var old in Directory.EnumerateFiles(previous, "*", SearchOption.AllDirectories))
        {
            var relative = Path.GetRelativePath(previous, old);
            if (File.Exists(Path.Combine(current, relative))) continue;

            var destination = Path.Combine(quarantine, relative);
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            File.Move(old, destination);
            count++;
        }
        if (count > 0) log($"[ok] {count} file(s) of the previous pack moved to {quarantine}.");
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

    /// <summary>Reads RETIRED from retired_shaders.rs or shader_replace.rs as "hash.stage" names.
    /// Throws when the list is not found.</summary>
    private static HashSet<string> RetiredStems(string file)
    {
        var text = Regex.Replace(File.ReadAllText(file), @"//.*$", "", RegexOptions.Multiline);
        var block = Regex.Match(text, @"const RETIRED:\s*&\[&str\]\s*=\s*&\[(.*?)\];", RegexOptions.Singleline);
        if (!block.Success) throw new IOException($"RETIRED list not found in {Path.GetFileName(file)}.");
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
