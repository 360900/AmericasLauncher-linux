// SPDX-License-Identifier: GPL-2.0-only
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
/// Action buttons keep the Content strings that code sets and the Localizer translates whole ("↻  Update Source",
/// "⚙  Build", "Install ▾"). The dock buttons draw their own Font.Icon glyph (from Tag), so for display this drops a
/// leading text glyph ("text"), and turns a trailing "▾" into a chevron glyph ("menu"; empty when there is none).
/// </summary>
public sealed class ActionLabelConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var s = (value as string ?? "").Trim();
        var menu = s.EndsWith('▾');
        if ((parameter as string) == "menu") return menu ? "" : "";
        if (menu) s = s[..^1].TrimEnd();
        if (s.Length > 1 && !char.IsLetterOrDigit(s[0]) && char.IsWhiteSpace(s[1])) s = s[1..].TrimStart();
        return s;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
#if AVALONIA
        BindingOperations.DoNothing;
#else
        Binding.DoNothing;
#endif
}
