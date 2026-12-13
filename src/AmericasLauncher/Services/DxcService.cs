// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;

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
/// The rename is only applied to the files that declare it, and "git reset" on Update Source restores the original.
/// </summary>
public static class VodkaShaderFix
{
    private static readonly System.Text.RegularExpressions.Regex Declaration =
        new(@"ByteAddressBuffer\s+matrix\s*=", System.Text.RegularExpressions.RegexOptions.Compiled);
    private static readonly System.Text.RegularExpressions.Regex Name =
        new(@"\bmatrix\b", System.Text.RegularExpressions.RegexOptions.Compiled);

    /// <summary>Returns how many shader files were changed.</summary>
    public static int Apply(string sourceDir, Action<string> log)
    {
        var replace = Path.Combine(sourceDir, "shaders", "replace");
        if (!Directory.Exists(replace)) return 0;
        var changed = 0;
        foreach (var file in Directory.EnumerateFiles(replace, "*.hlsl"))
        {
            var text = File.ReadAllText(file);
            if (!Declaration.IsMatch(text)) continue;
            File.WriteAllText(file, Name.Replace(text, "mtx"));
            changed++;
        }
        if (changed > 0)
            log($"[..] Renamed the HLSL variable 'matrix' to 'mtx' in {changed} replacement shader(s) (HLSL reserves 'matrix').");
        return changed;
    }
}
