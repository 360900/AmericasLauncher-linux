// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>Blocking message box like WPF's MessageBox, in the launcher's colors.</summary>
public static class MessageBox
{
    public static MessageBoxResult Show(string text, string caption, MessageBoxButton button = MessageBoxButton.OK,
        MessageBoxImage icon = MessageBoxImage.None) => Show(null, text, caption, button, icon);

    public static MessageBoxResult Show(Avalonia.Controls.Window? owner, string text, string caption, MessageBoxButton button = MessageBoxButton.OK,
        MessageBoxImage icon = MessageBoxImage.None)
    {
        owner ??= WpfCompat.MainWindowOrNull;
        // Closing the box counts as Cancel (No for Yes/No, OK for OK), like WPF.
        var cancel = button switch
        {
            MessageBoxButton.OK => MessageBoxResult.OK,
            MessageBoxButton.YesNo => MessageBoxResult.No,
            _ => MessageBoxResult.Cancel
        };
        var result = cancel;

        var (glyph, color) = icon switch
        {
            MessageBoxImage.Error => ("✕", "#E5484D"),
            MessageBoxImage.Warning => ("!", "#F5A524"),
            MessageBoxImage.Question => ("?", "#3B82F6"),
            MessageBoxImage.Information => ("i", "#3B82F6"),
            _ => ("", "")
        };

        var window = new Window
        {
            Title = caption,
            SizeToContent = SizeToContent.WidthAndHeight,
            MinWidth = 360,
            MaxWidth = 640,
            CanResize = false,
            ShowInTaskbar = owner == null,
            WindowStartupLocation = owner == null ? WindowStartupLocation.CenterScreen : WindowStartupLocation.CenterOwner,
            FontFamily = owner?.FontFamily ?? FontFamily.Default,
        };

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right };
        void Add(string label, MessageBoxResult value, bool primary)
        {
            var b = new Button
            {
                Content = Localizer.T(label),
                MinWidth = 88,
                HorizontalContentAlignment = HorizontalAlignment.Center,
                IsDefault = primary,
                IsCancel = value == cancel,
            };
            // Primary: PatriotBlueButton's colours; the others keep the theme's Button.
            if (primary)
            {
                b.Bind(Button.BackgroundProperty, b.GetResourceObservable("Accent.BlueFill"));
                b.Bind(Button.BorderBrushProperty, b.GetResourceObservable("Accent.BlueHover"));
            }
            b.Click += (_, _) => { result = value; window.Close(); };
            buttons.Children.Add(b);
        }
        switch (button)
        {
            case MessageBoxButton.OK: Add("OK", MessageBoxResult.OK, true); break;
            case MessageBoxButton.OKCancel: Add("OK", MessageBoxResult.OK, true); Add("Cancel", MessageBoxResult.Cancel, false); break;
            case MessageBoxButton.YesNo: Add("Yes", MessageBoxResult.Yes, true); Add("No", MessageBoxResult.No, false); break;
            case MessageBoxButton.YesNoCancel:
                Add("Yes", MessageBoxResult.Yes, true); Add("No", MessageBoxResult.No, false); Add("Cancel", MessageBoxResult.Cancel, false);
                break;
        }

        var body = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 14 };
        if (glyph != "")
            body.Children.Add(new Border
            {
                Width = 30, Height = 30, CornerRadius = new CornerRadius(15), Background = Avalonia.Media.Brush.Parse(color),
                VerticalAlignment = VerticalAlignment.Top,
                Child = new TextBlock
                {
                    Text = glyph, FontWeight = FontWeight.Bold, FontSize = 16, Foreground = Brushes.White,
                    HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
                }
            });
        body.Children.Add(new SelectableTextBlock { Text = text, TextWrapping = TextWrapping.Wrap, MaxWidth = 540, FontSize = 13 });

        window.Content = new StackPanel { Margin = new Thickness(20), Spacing = 18, Children = { body, buttons } };
        window.KeyDown += (_, e) => { if (e.Key == Key.Escape) { result = cancel; window.Close(); } };

        if (owner is { IsVisible: true })
            WpfCompat.Wait(window.ShowDialog(owner));
        else
        {
            var closed = new TaskCompletionSource();
            window.Closed += (_, _) => closed.TrySetResult();
            window.Show();
            WpfCompat.Wait(closed.Task);
        }
        return result;
    }
}
