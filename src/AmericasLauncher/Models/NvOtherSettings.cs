// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Models;

/// <summary>One setting of the Darner game's F1 menu that the launcher's own DLSS settings do not have.</summary>
public sealed record NvOtherSetting(string Group, string Key, string Label, string Hint, (string Value, string Label)[] Values, bool IsText = false)
{
    /// <summary>The value the game uses when the settings file does not hold the key (the first value of its menu).</summary>
    public string Default => Values[0].Value;
}

/// <summary>Generated from the F1 menu of github.com/trustno1-coder/VIctory-NVIDIA (crates/victory-gpu/src/host/menu.rs).</summary>
public static class NvOtherSettings
{
    public static readonly NvOtherSetting[] All =
    {
        new("Controls and display", "DARNER_ADVISOR", "What limits FPS (F2)", "A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play.", new[] { ("0", "Off"), ("1", "On") }),
        new("Controls and display", "DARNER_CONTROLS", "Controls", "Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse.", new[] { ("", "Auto"), ("keyboard", "Keyboard"), ("gamepad", "Gamepad"), ("dualsense", "DualSense (native)") }),
        new("Controls and display", "DARNER_VEHICLE_AUTO_CENTER", "Vehicle auto-center", "On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it.", new[] { ("", "Off"), ("1", "On") }),
        new("Controls and display", "DARNER_IME_ENGLISH", "English keyboard", "On: An english keyboard layout is used in the game window, so another language input does not take the keys.", new[] { ("", "Off"), ("1", "On") }),
        new("Controls and display", "DARNER_ADAPTER", "GPU (part of its name)", "Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick.", new[] { ("", "") }, IsText: true),
        new("Frame generation", "DARNER_MOVIE_GATE", "Frame gen paused in movies", "On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time.", new[] { ("", "Off"), ("1", "On") }),
        new("Frame generation", "DARNER_FORCE_MFG_RTX40", "Force 3x on RTX 40 (mod)", "RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start.", new[] { ("", "Off"), ("1", "On") }),
        new("Picture", "DARNER_AMBIENT", "Light estimate", "Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker.", new[] { ("0.8", "0.8"), ("1", "1"), ("0.5", "0.5"), ("", "Off") }),
        new("Picture", "DARNER_SHADOW_LIFT", "Gray shadow lift", "Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting.", new[] { ("0", "0% (off)"), ("0.03", "10%"), ("0.06", "20%"), ("0.09", "30%"), ("0.12", "40%"), ("0.15", "50%"), ("0.18", "60%"), ("0.21", "70%"), ("0.24", "80%"), ("0.27", "90%"), ("0.3", "100% (max)") }),
        new("Picture", "DARNER_PROBE_NEUTRAL", "Neutral probe light", "On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off.", new[] { ("0.3", "On"), ("0", "Off") }),
        new("Picture", "DARNER_AMBIENT_SPECULAR", "Reflection estimate", "On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong.", new[] { ("1", "On"), ("", "Off") }),
        new("Picture", "DARNER_AMBIENT_AIR", "Fog cap", "The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it.", new[] { ("1", "1"), ("1.5", "1.5"), ("2", "2"), ("", "None") }),
        new("Picture", "DARNER_BVH_BUILDER", "Ray tracing", "The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in.", new[] { ("", "Off"), ("1", "On") }),
        new("Picture", "DARNER_HW_RT", "Hardware ray tracing", "The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again.", new[] { ("", "Off"), ("1", "On") }),
        new("Picture", "DARNER_WATER_LIGHT", "Water light", "On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster.", new[] { ("", "On"), ("0", "Off") }),
        new("Picture", "DARNER_LEAVE_OUT", "Face relocation and heat haze", "Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both.", new[] { ("02384a60fda6f2d0,731a39171b568298", "Left out"), ("", "Run (slower, smears)") }),
        new("Picture", "DARNER_PAINTED_EVERY", "Repainted textures", "Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks.", new[] { ("", "Off"), ("1", "Every frame"), ("4", "Every 4 frames") }),
        new("Performance (advanced)", "DARNER_EARLY_DEPTH", "Early depth test", "On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests.", new[] { ("1", "On"), ("", "Off") }),
        new("Performance (advanced)", "DARNER_WC_NO_BACK", "Skip big copy-backs", "On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture.", new[] { ("1", "On"), ("", "Off") }),
        new("Performance (advanced)", "DARNER_SOFT_VIEWS", "Soft views (no cut freezes)", "On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts.", new[] { ("copies", "On"), ("", "Off") }),
        new("Performance (advanced)", "DARNER_TEXTURE_NO_WAIT", "Texture no wait", "On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment.", new[] { ("1", "On"), ("", "Off") }),
        new("Performance (advanced)", "DARNER_RELAY", "Relay (speed, triangles)", "Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do.", new[] { ("2", "2"), ("1", "1"), ("0", "0 (off)") }),
        new("Performance (advanced)", "DARNER_CARD_STEPS", "Card steps", "Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks.", new[] { ("2", "2"), ("1", "1"), ("0", "0 (off)") }),
        new("Performance (advanced)", "DARNER_PLACED_FILLS", "Constants after placed copies", "On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs.", new[] { ("", "Off"), ("1", "On") }),
        new("Performance (advanced)", "DARNER_NARROW_BARRIERS", "Narrow GPU barriers", "On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks.", new[] { ("", "Off"), ("1", "On") }),
        new("Performance (advanced)", "DARNER_INDIRECT_BATCH", "Indirect batch", "Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing.", new[] { ("2", "2"), ("1", "1"), ("0", "0 (off)") }),
        new("Performance (advanced)", "DARNER_CARD_BUFFERS_MIN_KB", "Card compares from (KB)", "The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory.", new[] { ("64", "64"), ("1024", "1024") }),
        new("Performance (advanced)", "DARNER_PORT_CONSTANTS", "Constants heap in place", "On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks.", new[] { ("", "Off"), ("1", "On") }),
        new("Performance (advanced)", "DARNER_THIN", "Thin lists", "On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit.", new[] { ("1", "On"), ("", "Off") }),
        new("Performance (advanced)", "DARNER_JOIN_PARTS", "Join parts", "How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time.", new[] { ("8", "8"), ("", "1 (off)") }),
        new("Performance (advanced)", "DARNER_ASYNC_SUBMIT", "Async submit (frame gen without thin)", "On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off.", new[] { ("", "Off"), ("1", "On") }),
        new("Memory", "DARNER_VRAM_BUDGET_MB", "Video memory limit", "Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget.", new[] { ("", "") }, IsText: true),
        new("Tools", "DARNER_CLEAR_SHADERS", "Clear shader cache", "On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture.", new[] { ("", "Off"), ("1", "On") }),
        new("Tools", "DARNER_PRELOAD", "Preload shaders", "On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait.", new[] { ("", "Off"), ("1", "On") }),
    };
}
