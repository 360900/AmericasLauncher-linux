// SPDX-License-Identifier: GPL-2.0-only
using System.IO;

namespace AmericasLauncher.Services;

/// <summary>What went wrong with a game run, in words for the player, and what to do about it.</summary>
public sealed record RunProblem(string Title, string Fix);

/// <summary>
/// Reads one run's output and exit code and names the known problem, if there is one. The causes and fixes are the
/// ones the runners document (LarpCity's troubleshooting guide, the Larp-AMD, SandBar and Vodka READMEs and issues).
/// An unknown failure gives nothing: a wrong guess would send the player the wrong way.
/// </summary>
public sealed class RunDiagnosis(string? gameExe)
{
    private enum Sign { None, UnknownGameExe, DeviceLost, NoHostCopy, MissingShaders, UnsupportedGpu, PageFile, AgilitySdk }

    // A line of a runner's output that names the cause. The first one seen is kept: later errors usually follow from it.
    private static readonly (string Text, Sign Sign)[] Signs =
    {
        ("no table of the pieces' functions", Sign.UnknownGameExe),
        ("no host copy of the texture", Sign.NoHostCopy),
        ("no replacement shaders", Sign.MissingShaders),
        ("host device: unsupported GPU", Sign.UnsupportedGpu),
        ("no usable D3D12 device", Sign.UnsupportedGpu),
        ("memory allocation of", Sign.PageFile),
        ("os error 1455", Sign.PageFile),
        ("SM 0x65", Sign.AgilitySdk),
        ("0x887A0005", Sign.DeviceLost),
        ("0x887A0006", Sign.DeviceLost),
        ("0x887A0007", Sign.DeviceLost),
        ("DXGI_ERROR_DEVICE", Sign.DeviceLost),
    };

    private Sign _sign;
    private bool _amdDriver;

    public void Watch(string line)
    {
        if (!_amdDriver && line.Contains("amdxc64.dll", StringComparison.OrdinalIgnoreCase)) _amdDriver = true;
        if (_sign != Sign.None) return;
        foreach (var (text, sign) in Signs)
            if (line.Contains(text, StringComparison.OrdinalIgnoreCase))
            {
                _sign = sign;
                return;
            }
    }

    /// <summary>The problem of a run that ended with <paramref name="exitCode"/>; null for a normal exit or an unknown one.</summary>
    public RunProblem? Finish(int exitCode)
    {
        if (exitCode == 0) return null;
        if (OperatingSystem.IsLinux() && ForLinux(_sign) is { } linux) return linux;
        return _sign switch
        {
            Sign.UnknownGameExe => new("The runner does not recognise this game file",
                "In Settings, set Game Exe to game_scarlett_master.exe from your own game dump. A patched or modded " +
                "exe, a different game version, or the launcher's own exe will not work. If it is the right file, " +
                "update the runner's source and build it again."),
            Sign.NoHostCopy => new("The game ran on the wrong graphics card or out of video memory",
                "In Windows Graphics settings, set the runner's exe to High performance. Use Series S, and close " +
                "other programs that use the graphics card."),
            Sign.MissingShaders => new("Replacement shaders are missing",
                "The runner's files are incomplete. Install it again, or build it again, and keep the shader-replace " +
                "folder next to its exe."),
            Sign.UnsupportedGpu => new("This graphics card or driver is not supported",
                "A card with mesh shaders and Shader Model 6.6 is needed (RTX 20 or RX 6000 and newer). Update the " +
                "graphics driver. On a laptop, set the runner's exe to High performance in Windows Graphics settings."),
            Sign.PageFile => new("Windows ran out of memory",
                "Set the page file to \"System managed\" (the game needs about 11 GB of it), restart Windows, and " +
                "close other heavy programs."),
            Sign.AgilitySdk => new("The Direct3D runtime is too old",
                "Update Windows and the graphics driver. On Windows 10, press Install / Update or Build again so the " +
                "runner is built with the Direct3D Agility SDK."),
            Sign.DeviceLost => DeviceLost(),
            _ => FromExitCode(unchecked((uint)exitCode))
        };
    }

