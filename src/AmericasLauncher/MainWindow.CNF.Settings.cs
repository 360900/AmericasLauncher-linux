// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.Globalization;
using System.IO;
#if !AVALONIA
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
#endif
using AmericasLauncher.Controls;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

public partial class MainWindow
{
    private bool _bindingsExpanded;

    private void CnfSettings_Expanded(object sender, RoutedEventArgs e)
    {
        if (ReferenceEquals(sender, e.OriginalSource)) LoadCnfSettings();
    }

    private string? CnfTitleFolder(CnfRunner runner)
    {
        var data = Path.Combine(CnfFolderFor(runner), "data");
        var communityTitle = Path.Combine(data, "7952987A");
        if (runner == CnfRunner.Community && Directory.Exists(communityTitle)) return communityTitle;
        var saves = FindSavesFolderIn(data);
        if (saves != null) return Path.GetDirectoryName(saves);
        if (!Directory.Exists(data)) return null;
        // A first run can write settings.ini before a save exists. Avoid guessing between titles.
        var candidates = Directory.EnumerateDirectories(data)
            .Where(dir => File.Exists(Path.Combine(dir, "settings.ini"))).Take(2).ToList();
        return candidates.Count == 1 ? candidates[0] : null;
    }

    private void LoadCnfSettings()
    {
        // A session dialog can borrow these controls for a different version.
        // Background refreshes must leave its settings and save handlers intact.
        if (CnfSettingsExpander?.Content != null) PopulateCnfSettings(CnfActive);
    }

    private void PopulateCnfSettings(CnfRunner runner)
    {
        if (CnfSettingsStatusText == null) return;
        CnfPicturePanel.Children.Clear();
        CnfOtherPanel.Children.Clear();
        var selectedTab = (CnfRunnerSettings.SelectedItem as TabItem)?.Tag as string;
        CnfRunnerSettings.Items.Clear();
        CnfRunnerSettings.Visibility = Visibility.Collapsed;
        CnfOtherExpander.Visibility = Visibility.Collapsed;
        CnfLaunchPanel.Children.Clear();
        CnfLaunchExpander.Visibility = Visibility.Collapsed;
        try
        {
            var title = CnfTitleFolder(runner);
            var file = title == null ? null : Path.Combine(title, "settings.ini");
            var community = runner == CnfRunner.Community;
            var canEdit = file != null && (!community || File.Exists(file));
            CnfSettingsStatusText.Text = canEdit ? "The game reads these changes at its next start. Title settings: " + file
                : "Start the game once to generate its title settings.";
            var tabs = community ? new LarpCitySettingsTabs(_bindingsExpanded, expanded => _bindingsExpanded = expanded) : null;
            var packageSetsRate = false;
            if (tabs != null)
            {
                AddHdrSettings(tabs);
                AddShaderHeap(tabs);
                packageSetsRate = AddLarpCityPackageSettings(tabs, title);
                if (canEdit) AddLarpCityInputAndMenu(title!, tabs);
            }
            AddLaunchOptions(runner, tabs);
            if (canEdit) AddTitleSettings(runner, file!, tabs, packageSetsRate);
            if (tabs != null)
            {
                tabs.Render(CnfRunnerSettings, selectedTab);
                CnfRunnerSettings.Visibility = Visibility.Visible;
            }
            CnfOtherExpander.Visibility = CnfOtherPanel.Children.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
            CnfLaunchExpander.Visibility = CnfLaunchPanel.Children.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            CnfSettingsStatusText.Text = "Could not read settings: " + ex.Message;
        }
        Localizer.Apply(CnfPicturePanel);
        Localizer.Apply(CnfRunnerSettings);
        Localizer.Apply(CnfOtherPanel);
        Localizer.Apply(CnfLaunchPanel);
    }

