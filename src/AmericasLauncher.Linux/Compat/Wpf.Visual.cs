// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.VisualTree;

namespace AmericasLauncher;

/// <summary>WPF's VisualTreeHelper, over Avalonia's visual tree.</summary>
internal static class VisualTreeHelper
{
    public static int GetChildrenCount(AvaloniaObject o) => o is Visual v ? v.GetVisualChildren().Count() : 0;
    public static Visual GetChild(AvaloniaObject o, int index) => ((Visual)o).GetVisualChildren().ElementAt(index);
    public static Visual? GetParent(AvaloniaObject o) => (o as Visual)?.GetVisualParent();
}

/// <summary>WPF's LogicalTreeHelper, over Avalonia's logical tree.</summary>
internal static class LogicalTreeHelper
{
    public static IEnumerable<object> GetChildren(AvaloniaObject o) =>
        o is Avalonia.LogicalTree.ILogical l ? l.LogicalChildren.Cast<object>() : Enumerable.Empty<object>();
    public static AvaloniaObject? GetParent(AvaloniaObject o) => (o as StyledElement)?.Parent;
}

/// <summary>A message box in the launcher's theme (the Linux MessageBox already is one).</summary>
internal static class ThemedMessageBox
{
    public static MessageBoxResult Show(Avalonia.Controls.Window? owner, string text, string caption, MessageBoxButton buttons, MessageBoxImage icon) =>
        owner == null ? MessageBox.Show(text, caption, buttons, icon) : MessageBox.Show((WpfWindow)owner, text, caption, buttons, icon);
}
