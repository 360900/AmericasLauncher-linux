// SPDX-License-Identifier: GPL-3.0-only
#if !AVALONIA
using System.Windows;
using System.Windows.Media;
#endif

namespace AmericasLauncher.Services;

/// <summary>
/// Looks up a colour token from Themes/ModernTheme.xaml for UI built in code,
/// so code-behind uses the same palette as the XAML instead of hex strings.
/// </summary>
internal static class ThemeBrushes
{
    /// <summary>Returns the brush stored under <paramref name="key"/> (e.g. "Text.Heading", "Status.DangerStrong").</summary>
    public static Brush Get(string key) => (Brush)Application.Current.FindResource(key);
}
