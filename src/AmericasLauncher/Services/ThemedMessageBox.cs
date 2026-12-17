// SPDX-License-Identifier: GPL-2.0-only
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
#endif

namespace AmericasLauncher.Services;

/// <summary>
/// The launcher's own message box: the same buttons and results as MessageBox.Show, drawn in the launcher's dark theme
/// (a rounded card, a tinted icon for the kind of message, the main button in blue). Text arrives already translated.
/// </summary>
internal static class ThemedMessageBox
{
    public static MessageBoxResult Show(Window? owner, string text, string caption, MessageBoxButton buttons, MessageBoxImage icon)
    {
        owner ??= Application.Current?.MainWindow;
        if (owner?.IsVisible != true) owner = null;

        // Closing a confirmation (Esc, Alt+F4) must never count as approval.
        var result = buttons switch
        {
            MessageBoxButton.OK => MessageBoxResult.OK,
            MessageBoxButton.YesNo => MessageBoxResult.No,
            _ => MessageBoxResult.Cancel
        };

        var dialog = new Window
        {
            Title = caption,
            Owner = owner,
            WindowStartupLocation = owner == null ? WindowStartupLocation.CenterScreen : WindowStartupLocation.CenterOwner,
            SizeToContent = SizeToContent.WidthAndHeight,
            WindowStyle = WindowStyle.None,
            AllowsTransparency = true,
            Background = Brushes.Transparent,
            ResizeMode = ResizeMode.NoResize,
            ShowInTaskbar = owner == null,
            Topmost = owner == null,
            Foreground = ThemeBrushes.Get("Text.Primary"),
            FontFamily = (Application.Current?.TryFindResource("Font.Ui") as FontFamily) ?? new FontFamily("Segoe UI"),
        };

        var (glyph, tint, wash) = icon switch
        {
            MessageBoxImage.Error => ("", "Status.DangerText", "Status.DangerSurface"),
            MessageBoxImage.Warning => ("", "Accent.Gold", "Accent.GoldSoft"),
            MessageBoxImage.Question => ("", "Accent.Light", "Accent.BlueSoft"),
            MessageBoxImage.Information => ("", "Accent.Light", "Accent.BlueSoft"),
            _ => ("", "", "")
        };

        var body = new Grid();
        body.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        if (glyph.Length > 0)
            body.Children.Add(new Border
            {
                Width = 40, Height = 40, CornerRadius = new CornerRadius(20), Margin = new Thickness(0, 0, 16, 0),
                VerticalAlignment = VerticalAlignment.Top, Background = ThemeBrushes.Get(wash),
                Child = new TextBlock
                {
                    Text = glyph, FontSize = 18, Foreground = ThemeBrushes.Get(tint),
                    FontFamily = (Application.Current?.TryFindResource("Font.Icon") as FontFamily) ?? new FontFamily("Segoe MDL2 Assets"),
                    HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
                }
            });
        var words = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        if (!string.IsNullOrWhiteSpace(caption))
            words.Children.Add(new TextBlock
            {
                Text = caption, FontSize = 16, FontWeight = FontWeights.SemiBold, Foreground = ThemeBrushes.Get("Text.Heading"),
                TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 6)
            });
        words.Children.Add(new ScrollViewer
        {
            MaxHeight = Math.Max(120, SystemParameters.WorkArea.Height - 260),
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            Content = new TextBlock
            {
                Text = text, TextWrapping = TextWrapping.Wrap, FontSize = 13, LineHeight = 20,
                Foreground = ThemeBrushes.Get("Text.Secondary")
            }
        });
        Grid.SetColumn(words, 1);
        body.Children.Add(words);

        var bar = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 24, 0, 0) };
        void AddButton(string label, MessageBoxResult value, bool primary, bool isCancel)
        {
            var button = new Button
            {
                Content = Localizer.T(label), MinWidth = 92, Height = 36, Padding = new Thickness(16, 0, 16, 0),
                Margin = new Thickness(8, 0, 0, 0), IsDefault = primary, IsCancel = isCancel
            };
            if (Application.Current?.TryFindResource(primary ? "PatriotRedButton" : "SecondaryButton") is Style style) button.Style = style;
            button.Click += (_, _) => { result = value; dialog.Close(); };
            bar.Children.Add(button);
        }
        // The secondary choice first, the main one last (on the right).
        switch (buttons)
        {
            case MessageBoxButton.OK:
                AddButton("OK", MessageBoxResult.OK, true, true);
                break;
            case MessageBoxButton.OKCancel:
                AddButton("Cancel", MessageBoxResult.Cancel, false, true);
                AddButton("OK", MessageBoxResult.OK, true, false);
                break;
            case MessageBoxButton.YesNo:
                AddButton("No", MessageBoxResult.No, false, true);
                AddButton("Yes", MessageBoxResult.Yes, true, false);
                break;
            case MessageBoxButton.YesNoCancel:
                AddButton("Cancel", MessageBoxResult.Cancel, false, true);
                AddButton("No", MessageBoxResult.No, false, false);
                AddButton("Yes", MessageBoxResult.Yes, true, false);
                break;
        }

        var stack = new StackPanel();
        stack.Children.Add(body);
        stack.Children.Add(bar);
        var card = new Border
        {
            Margin = new Thickness(24),   // room for the shadow
            MinWidth = 380, MaxWidth = 560,
            Padding = new Thickness(24, 22, 24, 20),
            CornerRadius = new CornerRadius(14),
            Background = ThemeBrushes.Get("Surface.Dialog"),
            BorderBrush = ThemeBrushes.Get("Border.Subtle"),
            BorderThickness = new Thickness(1),
            Effect = new DropShadowEffect { BlurRadius = 28, ShadowDepth = 6, Direction = 270, Opacity = 0.5, Color = Colors.Black },
            Child = stack
        };
        card.MouseLeftButtonDown += (_, e) => { if (e.ButtonState == MouseButtonState.Pressed) dialog.DragMove(); };
        dialog.Content = card;
        ThemeService.ApplyWindowTheme(dialog);
        dialog.ShowDialog();
        return result;
    }
}
