// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Styling;

namespace AmericasLauncher.Services;

/// <summary>Colour theme switching (Dark, Light, System) on Avalonia.</summary>
internal static class ThemeService
{
    public const string Dark = "dark";
    public const string Light = "light";
    public const string System = "system";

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
        ApplyEffective(Mode == Light || (Mode == System && !IsSystemDark()));
    }

    public static void Shutdown() { }

    public static void ApplyWindowTheme(Window? window)
    {
        if (window == null) return;
        if (Application.Current != null)
            Application.Current.RequestedThemeVariant = IsLight ? ThemeVariant.Light : ThemeVariant.Dark;
    }

    private static bool IsSystemDark()
    {
        var value = SystemTheme();
        return value == null || value == ThemeVariant.Dark;
    }

    private static ThemeVariant? SystemTheme() =>
        Application.Current?.ActualThemeVariant;

    private static void ApplyEffective(bool light)
    {
        IsLight = light;
        if (_appliedLight == light)
        {
            if (Application.Current != null)
                Application.Current.RequestedThemeVariant = light ? ThemeVariant.Light : ThemeVariant.Dark;
            return;
        }
        _appliedLight = light;

        var app = Application.Current;
        if (app != null)
        {
            app.RequestedThemeVariant = light ? ThemeVariant.Light : ThemeVariant.Dark;
            var uri = new Uri($"avares://AmericasLauncher/Themes/{(light ? "LightColors" : "DarkColors")}.axaml");
            try
            {
                if (Avalonia.Markup.Xaml.AvaloniaXamlLoader.Load(uri) is ResourceDictionary colors)
                    foreach (var key in colors.Keys)
                        app.Resources[key] = colors[key];
            }
            catch (Exception ex) { Console.Error.WriteLine("[theme] " + ex.Message); }
        }

        ThemeChanged?.Invoke();
    }
}
