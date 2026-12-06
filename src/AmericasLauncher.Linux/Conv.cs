// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Data.Converters;
using Avalonia.Media;
using AmericasLauncher.Models;

namespace AmericasLauncher;

/// <summary>Converters for what the WPF XAML did with DataTriggers.</summary>
public static class Conv
{
    public static readonly IValueConverter IsNotNotInstalled =
        new FuncValueConverter<RunnerHealthState, bool>(s => s != RunnerHealthState.NotInstalled);

    public static readonly IValueConverter ErrorBorder =
        new FuncValueConverter<bool, IBrush>(e => Avalonia.Media.Brush.Parse(e ? "#EF4444" : "#484848"));
}
