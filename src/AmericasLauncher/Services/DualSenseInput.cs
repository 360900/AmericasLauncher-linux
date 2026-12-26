#if !AVALONIA
using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace AmericasLauncher.Services;

/// <summary>Foreground gamepad reports, including while a launcher dialog has focus.</summary>
internal sealed class DualSenseInput : IDisposable
{
    private const int WmInput = 0xff, WmDeviceChange = 0xfe;
    private const uint RidInput = 0x10000003, RidiDeviceInfo = 0x2000000b;
    private const uint DeviceNotify = 0x2000, Remove = 1;
    private readonly HwndSource _source;
    private readonly Action _wake;
    private readonly bool _registered;
    private readonly Dictionary<nint, bool> _devices = new();
    private nint _active;
    private readonly DualSenseReport _report = new();
    private long _lastReport;

    public DualSenseInput(HwndSource source, Action wake)
    {
        _source = source;
        _wake = wake;
        _registered = RegisterRawInputDevices(new Registration(DeviceNotify, source.Handle), 1, (uint)Marshal.SizeOf<Registration>());
        if (_registered)
            source.AddHook(OnMessage);
    }

    public void Dispose()
    {
        if (!_registered) return;
        if (!_source.IsDisposed) _source.RemoveHook(OnMessage);
        RegisterRawInputDevices(new Registration(Remove, 0), 1, (uint)Marshal.SizeOf<Registration>());
    }

    public ushort TakePresses() => _report.TakePresses();

    public bool TryRead(out GamepadService.XInputGamepad pad)
    {
        pad = _report.Pad;
        // Foreground reports stop on focus loss. Never keep repeating a stale direction.
        if (Environment.TickCount64 - _lastReport > 250) _active = 0;
        return _active != 0;
    }

    private unsafe nint OnMessage(nint hwnd, int message, nint wParam, nint lParam, ref bool handled)
    {
        if (message == WmDeviceChange)
        {
            _devices.Remove(lParam);
            if (_active == lParam)
            {
                _active = 0;
                _report.TakePresses();
            }
        }
        if (message != WmInput) return 0;

        // RAWINPUTHEADER, followed by RAWHID (report size, count, then packed reports).
        const int capacity = 4096;
        byte* buffer = stackalloc byte[capacity];
        uint size = capacity;
        uint header = (uint)sizeof(Header);
        uint read = GetRawInputData(lParam, RidInput, buffer, ref size, header);
        if (read > capacity || read < header + 8) return 0;
        var input = *(Header*)buffer;
        if (input.Type != 2 || (_active != 0 && _active != input.Device)) return 0;
        if (!_devices.TryGetValue(input.Device, out bool supported))
        {
            uint length = 32; // RID_DEVICE_INFO, including its largest union member (keyboard)
            uint* info = stackalloc uint[8];
            info[0] = length;
            if (GetRawInputDeviceInfoW(input.Device, RidiDeviceInfo, info, ref length) != 32) return 0;
            _devices[input.Device] = supported = DualSenseReport.Supports(info[2], info[3]);
        }
        if (!supported) return 0;

        uint* hid = (uint*)(buffer + header);
        uint stride = hid[0], count = hid[1];
        if (stride == 0 || count == 0 || count > (read - header - 8) / stride) return 0;
        for (uint i = 0; i < count; i++)
        {
            var data = new ReadOnlySpan<byte>(buffer + header + 8 + i * stride, (int)stride);
            if (!_report.Update(data)) continue;
            if (_active == 0) _wake();
            _active = input.Device;
            _lastReport = Environment.TickCount64;
        }
        return 0; // Leave WM_INPUT cleanup to DefWindowProc.
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Registration(uint flags, nint target)
    {
        public ushort Page = 1, Usage = 5; // Generic Desktop / Game Pad
        public uint Flags = flags;
        public nint Target = target;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Header
    {
        public uint Type, Size;
        public nint Device, WParam;
    }

    [DllImport("user32.dll")]
    private static extern bool RegisterRawInputDevices(in Registration device, uint count, uint size);

    [DllImport("user32.dll")]
    private static extern unsafe uint GetRawInputData(nint handle, uint command, byte* data, ref uint size, uint header);

    [DllImport("user32.dll", ExactSpelling = true)]
    private static extern unsafe uint GetRawInputDeviceInfoW(nint device, uint command, uint* data, ref uint size);
}
#endif
