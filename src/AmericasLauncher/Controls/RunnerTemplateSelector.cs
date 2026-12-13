// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Models;
#if AVALONIA
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Metadata;
#else
using System.Windows;
using System.Windows.Controls;
#endif

namespace AmericasLauncher.Controls;

/// <summary>Picks the runner card for a runner and the dashed "Add Custom Runner" card for the list's last entry.</summary>
#if AVALONIA
public sealed class RunnerTemplateSelector : IDataTemplate
{
    public IDataTemplate? RunnerTemplate { get; set; }
    public IDataTemplate? AddTemplate { get; set; }

    public bool Match(object? data) => data is RunnerProfile;

    public Control? Build(object? item) =>
        (item is RunnerProfile { IsAddItem: true } ? AddTemplate : RunnerTemplate)?.Build(item);
}
#else
public sealed class RunnerTemplateSelector : DataTemplateSelector
{
    public DataTemplate? RunnerTemplate { get; set; }
    public DataTemplate? AddTemplate { get; set; }

    public override DataTemplate? SelectTemplate(object? item, DependencyObject container) =>
        item is RunnerProfile { IsAddItem: true } ? AddTemplate : RunnerTemplate;
}
#endif