    // The same causes where the advice differs on Linux. There is no exit code to go by: Linux keeps only its low byte.
    private static RunProblem? ForLinux(Sign sign) => sign switch
    {
        Sign.NoHostCopy => new("The game ran on the wrong graphics card or out of video memory",
            "On a laptop, make the game use the dedicated card (NVIDIA: add __NV_PRIME_RENDER_OFFLOAD=1 to the runner's " +
            "launch options; AMD: DRI_PRIME=1). Use Series S, and close other programs that use the graphics card."),
        Sign.UnsupportedGpu => new("This graphics card or driver is not supported",
            "A card with mesh shaders and Shader Model 6.6 is needed (RTX 20 or RX 6000 and newer). Update the graphics " +
            "driver (Mesa or NVIDIA) and Proton."),
        Sign.PageFile => new("The game ran out of memory",
            "Close other heavy programs and add swap (a swap file of 16 GB or more, or zram). Use Series S."),
        Sign.AgilitySdk => new("The Direct3D runtime is too old",
            "Update the graphics driver and Proton, and press Install / Update or Build again."),
        _ => null
    };

    private static RunProblem DeviceLost() => new("The graphics driver reset (device removed)",
        "NVIDIA: raise the driver's shader heap (Vodka: Runtime, then NVIDIA profile; LarpCity: Game Settings, " +
        "Shader Heap). Use Series S on cards with 12 GB or less, update the graphics driver, and remove overclocks " +
        "and undervolts.");

    private RunProblem? FromExitCode(uint code) => code switch
    {
        0x887A0005 or 0x887A0006 or 0x887A0007 => DeviceLost(),
        0x80000003 => Assertion(),
        0xC0000005 when _amdDriver => new("The AMD graphics driver crashed",
            "Update the AMD driver and the runner, then delete the runner's shader cache (Settings, Storage) and " +
            "start again."),
        0xC0000005 => new("The game crashed (access violation)",
            "Update the runner, turn off mods, remove CPU and graphics overclocks, and try Series S. If it keeps " +
            "happening, send the runner's crashes.log to the runner's project."),
        0xC0000409 => new("The runner stopped itself (abort)",
            "The last error line in the log names the reason. Try Series S, turn off mods and update the runner."),
        0xC000001D => new("This processor is missing an instruction the runner uses",
            "The CPU needs AVX2. If you built the runner yourself, clear any RUSTFLAGS target-cpu=native setting " +
            "and build it again."),
        0xC0000135 => new("A Windows file the runner needs is missing",
            "Install the Microsoft Visual C++ 2015-2022 Redistributable (x64), then start again. Do not download " +
            "single DLL files from other sites."),
        0xCFFFFFFF => new("Windows closed the game because it stopped responding",
            "The first start builds shaders and can look frozen for tens of minutes. Let it finish, and do not " +
            "close the window."),
        _ => null
    };

    private RunProblem Assertion()
    {
        // LarpCity's guide: a dump without this file stops with an assertion after the title screen.
        var dir = Path.GetDirectoryName(gameExe ?? "");
        var texture = string.IsNullOrEmpty(dir) ? "" : Path.Combine(dir, "data", "ttdb", "graphics", "ttdb_graphics.ttpf");
        if (texture.Length > 0 && Directory.Exists(Path.Combine(dir!, "data")) && !File.Exists(texture))
            return new("A game file is missing",
                "Your game dump has no data\\ttdb\\graphics\\ttdb_graphics.ttpf. Copy the game files again; " +
                "incomplete dumps often leave out this folder.");
        return new("The game stopped itself (error 0x80000003)",
            "This comes from the game or the runner, not the launcher. Check that your game files are complete, " +
            "turn off mods, remove a custom resolution from the game settings, try Series S and update the runner. " +
            "The +0x number in the runner's crashes.log identifies the cause when you report it.");
    }
}