    /// <summary>
    /// Every key of the package's options.ini (what series-x.cmd and series-s.cmd start the game with), with the values its
    /// comment names. Larpcity's frame rate and streaming budget keep their own controls in the tabs; its other keys and all of
    /// Larp-AMD's and Gimzzy's are added here, so a key a new package adds is shown without a launcher update.
    /// </summary>
    private void AddLaunchOptions(CnfRunner runner, LarpCitySettingsTabs? tabs)
    {
        var file = Path.Combine(CnfFolderFor(runner), "options.ini");
        if (!File.Exists(file)) return;
        foreach (var option in CnfLaunchOptions.Read(File.ReadAllText(file)))
        {
            if (tabs != null && option.Key.ToLowerInvariant() is "frame_rate" or "stream_budget") continue;
            var panel = tabs?.For(option.Key) ?? CnfLaunchPanel;
            var hint = "options.ini, read at each launch. " + option.Hint;
            var save = CnfWriter(file, "", option.Key, option.Value, StringComparison.OrdinalIgnoreCase);
            if (option.FreeForm)
                AddField(panel, option.Label, hint, option.Value, v => save(v.Length == 0 ? option.Choices.FirstOrDefault() ?? v : v), option.Choices);
            else
                AddChoice(panel, LarpCitySettings.Choice(option.Key, option.Label, hint, option.Choices), option.Value, save);
        }
    }

    private void AddTitleSettings(CnfRunner runner, string file, LarpCitySettingsTabs? tabs, bool packageSetsRate)
    {
        var rows = ReadCnfRows(file);
        var legacy = CnfSettings.Picture.Select(s => ("picture", s)).Concat(CnfSettings.Untested.Select(s => ("untested", s)));
        var definitions = legacy.ToDictionary(pair => (pair.Item1, pair.s.Key), pair => pair.s);
        if (rows.Any(r => r.Setting != null))
        {
            // The installed title's annotated entries supply both the vocabulary and the choices, for every larp-based
            // runner (Larpcity, Larp-AMD, Original CNF, Gimzzy): each one shows exactly the options its own build has.
            // A known entry whose comments were removed can still use its legacy definition. The legacy list is only
            // used as it is when the file has no annotations (an older build) or does not exist yet.
            definitions.Clear();
            var fallback = legacy.ToDictionary(pair => (pair.Item1, pair.s.Key), pair => pair.s);
            foreach (var row in rows)
            {
                var id = (row.Section, row.Key);
                var definition = row.Setting ?? definitions.GetValueOrDefault(id) ?? fallback.GetValueOrDefault(id);
                if (definition != null) definitions[id] = definition;
            }
        }

        foreach (var ((section, key), setting) in definitions)
        {
            if (packageSetsRate && key == "frame_rate") continue;
            // Gimzzy starts the game at the resolution set above the settings (LARP_RESOLUTION), which wins over the file.
            if (runner == CnfRunner.Gimzzy && key == "resolution") continue;
            var panel = tabs?.For(key, section) ?? (section == "picture" ? CnfPicturePanel : CnfOtherPanel);
            var stored = rows.LastOrDefault(r => r.Section == section && r.Key == key)?.Value;
            var save = CnfWriter(file, section, key, stored);
            if (setting.FreeForm || (section == "layer" && key == "pipeline_cache_dir"))
                AddField(panel, setting.Label, setting.Hint, stored ?? "default", v => save(v.Length == 0 ? "default" : v));
            else
                AddChoice(panel, setting, stored, save);
        }
    }

    private static List<CnfIni.Row> ReadCnfRows(string file)
    {
        try { return CnfIni.Rows(File.ReadAllText(file)).ToList(); }
        catch (FileNotFoundException) { return []; }
    }

    private Action<string> CnfWriter(string file, string section, string key, string? expected, StringComparison keyComparison = StringComparison.Ordinal,
        Action? beforeReplace = null) => value =>
    {
        CnfIni.Save(file, section, key, value, expected, keyComparison, beforeReplace);
        expected = value;
    };

