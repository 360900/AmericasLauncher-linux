// SPDX-License-Identifier: GPL-2.0-only
#if !AVALONIA
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher.Controls;

/// <summary>Placement follows LarpCity's F10 settings/look.rs. Values still come from the installed runner.</summary>
internal sealed class LarpCitySettingsTabs(bool bindingsExpanded, Action<bool> rememberBindingsExpanded)
{
#if AVALONIA
    private enum AutomationHeadingLevel { Level2 = 2, Level3 = 3 }
#endif
    private static readonly (string Tab, string Section, string Keys)[] Layout =
    [
        ("Display", "Output", "monitor console display_mode resolution frame_rate sync_interval stretch"),
        ("Display", "Picture", "gamma exposure"),
        ("Display", "HDR10", "hdr"),
        ("Display", "Language", "language"),
        ("Display", "Menu", "style see text"),
        ("Display", "Other", ""),
        ("Controls", "Mouse", "enabled sensitivity mouse_sensitivity ads_sensitivity invert_y wheel_invert lmb_melee stick_drag_range walk_scale"),
        ("Controls", "Camera", "first_person vehicle_auto_center"),
        ("Controls", "Vehicle", "keyboard_driving flight_mouse"),
        ("Controls", "Controller", "controls prompts ds_triggers ds_trigger_strength ds_lightbar ds_haptics haptics_gain"),
        ("Controls", "Bindings", "profile"),
        ("HUD and stats", "On-screen indicators", "advisor"),
        ("HUD and stats", "Performance panels", "perf_overlay panel_corner panel_scale panel_opacity panel_color"),
        ("HUD and stats", "Small panel", "panel_small_detail"),
        ("Memory", "Memory budgets", "stream_budget card_budget shader_heap nvapi_cvv"),
        ("Memory", "Pipeline cache", ""),
        ("Upscaling", "Upscaler", "upscaler scaling_mode upscaler_mode upscaler_sharpening"),
        ("Upscaling", "Detail", "taa texture_detail"),
        ("Frames", "Frame generation", "frame_generation frame_generator fg_backend"),
        ("Frames", "Compatibility mods", "mfg_unlocker"),
        ("Frames", "Latency", "reflex"),
        ("Frames", "Motion blur", "motion_blur motion_blur_limit motion_blur_scale"),
        ("Quality", Untested, ""),
        ("Shadows", Untested, ""),
        ("Textures", Untested, ""),
        ("Water and volumetrics", Untested, "")
    ];
    private const string Untested = "Untested: read by the title, their effect here is not known";
    // controls.ini keys name pad buttons. Group them by the in-game action shown to the player.
    private static readonly (string Title, string[] Keys)[] BindingGroups =
    [
        ("Movement and interaction", ["move_up", "move_down", "move_left", "move_right", "walk", "crouch", "sprint", "reload", "interact"]),
        ("Combat", ["aim_key", "shoot_key", "weapon_wheel", "cover", "jump", "melee", "focus"]),
        ("Driving", ["enter_vehicle", "handbrake", "horn", "radio_wheel", "headlights"]),
        ("Aircraft", ["flight_throttle_up", "flight_throttle_down", "flight_yaw_left", "flight_yaw_right", "flight_pitch_down",
            "flight_pitch_up", "flight_roll_left", "flight_roll_right", "flight_fire", "flight_gear"]),
        ("Camera and puzzles", ["view", "look_behind", "right_stick_mouse", "left_stick_drag", "right_stick_drag"]),
        ("D-pad and menus", ["dpad_up", "dpad_down", "dpad_left", "dpad_right", "menu", "pause", "map", "confirm", "cancel"]),
    ];
    private readonly Dictionary<(string Tab, string Section, string Key), WrapPanel> _panels = new();

    public Panel For(string key, string source = "")
    {
        var (tab, section) = Place(key.ToLowerInvariant(), source);
        var id = (tab, section, key);
        if (!_panels.TryGetValue(id, out var panel)) _panels[id] = panel = new WrapPanel();
        return panel;
    }

