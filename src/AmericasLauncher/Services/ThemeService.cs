// SPDX-License-Identifier: GPL-2.0-only
#if !AVALONIA
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using Microsoft.Win32;
#else
using Avalonia;
using Avalonia.Styling;
#endif

namespace AmericasLauncher.Services;

/// <summary>
/// Manages the launcher's active colour palette (Dark, Light, or System) by swapping the palette
/// ResourceDictionary and updating native Windows title bars via DWM.
/// </summary>
internal static class ThemeService
{
    public const string Dark = "dark";
    public const string Light = "light";
    public const string System = "system";

    private const int DwmwaUseImmersiveDarkMode = 20;

    private static bool _listeningSystem;
    private static bool? _appliedLight;

    public static string Mode { get; private set; } = Dark;
    public static bool IsLight { get; private set; }

    public static event Action? ThemeChanged;

    public static string Normalize(string? mode) => mode?.Trim().ToLowerInvariant() switch
    {
        Light => Light,
        System => System,
        _ => Dark
    };

    public static void Apply(string? mode)
    {
        Mode = Normalize(mode);
#if AVALONIA
        var variant = Mode switch
        {
            Light => ThemeVariant.Light,
            Dark => ThemeVariant.Dark,
            _ => ThemeVariant.Default
        };
        if (Application.Current is { } app)
        {
            app.RequestedThemeVariant = variant;
            IsLight = app.ActualThemeVariant == ThemeVariant.Light;
        }
        else
        {
            IsLight = Mode == Light;
        }
        if (_appliedLight != IsLight)
        {
            _appliedLight = IsLight;
            ThemeChanged?.Invoke();
        }
#else
        UpdateSystemListener(Mode == System);
        ApplyEffective(Mode == Light || (Mode == System && IsWindowsAppsLightTheme()));
#endif
    }

    public static void ApplyWindowTheme(Window window)
    {
#if !AVALONIA
        ApplyWindowTitleBar(window, IsLight);
#endif
    }

    public static void Shutdown()
    {
#if !AVALONIA
        UpdateSystemListener(false);
#endif
    }

#if !AVALONIA

    /// <summary>Sets DWM immersive dark/light mode on <paramref name="window"/> (safe before or after handle creation).</summary>
    public static void ApplyWindowTheme(Window? window)
    {
        if (window == null) return;
        var handle = new WindowInteropHelper(window).Handle;
        if (handle == IntPtr.Zero)
        {
            window.SourceInitialized -= OnWindowSourceInitialized;
            window.SourceInitialized += OnWindowSourceInitialized;
            return;
        }
        var dark = IsLight ? 0 : 1;
        _ = DwmSetWindowAttribute(handle, DwmwaUseImmersiveDarkMode, ref dark, sizeof(int));
    }

    private static void OnWindowSourceInitialized(object? sender, EventArgs e)
    {
        if (sender is not Window window) return;
        window.SourceInitialized -= OnWindowSourceInitialized;
        ApplyWindowTheme(window);
    }

    private static void ApplyEffective(bool light)
    {
        IsLight = light;
        if (_appliedLight == light) return;
        _appliedLight = light;

        var app = Application.Current;
        if (app == null) return;

        var uri = new Uri($"Themes/{(light ? "LightColors" : "DarkColors")}.xaml", UriKind.Relative);
        var next = new ResourceDictionary { Source = uri };
        var merged = app.Resources.MergedDictionaries;
        var index = -1;
        for (var i = 0; i < merged.Count; i++)
        {
            var src = merged[i].Source?.OriginalString;
            if (src != null && (src.EndsWith("DarkColors.xaml", StringComparison.OrdinalIgnoreCase)
                || src.EndsWith("LightColors.xaml", StringComparison.OrdinalIgnoreCase)))
            {
                index = i;
                break;
            }
        }
        if (index >= 0) merged[index] = next;
        else merged.Insert(0, next);

        foreach (Window window in app.Windows)
            ApplyWindowTheme(window);

        ThemeChanged?.Invoke();
    }

    private static void UpdateSystemListener(bool listen)
    {
        if (listen == _listeningSystem) return;
        _listeningSystem = listen;
        if (listen) SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;
        else SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged;
    }

    private static void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
    {
        if (Mode != System) return;
        var dispatcher = Application.Current?.Dispatcher;
        if (dispatcher == null) return;
        dispatcher.BeginInvoke(() =>
        {
            if (Mode == System) ApplyEffective(IsWindowsAppsLightTheme());
        });
    }

    internal static bool IsWindowsAppsLightTheme()
    {
        try
        {
            var value = Registry.GetValue(
                @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize",
                "AppsUseLightTheme", 0);
            return value is int i && i != 0;
        }
        catch
        {
            return false;
        }
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int size);
#endif
}
