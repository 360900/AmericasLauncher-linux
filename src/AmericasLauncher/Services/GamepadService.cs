using System.Diagnostics;
using System.Runtime.InteropServices;
#if !AVALONIA
using System.Windows.Threading;
#endif

namespace AmericasLauncher.Services;

/// <summary>
/// Prefer XInput (including virtual pads), falling back to native DualSense reports.
/// Events are raised on the UI thread.
/// </summary>
public sealed partial class GamepadService : IDisposable
{
    private const uint ErrorSuccess = 0;

    private readonly DispatcherTimer _timer;
    private readonly Func<bool> _canListen;
#if !AVALONIA
    private DualSenseInput? _dualSense;
    private long _nextScan;
#endif
    private int _activeIndex = -1;
    private bool _disposed;

    /// <param name="canListen">Checked every tick. False pauses input (no window focus, a game running, or the setting is off).</param>
    public GamepadService(Func<bool> canListen)
    {
        _canListen = canListen;
        // Controller polling is optional background work. Keep it below real mouse/keyboard input in the dispatcher queue.
        _timer = new DispatcherTimer(DispatcherPriority.Background) { Interval = ActiveRate };
        _timer.Tick += OnTick;
    }

#if AVALONIA
    public void Start() => _timer.Start();
#else
    public void Start(System.Windows.Interop.HwndSource source)
    {
        _dualSense = new DualSenseInput(source, () => PollEvery(ActiveRate));
        _timer.Start();
    }
#endif

    // 60 polls a second only while a pad can steer the launcher. Without a pad, or with a game in front, it looks
    // rarely: XInput is slow to answer for an empty slot, and the game needs the processor.
    private static readonly TimeSpan ActiveRate = TimeSpan.FromMilliseconds(16);
    private static readonly TimeSpan PausedRate = TimeSpan.FromMilliseconds(250);
    private static readonly TimeSpan NoPadRate = TimeSpan.FromSeconds(2);

    private void PollEvery(TimeSpan rate)
    {
        if (_timer.Interval != rate) _timer.Interval = rate;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _timer.Stop();
#if !AVALONIA
        _dualSense?.Dispose();
#endif
        _timer.Tick -= OnTick;
    }

    private void OnTick(object? sender, EventArgs e)
    {
        try
        {
#if !AVALONIA
            // Always drain the native buffer, even while a virtual XInput pad takes priority.
            ushort taps = _dualSense?.TakePresses() ?? 0;
#else
            ushort taps = 0;
#endif
            if (!TryReadPad(out var pad))
            {
                PollEvery(NoPadRate);
                ResetInput();
                return;
            }

            if (!_canListen())
            {
                // A button held while paused must not fire on resume.
                ResetInput(pad.Buttons);
                PollEvery(PausedRate);
                return;
            }
            PollEvery(ActiveRate);
            ProcessInput(pad, Environment.TickCount64, _activeIndex < 0 ? taps : (ushort)0);
        }
        catch (Exception ex)
        {
            // A failed poll must never take the launcher down.
            Debug.WriteLine($"Controller input: {ex.Message}");
        }
    }

#if AVALONIA
    // Linux: the kernel's joystick interface (/dev/input/js*), in the layout the xpad and PlayStation drivers use.
    // A background thread keeps the newest state; the timer above reads it as XInput's would be.
    private readonly object _padLock = new();
    private XInputGamepad _state;
    private bool _connected;
    private Thread? _reader;

    private bool TryReadPad(out XInputGamepad pad)
    {
        if (_reader == null)
        {
            _reader = new Thread(ReadDevices) { IsBackground = true, Name = "controller" };
            _reader.Start();
        }
        lock (_padLock) { pad = _state; return _connected; }
    }

