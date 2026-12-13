using System.Diagnostics;
using System.Runtime.InteropServices;
#if !AVALONIA
using System.Windows.Threading;
#endif

namespace AmericasLauncher.Services;

/// <summary>
/// Reads the first connected XInput controller (Xbox, and PlayStation pads when Steam Input or
/// DS4Windows exposes them as XInput) and turns it into launcher navigation events.
/// Events are raised on the UI thread.
/// </summary>
public sealed class GamepadService : IDisposable
{
    public enum Nav { Up, Down, Left, Right }

    public event Action<Nav>? Navigate;
    public event Action? Confirm;   // A
    public event Action? Back;      // B
    public event Action? PreviousTab;   // LB
    public event Action? NextTab;       // RB
    public event Action? StartPressed;  // Start (Quick Play)

    private const ushort ButtonDpadUp = 0x0001;
    private const ushort ButtonDpadDown = 0x0002;
    private const ushort ButtonDpadLeft = 0x0004;
    private const ushort ButtonDpadRight = 0x0008;
    private const ushort ButtonLeftShoulder = 0x0100;
    private const ushort ButtonRightShoulder = 0x0200;
    private const ushort ButtonA = 0x1000;
    private const ushort ButtonB = 0x2000;
    private const ushort ButtonStart = 0x0010;

    private const uint ErrorSuccess = 0;
    private const short StickDeadzone = 7849;   // XINPUT_GAMEPAD_LEFT_THUMB_DEADZONE
    private const int FirstRepeatMs = 400;
    private const int RepeatMs = 120;

    private readonly DispatcherTimer _timer;
    private readonly Func<bool> _canListen;
    private int _activeIndex = -1;
    private ushort _lastButtons;
    private readonly Repeater[] _repeaters = { new(), new(), new(), new() };   // Up, Down, Left, Right
    private bool _disposed;

    /// <param name="canListen">Checked every tick. False pauses input (no window focus, a game running, or the setting is off).</param>
    public GamepadService(Func<bool> canListen)
    {
        _canListen = canListen;
        // Controller polling is optional background work. Keep it below real mouse/keyboard input in the dispatcher queue.
        _timer = new DispatcherTimer(DispatcherPriority.Background) { Interval = ActiveRate };
        _timer.Tick += OnTick;
    }

    public void Start() => _timer.Start();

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
        _timer.Tick -= OnTick;
    }

    private void OnTick(object? sender, EventArgs e)
    {
        try
        {
            if (!TryReadPad(out var pad))
            {
                PollEvery(NoPadRate);
                ResetInput();
                return;
            }

            if (!_canListen())
            {
                // Keep the last state up to date, so a button held while paused does not fire on resume.
                _lastButtons = pad.Buttons;
                ResetInput();
                PollEvery(PausedRate);
                return;
            }
            PollEvery(ActiveRate);

            var now = DateTime.UtcNow;
            var buttons = pad.Buttons;
            var pressed = (buttons & ~_lastButtons);
            _lastButtons = buttons;

            // Left stick: dominant axis gives the direction; repeats while held.
            bool stickUp = false, stickDown = false, stickLeft = false, stickRight = false;
            int x = pad.ThumbLX, y = pad.ThumbLY;
            if (Math.Abs(x) > StickDeadzone || Math.Abs(y) > StickDeadzone)
            {
                if (Math.Abs(x) >= Math.Abs(y))
                {
                    stickRight = x > 0;
                    stickLeft = x < 0;
                }
                else
                {
                    stickUp = y > 0;
                    stickDown = y < 0;
                }
            }

            FireIfDue(_repeaters[0], (buttons & ButtonDpadUp) != 0 || stickUp, now, GamepadService.Nav.Up);
            FireIfDue(_repeaters[1], (buttons & ButtonDpadDown) != 0 || stickDown, now, GamepadService.Nav.Down);
            FireIfDue(_repeaters[2], (buttons & ButtonDpadLeft) != 0 || stickLeft, now, GamepadService.Nav.Left);
            FireIfDue(_repeaters[3], (buttons & ButtonDpadRight) != 0 || stickRight, now, GamepadService.Nav.Right);

            // Buttons fire once per press.
            if ((pressed & ButtonA) != 0) Confirm?.Invoke();
            if ((pressed & ButtonB) != 0) Back?.Invoke();
            if ((pressed & ButtonLeftShoulder) != 0) PreviousTab?.Invoke();
            if ((pressed & ButtonRightShoulder) != 0) NextTab?.Invoke();
            if ((pressed & ButtonStart) != 0) StartPressed?.Invoke();
        }
        catch (Exception ex)
        {
            // A failed poll must never take the launcher down.
            Debug.WriteLine($"Controller input: {ex.Message}");
        }
    }

    private void FireIfDue(Repeater repeater, bool down, DateTime now, Nav nav)
    {
        if (repeater.Update(down, now, FirstRepeatMs, RepeatMs))
            Navigate?.Invoke(nav);
    }

    private void ResetInput()
    {
        foreach (var r in _repeaters) r.Reset();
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
                var device = Directory.Exists("/dev/input")
                    ? Directory.GetFiles("/dev/input", "js*").OrderBy(f => f, StringComparer.Ordinal).FirstOrDefault()
                    : null;
                if (device != null)
                {
                    using var stream = new FileStream(device, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 1);
                    lock (_padLock) { _state = default; _connected = true; }
                    while (!_disposed)
                    {
                        stream.ReadExactly(buffer);
                        Apply(BitConverter.ToInt16(buffer, 4), (byte)(buffer[6] & 0x7F), buffer[7]);
                    }
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }   // unplugged, or no access
            lock (_padLock) { _state = default; _connected = false; }
            Thread.Sleep(2000);
        }
    }

    private void Apply(short value, byte type, byte number)
    {
        lock (_padLock)
        {
            if (type == 1)   // button
            {
                ushort bit = number switch
                {
                    0 => ButtonA, 1 => ButtonB, 4 => ButtonLeftShoulder, 5 => ButtonRightShoulder, 7 => ButtonStart,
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

        for (var i = 0; i < 4; i++)
        {
            if (XInputGetState((uint)i, out var state) == ErrorSuccess)
            {
                _activeIndex = i;
                pad = state.Gamepad;
                return true;
            }
        }
        return false;
    }
#endif

    /// <summary>Edge-triggered with a delay before repeating, for held directions.</summary>
    private sealed class Repeater
    {
        private bool _held;
        private DateTime _next;

        public bool Update(bool down, DateTime now, int firstMs, int repeatMs)
        {
            if (!down)
            {
                _held = false;
                return false;
            }
            if (!_held)
            {
                _held = true;
                _next = now.AddMilliseconds(firstMs);
                return true;
            }
            if (now < _next) return false;
            _next = now.AddMilliseconds(repeatMs);
            return true;
        }

        public void Reset() => _held = false;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct XInputGamepad
    {
        public ushort Buttons;
        public byte LeftTrigger;
        public byte RightTrigger;
        public short ThumbLX;
        public short ThumbLY;
        public short ThumbRX;
        public short ThumbRY;
    }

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
