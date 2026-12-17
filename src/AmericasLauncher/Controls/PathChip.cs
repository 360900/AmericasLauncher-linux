using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using Primitives;
using System.Windows.Input;
using System.Windows.Media;
using AmericasLauncher.Services;

namespace AmericasLauncher.Controls;

/// <summary>
/// A folder or file path shown as a short trail ("larp › saves") instead of the whole line. A click shows the full path,
/// where every level opens in Explorer and the path can be copied. Text that is not a path is shown as it is.
/// </summary>
public sealed class PathChip : Button
{
    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text), typeof(string), typeof(PathChip), new PropertyMetadata("", (d, _) => ((PathChip)d).Rebuild()));

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    private Popup? _popup;
    private DateTime _closedAt;

    public PathChip()
    {
        SetResourceReference(StyleProperty, "PathChip");
        Loaded += (_, _) => Rebuild();
    }

    /// <summary>Folder names that say nothing on their own, left out of the short trail.</summary>
    private static readonly Regex Noise = new(@"^([0-9A-Fa-f]{8}|<TITLE_ID>|data|bin|out)$", RegexOptions.IgnoreCase);

    private static string[] Parts(string path) =>
        path.Split([Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar], StringSplitOptions.RemoveEmptyEntries);

    private string Expanded => Environment.ExpandEnvironmentVariables(Text ?? "");

    private bool IsPath => Path.IsPathRooted(Expanded) && Parts(Expanded).Length > 0;

    private void Rebuild()
    {
        if (_popup != null) _popup.IsOpen = false;
        var path = IsPath;
        IsHitTestVisible = Focusable = IsTabStop = path;
        if (!path)
        {
            var note = new TextBlock { Text = Text, TextWrapping = TextWrapping.Wrap };
            note.SetResourceReference(TextBlock.ForegroundProperty, "Text.Tertiary");
            Content = note;
            return;
        }

        var parts = Parts(Expanded);
        var leaf = parts[^1];
        var parent = parts.Take(parts.Length - 1).LastOrDefault(p => !Noise.IsMatch(p));
        var row = new DockPanel { FlowDirection = FlowDirection.LeftToRight };
        Add(row, Dock.Left, Glyph(Path.HasExtension(leaf) && !Directory.Exists(Expanded) ? "" : "", 13, new Thickness(0, 0, 8, 0)));
        Add(row, Dock.Right, Glyph("", 8, new Thickness(8, 2, 0, 0)));
        if (parent != null)
        {
            var from = new TextBlock { Text = parent + "  ›  ", VerticalAlignment = VerticalAlignment.Center, MaxWidth = 180, TextTrimming = TextTrimming.CharacterEllipsis };
            from.SetResourceReference(TextBlock.ForegroundProperty, "Text.Tertiary");
            Add(row, Dock.Left, from);
        }
        row.Children.Add(new TextBlock { Text = leaf, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis });
        Content = row;

        static void Add(DockPanel panel, Dock side, UIElement child)
        {
            DockPanel.SetDock(child, side);
            panel.Children.Add(child);
        }
    }

    private static TextBlock Glyph(string glyph, double size, Thickness margin)
    {
        var icon = new TextBlock { Text = glyph, FontSize = size, Margin = margin, VerticalAlignment = VerticalAlignment.Center };
        icon.SetResourceReference(TextBlock.FontFamilyProperty, "Font.Icon");
        icon.SetResourceReference(TextBlock.ForegroundProperty, "Text.Tertiary");
        return icon;
    }

    protected override void OnClick()
    {
        base.OnClick();
        // The click that closes the pop-up must not open it again.
        if (!IsPath || (DateTime.UtcNow - _closedAt).TotalMilliseconds < 200) return;

        var parts = Parts(Expanded);
        var trail = new WrapPanel { FlowDirection = FlowDirection.LeftToRight };
        var at = Path.GetPathRoot(Expanded) ?? "";
        var root = Parts(at).Length;
        for (var i = 0; i < parts.Length; i++)
        {
            if (i >= root) at = Path.Combine(at, parts[i]);
            var level = i >= root ? at : Path.GetPathRoot(Expanded)!;
            if (i > 0) trail.Children.Add(Glyph("", 8, new Thickness(1, 1, 1, 0)));
            var segment = new Button { Content = new TextBlock { Text = parts[i], Tag = "ProperName" }, IsEnabled = Directory.Exists(level) };
            segment.SetResourceReference(StyleProperty, "PathSegment");
            segment.Click += (_, _) => Open(level);
            trail.Children.Add(segment);
        }

        var actions = new WrapPanel { Margin = new Thickness(0, 12, 0, 0) };
        var folder = Directory.Exists(Expanded) ? Expanded : Path.GetDirectoryName(Expanded);
        Button Action(string label, Action run)
        {
            var button = new Button { Content = Localizer.T(label), Margin = new Thickness(0, 0, 8, 0), Padding = new Thickness(14, 6, 14, 6) };
            button.SetResourceReference(StyleProperty, "SecondaryButton");
            button.Click += (_, _) => run();
            actions.Children.Add(button);
            return button;
        }
        Action("Open folder", () => Open(folder!)).IsEnabled = Directory.Exists(folder);
        Button copy = null!;
        copy = Action("Copy path", () =>
        {
            try { Clipboard.SetText(Expanded); copy.Content = Localizer.T("Copied"); }
            catch (System.Runtime.InteropServices.ExternalException) { /* another program holds the clipboard */ }
        });

        var body = new StackPanel();
        body.Children.Add(trail);
        body.Children.Add(actions);
        var card = new Border
        {
            Child = body, MaxWidth = 520, Padding = new Thickness(14), CornerRadius = new CornerRadius(12), BorderThickness = new Thickness(1),
            FlowDirection = FlowDirection
        };
        card.SetResourceReference(Border.BackgroundProperty, "Surface.Elevated");
        card.SetResourceReference(Border.BorderBrushProperty, "Surface.Border");
        card.KeyDown += (_, e) =>
        {
            if (e.Key != Key.Escape) return;
            _popup!.IsOpen = false;
            Focus();
            e.Handled = true;
        };

        _popup = new Popup { PlacementTarget = this, Placement = PlacementMode.Bottom, VerticalOffset = 4, StaysOpen = false, AllowsTransparency = true, Child = card };
        _popup.Closed += (_, _) => _closedAt = DateTime.UtcNow;
        _popup.IsOpen = true;
        actions.Children[0].Focus();
    }

    private void Open(string folder)
    {
        if (_popup != null) _popup.IsOpen = false;
        if (!Directory.Exists(folder)) return;
        // The trailing separator keeps a folder from being mistaken for a program with the same name.
        try { Process.Start(new ProcessStartInfo(Path.TrimEndingDirectorySeparator(folder) + Path.DirectorySeparatorChar) { UseShellExecute = true }); }
        catch (System.ComponentModel.Win32Exception) { /* Explorer could not be started */ }
    }
}
