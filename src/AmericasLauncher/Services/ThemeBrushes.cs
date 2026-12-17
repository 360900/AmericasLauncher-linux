// SPDX-License-Identifier: GPL-3.0-only
#if !AVALONIA
using System.Windows;
using System.Windows.Media;
#endif

namespace AmericasLauncher.Services;

/// <summary>
/// Looks up a colour token from the active theme dictionary (Themes/DarkColors.xaml or Themes/LightColors.xaml)
/// for UI built in code, so code-behind uses the same palette as the XAML instead of hex strings.
/// </summary>
internal static class ThemeBrushes
{
    /// <summary>Returns the brush stored under <paramref name="key"/> (e.g. "Text.Heading", "Status.DangerStrong").</summary>
    public static Brush Get(string key) => (Brush)Application.Current.FindResource(key);

    /// <summary>Binds a <see cref="FrameworkElement"/> dependency property to a theme resource key so live theme switches update it automatically.</summary>
    public static T Bind<T>(T element, DependencyProperty property, string key) where T : FrameworkElement
    {
        element.SetResourceReference(property, key);
        return element;
    }

#if !AVALONIA
    /// <summary>Binds a <see cref="FrameworkContentElement"/> dependency property (e.g. Run, Hyperlink) to a theme resource key.</summary>
    public static T BindContent<T>(T element, DependencyProperty property, string key) where T : FrameworkContentElement
    {
        element.SetResourceReference(property, key);
        return element;
    }
#endif
}
