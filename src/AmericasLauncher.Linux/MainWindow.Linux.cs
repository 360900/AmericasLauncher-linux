// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher;

// Linux-only MainWindow parts: the window chrome WPF's WindowChrome gives, and WPF event semantics.
public partial class MainWindow
{
    private bool _uiScaleDragging;

    // Scaling during a drag moves the slider away from the pointer: the number follows the drag, the window on release.
    private void WireUiScaleSlider()
    {
        void Release()
        {
            if (!_uiScaleDragging) return;
            _uiScaleDragging = false;
            CommitUiScale();
        }
        UiScaleSlider.AddHandler(PointerPressedEvent, (_, _) => _uiScaleDragging = true, RoutingStrategies.Tunnel, handledEventsToo: true);
        UiScaleSlider.AddHandler(PointerReleasedEvent, (_, _) => Release(), RoutingStrategies.Tunnel, handledEventsToo: true);
        // Also covers a drag that ends without a button release, such as switching windows.
        UiScaleSlider.AddHandler(Thumb.DragCompletedEvent, (_, _) => Release(), RoutingStrategies.Bubble, handledEventsToo: true);
    }

    private void TitleBar_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed && e.ClickCount == 1) BeginMoveDrag(e);
    }

    private void TitleBar_DoubleTapped(object? sender, TappedEventArgs e) =>
        WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;

    private void ResizeGrip_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (WindowState == WindowState.Normal && sender is Control { Tag: string edge } && e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            BeginResizeDrag(Enum.Parse<WindowEdge>(edge), e);
    }

    // WPF's Checked: Avalonia also raises this on uncheck, and before the group unchecks the previous page.
    private void Nav_IsCheckedChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is RadioButton { IsChecked: true } b)
            Dispatcher.UIThread.Post(() => { if (b.IsChecked == true) Nav_Checked(b, e); }, DispatcherPriority.Send);
    }

    // No WindowChrome overhang to pad when maximized.
    protected override void OnStateChanged()
    {
        RootGrid.Margin = default;
        ResizeGrips.IsVisible = WindowState == WindowState.Normal;
    }

    private void ProtonPresets_Click(object? sender, RoutedEventArgs e)
    {
        if (_launchOptionsRunner == null) return;

        var glCache = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AmericasLauncher", "gl-shader-cache");
        var runnerDir = VodkaOutputDir(_launchOptionsRunner)
            ?? (Path.GetDirectoryName(RunnerService.ExePath(_launchOptionsRunner)) is { Length: > 0 } d ? d : null);
        var larpRoot = runnerDir != null ? Proton.WinPath(runnerDir) : @"C:\users\steamuser\AppData\Local\CNF-Larp-Community";
        var larpVars = new List<(string Key, string Value)>
        {
            ("LARP_DLSS_PATH", larpRoot.TrimEnd('\\') + @"\dlss"),
            ("LARP_STREAMLINE_DIR", larpRoot.TrimEnd('\\') + @"\streamline"),
            ("LARP_MFG_UNLOADER", larpRoot.TrimEnd('\\') + @"\mfg"),
            ("LARP_FSR_PATH", larpRoot.TrimEnd('\\') + @"\fsr"),
            ("LARP_DSTORAGE_WORKERS", "8"),
            ("LARP_DSTORAGE_CACHE_GB", "64"),
        };
        if (runnerDir == null || Directory.Exists(Path.Combine(runnerDir, "shader-replace")))
            larpVars.Add(("LARP_SHADER_REPLACE", larpRoot.TrimEnd('\\') + @"\shader-replace"));

        var presets = new (string Title, string Summary, (string Key, string Value)[] Vars)[]
        {
            ("Proton optimizations",
                "PROTON_USE_NTSYNC, PROTON_LOCAL_SHADER_CACHE, VKD3D_CONFIG (pipeline_library_app_cache,no_upload_hvv)",
                [
                    ("PROTON_USE_NTSYNC", "1"),
                    ("PROTON_LOCAL_SHADER_CACHE", "1"),
                    ("VKD3D_CONFIG", "pipeline_library_app_cache,no_upload_hvv"),
                ]),
            ("NVIDIA profile (Proton + Shader Cache)",
                "PROTON_FORCE_NVAPI, VKD3D/DXVK NVIDIA filter, PROTON_ENABLE_NGX_UPDATER=0, __GL_SHADER_DISK_CACHE",
                [
                    ("PROTON_FORCE_NVAPI", "1"),
                    ("VKD3D_FILTER_DEVICE_NAME", "NVIDIA"),
                    ("DXVK_FILTER_DEVICE_NAME", "NVIDIA"),
                    ("PROTON_ENABLE_NGX_UPDATER", "0"),
                    ("__GL_SHADER_DISK_CACHE", "1"),
                    ("__GL_SHADER_DISK_CACHE_SKIP_CLEANUP", "1"),
                    ("__GL_SHADER_DISK_CACHE_PATH", glCache),
                ]),
            ("AMD profile (Proton + RADV)",
                "AMD_VULKAN_ICD=RADV, RADV_PERFTEST=gpl,nggc, VKD3D/DXVK AMD filter, MESA_SHADER_CACHE_MAX_SIZE=12G",
                [
                    ("AMD_VULKAN_ICD", "RADV"),
                    ("RADV_PERFTEST", "gpl,nggc"),
                    ("VKD3D_FILTER_DEVICE_NAME", "AMD"),
                    ("DXVK_FILTER_DEVICE_NAME", "AMD"),
                    ("MESA_SHADER_CACHE_MAX_SIZE", "12G"),
                ]),
            ("Larp-based universal library paths & DirectStorage",
                "LARP_DLSS_PATH, LARP_STREAMLINE_DIR, LARP_MFG_UNLOADER, LARP_FSR_PATH, LARP_SHADER_REPLACE, LARP_DSTORAGE_*",
                larpVars.ToArray()),
        };

        var win = NewDialog("Proton presets", 580, 480);
        var list = new StackPanel();
        var checks = new List<(CheckBox Box, (string Key, string Value)[] Vars)>();
        foreach (var (title, summary, vars) in presets)
        {
            var box = new CheckBox
            {
                Content = Localizer.T(title),
                FontWeight = FontWeights.SemiBold,
                Foreground = ThemeBrushes.Get("Text.Heading"),
            };
            var desc = new TextBlock
            {
                Text = summary,
                FontSize = 11.5,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(54, 2, 0, 12),
                Foreground = ThemeBrushes.Get("Text.Muted"),
            };
            list.Children.Add(box);
            list.Children.Add(desc);
            checks.Add((box, vars));
        }

        var apply = new Button
        {
            Content = Localizer.T("Apply"),
            Theme = (Style)FindResource("PatriotBlueButton"),
            Padding = new Thickness(18, 8),
            IsDefault = true,
        };
        var cancel = new Button
        {
            Content = Localizer.T("Cancel"),
            Theme = (Style)FindResource("SecondaryButton"),
            Padding = new Thickness(18, 8),
            Margin = new Thickness(8, 0, 0, 0),
            IsCancel = true,
        };
        apply.Click += (_, _) => win.DialogResult = true;

        var scroll = new ScrollViewer { Content = list, MaxHeight = 320, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        win.Content = DialogLayout(
            [Txt("Choose which Proton, GPU, or Larp presets to add to this runner.", 13, "Text.BodyMuted"), scroll],
            apply, cancel);
        if (win.ShowDialog() != true) return;

        var added = 0;
        foreach (var (box, vars) in checks)
        {
            if (box.IsChecked != true) continue;
            foreach (var (key, value) in vars)
            {
                var existing = _envRows.FirstOrDefault(r => string.Equals(r.Name.Trim(), key, StringComparison.OrdinalIgnoreCase));
                if (existing != null) existing.Value = value;
                else AddEnvRow(key, value);
                added++;
            }
        }
        if (added > 0)
        {
            UpdateEnvRowsEmptyText();
            ScheduleLaunchOptionsSave();
        }
    }
}
