using System.Diagnostics;
using System.Runtime.InteropServices;
#if AVALONIA
using System.Text;
#endif
#if !AVALONIA
using System.Windows.Threading;
#endif

namespace AmericasLauncher.Services;

/// <summary>
/// Reads the connected controller and turns it into launcher navigation events: on Windows the first XInput
/// slot (Xbox, and PlayStation pads when Steam Input or DS4Windows exposes them as XInput), on Linux the
/// first /dev/input/js* that works as a pad.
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
    // A background thread keeps the newest state; the timer above reads it as XInput's would be. Keys and their
    // radio dongles offer a joystick too, with the axes parked at an end stop — read as a held stick, which
    // steered the pages by itself — so the pad is picked among the devices, not taken as the first one.
    private readonly object _padLock = new();
    private XInputGamepad _state;
    private bool _connected;
    private Thread? _reader;
    private string _told = "";   // the last controller report written to the console; written again only when it changes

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
            FileStream? stream = null;
            try
            {
                var (opened, report) = OpenPad(buffer);
                stream = opened;
                Tell(report);
                if (stream != null)
                {
                    lock (_padLock) { _connected = true; }
                    while (!_disposed)
                    {
                        stream.ReadExactly(buffer);
                        // Ignore synthetic JS_EVENT_INIT (0x80) events so resting axes/triggers don't trigger navigation on open.
                        if ((buffer[6] & 0x80) != 0) continue;
                        Apply(BitConverter.ToInt16(buffer, 4), buffer[6], buffer[7]);
                    }
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)   // the pad went away, or no access
            {
                Tell("the pad went away; looking again");
            }
            lock (_padLock) { _state = default; _connected = false; }
            stream?.Dispose();
            Thread.Sleep(2000);
        }
    }

    /// <summary>
    /// Opens the first /dev/input/js* that works as the pad this service listens to. A keyboard dongle or a
    /// virtual pointer offers a joystick too, but parks its axes at an end stop, which read as a held stick
    /// and steered the pages by themselves (#62). The pad the launcher can steer with has a left stick
    /// in axes 0 and 1 and the buttons through Start (7), resting inside the deadzone; the state every
    /// device reports when it is opened tells the resting axes. Returns the opened device and the report
    /// for the console.
    /// </summary>
    private (FileStream?, string) OpenPad(byte[] buffer)
    {
        if (!Directory.Exists("/dev/input")) return (null, "no pad: there is no /dev/input");
        var skipped = new List<string>();
        foreach (var path in Directory.GetFiles("/dev/input", "js*").OrderBy(f => f, StringComparer.Ordinal))
        {
            if (!HasPadButtons(path))
            {
                skipped.Add($"{Path.GetFileName(path)}: no joystick or gamepad buttons");
                continue;
            }
            FileStream? stream = null;
            try
            {
                stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 1);
                var fd = (int)stream.SafeFileHandle.DangerousGetHandle();
                if (ioctl(fd, Jsiocgaxes, out var axes) != 0 || ioctl(fd, Jsiocgbuttons, out var buttons) != 0)
                {
                    skipped.Add($"{Label(path, fd)} tells no joystick counts");
                }
                else
                {
                    // The startup burst: one event per axis and button, carrying the resting values. The device
                    // makes them as they are read, so exactly this many never wait for input.
                    short leftX = 0, leftY = 0, hatX = 0, hatY = 0;
                    for (var i = 0; i < axes + buttons; i++)
                    {
                        stream.ReadExactly(buffer);
                        var value = BitConverter.ToInt16(buffer, 4);
                        var type = (byte)(buffer[6] & 0x7F);
                        Apply(value, type, buffer[7]);
                        if (type == 2 && buffer[7] == 0) leftX = value;
                        else if (type == 2 && buffer[7] == 1) leftY = value;
                        else if (type == 2 && buffer[7] == 6) hatX = value;
                        else if (type == 2 && buffer[7] == 7) hatY = value;
                    }
                    if (!WorksAsAPad(axes, buttons, leftX, leftY, hatX, hatY))
                        skipped.Add(axes < 2 || buttons < 8
                            ? $"{Label(path, fd)}: {axes} axes and {buttons} buttons, not a pad's inputs"
                            : $"{Label(path, fd)}: the inputs rest parked (left stick {leftX}, {leftY}"
                              + (axes >= 8 ? $", d-pad {hatX}, {hatY})" : ")"));
                    else
                        return (stream, Label(path, fd));
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                skipped.Add($"{Path.GetFileName(path)}: unreadable");
            }
            // Not a pad, or it went away while it was probed: its state must not leak into the next one.
            stream?.Dispose();
            lock (_padLock) { _state = default; }
        }
        return (null, "no pad: " + (skipped.Count > 0 ? string.Join("; ", skipped) : "/dev/input has no js* devices"));
    }

    private static bool HasPadButtons(string path)
    {
        try
        {
            var caps = File.ReadAllText($"/sys/class/input/{Path.GetFileName(path)}/device/capabilities/key")
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);
            // Linux input_event_codes: BTN_JOYSTICK (0x120 = bit 32) and BTN_GAMEPAD (0x130 = bit 48) live in word[^5].
            return caps.Length >= 5 && ulong.TryParse(caps[^5], System.Globalization.NumberStyles.HexNumber, null, out var word)
                && (word & ((1UL << 32) | (1UL << 48))) != 0;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return false; }
    }

    /// <summary>Whether the inputs and the resting axes fit the pad this service listens to: a left stick in axes 0 and 1, the buttons through Start (7), the stick resting inside the deadzone, and the d-pad axes, when the device has them, not parked either.</summary>
    internal static bool WorksAsAPad(int axes, int buttons, int leftX, int leftY, int hatX, int hatY) =>
        axes >= 2 && buttons >= 8
        && Math.Abs(leftX) <= StickDeadzone && Math.Abs(leftY) <= StickDeadzone
        && (axes < 8 || (Math.Abs(hatX) <= DpadRange && Math.Abs(hatY) <= DpadRange));

    /// <summary>The device for the console: js1 '8BitDo Ultimate 2 Wireless Controller', or js1 when it has no name.</summary>
    private string Label(string path, int fd)
    {
        var name = new StringBuilder(128);
        var told = ioctl(fd, Jsiocgname, name) > 0 ? name.ToString() : "";
        return told == "" ? Path.GetFileName(path) : $"{Path.GetFileName(path)} '{told}'";
    }

    /// <summary>Writes a report on the controller to the console, again only when it changes, so the scan every 2 s stays quiet.</summary>
    private void Tell(string report)
    {
        if (report == _told) return;
        _told = report;
        Console.Error.WriteLine("controller: " + report);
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
        if (value < -DpadRange) buttons |= negative;
        else if (value > DpadRange) buttons |= positive;
        _state.Buttons = buttons;
    }

    // The joystick driver's queries (linux/joystick.h): how many axes and buttons a device has, and its name.
    private const uint Jsiocgaxes = 0x80016a11;      // _IOR('j', 0x11, __u8)
    private const uint Jsiocgbuttons = 0x80016a12;   // _IOR('j', 0x12, __u8)
    private const uint Jsiocgname = 0x80806a13;      // _IOC(_IOC_READ, 'j', 0x13, 128)
    private const short StickDeadzone = 7849;   // XInput's left stick deadzone
    private const short DpadRange = 16000;   // where the d-pad's axes read as pressed

    [DllImport("libc", SetLastError = true)]
    private static extern int ioctl(int fd, uint request, out byte value);

    [DllImport("libc", SetLastError = true, CharSet = CharSet.Ansi)]
    private static extern int ioctl(int fd, uint request, StringBuilder name);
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