    private void AddHdrSettings(LarpCitySettingsTabs tabs)
    {
        var status = new TextBlock { Foreground = ThemeBrushes.Get("Text.Primary"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 8) };
        var panel = new WrapPanel();
        var group = new StackPanel();
        group.Children.Add(status);
        group.Children.Add(panel);
        tabs.For("hdr").Children.Add(group);
        var hdr = _config.CommunityHdr ?? new LarpCityHdr();
        void Save(LarpCityHdr next)
        {
            var previous = _config.CommunityHdr;
            _config.CommunityHdr = next;
            try { _configService.Save(_config); }
            catch { _config.CommunityHdr = previous; throw; }
            hdr = next;
        }
        AddChoice(panel, LarpCitySettings.Choice("hdr", "HDR10 output", "Turn on Windows HDR first. Applies at the next launch.", "Runner default", "Enable HDR10"),
            hdr.Enable ? "Enable HDR10" : "Runner default", v => Save(hdr with { Enable = v == "Enable HDR10" }));
        var (pickerRow, monitorLabel) = CnfLabel(tabs.For("monitor"), "Game monitor", "Move the game window to this display after launch and use its HDR brightness values.");
#if AVALONIA
        var picker = new ComboBox { Width = 260, HorizontalAlignment = HorizontalAlignment.Left, SelectedValueBinding = new Avalonia.Data.Binding("Tag") };
#else
        var picker = new ComboBox { Width = 260, HorizontalAlignment = HorizontalAlignment.Left, SelectedValuePath = "Tag" };
#endif
        LabelCnfInput(picker, monitorLabel);
        if (TryFindResource("ModernComboBox") is Style pickerStyle) picker.Style = pickerStyle;
        pickerRow.Children.Add(picker);
        var monitorNotice = new TextBlock { TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 4, 0, 0), Visibility = Visibility.Collapsed };
        monitorNotice.SetResourceReference(TextBlock.ForegroundProperty, "Text.Heading");
        pickerRow.Children.Add(monitorNotice);
        var updating = false;
        var peakField = NitsField("Peak luminance (nits)", 200, 10000, () => hdr.PeakNits, n => Save(hdr with { PeakNits = n }));
        var whiteField = NitsField("HUD paper white (nits)", 80, 500, () => hdr.PaperWhite, n => Save(hdr with { PaperWhite = n }));

        Action<int?, bool> NitsField(string label, int min, int max, Func<int?> manual, Action<int?> store)
        {
            var (row, caption) = CnfLabel(panel, label, $"Windows fills this value automatically. Save a value from {min} to {max} to override it.");
            var line = new DockPanel();
            var box = new TextBox { Padding = new Thickness(8, 4, 8, 4), VerticalContentAlignment = VerticalAlignment.Center };
            LabelCnfInput(box, caption);
            var save = new Button { Content = "Apply" };
            var auto = new Button { Content = "Auto", ToolTip = "Use the current display value" };
            foreach (var button in new[] { auto, save })
            {
                NameCnfButton(button, caption);
                button.Margin = new Thickness(4, 0, 0, 0);
                button.Padding = new Thickness(7, 2, 7, 2);
                DockPanel.SetDock(button, Dock.Right);
                line.Children.Add(button);
            }
            line.Children.Add(box);
            row.Children.Add(line);
            string lastShown = "";
            int? detected = null;
            void Show(int? value, bool force)
            {
                detected = value.HasValue ? Math.Clamp(value.Value, min, max) : null;
                if (force || box.Text == lastShown)
                    box.Text = lastShown = (manual() ?? detected)?.ToString(CultureInfo.InvariantCulture) ?? "";
            }
            save.Click += (_, _) => { if (TryCnfSave(() => store(OptionalNumber(box.Text.Trim(), min, max)))) Show(detected, true); };
            auto.Click += (_, _) => { if (TryCnfSave(() => store(null))) Show(detected, true); };
            return Show;
        }