    private static (string Tab, string Section) Place(string key, string source)
    {
        if (source == "bindings") return ("Controls", "Bindings");
        if (source == "untested")
        {
            if (key.Contains("shadow") || key.StartsWith("rt_", StringComparison.Ordinal)) return ("Shadows", Untested);
            if (key.StartsWith("water", StringComparison.Ordinal) || key.StartsWith("volumetrics", StringComparison.Ordinal))
                return ("Water and volumetrics", Untested);
            if (key.StartsWith("tex_", StringComparison.Ordinal) || key.Contains("lod") || key.Contains("texture")
                || key.Contains("mip") || key.Contains("cull") || key.Contains("decoration") || key == "object_detail_distance")
                return ("Textures", Untested);
            return ("Quality", Untested);
        }
        if (source == "layer") return ("Memory", "Pipeline cache");
        foreach (var (tab, section, keys) in Layout)
            if (keys.Split(' ').Contains(key)) return (tab, section);
        return ("Display", "Other");
    }

    private static void AddSection(Panel content, string title, WrapPanel rows, AutomationHeadingLevel level)
    {
        if (rows.Children.Count == 0) return;
        var header = new TextBlock
        {
            Text = title, FontWeight = FontWeights.SemiBold, Foreground = ThemeBrushes.Get("Text.Primary"),
            TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 10, 0, 6)
        };
        AutomationProperties.SetHeadingLevel(header, (int)level);
        content.Children.Add(header);
        content.Children.Add(rows);
    }

    private Expander GroupBindings(Dictionary<string, WrapPanel> controls)
    {
        var content = new StackPanel { Margin = new Thickness(12, 4, 0, 0) };
        if (controls.Remove("profile", out var profile)) content.Children.Add(profile);
        foreach (var (title, keys) in BindingGroups)
        {
            var rows = new WrapPanel();
            foreach (var key in keys)
                if (controls.Remove(key, out var editor)) rows.Children.Add(editor);
            AddSection(content, title, rows, AutomationHeadingLevel.Level3);
        }
        if (controls.Count > 0)
        {
            var rows = new WrapPanel();
            foreach (var editor in controls.Values) rows.Children.Add(editor);
            AddSection(content, "Other controls", rows, AutomationHeadingLevel.Level3);
        }
        var header = new TextBlock { Text = "Bindings", FontWeight = FontWeights.SemiBold, Foreground = ThemeBrushes.Get("Text.Primary") };
        AutomationProperties.SetHeadingLevel(header, (int)AutomationHeadingLevel.Level2);
        var expander = new Expander
        {
            Header = header, Content = content, Foreground = ThemeBrushes.Get("Text.Primary"),
            IsExpanded = bindingsExpanded, Margin = new Thickness(0, 10, 0, 6)
        };
        AutomationProperties.SetLabeledBy(expander, header);
        expander.Expanded += (_, _) => rememberBindingsExpanded(true);
        expander.Collapsed += (_, _) => rememberBindingsExpanded(false);
        return expander;
    }

    public void Render(TabControl tabs, string? selected)
    {
        foreach (var group in Layout.GroupBy(row => row.Tab))
        {
            var content = new StackPanel();
            foreach (var (_, section, keys) in group)
            {
                var order = keys.Split(' ');
                var items = _panels.Where(p => p.Key.Tab == group.Key && p.Key.Section == section);
                if (section == "Bindings")
                {
                    var controls = items.ToDictionary(p => p.Key.Key, p => p.Value, StringComparer.OrdinalIgnoreCase);
                    if (controls.Count > 0) content.Children.Add(GroupBindings(controls));
                    continue;
                }
                var rows = new WrapPanel();
                foreach (var panel in items.OrderBy(p => Array.IndexOf(order, p.Key.Key)).Select(p => p.Value))
                {
                    var children = panel.Children.Cast<UIElement>().ToList();
                    panel.Children.Clear();
                    foreach (var child in children) rows.Children.Add(child);
                }
                AddSection(content, section, rows, AutomationHeadingLevel.Level2);
            }
            if (content.Children.Count == 0) continue;
            // Keep the segmented style even while a tab is being detached during a settings refresh.
            // The default WPF tab template tries to bind to a TabControl that is no longer its parent.
            var tab = new TabItem {
#if !AVALONIA
                Style = tabs.ItemContainerStyle,
#endif
                Header = group.Key, Tag = group.Key, Content = content };
            tabs.Items.Add(tab);
            if (group.Key == selected) tabs.SelectedItem = tab;
        }
        if (tabs.SelectedIndex < 0 && tabs.Items.Count > 0) tabs.SelectedIndex = 0;
    }
}
