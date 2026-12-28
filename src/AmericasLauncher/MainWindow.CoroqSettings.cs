// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Text.Json;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using Primitives;
using System.Windows.Media;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Coroq Game Settings dialog: mirrors Coroq's own left-sidebar layout (Quick settings, Graphics, Display,
/// Controls, Sound, Overlay, System) using AmericasLauncher's theme colors.
/// </summary>
public partial class MainWindow
{
    private static string CoroqSettingsFilePath => Path.Combine(CoroqService.Dir, "graphics.json");

    private sealed record CoroqSettingItem(string Category, string Key, string Label, string Kind, string[] Options, string DefaultValue);

    private static readonly (string Id, string Title, string Icon)[] CoroqCategories =
    [
        ("quick", "Quick settings", "\uE734"),
        ("graphics", "Graphics", "\uEB9F"),
        ("display", "Display", "\uE7F4"),
        ("controls", "Controls", "\uE7FC"),
        ("sound", "Sound", "\uE767"),
        ("overlay", "Overlay", "\uE9D9"),
        ("system", "System", "\uE713"),
    ];

    private static readonly CoroqSettingItem[] CoroqSettingItems =
    [
        // Quick settings (same rows & order as Coroq's own Game Settings)
        new("quick", "display_mode", "Display mode", "segment", ["Windowed", "Fullscreen"], "Fullscreen"),
        new("quick", "resolution", "Resolution", "combo", ["Native (1920 × 1080)", "3840 × 2160", "2560 × 1440", "1920 × 1080", "1664 × 936", "1280 × 720"], "Native (1920 × 1080)"),
        new("quick", "frame_rate_limit", "Frame rate limit", "combo", ["Unlocked", "30", "40", "60", "120", "144", "240"], "Unlocked"),
        new("quick", "limit_applies_to", "Limit applies to", "segment", ["Displayed FPS", "Rendered FPS"], "Displayed FPS"),
        new("quick", "upscaling", "Upscaling", "segment", ["Off", "DLSS", "FSR", "XeSS"], "DLSS"),
        new("quick", "upscaling_mode", "Upscaling mode", "combo", ["Native", "Ultra Quality", "Quality", "Balanced", "Performance", "Ultra Performance"], "Quality"),
        new("quick", "frame_generation", "Frame generation", "segment", ["Off", "2x", "3x", "4x"], "Off"),
        new("quick", "ray_tracing", "Ray tracing", "toggle", ["Off", "On"], "On"),
        new("quick", "texture_detail", "Texture detail", "segment", ["Full", "1 level down", "2 levels down"], "Full"),
        new("quick", "hdr", "HDR", "segment", ["Off", "On", "Auto"], "Off"),

        // Graphics
        new("graphics", "shadow_quality", "Shadow quality", "combo", ["Low", "Medium", "High", "Ultra"], "High"),
        new("graphics", "reflection_quality", "Reflection quality", "combo", ["Low", "Medium", "High", "Ultra"], "High"),
        new("graphics", "volumetrics_quality", "Volumetrics quality", "combo", ["Low", "Medium", "High", "Ultra"], "High"),
        new("graphics", "motion_blur", "Motion blur", "toggle", ["Off", "On"], "Off"),
        new("graphics", "depth_of_field", "Depth of field", "toggle", ["Off", "On"], "On"),
        new("graphics", "sharpening", "Upscaler sharpening", "combo", ["Off", "0.2", "0.4", "0.6", "0.8", "1.0"], "0.4"),

        // Display
        new("display", "vsync", "VSync", "toggle", ["Off", "On"], "Off"),
        new("display", "gamma", "Gamma", "combo", ["1.8", "2.0", "2.2", "2.4", "2.6"], "2.2"),
        new("display", "exposure", "Exposure (EV)", "combo", ["-1.0", "-0.5", "0.0", "+0.5", "+1.0"], "0.0"),
        new("display", "aspect_mode", "Aspect ratio", "segment", ["Auto", "16:9", "21:9", "32:9"], "Auto"),

        // Controls
        new("controls", "mouse_capture", "Mouse capture", "toggle", ["Off", "On"], "On"),
        new("controls", "controller_vibration", "Controller vibration", "toggle", ["Off", "On"], "On"),
        new("controls", "adaptive_triggers", "DualSense adaptive triggers", "toggle", ["Off", "On"], "On"),

        // Sound
        new("sound", "master_volume", "Master volume", "combo", ["0%", "25%", "50%", "75%", "100%"], "100%"),
        new("sound", "audio_mode", "Audio output", "segment", ["Stereo", "Surround"], "Stereo"),

        // Overlay
        new("overlay", "show_fps", "Show FPS overlay (F9)", "toggle", ["Off", "On"], "On"),
        new("overlay", "overlay_detail", "Overlay mode", "segment", ["Minimal", "Detailed"], "Minimal"),
        new("overlay", "overlay_scale", "Overlay scale", "combo", ["75%", "100%", "125%", "150%"], "100%"),

        // System
        new("system", "console_mode", "Console mode", "segment", ["Series X", "Series S"], "Series X"),
        new("system", "reflex", "NVIDIA Reflex", "segment", ["Off", "On", "Boost"], "On"),
        new("system", "async_compute", "Async compute", "toggle", ["Off", "On"], "On"),
        new("system", "keep_pipelines", "Keep pipelines in RAM", "toggle", ["Off", "On"], "Off"),
    ];

