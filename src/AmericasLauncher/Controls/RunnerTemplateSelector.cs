// SPDX-License-Identifier: GPL-2.0-only
#if AVALONIA
using AmericasLauncher.Models;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
#else
using System.Windows;
using System.Windows.Controls;
#endif

namespace AmericasLauncher.Controls;

/// <summary>Picks the runner card for a runner and the dashed "Add Custom Runner" card for the list's last entry.</summary>
#if AVALONIA
public sealed class RunnerTemplateSelector : IDataTemplate
{
    // The final button is a list item, but never a selectable runner.
    public static object AddItem { get; } = new();
    public IDataTemplate? RunnerTemplate { get; set; }
    public IDataTemplate? AddTemplate { get; set; }

    public bool Match(object? data) => data is RunnerCard || data is RunnerProfile || ReferenceEquals(data, AddItem);

    public Control? Build(object? item) =>
        (ReferenceEquals(item, AddItem) ? AddTemplate : RunnerTemplate)?.Build(item);
}
#else
public sealed class RunnerTemplateSelector : DataTemplateSelector
{
    // The final button is a list item, but never a selectable runner.
    public static object AddItem { get; } = new();
    public DataTemplate? RunnerTemplate { get; set; }
    public DataTemplate? AddTemplate { get; set; }

    public override DataTemplate? SelectTemplate(object? item, DependencyObject container) =>
        ReferenceEquals(item, AddItem) ? AddTemplate : RunnerTemplate;
}
#endif