        void Refresh(bool changedMonitor = false)
        {
            var displays = LarpCityDisplay.Connected();
            var selection = LarpCityDisplay.Select(displays, hdr);
            var display = selection.Effective;
            var noticeText = selection.FallbackNotice;
            // Older launcher configs have only the device ID. Remember its label the first time we see it.
            if (selection.Target is { } target && string.IsNullOrWhiteSpace(hdr.MonitorName))
            {
                try { Save(hdr with { MonitorName = target.Name }); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    noticeText = $"Could not save the monitor name: {ex.Message}";
                }
            }
            var choices = displays.Select(d => new ComboBoxItem
            {
                Tag = d.Id,
                Content = displays.Count(other => other.Name == d.Name) > 1 ? $"{d.Name} ({d.Device})" : d.Name
            }).ToList();
            choices.Insert(0, new ComboBoxItem { Tag = "", Content = "Runner default" });
            if (selection.FallbackNotice != null)
                choices.Add(new ComboBoxItem { Tag = hdr.MonitorId, Content = hdr.MonitorName ?? "Saved monitor (unavailable)" });
            updating = true;
            try
            {
                // Replacing the selected item during SelectionChanged can clear the closed picker's label.
                if (!picker.Items.Cast<ComboBoxItem>().Select(i => (i.Tag, i.Content))
                    .SequenceEqual(choices.Select(i => (i.Tag, i.Content))))
                    picker.ItemsSource = choices;
                picker.SelectedValue = selection.Target?.Id ?? hdr.MonitorId ?? "";
            }
            finally { updating = false; }
            monitorNotice.Text = noticeText ?? "";
            monitorNotice.Visibility = noticeText == null ? Visibility.Collapsed : Visibility.Visible;
            panel.IsEnabled = display?.Active != false;
            panel.Opacity = panel.IsEnabled ? 1 : 0.55;
            peakField(display?.PeakNits, changedMonitor);
            whiteField(display?.WhiteNits ?? (display?.Active == true ? 150 : null), changedMonitor);
            status.Text = display switch
            {
                null => "Windows display information is unavailable. Manual HDR settings are available.",
                { Active: false, Supported: false } => $"{display.Name} does not support HDR in its current configuration.",
                { Active: false } => $"Windows HDR is off or unavailable on {display.Name}.",
                _ => $"{display.Name} \u00b7 Windows HDR on" +
                    (display.PeakNits is int peak ? $" \u00b7 Windows peak {peak} nits" : " \u00b7 Windows peak unavailable") +
                    (display.WhiteNits is int white ? $" \u00b7 SDR white {white} nits" : "")
            };
            if (selection.HdrNotice is { } notice) status.Text += Environment.NewLine + notice;
        }
        picker.SelectionChanged += (_, _) =>
        {
            if (updating || picker.SelectedItem is not ComboBoxItem { Tag: string id } item
                || string.Equals(id, hdr.MonitorId ?? "", StringComparison.OrdinalIgnoreCase)) return;
            var saved = TryCnfSave(() => Save(hdr with { MonitorId = id.Length == 0 ? null : id,
                MonitorName = id.Length == 0 ? null : item.Content as string }));
            Refresh(saved);
        };
        void DisplayChanged(object? sender, EventArgs e) => Dispatcher.InvokeAsync(() => { if (group.IsLoaded) Refresh(); });
        group.Loaded += (_, _) =>
        {
            Refresh();
            Activated += DisplayChanged;
    #if !AVALONIA
        Microsoft.Win32.SystemEvents.DisplaySettingsChanged += DisplayChanged;
#endif
        };
        group.Unloaded += (_, _) =>
        {
            Activated -= DisplayChanged;
    #if !AVALONIA
        Microsoft.Win32.SystemEvents.DisplaySettingsChanged -= DisplayChanged;
#endif
        };

    }

    private static int? OptionalNumber(string value, int min, int max)
    {
        if (value == "") return null;
        if (int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var n) && n >= min && n <= max) return n;
        throw new ArgumentException($"Enter a whole number from {min} to {max}.");
    }

    private bool AddLarpCityPackageSettings(LarpCitySettingsTabs tabs, string? title)
    {
        var file = Path.Combine(CnfCommunityFolder, "options.ini");
        var script = Path.Combine(CnfCommunityFolder, "bin", "launch.ps1");
        var package = File.Exists(file) || (File.Exists(script) && File.ReadLines(script).Any(line => line.Contains("options.ini", StringComparison.OrdinalIgnoreCase)));
        var menu = title == null ? null : Path.Combine(title, "menu_style.ini");
        if (!package && menu == null) return false;

        var panel = tabs.For("stream_budget");
        var status = new TextBlock { TextWrapping = TextWrapping.Wrap, Width = 260, VerticalAlignment = VerticalAlignment.Center };
        status.SetResourceReference(TextBlock.ForegroundProperty, "Text.Secondary");
        string? packageBudget = null, menuBudget = null;
        void ShowBudget()
        {
            status.Text = packageBudget is not (null or "" or "default") ? $"Active streaming budget: {packageBudget} MB (package)"
                : int.TryParse(menuBudget, out var mb) && mb is > 0 and <= 1048576 ? $"Active streaming budget: {mb} MB (F10)"
                : "Active streaming budget: console default";
        }
        string BudgetValue(string input) => input.Length == 0 || input.Equals("default", StringComparison.OrdinalIgnoreCase)
            ? "default" : OptionalNumber(input, 1, 1048576)!.Value.ToString(CultureInfo.InvariantCulture);
        string[] presets = ["default", "2000", "3000", "4000", "5000", "6000"];
        if (package)
        {
            var rows = ReadCnfRows(file);
            var rate = rows.LastOrDefault(r => r.Section == "" && r.Key.Equals("frame_rate", StringComparison.OrdinalIgnoreCase));
            var budget = rows.LastOrDefault(r => r.Section == "" && r.Key.Equals("stream_budget", StringComparison.OrdinalIgnoreCase));
            AddChoice(tabs.For("frame_rate"), LarpCitySettings.Choice("frame_rate", "Frame-rate cap", "The Series S and X scripts take their frame-rate cap from options.ini.", "30", "40", "60"),
                rate?.Value ?? "60", CnfWriter(file, "", "frame_rate", rate?.Value, StringComparison.OrdinalIgnoreCase));
            packageBudget = budget?.Value.ToLowerInvariant();
            var save = CnfWriter(file, "", "stream_budget", budget?.Value, StringComparison.OrdinalIgnoreCase);
            AddField(panel, "Package streaming budget (MB)", "Default uses the F10 streaming budget.", packageBudget ?? "default", input =>
            {
                var value = BudgetValue(input);
                save(value);
                packageBudget = value;
                ShowBudget();
            }, presets);
        }
        if (menu != null)
        {
            menuBudget = ReadCnfRows(menu).LastOrDefault(r => r.Key == "stream_budget" && r.Value.Length > 0)?.Value;
            AddField(panel, "F10 streaming budget (MB)", "Used when the package budget is default. Choose default to clear the F10 override.", menuBudget ?? "default", input =>
            {
                var value = BudgetValue(input);
                CnfIni.Update(menu, text =>
                {
                    var stored = CnfIni.Rows(text).LastOrDefault(r => r.Key == "stream_budget" && r.Value.Length > 0)?.Value;
                    if (stored != menuBudget) throw new IOException("The F10 streaming budget changed. Reopen settings.");
                    return CnfIni.ReplaceFlatValues(text, new(StringComparer.Ordinal) { ["stream_budget"] = value == "default" ? null : value });
                });
                menuBudget = value == "default" ? null : value;
                ShowBudget();
            }, presets);
        }
        ShowBudget();
        panel.Children.Add(status);
        return package;
    }

    private void AddLarpCityInputAndMenu(string title, LarpCitySettingsTabs tabs)
    {
        var file = Path.Combine(title, "menu_style.ini");
        var rows = ReadCnfRows(file);
        var script = Path.Combine(CnfCommunityFolder, "bin", "launch.ps1");
        var packageSettings = File.Exists(script) ? File.ReadAllText(script) : "";
        foreach (var setting in LarpCitySettings.Menu)
        {
            var stored = rows.LastOrDefault(r => r.Key == setting.Key)?.Value;
            var packageVariable = setting.Key switch { "prompts" => "PROMPTS", "ds_triggers" => "DS_TRIGGERS", _ => null };
            var assigned = packageVariable == null ? null : System.Text.RegularExpressions.Regex.Match(packageSettings,
                $"""(?im)^[ \t]*\$env:LARP_{packageVariable}\s*=\s*['"](?<value>[^'"\r\n]+)['"][ \t]*(?:\#.*)?\r?$""");
            var forced = assigned is { Success: true } ? assigned.Groups["value"].Value : null;
            var write = CnfWriter(file, "", setting.Key, stored);
            Action<string> save = setting.Key != "console" ? write : value =>
            {
                write(value);
                // The S/X switch on the page is the same choice: move it too (series-x.cmd keeps the F10 console, series-s.cmd sets S).
                _config.OneClickCnfConsole = value == "series-s" ? "s" : "x";
                try { _configService.Save(_config); } catch { }
                ApplyCnfConsoleThumb(animate: false);
            };
            var picker = AddChoice(tabs.For(setting.Key), setting, forced ?? stored, save);
            if (forced != null)
            {
                picker.IsEnabled = false;
                picker.ToolTip = $"The installed launch.ps1 sets LARP_{packageVariable} to {forced}.";
#if AVALONIA
                Avalonia.Controls.ToolTip.SetShowOnDisabled(picker, true);
#else
                ToolTipService.SetShowOnDisabled(picker, true);
#endif
            }
        }
        var card = rows.LastOrDefault(r => r.Key == "card_budget")?.Value;
        var saveBudget = CnfWriter(file, "", "card_budget", card);
        AddField(tabs.For("card_budget"), "GPU memory budget (MiB)", "1 to 1048576. Leave blank for the system budget.", string.IsNullOrEmpty(card) ? "default" : card,
            v => saveBudget(v == "default" ? "" : OptionalNumber(v, 1, 1048576)?.ToString(CultureInfo.InvariantCulture) ?? ""),
            ["default", "4096", "6144", "8192", "10240", "12288"]);

        AddLarpCityControls(title, tabs);
    }

    private static (StackPanel Row, TextBlock Caption) CnfLabel(Panel parent, string label, string hint)
    {
        var row = new StackPanel { Width = 270, Margin = new Thickness(0, 0, 24, 12), ToolTip = hint };
        var caption = new TextBlock { Text = label.ToUpperInvariant(), FontSize = 12, FontWeight = FontWeights.SemiBold,
            Foreground = ThemeBrushes.Get("Text.Muted"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 4) };
        row.Children.Add(caption);
        parent.Children.Add(row);
        return (row, caption);
    }

