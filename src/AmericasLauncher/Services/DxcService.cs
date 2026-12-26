// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// Finds a DirectX shader compiler (dxc.exe) that accepts "-HV 2021". Vodka compiles its shaders with that flag,
/// and an older dxc (from an old Windows SDK, or on PATH) stops with "Unknown HLSL version: 2021".
/// If none works, the Windows SDK 10.0.22621 is installed with winget (it includes a newer dxc) and the search runs again.
/// </summary>
public static class DxcService
{
    /// <summary>The bin folder of the installed Windows SDK (see DependencyService.WindowsKitsRoot).</summary>
    private static string KitsBin => Path.Combine(DependencyService.WindowsKitsRoot(), "bin");

    /// <summary>The dxc to use for the build (a full path, or "dxc" from PATH), or null when none accepts HLSL 2021.</summary>
    public static async Task<string?> FindCompatibleAsync(Action<string> log, CancellationToken ct)
    {
        var dxc = await FirstCompatibleAsync(ct);
        if (dxc != null) { log($"[ok] Shader compiler: {dxc}"); return dxc; }

        log("[..] No installed shader compiler (dxc.exe) accepts HLSL 2021. Installing Windows SDK 10.0.22621 (it includes one)...");
        try
        {
            await ProcessRunner.RunAsync("winget",
                "install --id Microsoft.WindowsSDK.10.0.22621 --exact --accept-package-agreements --accept-source-agreements --silent",
                null, log, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            log("[!!] winget could not install the Windows SDK: " + ex.Message);
        }

        dxc = await FirstCompatibleAsync(ct);
        if (dxc != null) { log($"[ok] Shader compiler: {dxc}"); return dxc; }
        log("[!!] No shader compiler that accepts HLSL 2021 is available. Install the Windows SDK 10.0.22621 (or newer) and try again.");
        return null;
    }

    /// <summary>Every dxc.exe of the installed Windows Kits, newest first, then "dxc" from PATH.</summary>
    private static List<string> Candidates()
    {
        var list = new List<string>();
        try
        {
            if (Directory.Exists(KitsBin))
            {
                list.AddRange(Directory.EnumerateDirectories(KitsBin)
                    .Select(v => (Dir: v, Version: Version.TryParse(Path.GetFileName(v), out var ver) ? ver : new Version(0, 0)))
                    .OrderByDescending(v => v.Version)
                    .Select(v => Path.Combine(v.Dir, "x64", "dxc.exe"))
                    .Where(File.Exists));
            }
        }
        catch { /* no kits */ }
        list.Add("dxc");
        return list;
    }

    private static async Task<string?> FirstCompatibleAsync(CancellationToken ct)
    {
        foreach (var dxc in Candidates())
        {
            if (await SupportsHlsl2021Async(dxc, ct)) return dxc;
        }
        return null;
    }

    /// <summary>Compiles a one-line compute shader with "-HV 2021". True when dxc exits with 0.</summary>
    private static async Task<bool> SupportsHlsl2021Async(string dxc, CancellationToken ct)
    {
        var dir = Path.Combine(Path.GetTempPath(), "AmericasLauncher-dxc");
        try
        {
            Directory.CreateDirectory(dir);
            var source = Path.Combine(dir, "probe.hlsl");
            var output = Path.Combine(dir, "probe.dxil");
            await File.WriteAllTextAsync(source, "[numthreads(1,1,1)] void main() { }\n", ct);
            var psi = new ProcessStartInfo(dxc, $"-nologo -T cs_6_0 -E main -HV 2021 \"{source}\" -Fo \"{output}\"")
            {
                UseShellExecute = false, CreateNoWindow = true,
                RedirectStandardOutput = true, RedirectStandardError = true
            };
            using var proc = Process.Start(psi);
            if (proc == null) return false;
            var drain = Task.WhenAll(proc.StandardOutput.ReadToEndAsync(), proc.StandardError.ReadToEndAsync());
            await proc.WaitForExitAsync(ct).WaitAsync(TimeSpan.FromSeconds(30), ct);
            await drain;
            return proc.ExitCode == 0;
        }
        catch (OperationCanceledException) { throw; }
        catch { return false; }
        finally
        {
            try { Directory.Delete(dir, true); } catch { /* temp folder */ }
        }
    }
}

/// <summary>
/// Vodka's replacement shaders declare a variable named "matrix", which HLSL reserves as a type name, so dxc fails
/// with "template specialization requires 'template<>'". Renames that variable in the local source before the build.
/// Update Source checks for this exact rename before switching revisions.
/// </summary>
public static class VodkaShaderFix
{
    private static readonly Regex Declaration = new(@"ByteAddressBuffer\s+matrix\s*=", RegexOptions.Compiled);
    private static readonly Regex Name = new(@"\bmatrix\b", RegexOptions.Compiled);

