// SPDX-License-Identifier: GPL-2.0-only
using System.Globalization;
using System.IO;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
#endif
using AmericasLauncher.Controls;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

public partial class MainWindow
{
    private void AddLarpCityControls(string title, LarpCitySettingsTabs tabs)
    {
        var folder = CnfFolderPath;
        var root = Path.Combine(folder, "controls.ini");
        var file = new[] { root, Path.Combine(folder, "data", "7952987A", "controls.ini"),
            Path.Combine(folder, "bin", "controls.ini"), Path.Combine(title, "controls.ini") }.FirstOrDefault(File.Exists) ?? root;
        var example = Path.Combine(folder, "controls.example.ini");
        // F10 writes the runner's in-memory copy of the entire file.
        void RequireGameClosed()
        {
            // The process lookup cannot see a game running under Wine, so a Play from here counts too.
            if (_cnfRunning || CnfGameRunning(folder))
                throw new IOException("Close LarpCity to save controls here, or change them in the game's F10 menu.");
        }
        var active = ReadCnfRows(file);
        var samples = ReadCnfRows(example);
        var updatedFlight = LarpCityBindings.HasUpdatedFlightBindings(folder);
        void CheckBindingSave()
        {
            RequireGameClosed();
            if (LarpCityBindings.HasUpdatedFlightBindings(folder) != updatedFlight)
                throw new IOException("The installed LarpCity version changed. Reopen settings before saving bindings.");
        }
        var bindings = new LarpCityBindings(active, updatedFlight);
        var profile = LarpCitySettings.Choice("profile", "Controls profile",
            "Classic PC and Modern PC apply presets. Saving a changed binding switches to Custom and keeps the other bindings.",
            "classic", "modern", "custom");
        Action<string?>? refreshKeyboardDriving = null;
        AddChoice(tabs.For("profile"), profile, bindings.Profile, choice =>
        {
            bindings.Save(file, choice, beforeReplace: CheckBindingSave);
            LoadCnfSettings();
        }, out var showProfile);

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "profile" };
        foreach (var action in LarpCityBindings.Actions)
        {
            seen.Add(action.Key);
            seen.UnionWith(action.Aliases);
            AddBinding(tabs.For(action.Key, "bindings"), action.Label, action.Key, bindings.Value(action), value =>
            {
                bindings.Save(file, "custom", action, value, CheckBindingSave);
                bindings = new LarpCityBindings(ReadCnfRows(file), updatedFlight);
                showProfile(bindings.Profile);
                refreshKeyboardDriving?.Invoke(bindings.KeyboardDriving);
                return bindings.Value(action);
            });
        }