    private void ReadDevices()
    {
        var buffer = new byte[8];   // struct js_event: u32 time, s16 value, u8 type, u8 number
        while (!_disposed)
        {
            try
            {
                var device = FindGamepadDevice();
                if (device != null)
                {
                    using var stream = new FileStream(device, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 1);
                    lock (_padLock) { _state = default; _connected = true; }
                    while (!_disposed)
                    {
                        stream.ReadExactly(buffer);
                        // Ignore synthetic JS_EVENT_INIT (0x80) events so resting axes/triggers don't trigger navigation on open.
                        if ((buffer[6] & 0x80) != 0) continue;
                        Apply(BitConverter.ToInt16(buffer, 4), buffer[6], buffer[7]);
                    }
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }   // unplugged, or no access
            lock (_padLock) { _state = default; _connected = false; }
            Thread.Sleep(2000);
        }
    }

    private static string? FindGamepadDevice()
    {
        if (!Directory.Exists("/dev/input")) return null;
        foreach (var path in Directory.GetFiles("/dev/input", "js*").OrderBy(f => f, StringComparer.Ordinal))
        {
            var dev = Path.GetFileName(path);
            var sys = $"/sys/class/input/{dev}/device";
            try
            {
                var caps = File.ReadAllText(Path.Combine(sys, "capabilities", "key"))
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries);
                // Linux input_event_codes: BTN_JOYSTICK (0x120 = bit 32) and BTN_GAMEPAD (0x130 = bit 48) live in word[^5].
                if (caps.Length >= 5 && ulong.TryParse(caps[^5], System.Globalization.NumberStyles.HexNumber, null, out var word)
                    && (word & ((1UL << 32) | (1UL << 48))) != 0)
                    return path;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
        return null;
    }

    private void Apply(short value, byte type, byte number)
    {
        lock (_padLock)
        {
            if (type == 1)   // button
            {
                ushort bit = number switch
                {
                    0 => ButtonA, 1 => ButtonB, 4 => ButtonLeftShoulder, 5 => ButtonRightShoulder, 7 or 9 => ButtonStart,
                    _ => (ushort)0
                };
                _state.Buttons = value != 0 ? (ushort)(_state.Buttons | bit) : (ushort)(_state.Buttons & ~bit);
            }
            else if (type == 2)   // axis; down is positive here, up is positive in XInput
            {
                if (number == 0) _state.ThumbLX = value;
                else if (number == 1) _state.ThumbLY = (short)Math.Clamp(-value, short.MinValue, short.MaxValue);
                else if (number == 6) SetPair(ButtonDpadLeft, ButtonDpadRight, value);
                else if (number == 7) SetPair(ButtonDpadUp, ButtonDpadDown, value);
            }
        }
    }

    private void SetPair(ushort negative, ushort positive, short value)
    {
        var buttons = (ushort)(_state.Buttons & ~(negative | positive));
        if (value < -16000) buttons |= negative;
        else if (value > 16000) buttons |= positive;
        _state.Buttons = buttons;
    }
#else
    /// <summary>Reads the connected pad. Looks for a controller only when none is known yet.</summary>
    private bool TryReadPad(out XInputGamepad pad)
    {
        pad = default;
        if (_activeIndex >= 0)
        {
            if (XInputGetState((uint)_activeIndex, out var state) == ErrorSuccess)
            {
                pad = state.Gamepad;
                return true;
            }
            _activeIndex = -1;   // unplugged
        }

        // Avoid probing four empty XInput slots every frame while using a DualSense.
        if (Environment.TickCount64 < _nextScan)
            return _dualSense != null && _dualSense.TryRead(out pad);

        for (var i = 0; i < 4; i++)
        {
            if (XInputGetState((uint)i, out var state) == ErrorSuccess)
            {
                _activeIndex = i;
                pad = state.Gamepad;
                return true;
            }
        }
        _nextScan = Environment.TickCount64 + (long)NoPadRate.TotalMilliseconds;
        return _dualSense != null && _dualSense.TryRead(out pad);
    }
#endif

#if !AVALONIA
    [StructLayout(LayoutKind.Sequential)]
    private struct XInputState
    {
        public uint PacketNumber;
        public XInputGamepad Gamepad;
    }

    [DllImport("xinput1_4.dll", EntryPoint = "XInputGetState")]
    private static extern uint XInputGetState(uint dwUserIndex, out XInputState pState);
#endif
}
