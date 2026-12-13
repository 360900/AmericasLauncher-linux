// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

/// <summary>
/// The Windows build reads the connected monitors and their HDR levels through Win32; there is no such list here,
/// so Larpcity's monitor and HDR choices stay on Auto and no game window is moved.
/// </summary>
internal sealed record LarpCityDisplay(string Id, string Device, string Name, bool DefaultOutput, bool Active,
    bool? Supported, int? PeakNits, int? WhiteNits)
{
    public static List<LarpCityDisplay> Connected() => [];

    public static LarpCityMonitorSelection Select(List<LarpCityDisplay> displays, LarpCityHdr? hdr)
    {
        var runner = displays.Find(d => d.DefaultOutput);
        var target = displays.Find(d => string.Equals(d.Id, hdr?.MonitorId, StringComparison.OrdinalIgnoreCase));
        return new(target, runner, null);
    }

    public bool PlaceWindow(IntPtr handle) => false;
}

internal sealed record LarpCityMonitorSelection(LarpCityDisplay? Target, LarpCityDisplay? RunnerDefault, string? FallbackNotice)
{
    public LarpCityDisplay? Effective => Target ?? RunnerDefault;
    public string? HdrNotice => null;
}