        (string Key, string Label, string Default)[] options =
        [
            ("enabled", "Enable mouse and keyboard", ""), ("sensitivity", "Mouse sensitivity", "1"),
            ("invert_y", "Invert mouse Y axis", ""), ("wheel_invert", "Invert mouse wheel", ""),
            ("vehicle_auto_center", "Auto-center the camera when driving", ""), ("keyboard_driving", "Keyboard driving", ""),
            ("walk_scale", "Walking speed", "0.4"), ("lmb_melee", "Left-click melee", ""),
            ("ads_sensitivity", "Aim-down-sights sensitivity", "1"), ("stick_drag_range", "Stick drag range", "400"),
            ("flight_mouse", "Mouse flight controls", "")
        ];
        seen.Add("mouse_sensitivity");
        foreach (var (key, label, fallback) in options)
        {
            seen.Add(key);
            var row = active.LastOrDefault(r => r.Key.Equals(key, StringComparison.OrdinalIgnoreCase) && r.Value.Length > 0);
            if (key == "sensitivity")
                row ??= active.LastOrDefault(r => r.Key.Equals("mouse_sensitivity", StringComparison.OrdinalIgnoreCase) && r.Value.Length > 0);
            var iniKey = row?.Key ?? key;
            var expected = row?.Value;
            void Save(string value)
            {
                CnfIni.Update(file, text =>
                {
                    var stored = CnfIni.Rows(text).LastOrDefault(r => r.Key.Equals(iniKey, StringComparison.OrdinalIgnoreCase) && r.Value.Length > 0)?.Value;
                    if (stored != expected) throw new IOException("The control changed on disk. Reopen settings.");
                    return CnfIni.ReplaceFlatValues(text, new(StringComparer.OrdinalIgnoreCase) { [iniKey] = value.Length > 0 ? value : null });
                }, RequireGameClosed);
                expected = value.Length > 0 ? value : null;
            }
            var hint = key == "enabled" ? "Used when Input mode is Auto." : $"controls.ini ({key})";
            var target = tabs.For(key);
            if (LarpCitySettings.IsControlSwitch(key))
            {
                (string, string)[] states = key == "vehicle_auto_center"
                    ? [("", "Runner default"), ("1", "On"), ("auto", "Auto"), ("0", "Off")]
                    : [("", "Runner default"), ("0", "Off"), ("1", "On")];
                AddChoice(target, new(key, label, hint, states), LarpCitySettings.ControlSwitchValue(key, expected), Save, out var showValue);
                if (key == "keyboard_driving")
                    refreshKeyboardDriving = stored =>
                    {
                        expected = stored;
                        showValue(LarpCitySettings.ControlSwitchValue(key, stored));
                    };
            }
            else if (LarpCitySettings.ControlNumbers(key) is { } range)
            {
                AddField(target, label, hint, row?.Value is { Length: > 0 } v ? v : fallback, input =>
                {
                    if (!float.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out var n)
                        || !float.IsFinite(n) || n < range.Min || n > range.Max)
                        throw new ArgumentException($"Enter {label.ToLowerInvariant()} from {range.Min} to {range.Max}.");
                    Save(input);
                }, range.Presets);
            }
        }

        // Keep package-specific and future entries available even when their actions have no built-in label.
        foreach (var group in active.Concat(samples).Where(r => !seen.Contains(r.Key)).GroupBy(r => r.Key, StringComparer.OrdinalIgnoreCase))
        {
            var key = group.Key;
            var saved = active.LastOrDefault(r => r.Key.Equals(key, StringComparison.OrdinalIgnoreCase));
            var sample = samples.LastOrDefault(r => r.Key.Equals(key, StringComparison.OrdinalIgnoreCase));
            var save = CnfWriter(file, saved?.Section ?? "", saved?.Key ?? key, saved?.Value, StringComparison.OrdinalIgnoreCase, RequireGameClosed);
            var value = saved?.Value ?? sample?.Value ?? "";
            var label = key.Replace('_', ' ');
            if (LarpCitySettings.HasBindingExample(sample?.Value ?? ""))
                AddBinding(tabs.For(key, "bindings"), label, key, value, input =>
                {
                    save(input);
                    return input;
                });
            else AddField(tabs.For(key, "bindings"), label, $"controls.ini ({key})", value, save);
        }
    }

    private void AddBinding(Panel parent, string label, string key, string savedValue, Func<string, string> save)
    {
        var multiple = LarpCityBindings.SupportsAlternatives(key);
        var hint = multiple ? "Each listed key or mouse button triggers this action. Separate alternatives with commas." : "This action accepts one key or mouse button.";
        var (row, caption) = CnfLabel(parent, label, $"controls.ini ({key}). {hint} Enter none to clear.");
        var box = new TextBox { Text = savedValue, VerticalContentAlignment = VerticalAlignment.Center };
        LabelCnfInput(box, caption);
        row.Children.Add(box);
        var buttons = new WrapPanel { Margin = new Thickness(0, 4, 0, 0) };
        row.Children.Add(buttons);
        buttons.Children.Add(BindingRecorder(multiple ? "Replace" : "Record", "Record a new binding.", token => box.Text = token));
        if (multiple)
            buttons.Children.Add(BindingRecorder("Add key", "Keep the current bindings and record another.", token => box.Text = LarpCityBindings.AddAlternative(box.Text, token)));
        var revert = new Button
        {
            Content = "Revert edit", ToolTip = "Restore this binding’s last saved keys.", IsEnabled = false,
            Margin = new Thickness(0, 0, 4, 0), Padding = new Thickness(6, 2, 6, 2)
        };
        buttons.Children.Add(revert);
        var apply = new Button { Content = "Apply", IsEnabled = false, Padding = new Thickness(6, 2, 6, 2) };
        buttons.Children.Add(apply);
        void UpdateButtons()
        {
            revert.IsEnabled = box.Text != savedValue;
            apply.IsEnabled = revert.IsEnabled && !LarpCityBindings.Equivalent(box.Text, savedValue);
        }
        box.TextChanged += (_, _) => UpdateButtons();
        revert.Click += (_, _) =>
        {
            box.Text = savedValue;
            CnfSettingsStatusText.Text = "Unsaved binding discarded.";
        };
        foreach (Button button in buttons.Children) NameCnfButton(button, caption);
        apply.Click += (_, _) => TryCnfSave(() =>
        {
            var input = (box.Text ?? "").Trim();
            LarpCityBindings.Validate(input);
            savedValue = save(input);
            box.Text = savedValue;
            UpdateButtons();
        });
    }

#if AVALONIA
    // Avalonia's key and pointer events differ from WPF's: written in MainWindow.Bindings.cs of the Linux project.
    private static partial Button BindingRecorder(string caption, string hint, Action<string> captured);
#else
    private static Button BindingRecorder(string caption, string hint, Action<string> captured)
    {
        var record = new Button
        {
            Content = caption, ToolTip = hint + " Press a key or mouse button. Esc cancels.",
            Margin = new Thickness(0, 0, 4, 0), Padding = new Thickness(6, 2, 6, 2)
        };
        bool listening = false;
        void Finish(string? token = null)
        {
            listening = false;
            record.Content = caption;
            if (record.IsMouseCaptured) record.ReleaseMouseCapture();
            if (token != null) captured(token);
        }
        record.Click += (_, _) =>
        {
            record.Focus();
            listening = true;
            record.CaptureMouse();
            record.Content = "Press input…";
        };
        record.LostKeyboardFocus += (_, _) => Finish();
        record.LostMouseCapture += (_, _) => { if (listening) Finish(); };
        record.Unloaded += (_, _) => Finish();
        record.PreviewKeyDown += (_, e) =>
        {
            if (!listening) return;
            e.Handled = true;
            if (e.IsRepeat) return;
            var keyPressed = e.Key == Key.System ? e.SystemKey : e.Key;
            if (keyPressed == Key.Escape) { Finish(); return; }
            var vk = KeyInterop.VirtualKeyFromKey(keyPressed);
            if (vk is > 0 and <= 255) Finish(LarpCityBindings.Token(vk));
        };
        record.PreviewMouseDown += (_, e) =>
        {
            if (!listening) return;
            e.Handled = true;
            Finish(e.ChangedButton switch
            {
                MouseButton.Left => "MOUSE1", MouseButton.Right => "MOUSE2", MouseButton.Middle => "MOUSE3",
                MouseButton.XButton1 => "MOUSE4", MouseButton.XButton2 => "MOUSE5", _ => null
            });
        };
        return record;
    }
#endif
}