    private static Dictionary<string, string> LoadCoroqSettings()
    {
        var values = CoroqSettingItems.ToDictionary(i => i.Key, i => i.DefaultValue, StringComparer.OrdinalIgnoreCase);
        try
        {
            if (File.Exists(CoroqSettingsFilePath))
            {
                var saved = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(CoroqSettingsFilePath));
                if (saved != null)
                {
                    foreach (var (k, v) in saved)
                        if (!string.IsNullOrEmpty(v)) values[k] = v;
                }
            }
        }
        catch { }
        return values;
    }

    private static void SaveCoroqSettings(Dictionary<string, string> values)
    {
        try
        {
            Directory.CreateDirectory(CoroqService.Dir);
            File.WriteAllText(CoroqSettingsFilePath, JsonSerializer.Serialize(values, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch { }
    }

    private void CoroqGameSettings_Click(object sender, RoutedEventArgs e)
    {
        var values = LoadCoroqSettings();
        var activeCategory = "quick";
        var searchText = "";

        var root = new Grid();
        root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(220) });
        root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        // Left sidebar
        var sidebarBorder = new Border
        {
            Background = ThemeBrushes.Get("Surface.Window"),
            BorderBrush = ThemeBrushes.Get("Border.Divider"),
            BorderThickness = new Thickness(0, 0, 1, 0),
            Padding = new Thickness(12, 16, 12, 12),
        };
        var sidebarDock = new DockPanel();

        var searchBox = new TextBox
        {
            Margin = new Thickness(0, 0, 0, 12),
            Padding = new Thickness(8, 6, 8, 6),
            FontSize = 13,
            VerticalContentAlignment = VerticalAlignment.Center,
        };
        DockPanel.SetDock(searchBox, Dock.Top);
        sidebarDock.Children.Add(searchBox);

        var resetBtn = new Button
        {
            Content = "Reset to defaults",
            Style = (Style)FindResource("SecondaryButton"),
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Margin = new Thickness(0, 8, 0, 0),
            Padding = new Thickness(10, 7, 10, 7),
        };
        DockPanel.SetDock(resetBtn, Dock.Bottom);
        sidebarDock.Children.Add(resetBtn);

        var navList = new StackPanel();
        sidebarDock.Children.Add(navList);
        sidebarBorder.Child = sidebarDock;
        Grid.SetColumn(sidebarBorder, 0);
        root.Children.Add(sidebarBorder);

        // Right content
        var rightScroll = new ScrollViewer
        {
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            Padding = new Thickness(24, 20, 24, 20),
        };
        var rightPanel = new StackPanel();
        rightScroll.Content = rightPanel;
        Grid.SetColumn(rightScroll, 1);
        root.Children.Add(rightScroll);

        var navButtons = new Dictionary<string, Button>();

        void RefreshNavStyles()
        {
            foreach (var (id, btn) in navButtons)
            {
                var selected = id == activeCategory && string.IsNullOrWhiteSpace(searchText);
                btn.Background = selected ? ThemeBrushes.Get("Surface.Card") : Brushes.Transparent;
                btn.BorderBrush = selected ? ThemeBrushes.Get("Accent.Blue") : Brushes.Transparent;
                btn.Foreground = ThemeBrushes.Get(selected ? "Text.Heading" : "Text.Body");
            }
        }

        void RenderRows()
        {
            rightPanel.Children.Clear();
            var filtered = string.IsNullOrWhiteSpace(searchText)
                ? CoroqSettingItems.Where(i => i.Category == activeCategory).ToList()
                : CoroqSettingItems.Where(i => i.Label.Contains(searchText, StringComparison.OrdinalIgnoreCase)).ToList();

            var headingText = string.IsNullOrWhiteSpace(searchText)
                ? CoroqCategories.First(c => c.Id == activeCategory).Title
                : $"Search: {searchText}";
            var heading = Txt(headingText, 16, "Text.Heading");
            heading.FontWeight = FontWeights.SemiBold;
            heading.Margin = new Thickness(0, 0, 0, 14);
            rightPanel.Children.Add(heading);

            foreach (var item in filtered)
            {
                var row = new Grid { Margin = new Thickness(0, 0, 0, 12) };
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(280) });

                var label = Txt(item.Label, 13, "Text.Body");
                label.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetColumn(label, 0);
                row.Children.Add(label);

                var current = values.GetValueOrDefault(item.Key, item.DefaultValue);
                UIElement control;

                if (item.Kind == "toggle")
                {
                    var toggle = new CheckBox
                    {
                        IsChecked = string.Equals(current, "On", StringComparison.OrdinalIgnoreCase),
                        HorizontalAlignment = HorizontalAlignment.Right,
                        VerticalAlignment = VerticalAlignment.Center,
                        Content = string.Equals(current, "On", StringComparison.OrdinalIgnoreCase) ? "On" : "Off",
                        Foreground = ThemeBrushes.Get("Text.Body"),
                    };
#if AVALONIA
                    toggle.IsCheckedChanged += (_, _) =>
                    {
                        var on = toggle.IsChecked == true;
                        values[item.Key] = on ? "On" : "Off";
                        toggle.Content = on ? "On" : "Off";
                        SaveCoroqSettings(values);
                    };
#else
                    toggle.Checked += (_, _) => { values[item.Key] = "On"; toggle.Content = "On"; SaveCoroqSettings(values); };
                    toggle.Unchecked += (_, _) => { values[item.Key] = "Off"; toggle.Content = "Off"; SaveCoroqSettings(values); };
#endif
                    control = toggle;
                }
                else if (item.Kind == "segment")
                {
                    var strip = new UniformGrid { Rows = 1, HorizontalAlignment = HorizontalAlignment.Stretch };
                    var segButtons = new List<Button>();
                    void PaintSegments()
                    {
                        var val = values.GetValueOrDefault(item.Key, item.DefaultValue);
                        foreach (var b in segButtons)
                        {
                            var active = string.Equals(b.Content as string, val, StringComparison.OrdinalIgnoreCase);
                            b.Background = active ? ThemeBrushes.Get("Accent.Blue") : ThemeBrushes.Get("Surface.Card");
                            b.Foreground = active ? Brushes.White : ThemeBrushes.Get("Text.Body");
                            b.BorderBrush = active ? ThemeBrushes.Get("Accent.Blue") : ThemeBrushes.Get("Border.Divider");
                        }
                    }
                    foreach (var opt in item.Options)
                    {
                        var b = new Button
                        {
                            Content = opt,
                            Padding = new Thickness(8, 5, 8, 5),
                            Margin = new Thickness(2, 0, 2, 0),
                            FontSize = 12,
                            BorderThickness = new Thickness(1),
                            Cursor = Cursors.Hand,
                        };
                        b.Click += (_, _) =>
                        {
                            values[item.Key] = opt;
                            SaveCoroqSettings(values);
                            PaintSegments();
                        };
                        segButtons.Add(b);
                        strip.Children.Add(b);
                    }
                    PaintSegments();
                    control = strip;
                }
                else
                {
                    var box = new ComboBox { Style = (Style)FindResource("ModernComboBox") };
                    foreach (var opt in item.Options) box.Items.Add(opt);
                    box.SelectedItem = item.Options.FirstOrDefault(o => string.Equals(o, current, StringComparison.OrdinalIgnoreCase)) ?? item.DefaultValue;
                    box.SelectionChanged += (_, _) =>
                    {
                        if (box.SelectedItem is string val)
                        {
                            values[item.Key] = val;
                            SaveCoroqSettings(values);
                        }
                    };
                    control = box;
                }

                Grid.SetColumn(control, 1);
                row.Children.Add(control);
                rightPanel.Children.Add(row);
            }
        }

        foreach (var (id, title, icon) in CoroqCategories)
        {
            var btn = new Button
            {
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Padding = new Thickness(12, 9, 12, 9),
                Margin = new Thickness(0, 0, 0, 4),
                BorderThickness = new Thickness(3, 0, 0, 0),
                Cursor = Cursors.Hand,
                Content = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Children =
                    {
                        new TextBlock { Text = icon, FontFamily = new FontFamily("Segoe MDL2 Assets"), FontSize = 14, Margin = new Thickness(0, 0, 10, 0), VerticalAlignment = VerticalAlignment.Center },
                        new TextBlock { Text = title, FontSize = 13, VerticalAlignment = VerticalAlignment.Center },
                    }
                }
            };
            btn.Click += (_, _) =>
            {
                activeCategory = id;
                searchText = "";
                searchBox.Text = "";
                RefreshNavStyles();
                RenderRows();
            };
            navButtons[id] = btn;
            navList.Children.Add(btn);
        }

        searchBox.TextChanged += (_, _) =>
        {
            searchText = searchBox.Text.Trim();
            RefreshNavStyles();
            RenderRows();
        };

        resetBtn.Click += (_, _) =>
        {
            values = CoroqSettingItems.ToDictionary(i => i.Key, i => i.DefaultValue, StringComparer.OrdinalIgnoreCase);
            SaveCoroqSettings(values);
            RenderRows();
        };

        RefreshNavStyles();
        RenderRows();

        var win = NewDialog("Coroq - Game Settings", 860, 580);
        win.Content = root;
        win.ShowDialog();
    }
}