    private static string? ForBuild(string text) => Declaration.IsMatch(text) ? Name.Replace(text, "mtx") : null;

    // --keep correctly refuses to overwrite a modified shader. Undo only the exact build edit,
    // and only if the incoming revision also changes that file. The caller checked for staged edits.
    internal static async Task UndoForUpdateAsync(string dir, string target, Action<string> log, CancellationToken ct)
    {
        const string shaders = "-- shaders/replace/*.hlsl";
        static string[] Lines(string output) => output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        var modified = await ProcessRunner.RunAndCaptureAsync("git", $"diff --name-only --diff-filter=M {shaders}", dir, ct);
        if (modified.Length == 0) return;
        var incoming = await ProcessRunner.RunAndCaptureAsync("git", $"diff --name-only HEAD {target} {shaders}", dir, ct);
        foreach (var path in Lines(modified).Intersect(Lines(incoming)))
        {
            if (!Regex.IsMatch(path, @"^shaders/replace/[\w.-]+\.hlsl$")) continue;
            var file = Path.Combine(dir, path);
            if (new DirectoryInfo(Path.Combine(dir, "shaders")).LinkTarget != null
                || new DirectoryInfo(Path.Combine(dir, "shaders", "replace")).LinkTarget != null
                || new FileInfo(file).LinkTarget != null) continue;

            // Ask Git for the unmodified checkout, including this checkout's line endings.
            var result = await ProcessRunner.RunAndCaptureAsync("git", $"checkout-index --temp -- {path}", dir, ct);
            var parts = result.TrimEnd().Split('\t');
            if (parts.Length != 2 || parts[1] != path || !Regex.IsMatch(parts[0], @"^\.merge_file_[A-Za-z0-9]+$")) continue;
            var original = Path.Combine(dir, parts[0]);
            try
            {
                ct.ThrowIfCancellationRequested();
                if (ForBuild(File.ReadAllText(original)) is not { } patched) continue;
                var expected = Encoding.UTF8.GetBytes(patched);
                if (new FileInfo(file).Length != expected.Length || !File.ReadAllBytes(file).AsSpan().SequenceEqual(expected)) continue;
                File.Move(original, file, overwrite: true);
                log("[..] Undid the launcher's matrix rename in " + path);
            }
            finally { File.Delete(original); }
        }
    }

    /// <summary>
    /// The rename for the length of one build: disposing puts the shaders back, so the checkout is left as downloaded
    /// and a later update has nothing of the launcher's in its way.
    /// </summary>
    public static IDisposable ApplyForBuild(string sourceDir, Action<string> log)
    {
        var edits = new BuildEdits(log);
        Apply(sourceDir, log, edits);
        return edits;
    }

    private sealed class BuildEdits(Action<string> log) : IDisposable
    {
        public readonly List<(string File, byte[] Original, byte[] Patched)> Files = new();

        public void Dispose()
        {
            foreach (var (file, original, patched) in Files)
            {
                try
                {
                    // Only the launcher's own edit is undone: a file changed since then is left alone.
                    if (File.Exists(file) && File.ReadAllBytes(file).AsSpan().SequenceEqual(patched))
                        File.WriteAllBytes(file, original);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    // The next Update Source undoes it (UndoForUpdateAsync).
                    log($"[!] Could not restore {file}: {ex.Message}");
                }
            }
        }
    }

    /// <summary>Returns how many shader files were changed.</summary>
    public static int Apply(string sourceDir, Action<string> log) => Apply(sourceDir, log, null);

    private static int Apply(string sourceDir, Action<string> log, BuildEdits? edits)
    {
        var replace = Path.Combine(sourceDir, "shaders", "replace");
        if (!Directory.Exists(replace)) return 0;
        var changed = 0;
        foreach (var file in Directory.EnumerateFiles(replace, "*.hlsl"))
        {
            if (ForBuild(File.ReadAllText(file)) is not { } patched) continue;
            var original = File.ReadAllBytes(file);
            File.WriteAllText(file, patched);
            edits?.Files.Add((file, original, File.ReadAllBytes(file)));
            changed++;
        }
        if (changed > 0)
            log($"[..] Renamed the HLSL variable 'matrix' to 'mtx' in {changed} replacement shader(s) (HLSL reserves 'matrix').");
        return changed;
    }
}
