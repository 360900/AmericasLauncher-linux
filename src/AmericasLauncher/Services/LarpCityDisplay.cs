// SPDX-License-Identifier: GPL-2.0-only
using System.Runtime.InteropServices;
using AmericasLauncher.Models;
using Windows.Win32;
using Windows.Win32.Devices.Display;
using Windows.Win32.Foundation;
using Windows.Win32.Graphics.Dxgi;
using Windows.Win32.Graphics.Dxgi.Common;
using Windows.Win32.Graphics.Gdi;
using Windows.Win32.UI.WindowsAndMessaging;
using static Windows.Win32.Devices.Display.DISPLAYCONFIG_DEVICE_INFO_TYPE;

namespace AmericasLauncher.Services;

internal sealed record LarpCityDisplay(string Id, string Device, string Name, bool DefaultOutput, bool Active,
    bool? Supported, int? PeakNits, int? WhiteNits, RECT Bounds)
{
    public static List<LarpCityDisplay> Connected()
    {
        var displays = new List<LarpCityDisplay>();
        if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 10240)) return displays;
        IDXGIFactory1? factory = null;
        try
        {
            if (PInvoke.CreateDXGIFactory1(out factory).Failed || factory == null) return displays;
            for (uint a = 0; factory.EnumAdapters1(a, out var adapter).Succeeded; a++)
            {
                try
                {
                    for (uint o = 0; adapter.EnumOutputs(o, out var output).Succeeded; o++)
                    {
                        try
                        {
                            if (output is not IDXGIOutput6 hdr) continue;
                            var desc = hdr.GetDesc1();
                            if (!desc.AttachedToDesktop) continue;
                            var device = desc.DeviceName.ToString();
                            var (id, name, supported, white) = TargetInfo(device);
                            var active = desc.ColorSpace == DXGI_COLOR_SPACE_TYPE.DXGI_COLOR_SPACE_RGB_FULL_G2084_NONE_P2020;
                            var peak = desc.MaxLuminance;
                            displays.Add(new(id, device, name, a == 0 && o == 0, active, supported,
                                active && float.IsFinite(peak) && peak is > 0 and <= 10000 ? (int)Math.Round(peak) : null,
                                active ? white : null, desc.DesktopCoordinates));
                        }
                        finally { Marshal.ReleaseComObject(output); }
                    }
                }
                finally { Marshal.ReleaseComObject(adapter); }
            }
        }
        catch (Exception ex) when (ex is COMException or InvalidCastException or DllNotFoundException or EntryPointNotFoundException) { }
        finally { if (factory != null) Marshal.ReleaseComObject(factory); }
        return displays;
    }

    public static LarpCityMonitorSelection Select(List<LarpCityDisplay> displays, LarpCityHdr? hdr)
    {
        var runner = displays.Find(d => d.DefaultOutput);
        var target = displays.Find(d => string.Equals(d.Id, hdr?.MonitorId, StringComparison.OrdinalIgnoreCase));
        string? fallback = null;
        if (!string.IsNullOrEmpty(hdr?.MonitorId) && target == null)
        {
            var saved = string.IsNullOrWhiteSpace(hdr.MonitorName) ? "The saved game monitor" : hdr.MonitorName;
            var output = runner == null ? "the runner default" : $"{runner.Name} (runner default)";
            fallback = $"{saved} is unavailable. Using {output} until it reconnects.";
        }
        return new(target, runner, fallback);
    }

    public bool PlaceWindow(IntPtr handle)
    {
        var hwnd = new HWND(handle);
        Span<char> name = stackalloc char[64];
        var length = PInvoke.GetClassName(hwnd, name);
        // LarpCity presents into the title's window when available, or its own "larp" window as a fallback.
        var windowClass = name[..length];
        if (!(windowClass.SequenceEqual("sgaWindowClass") || windowClass.SequenceEqual("larp"))
            || !PInvoke.GetWindowRect(hwnd, out var rect)) return false;
        var source = new MONITORINFO { cbSize = (uint)Marshal.SizeOf<MONITORINFO>() };
        if (!PInvoke.GetMonitorInfo(PInvoke.MonitorFromWindow(hwnd, MONITOR_FROM_FLAGS.MONITOR_DEFAULTTONEAREST), ref source)) return false;
        if (source.rcMonitor.Equals(Bounds)) return true;
        var width = rect.right - rect.left;
        var height = rect.bottom - rect.top;
        var targetWidth = Bounds.right - Bounds.left;
        var targetHeight = Bounds.bottom - Bounds.top;
        // Borderless LarpCity windows may be one pixel short for desktop composition.
        var trim = source.rcMonitor.bottom - rect.bottom;
        if (rect.left == source.rcMonitor.left && rect.right == source.rcMonitor.right && rect.top == source.rcMonitor.top && trim is 0 or 1)
        {
            width = targetWidth;
            height = targetHeight - trim;
        }
        if (!PInvoke.SetWindowPos(hwnd, default, Bounds.left + Math.Max(0, (targetWidth - width) / 2),
            Bounds.top + Math.Max(0, (targetHeight - height) / 2), width, height,
            SET_WINDOW_POS_FLAGS.SWP_NOACTIVATE | SET_WINDOW_POS_FLAGS.SWP_NOZORDER)) return false;
        return PInvoke.GetMonitorInfo(PInvoke.MonitorFromWindow(hwnd, MONITOR_FROM_FLAGS.MONITOR_DEFAULTTONEAREST), ref source)
            && source.rcMonitor.Equals(Bounds);
    }

    private static unsafe (string Id, string Name, bool? Supported, int? White) TargetInfo(string device)
    {
        const QUERY_DISPLAY_CONFIG_FLAGS flags = QUERY_DISPLAY_CONFIG_FLAGS.QDC_ONLY_ACTIVE_PATHS;
        if (PInvoke.GetDisplayConfigBufferSizes(flags, out var pathCount, out var modeCount) != 0) return (device, device, null, null);
        var paths = new DISPLAYCONFIG_PATH_INFO[pathCount];
        var modes = new DISPLAYCONFIG_MODE_INFO[modeCount];
        if (PInvoke.QueryDisplayConfig(flags, ref pathCount, paths, ref modeCount, modes) != 0) return (device, device, null, null);
        for (int i = 0; i < pathCount; i++)
        {
            var path = paths[i];
            var source = new DISPLAYCONFIG_SOURCE_DEVICE_NAME { header = Header<DISPLAYCONFIG_SOURCE_DEVICE_NAME>(
                DISPLAYCONFIG_DEVICE_INFO_GET_SOURCE_NAME, path.sourceInfo.adapterId, path.sourceInfo.id) };
            if (PInvoke.DisplayConfigGetDeviceInfo(ref source.header) != 0 ||
                !device.Equals(source.viewGdiDeviceName.ToString(), StringComparison.OrdinalIgnoreCase)) continue;
            var target = path.targetInfo;
            var name = new DISPLAYCONFIG_TARGET_DEVICE_NAME { header = Header<DISPLAYCONFIG_TARGET_DEVICE_NAME>(
                DISPLAYCONFIG_DEVICE_INFO_GET_TARGET_NAME, target.adapterId, target.id) };
            var color = new DISPLAYCONFIG_GET_ADVANCED_COLOR_INFO_2 { header = Header<DISPLAYCONFIG_GET_ADVANCED_COLOR_INFO_2>(
                DISPLAYCONFIG_DEVICE_INFO_GET_ADVANCED_COLOR_INFO_2, target.adapterId, target.id) };
            var white = new DISPLAYCONFIG_SDR_WHITE_LEVEL { header = Header<DISPLAYCONFIG_SDR_WHITE_LEVEL>(
                DISPLAYCONFIG_DEVICE_INFO_GET_SDR_WHITE_LEVEL, target.adapterId, target.id) };
            var label = PInvoke.DisplayConfigGetDeviceInfo(ref name.header) == 0 ? name.monitorFriendlyDeviceName.ToString() : "";
            bool? supported = PInvoke.DisplayConfigGetDeviceInfo(ref color.header) == 0 ? color.highDynamicRangeSupported : null;
            // Windows expresses reference white in thousandths of 80 nits.
            int? nits = PInvoke.DisplayConfigGetDeviceInfo(ref white.header) == 0 && white.SDRWhiteLevel > 0
                ? (int)Math.Round(white.SDRWhiteLevel * 0.08) : null;
            var pathId = name.monitorDevicePath.ToString();
            return (pathId.Length > 0 ? pathId : device, label.Length > 0 ? label : device, supported, nits);
        }
        return (device, device, null, null);
    }

    private static unsafe DISPLAYCONFIG_DEVICE_INFO_HEADER Header<T>(DISPLAYCONFIG_DEVICE_INFO_TYPE type, LUID adapter, uint id)
        where T : unmanaged => new() { type = type, size = (uint)sizeof(T), adapterId = adapter, id = id };
}

internal sealed record LarpCityMonitorSelection(LarpCityDisplay? Target, LarpCityDisplay? RunnerDefault, string? FallbackNotice)
{
    public LarpCityDisplay? Effective => Target ?? RunnerDefault;

    // v1.3.0 checks adapter 0, output 0 before it considers the luminance overrides.
    public string? HdrNotice => Target is { Active: true } && RunnerDefault is { Active: false }
        ? $"LarpCity v1.3.0 falls back to SDR while Windows HDR is off on its first output ({RunnerDefault.Name})."
        : null;
}
