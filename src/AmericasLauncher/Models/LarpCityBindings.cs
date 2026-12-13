// SPDX-License-Identifier: GPL-2.0-only
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using AmericasLauncher.Services;

namespace AmericasLauncher.Models;

// The controls.ini identifiers name Xbox buttons. The labels describe the actions in the game's default pad layout.
internal sealed record LarpCityBinding(string Key, string Label, string Modern, string Classic, params string[] Aliases)
{
    public string LegacyClassic { get; init; } = Classic;
    public string ClassicFor(bool updatedFlightBindings) => updatedFlightBindings ? Classic : LegacyClassic;
}

internal sealed class LarpCityBindings
{
    internal static readonly LarpCityBinding[] Actions =
    [
        new("move_up", "Move forward / Gas", "W", "W", "moveup"),
        new("move_down", "Move backward / Brake", "S", "S", "movedown"),
        new("move_left", "Move left / Steer left", "A", "A", "moveleft"),
        new("move_right", "Move right / Steer right", "D", "D", "moveright"),
        new("sprint", "Jump / Confirm (A)", "Shift", "SPACE", "a"),
        new("jump", "Melee (X)", "Space", "B", "x"),
        new("reload", "Crouch / Back (B)", "R", "CTRL", "b"),
        new("enter_vehicle", "Enter / Hijack (Y)", "F", "F, E", "y"),
        new("interact", "Interact (D-pad Right)", "E", "none"),
        new("weapon_wheel", "Weapon wheel (LB)", "Tab", "TAB", "lb"),
        new("cover", "Cover / Next inventory (RB)", "Q", "Q, MOUSE3", "rb"),
        new("crouch", "Sprint / Horn (LS)", "Ctrl", "SHIFT", "ls"),
        new("look_behind", "Look behind (RS)", "C", "C", "rs"),
        new("focus", "Focus / Special (LS+RS)", "CapsLock", "CAPSLOCK"),
        new("menu", "Pause / Menu (Start)", "Esc", "ESC", "start"),
        new("view", "Camera / View (Back)", "V", "V, M", "back", "select"),
        new("dpad_up", "D-pad Up (Phone)", "Up", "UP, T", "dpadup"),
        new("dpad_down", "D-pad Down", "Down", "DOWN", "dpaddown"),
        new("dpad_left", "D-pad Left", "Left", "LEFT", "dpadleft"),
        new("dpad_right", "D-pad Right", "Right", "RIGHT", "dpadright"),
        new("shoot_key", "Shoot fallback (RT)", "X", "X", "rt"),
        new("aim_key", "Aim fallback (LT)", "Z", "Z", "lt"),
        new("handbrake", "Driving handbrake (A)", "Space", "SPACE"),
        new("right_stick_mouse", "Mouse -> Right stick", "Alt", "ALT", "rightstickmouse"),
        new("walk", "Walk (hold)", "none", "G"),
        new("horn", "Horn (in vehicle)", "none", "G"),
        new("radio_wheel", "Radio / vehicle menu (in vehicle)", "none", "Q"),
        new("headlights", "Headlights (in vehicle)", "none", "H"),
        new("left_stick_drag", "Puzzle drag: left stick (hold)", "none", "MOUSE4"),
        new("right_stick_drag", "Puzzle drag: right stick (R icon)", "none", "R, MOUSE5"),
        new("flight_throttle_up", "Aircraft: throttle up / climb", "none", "W, NUMADD", "flightthrottleup") { LegacyClassic = "NUMADD" },
        new("flight_throttle_down", "Aircraft: throttle down / descend", "none", "S, NUMSUBTRACT", "flightthrottledown") { LegacyClassic = "NUMSUBTRACT" },
        new("flight_yaw_left", "Aircraft: yaw left (X)", "none", "A, NUM7", "flightyawleft") { LegacyClassic = "Q, NUM7" },
        new("flight_yaw_right", "Aircraft: yaw right (B)", "none", "D, NUM9", "flightyawright") { LegacyClassic = "E, NUM9" },
        new("flight_pitch_down", "Aircraft: pitch forward (nose down)", "none", "NUM8, I", "flightpitchdown") { LegacyClassic = "W, NUM8" },
        new("flight_pitch_up", "Aircraft: pitch back (nose up)", "none", "NUM5, K", "flightpitchup") { LegacyClassic = "S, NUM5" },
        new("flight_roll_left", "Aircraft: roll left", "none", "NUM4, J", "flightrollleft") { LegacyClassic = "A, NUM4" },
        new("flight_roll_right", "Aircraft: roll right", "none", "NUM6, L", "flightrollright") { LegacyClassic = "D, NUM6" },
        new("flight_fire", "Aircraft: fire (RB)", "none", "SPACE, NUM0", "flightfire"),
        new("flight_gear", "Aircraft: landing gear (L3)", "none", "G", "flightgear"),
        new("melee", "Additional melee key (X)", "none", "none"),
        new("confirm", "Confirm (A)", "Enter", "ENTER"),
        new("cancel", "Cancel (B)", "Backspace", "BACKSPACE"),
        new("pause", "Pause (Start)", "P", "P"),
        new("map", "Map (Start)", "M", "none"),
    ];

