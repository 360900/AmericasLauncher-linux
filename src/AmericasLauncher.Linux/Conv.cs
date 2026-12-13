// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Data.Converters;
using Avalonia.Media;
using AmericasLauncher.Models;

namespace AmericasLauncher;

/// <summary>Converters for what the WPF XAML did with DataTriggers.</summary>
public static class Conv
{
    /// <summary>A runner card's launch options button: hidden on built-in runners that are not installed.</summary>
    public static readonly IValueConverter ShowCardOptions =
        new FuncValueConverter<object?, bool>(o => o is not RunnerProfile r || r.IsCustom || r.HealthState != RunnerHealthState.NotInstalled);

    /// <summary>A folder row's dot: green when the code marked the folder as present (Tag).</summary>
    public static readonly IValueConverter DotFill =
        new FuncValueConverter<object?, IBrush?>(o => Services.ThemeBrushes.Get(o is true or "True" ? "Status.SuccessVivid" : "Text.StatusIdle"));

    /// <summary>A DataTrigger's "Value": true when the bound value reads as the parameter.</summary>
    public static readonly IValueConverter Eq = new EqualsText();

    private sealed class EqualsText : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture) =>
            string.Equals(value?.ToString() ?? "", parameter as string ?? "", StringComparison.Ordinal);

        public object ConvertBack(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture) =>
            Avalonia.Data.BindingOperations.DoNothing;
    }

    public static readonly IValueConverter IsNotNotInstalled =
        new FuncValueConverter<RunnerHealthState, bool>(s => s != RunnerHealthState.NotInstalled);

    public static readonly IValueConverter ErrorBorder =
        new FuncValueConverter<bool, IBrush>(e => Avalonia.Media.Brush.Parse(e ? "#EF4444" : "#484848"));
}