#if AVALONIA
    private static void LabelCnfInput(Control input, TextBlock caption)
    {
        Avalonia.Automation.AutomationProperties.SetLabeledBy(input, caption);
        input.Bind(Avalonia.Automation.AutomationProperties.NameProperty,
            new Avalonia.Data.Binding(nameof(TextBlock.Text)) { Source = caption });
    }

    private static void NameCnfButton(Button button, TextBlock caption)
    {
        var name = new Avalonia.Data.MultiBinding { StringFormat = "{0} {1}" };
        name.Bindings.Add(new Avalonia.Data.Binding(nameof(Button.Content)) { Source = button });
        name.Bindings.Add(new Avalonia.Data.Binding(nameof(TextBlock.Text)) { Source = caption });
        button.Bind(Avalonia.Automation.AutomationProperties.NameProperty, name);
    }
#else
    private static void LabelCnfInput(Control input, TextBlock caption)
    {
        AutomationProperties.SetLabeledBy(input, caption);
        input.SetBinding(AutomationProperties.NameProperty, new Binding(nameof(TextBlock.Text)) { Source = caption });
    }

    private static void NameCnfButton(Button button, TextBlock caption)
    {
        // Follow both visible strings when the language or recording state changes.
        var name = new MultiBinding { StringFormat = "{0} {1}" };
        name.Bindings.Add(new Binding(nameof(Button.Content)) { Source = button });
        name.Bindings.Add(new Binding(nameof(TextBlock.Text)) { Source = caption });
        button.SetBinding(AutomationProperties.NameProperty, name);
    }
