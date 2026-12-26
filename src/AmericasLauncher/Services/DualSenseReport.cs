namespace AmericasLauncher.Services;

// Normalize only the controls used for launcher navigation to the XInput layout.
internal sealed class DualSenseReport
{
    internal GamepadService.XInputGamepad Pad { get; private set; }
    private ushort _presses;

    // HID reports can arrive several times between two timer ticks. Preserve even a short
    // press followed by a release, but use the latest stick position for navigation.
    internal bool Update(ReadOnlySpan<byte> report)
    {
        if (!TryDecode(report, out var buttons, out var x, out var y)) return false;
        _presses |= (ushort)(buttons & ~Pad.Buttons);
        Pad = new() { Buttons = buttons, ThumbLX = x, ThumbLY = y };
        return true;
    }

    internal ushort TakePresses()
    {
        var presses = _presses;
        _presses = 0;
        return presses;
    }

    internal static bool Supports(uint vendor, uint product) =>
        vendor == 0x054c && product is 0x0ce6 or 0x0df2; // Sony DualSense / Edge

    internal static bool TryDecode(ReadOnlySpan<byte> report, out ushort buttons, out short x, out short y)
    {
        buttons = 0;
        x = y = 0;
        if (report.IsEmpty) return false;

        // Bluetooth starts in simple mode. Windows may pad it to the full report size.
        // Another application can enable enhanced Bluetooth mode while connected.
        var (stick, face) = (report[0], report.Length) switch
        {
            (0x01, 64) => (1, 8),       // USB
            (0x01, 10 or 78) => (1, 5), // Bluetooth simple
            (0x31, 78) => (2, 9),       // Bluetooth enhanced
            _ => (0, 0)
        };
        if (stick == 0) return false;

        x = (short)(report[stick] * 257 - 32768);
        y = (short)(32767 - report[stick + 1] * 257);
        buttons = (ushort)((report[face] & 15) switch
        {
            0 => 1, 1 => 9, 2 => 8, 3 => 10, // N, NE, E, SE
            4 => 2, 5 => 6, 6 => 4, 7 => 5,  // S, SW, W, NW
            _ => 0
        });
        if ((report[face] & 0x20) != 0) buttons |= 0x1000; // Cross
        if ((report[face] & 0x40) != 0) buttons |= 0x2000; // Circle
        if ((report[face + 1] & 1) != 0) buttons |= 0x0100; // L1
        if ((report[face + 1] & 2) != 0) buttons |= 0x0200; // R1
        if ((report[face + 1] & 0x20) != 0) buttons |= 0x0010; // Options
        return true;
    }
}
