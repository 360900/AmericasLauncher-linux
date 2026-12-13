// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Globalization;
#if AVALONIA
using Avalonia.Data;
using Avalonia.Data.Converters;
#else
using System.Windows.Data;
#endif

namespace AmericasLauncher.Controls;

/// <summary>
/// The Launch button's Content is a string set from code ("▶  Launch Game", "■  Stop Game", "Install") that the
/// Localizer translates as a whole. This splits it for display: parameter "icon" gives the Font.Icon glyph that
/// replaces the leading text glyph (empty when there is none), "text" gives the label without it.
/// </summary>
public sealed class LaunchContentConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var s = value as string ?? "";
        var glyph = s.Length > 0 && (s[0] == '\u25B6' || s[0] == '\u25A0') ? s[0] : '\0';
        if ((parameter as string) == "icon")
            return glyph == '\u25B6' ? "\uE768" : glyph == '\u25A0' ? "\uE71A" : "";
        return glyph == '\0' ? s : s.Substring(1).Trim();
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
#if AVALONIA
        BindingOperations.DoNothing;
#else
        Binding.DoNothing;
#endif
}
