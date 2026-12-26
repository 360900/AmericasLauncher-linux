// SPDX-License-Identifier: GPL-2.0-only
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// The NVIDIA shader heap for Larp More Better, done the way the launcher does it: larp.exe's own `nv-profile` command
/// reads the value, and sets it to 2048 MiB with administrator permission (Windows asks with UAC).
/// </summary>
public static class NvHeapService
{
    public const int TargetMb = 2048;
    private static readonly string[] Engines = { "larp.exe", "larp-znver5.exe", "larp-alderlake.exe" };

    /// <summary>The engine binaries in bin the heap is set for: larp.exe, and the others when they are there.</summary>
    public static List<string> Leaves(string binDir)
    {
        var leaves = Engines.Where(e => File.Exists(Path.Combine(binDir, e))).ToList();
        if (leaves.Count == 0) leaves.Add("larp.exe");
        return leaves;
    }

    /// <summary>The lowest heap (MiB) across the engine binaries, or null when it cannot be read.</summary>
    public static async Task<int?> ReadAsync(string root, string binDir)
    {
        var leaves = Leaves(binDir);
        var args = "nv-profile" + string.Concat(leaves.Select(l => " --exe " + l));
        var psi = new ProcessStartInfo(Path.Combine(binDir, "larp.exe"), args)
        {
            WorkingDirectory = root,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        using var proc = Process.Start(psi);
        if (proc == null) return null;
        var stdout = proc.StandardOutput.ReadToEndAsync();
        var stderr = proc.StandardError.ReadToEndAsync();
        var finished = await Task.Run(() => proc.WaitForExit(15000));
        if (!finished)
        {
            try { proc.Kill(true); } catch (InvalidOperationException) { }
            return null;
        }
        return Parse(await stdout + "\n" + await stderr, leaves);
    }

    /// <summary>Each leaf must appear exactly once as "name: ... shader heap N MiB". Returns the lowest N, or null.</summary>
    public static int? Parse(string output, IEnumerable<string> leaves)
    {
        int? min = null;
        foreach (var leaf in leaves)
        {
            int? mb = null;
            var hits = 0;
            foreach (var line in output.Split('\n'))
            {
                var colon = line.IndexOf(':');
                if (colon < 0 || !line[..colon].Trim().Equals(leaf, StringComparison.OrdinalIgnoreCase)) continue;
                var m = Regex.Match(line[(colon + 1)..], @"shader heap (\d+) MiB");
                if (!m.Success) continue;
                hits++;
                mb = int.Parse(m.Groups[1].Value);
            }
            if (hits != 1 || mb == null) return null;
            min = min == null ? mb : Math.Min(min.Value, mb.Value);
        }
        return min;
    }

    /// <summary>Sets the heap with administrator permission. False when the UAC prompt is declined or the command fails.</summary>
    public static async Task<bool> SetAsync(string root, string binDir)
    {
        var leaves = Leaves(binDir);
        var args = $"nv-profile --mb {TargetMb}" + string.Concat(leaves.Select(l => " --exe " + l));
        var psi = new ProcessStartInfo(Path.Combine(binDir, "larp.exe"), args)
        {
            WorkingDirectory = root,
            UseShellExecute = true,
            Verb = "runas",
            WindowStyle = ProcessWindowStyle.Normal,
        };
        try
        {
            using var proc = Process.Start(psi);
            if (proc == null) return false;
            return await Task.Run(() => proc.WaitForExit(30000) && proc.ExitCode == 0);
        }
        catch (Win32Exception)
        {
            return false;   // the UAC prompt was declined
        }
    }
}