#endif

    private ComboBox AddChoice(Panel parent, CnfSetting setting, string? stored, Action<string> save)
        => AddChoice(parent, setting, stored, save, out _);

    private ComboBox AddChoice(Panel parent, CnfSetting setting, string? stored, Action<string> save, out Action<string> showValue)
    {
        var (row, caption) = CnfLabel(parent, setting.Label, setting.Hint);
        var combo = new ComboBox { Width = 260, HorizontalAlignment = HorizontalAlignment.Left, ToolTip = setting.Hint };
        LabelCnfInput(combo, caption);
        if (TryFindResource("ModernComboBox") is Style style) combo.Style = style;
        var selected = stored ?? setting.Default;
        foreach (var (value, text) in setting.Values)
            combo.Items.Add(new ComboBoxItem { Tag = value, Content = text });
        void SelectStored(string value)
        {
            var item = combo.Items.Cast<ComboBoxItem>().FirstOrDefault(i => Equals(i.Tag, value));
            if (item == null)
            {
                item = new ComboBoxItem { Tag = value, Content = value };
                combo.Items.Add(item);
            }
            selected = value;
            combo.SelectedItem = item;
        }
        showValue = SelectStored;
        SelectStored(selected);
        combo.SelectionChanged += (_, _) =>
        {
            if (combo.SelectedItem is ComboBoxItem { Tag: string value } && value != selected)
            {
                if (TryCnfSave(() => save(value))) selected = value;
                else SelectStored(selected);
            }
        };
        row.Children.Add(combo);
        return combo;
    }

    private void AddField(Panel parent, string label, string hint, string value, Action<string> save, string[]? presets = null, string? placeholder = null)
    {
        var (row, caption) = CnfLabel(parent, label, hint);
        var line = new DockPanel();
        var button = new Button { Content = "Apply", Margin = new Thickness(6, 0, 0, 0), Padding = new Thickness(7, 2, 7, 2) };
        NameCnfButton(button, caption);
        DockPanel.SetDock(button, Dock.Right);
        line.Children.Add(button);
        if (presets == null)
        {
            var box = new TextBox { Text = value };
            LabelCnfInput(box, caption);
            UIElement input = box;
            if (placeholder != null)
            {
                // Shown inside the empty box, so a blank field reads as "Default"
                var hintText = new TextBlock
                {
                    Text = placeholder,
                    Foreground = Themed("Text.Secondary"),
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(7, 0, 0, 0),
                    IsHitTestVisible = false,
                    Visibility = string.IsNullOrEmpty(value) ? Visibility.Visible : Visibility.Collapsed,
                };
                box.TextChanged += (_, _) => hintText.Visibility = string.IsNullOrEmpty(box.Text) ? Visibility.Visible : Visibility.Collapsed;
                var grid = new Grid();
                grid.Children.Add(box);
                grid.Children.Add(hintText);
                input = grid;
            }
            line.Children.Add(input);
            button.Click += (_, _) => TryCnfSave(() => save(box.Text.Trim()));
        }
        else
        {
            var picker = new ComboBox { IsEditable = true, IsTextSearchEnabled = false, ItemsSource = presets, Text = value };
            LabelCnfInput(picker, caption);
            line.Children.Add(picker);
            button.Click += (_, _) => TryCnfSave(() => save(picker.Text.Trim()));
        }
        row.Children.Add(line);
    }

    private bool TryCnfSave(Action save)
    {
        try
        {
            save();
            CnfSettingsStatusText.Text = "Saved.";
            return true;
        }
        catch (Exception ex)
        {
            CnfSettingsStatusText.Text = ex.Message;
            return false;
        }
    }

    /// <summary>True while a larp.exe from the runner's bin folder is running. Unreadable processes count as running.</summary>
    private static bool CnfGameRunning(string folder, Action<Process>? onMatch = null)
    {
        var exe = Path.GetFullPath(Path.Combine(folder, "bin", "larp.exe"));
        return CheckCnfProcesses(exe, Process.GetProcessesByName("larp"), onMatch);
    }

    private static bool CheckCnfProcesses(string exe, Process[] candidates, Action<Process>? onMatch)
    {
        var running = false;
        foreach (var process in candidates)
        {
            // GetProcessesByName returns an array of owned handles. Finish the scan even when the first
            // copy is unreadable or an older game, since the newly started window can be further down.
            try
            {
                if (process.HasExited) continue;
                var path = process.MainModule?.FileName;
                if (path == null) { running = true; continue; }
                if (!string.Equals(path, exe, StringComparison.OrdinalIgnoreCase)) continue;
                running = true;
                onMatch?.Invoke(process);
            }
            catch (Exception)
            {
                running = true;  // keep controls read-only if a matching name cannot be inspected
            }
            finally { process.Dispose(); }
        }
        return running;
    }

    /// <summary>
    /// Community CNF-Larp and Larp-AMD: watches the game process after Play. When the game that was seen running has closed,
    /// settings.ini is read again and the page shows what it holds. Stops when the token is cancelled.
    /// </summary>
    private void WatchCnfGameExit(string folder, CancellationToken token, LarpCityDisplay? destination)
    {
        var launched = DateTime.UtcNow;
        void PlaceWindow(Process process)
        {
            if (destination != null && process.StartTime.ToUniversalTime() >= launched && process.MainWindowHandle != IntPtr.Zero
                && destination.PlaceWindow(process.MainWindowHandle)) destination = null;
        }
        _ = Task.Run(async () =>
        {
            var seen = false;
            try
            {
                while (!token.IsCancellationRequested)
                {
                    await Task.Delay(destination == null ? 2000 : 500, token);
                    if (CnfGameRunning(folder, PlaceWindow)) seen = true;
                    else if (seen)
                    {
                        await Dispatcher.InvokeAsync(LoadCnfSettings);
                        return;
                    }
                }
            }
            catch (OperationCanceledException) { }
        });
    }

}
