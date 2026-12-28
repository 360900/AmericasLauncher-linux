using System.Runtime.InteropServices;

namespace AmericasLauncher.Services;

// Controller state processing is independent of the WPF timer and the Windows input APIs.
public sealed partial class GamepadService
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

    private const int FirstRepeatMs = 400;
    private const int RepeatMs = 150;
    private ushort _lastButtons;
    private Nav? _held;
    private long _nextRepeat;

    internal void ResetInput(ushort buttons = 0)
    {
        _held = null;
        _lastButtons = buttons;
    }

    internal void ProcessInput(XInputGamepad pad, long now, ushort taps = 0)
    {
        int pressed = (pad.Buttons & ~_lastButtons) | taps;
        _lastButtons = pad.Buttons;

        // Use the last live direction, or a D-pad tap that ended between two polls.
        const ushort dpad = ButtonDpadUp | ButtonDpadDown | ButtonDpadLeft | ButtonDpadRight;
        if ((pad.Buttons & dpad) == 0) pad.Buttons |= (ushort)(taps & dpad);
        var direction = Direction(pad);
        if (direction == null) _held = null;
        else if ((pressed & (ButtonA | ButtonB | ButtonLeftShoulder | ButtonRightShoulder | ButtonStart)) != 0)
        {
            // Don't move the focus just before activating the highlighted control.
            _held = direction;
            _nextRepeat = now + FirstRepeatMs;
        }
        else if (direction != _held || now >= _nextRepeat)
        {
            _nextRepeat = now + (direction == _held ? RepeatMs : FirstRepeatMs);
            _held = direction;
            Navigate?.Invoke(direction.Value);
        }

        if ((pressed & ButtonA) != 0) Confirm?.Invoke();
        if ((pressed & ButtonB) != 0) Back?.Invoke();
        if ((pressed & ButtonLeftShoulder) != 0) PreviousTab?.Invoke();
        if ((pressed & ButtonRightShoulder) != 0) NextTab?.Invoke();
        if ((pressed & ButtonStart) != 0) StartPressed?.Invoke();
    }

    private Nav? Direction(XInputGamepad pad)
    {
        var buttons = pad.Buttons;
        Nav? vertical = (buttons & ButtonDpadUp) != 0 ? Nav.Up :
            (buttons & ButtonDpadDown) != 0 ? Nav.Down : null;
        Nav? horizontal = (buttons & ButtonDpadLeft) != 0 ? Nav.Left :
            (buttons & ButtonDpadRight) != 0 ? Nav.Right : null;
        if (vertical != null || horizontal != null)
            return horizontal == _held && horizontal != null ? horizontal : vertical ?? horizontal;

        // Use a lower release threshold and keep the previous axis near a diagonal.
        // This avoids repeatedly changing direction due to small fluctuations in stick position.
        int x = pad.ThumbLX, y = pad.ThumbLY;
        int ax = Math.Abs(x), ay = Math.Abs(y);
        const int engage = 15000, release = 9800, axisMargin = 5000;
        if (Math.Max(ax, ay) < (_held == null ? engage : release)) return null;
        bool useX = _held switch
        {
            Nav.Left or Nav.Right => ax + axisMargin >= ay,
            Nav.Up or Nav.Down => ax > ay + axisMargin,
            _ => ax > ay
        };
        if (useX) return x > 0 ? Nav.Right : Nav.Left;
        return y > 0 ? Nav.Up : Nav.Down;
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
}