    private readonly Dictionary<string, string> entries = new(StringComparer.OrdinalIgnoreCase);
    private readonly bool updatedFlightBindings;
    public string Profile { get; }
    public string? KeyboardDriving => entries.GetValueOrDefault("keyboard_driving");

    public static bool HasUpdatedFlightBindings(string folder)
    {
        try
        {
            var header = File.ReadLines(Path.Combine(folder, "BUILD.txt")).FirstOrDefault() ?? "";
            var match = Regex.Match(header, @"^\s*(?:LarpCity|LARP)\s+v(\d+\.\d+\.\d+)(?=[\s(-]|$)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            return Version.TryParse(match.Groups[1].Value, out var version) && version >= new Version(1, 3, 0);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    public LarpCityBindings(IEnumerable<CnfIni.Row> rows, bool updatedFlightBindings)
    {
        this.updatedFlightBindings = updatedFlightBindings;
        foreach (var row in rows.Where(r => r.Value.Length > 0)) entries[row.Key] = row.Value;
        var declared = entries.GetValueOrDefault("profile")?.ToLowerInvariant() switch
        {
            "classic" => "classic",
            "modern" or "default" => "modern",
            "custom" => "custom",
            _ => null
        };
        var hasBindings = Actions.Any(action => Stored(action) != null);
        Profile = declared switch
        {
            null or "classic" when !hasBindings || MatchesClassic(updatedFlightBindings)
                || (updatedFlightBindings && MatchesClassic(false)) => "classic",
            null or "modern" when Actions.All(a => Equivalent(Stored(a) ?? a.Modern, a.Modern)) => "modern",
            _ => "custom"
        };
    }

    private string? Stored(LarpCityBinding action)
    {
        // Menu, View and flight bindings take precedence over their legacy aliases in the runner.
        if ((action.Key is "menu" or "view" || action.Key.StartsWith("flight_", StringComparison.Ordinal))
            && entries.TryGetValue(action.Key, out var canonical)) return canonical;
        foreach (var alias in action.Aliases)
            if (entries.TryGetValue(alias, out var value)) return value;
        return entries.GetValueOrDefault(action.Key);
    }

    private bool MatchesClassic(bool updatedFlight)
    {
        bool Matches(string cover, string jump, string melee, string drag) => Actions.All(a =>
        {
            var expected = a.Key switch { "cover" => cover, "jump" => jump, "melee" => melee, "right_stick_drag" => drag, _ => a.ClassicFor(updatedFlight) };
            var added = a.Key.StartsWith("flight_", StringComparison.Ordinal) || a.Key is "left_stick_drag" or "right_stick_drag";
            return Equivalent(Stored(a) ?? (added ? expected : a.Modern), expected);
        });
        return Matches("Q, Mouse3", "B", "none", "R, Mouse5") || Matches("Q, Mouse3", "B", "none", "Mouse5")
            || Matches("Q", "Mouse3, B", "none", "Mouse5") || Matches("Q", "none", "Mouse3, B", "Mouse5");
    }

    public string Value(LarpCityBinding action) => Profile == "classic" ? action.ClassicFor(updatedFlightBindings) : Stored(action) ?? action.Modern;

    // Compare the binding map on disk before replacing a preset. Rebuild only its keys, preserving unrelated options and comments.
    public void Save(string file, string profile, LarpCityBinding? edit = null, string? value = null, Action? beforeReplace = null)
    {
        if (profile is not ("modern" or "classic" or "custom")) throw new ArgumentException("Unknown controls profile.");
        if (edit != null)
        {
            Validate(value ?? "");
            if (!SupportsAlternatives(edit.Key) && value!.Contains(','))
                throw new ArgumentException("This action accepts one key or mouse button.");
        }
        CnfIni.Update(file, text =>
        {
            var actual = new LarpCityBindings(CnfIni.Rows(text), updatedFlightBindings);
            if (actual.Profile != Profile || Actions.Any(a => !Equivalent(actual.Value(a), Value(a))))
                throw new IOException("Bindings changed on disk. Reopen the settings and try again.");
            if (edit != null && Equivalent(actual.Value(edit), value!)) return text;

            var changes = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase) { ["profile"] = profile };
            // On first load the runner resolves this missing option against the original profile.
            if (!actual.entries.ContainsKey("keyboard_driving") && (Profile == "classic") != (profile == "classic"))
                changes["keyboard_driving"] = Profile == "classic" ? "1" : "0";
            foreach (var action in Actions)
            {
                // Materialize inherited Classic bindings before switching to Custom, including the aircraft keys.
                if (profile == "custom" && Profile != "classic" && action != edit) continue;
                foreach (var alias in action.Aliases) changes[alias] = null;
                changes[action.Key] = action == edit ? value : profile switch
                {
                    "modern" => null,
                    "classic" => action.Classic == "none" && action.Modern == "none" ? null : action.ClassicFor(updatedFlightBindings),
                    _ => Value(action)
                };
            }
            return CnfIni.ReplaceFlatValues(text, changes);
        }, beforeReplace);
    }

    // First name is the canonical controls.ini spelling for a captured Windows virtual key.
    private static readonly Dictionary<int, string> Names = new()
    {
        [0x01] = "MOUSE1 LMB LEFTMOUSE",
        [0x02] = "MOUSE2 RMB RIGHTMOUSE",
        [0x04] = "MOUSE3 MMB",
        [0x05] = "MOUSE4 XBUTTON1",
        [0x06] = "MOUSE5 XBUTTON2",
        [0x20] = "SPACE SPACEBAR",
        [0x10] = "SHIFT",
        [0xA0] = "LSHIFT LEFT_SHIFT LEFTSHIFT",
        [0xA1] = "RSHIFT RIGHT_SHIFT RIGHTSHIFT",
        [0x11] = "CTRL CONTROL",
        [0xA2] = "LCTRL LCONTROL LEFT_CTRL LEFTCTRL",
        [0xA3] = "RCTRL RCONTROL RIGHT_CTRL RIGHTCTRL",
        [0x12] = "ALT MENU",
        [0xA4] = "LALT LMENU LEFT_ALT LEFTALT",
        [0xA5] = "RALT RMENU RIGHT_ALT RIGHTALT",
        [0x09] = "TAB",
        [0x0D] = "ENTER RETURN",
        [0x1B] = "ESC ESCAPE",
        [0x08] = "BACKSPACE BACK",
        [0x26] = "UP ARROW_UP",
        [0x28] = "DOWN ARROW_DOWN",
        [0x25] = "LEFT ARROW_LEFT",
        [0x27] = "RIGHT ARROW_RIGHT",
        [0x14] = "CAPSLOCK CAPS",
        [0x2D] = "INSERT INS",
        [0x2E] = "DELETE DEL",
        [0x24] = "HOME",
        [0x23] = "END",
        [0x21] = "PAGEUP PGUP",
        [0x22] = "PAGEDOWN PGDN",
        [0x70] = "F1",
        [0x71] = "F2",
        [0x72] = "F3",
        [0x73] = "F4",
        [0x74] = "F5",
        [0x75] = "F6",
        [0x76] = "F7",
        [0x77] = "F8",
        [0x78] = "F9",
        [0x79] = "F10",
        [0x7A] = "F11",
        [0x7B] = "F12",
        [0x60] = "NUM0 NUMPAD0",
        [0x61] = "NUM1 NUMPAD1",
        [0x62] = "NUM2 NUMPAD2",
        [0x63] = "NUM3 NUMPAD3",
        [0x64] = "NUM4 NUMPAD4",
        [0x65] = "NUM5 NUMPAD5",
        [0x66] = "NUM6 NUMPAD6",
        [0x67] = "NUM7 NUMPAD7",
        [0x68] = "NUM8 NUMPAD8",
        [0x69] = "NUM9 NUMPAD9",
        [0x6A] = "NUMMULTIPLY NUMPADMULTIPLY NUM*",
        [0x6B] = "NUMADD NUMPADADD NUMPLUS NUM+",
        [0x6D] = "NUMSUBTRACT NUMPADSUBTRACT NUMMINUS NUM-",
        [0x6E] = "NUMDECIMAL NUMPADDECIMAL NUM.",
        [0x6F] = "NUMDIVIDE NUMPADDIVIDE NUM/",
        [0xBD] = "MINUS -",
        [0xBB] = "EQUALS PLUS =",
        [0xBC] = "COMMA ,",
        [0xBE] = "PERIOD DOT .",
        [0xBF] = "SLASH /",
        [0xBA] = "SEMICOLON ;",
        [0xDB] = "LBRACKET [",
        [0xDD] = "RBRACKET ]",
        [0xDC] = "BACKSLASH \\",
        [0xC0] = "GRAVE TILDE `",
        [0xDE] = "QUOTE '",
    };
    private static readonly Dictionary<string, int> Codes = Names
        .SelectMany(p => p.Value.Split(' ').Select(alias => (alias, p.Key)))
        .ToDictionary(p => p.alias, p => p.Key, StringComparer.OrdinalIgnoreCase);

    public static string Token(int vk)
    {
        if (vk is >= 0x30 and <= 0x39 or >= 0x41 and <= 0x5A) return ((char)vk).ToString();
        return Names.TryGetValue(vk, out var names) ? names.Split(' ')[0] : $"0x{vk:X2}";
    }

    private static int Code(string token)
    {
        if (token.Length == 1 && char.IsAsciiLetterOrDigit(token[0])) return char.ToUpperInvariant(token[0]);
        if (token.StartsWith("0x", StringComparison.OrdinalIgnoreCase) && byte.TryParse(token.AsSpan(2), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var hex)) return hex;
        return Codes.GetValueOrDefault(token, -1);
    }

    public static bool SupportsAlternatives(string key) => key is not ("shoot_key" or "aim_key" or "handbrake" or "right_stick_mouse");

    public static string AddAlternative(string draft, string token)
    {
        var current = draft.Trim();
        if (current.Length == 0 || current.Equals("none", StringComparison.OrdinalIgnoreCase) || current.Equals("unbound", StringComparison.OrdinalIgnoreCase))
            return token;
        var keys = current.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        var code = Code(token);
        return keys.Any(k => Code(k) == code) ? draft : string.Join(", ", keys.Append(token));
    }

    public static void Validate(string value)
    {
        if (value.Equals("none", StringComparison.OrdinalIgnoreCase) || value.Equals("unbound", StringComparison.OrdinalIgnoreCase)) return;
        foreach (var token in value.Split(',', StringSplitOptions.TrimEntries))
            if (Code(token) < 0 || token.Contains(';')) throw new ArgumentException("Enter a recognized key, record a key or mouse button, or enter none.");
    }

    internal static bool Equivalent(string left, string right)
    {
        static string Normalize(string token)
        {
            if (token.Equals("unbound", StringComparison.OrdinalIgnoreCase)) return "NONE";
            var code = Code(token);
            return code >= 0 ? Token(code) : token.ToUpperInvariant();
        }
        return left.Split(',', StringSplitOptions.TrimEntries).Select(Normalize)
            .SequenceEqual(right.Split(',', StringSplitOptions.TrimEntries).Select(Normalize));
    }
}
