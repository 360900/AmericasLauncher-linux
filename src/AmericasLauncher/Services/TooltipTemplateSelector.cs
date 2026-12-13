// SPDX-License-Identifier: GPL-2.0-only
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif

namespace AmericasLauncher.Services;

/// <summary>
/// Text tooltips wrap onto several lines (a plain string in a tooltip is a single line that gets cut off at the
/// tooltip's width). Other content keeps the default template.
/// </summary>
public sealed class TooltipTemplateSelector : DataTemplateSelector
{
    public DataTemplate? TextTemplate { get; set; }

    public override DataTemplate? SelectTemplate(object? item, DependencyObject container) =>
        item is string ? TextTemplate : null;
}
