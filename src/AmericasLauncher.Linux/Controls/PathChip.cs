// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Styling;
using AmericasLauncher.Services;

namespace AmericasLauncher.Controls;

// Avalonia version of the Windows PathChip: a folder or file path shown as a short trail.
public sealed class PathChip : Button
{
    public static readonly StyledProperty<string> TextProperty =
        AvaloniaProperty.Register<PathChip, string>(nameof(Text), "", defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    public string Text
    {
        get => GetValue(TextProperty) ?? "";
        set => SetValue(TextProperty, value);
    }

    private Popup? _popup;
    private DateTime _closedAt;

    public PathChip()
    {
        if (ResourceNodeExtensions.FindResource(this, "PathChip") is ControlTheme theme) Theme = theme;
        Loaded += (_, _) => Rebuild();
        PropertyChanged += (_, e) => { if (e.Property == TextProperty) Rebuild(); };
    }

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
            note.Bind(TextBlock.ForegroundProperty, note.GetResourceObservable("Text.Tertiary"));
            Content = note;
            return;
        }

        var parts = Parts(Expanded);
        var leaf = parts[^1];
        var parent = parts.Take(parts.Length - 1).LastOrDefault(p => !Noise.IsMatch(p));
        var row = new DockPanel { FlowDirection = FlowDirection.LeftToRight };
        Add(row, Dock.Left, Glyph(Path.HasExtension(leaf) && !Directory.Exists(Expanded) ? "\uE7C3" : "\uE8B7", 13, new Thickness(0, 0, 8, 0)));
        Add(row, Dock.Right, Glyph("\uE70D", 8, new Thickness(8, 2, 0, 0)));
        if (parent != null)
        {
            var from = new TextBlock { VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center, MaxWidth = 180, TextTrimming = TextTrimming.CharacterEllipsis, Text = parent + "  \u203A  " };
            from.Bind(TextBlock.ForegroundProperty, from.GetResourceObservable("Text.Tertiary"));
            Add(row, Dock.Left, from);
        }
        row.Children.Add(new TextBlock { Text = leaf, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis });
        Content = row;

        static void Add(DockPanel panel, Dock side, Control child)
        {
            DockPanel.SetDock(child, side);
            panel.Children.Add(child);
        }
    }

    private static TextBlock Glyph(string glyph, double size, Thickness margin)
    {
        var icon = new TextBlock { Text = glyph, FontSize = size, Margin = margin, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center };
        icon.Bind(TextBlock.FontFamilyProperty, icon.GetResourceObservable("Font.Icon"));
        icon.Bind(TextBlock.ForegroundProperty, icon.GetResourceObservable("Text.Tertiary"));
        return icon;
    }

    protected override void OnClick()
    {
        base.OnClick();
        if (!IsPath || (DateTime.UtcNow - _closedAt).TotalMilliseconds < 200) return;

        var parts = Parts(Expanded);
        var trail = new WrapPanel { FlowDirection = FlowDirection.LeftToRight };
        var at = Path.GetPathRoot(Expanded) ?? "";
        var root = Parts(at).Length;
        for (var i = 0; i < parts.Length; i++)
        {
            if (i >= root) at = Path.Combine(at, parts[i]);
            var level = i >= root ? at : Path.GetPathRoot(Expanded)!;
            if (i > 0) trail.Children.Add(Glyph("\uE76C", 8, new Thickness(1, 1, 1, 0)));
            var segment = new Button { Content = new TextBlock { Text = parts[i] }, IsEnabled = Directory.Exists(level) };
            if (ResourceNodeExtensions.FindResource(this, "PathSegment") is ControlTheme segTheme) segment.Theme = segTheme;
            segment.Click += (_, _) => Open(level);
            trail.Children.Add(segment);
        }

        var actions = new WrapPanel { Margin = new Thickness(0, 12, 0, 0) };
        var folder = Directory.Exists(Expanded) ? Expanded : Path.GetDirectoryName(Expanded);
        Button Action(string label, Action run)
        {
            var button = new Button { Content = Localizer.T(label), Margin = new Thickness(0, 0, 8, 0), Padding = new Thickness(14, 6, 14, 6) };
            if (ResourceNodeExtensions.FindResource(this, "SecondaryButton") is ControlTheme style) button.Theme = style;
            button.Click += (_, _) => run();
            actions.Children.Add(button);
            return button;
        }
        var open = Action("Open folder", () => Open(folder!));
        open.IsEnabled = folder != null && Directory.Exists(folder);
        Button copy = null!;
        copy = Action("Copy path", () =>
        {
            try
            {
                TopLevel.GetTopLevel(this)?.Clipboard?.SetText(Expanded);
                copy.Content = Localizer.T("Copied");
            }
            catch (Exception ex) when (ex is System.Runtime.InteropServices.ExternalException or InvalidOperationException) { }
        });

        var body = new StackPanel();
        body.Children.Add(trail);
        body.Children.Add(actions);
        var card = new Border
        {
            Child = body, MaxWidth = 520, Padding = new Thickness(14), CornerRadius = new CornerRadius(12), BorderThickness = new Thickness(1)
        };
        card.Bind(Border.BackgroundProperty, card.GetResourceObservable("Surface.Elevated"));
        card.Bind(Border.BorderBrushProperty, card.GetResourceObservable("Surface.Border"));
        card.KeyDown += (_, e) =>
        {
            if (e.Key != Key.Escape) return;
            if (_popup != null) _popup.IsOpen = false;
            Focus();
            e.Handled = true;
        };

        _popup = new Popup { PlacementTarget = this, Placement = PlacementMode.BottomEdgeAlignedLeft, IsLightDismissEnabled = true, Child = card };
        _popup.Closed += (_, _) => _closedAt = DateTime.UtcNow;
        _popup.IsOpen = true;
        open.Focus();
    }

    private void Open(string folder)
    {
        if (_popup != null) _popup.IsOpen = false;
        if (!Directory.Exists(folder)) return;
        try { Process.Start(new ProcessStartInfo(Path.TrimEndingDirectorySeparator(folder) + Path.DirectorySeparatorChar) { UseShellExecute = true }); }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException) { }
    }
}
