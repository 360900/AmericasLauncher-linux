// SPDX-License-Identifier: GPL-3.0-only
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace AmericasLauncher.Services;

/// <summary>Persian buttons for launcher messages, including on an English Windows installation.</summary>
internal static class PersianMessageBox
{
    public static MessageBoxResult Show(Window? owner, string text, string caption, MessageBoxButton buttons, MessageBoxImage icon)
    {
        owner ??= Application.Current?.MainWindow;
        if (owner?.IsVisible != true) owner = null;

        // Closing a confirmation must never count as approval.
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
            MinWidth = 440,
            MaxWidth = Math.Min(720, SystemParameters.WorkArea.Width),
            MaxHeight = SystemParameters.WorkArea.Height,
            ResizeMode = ResizeMode.NoResize,
            ShowInTaskbar = false,
            FlowDirection = FlowDirection.RightToLeft,
            Background = (Brush)new BrushConverter().ConvertFromString("#191E29")!,
            Foreground = Brushes.White,
            FontFamily = new FontFamily("Segoe UI")
        };

        var content = new StackPanel { Margin = new Thickness(22) };
        var (label, color) = icon switch
        {
            MessageBoxImage.Error => ("خطا", "#F87171"),
            MessageBoxImage.Warning => ("هشدار", "#FBBF24"),
            MessageBoxImage.Question => ("پرسش", "#93C5FD"),
            MessageBoxImage.Information => ("توجه", "#93C5FD"),
            _ => ("", "#FFFFFF")
        };
        if (label.Length > 0)
            content.Children.Add(new TextBlock
            {
                Text = label,
                Foreground = (Brush)new BrushConverter().ConvertFromString(color)!,
                FontWeight = FontWeights.Bold,
                FontSize = 14,
                Margin = new Thickness(0, 0, 0, 8)
            });
        content.Children.Add(new ScrollViewer
        {
            MaxHeight = Math.Max(100, SystemParameters.WorkArea.Height - 220),
            MaxWidth = 620,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            Content = new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, FontSize = 14, LineHeight = 24 }
        });

        var bar = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Left,
            Margin = new Thickness(0, 20, 0, 0)
        };
        void AddButton(string labelText, MessageBoxResult value, bool isDefault, bool isCancel)
        {
            var button = new Button
            {
                Content = labelText,
                MinWidth = 86,
                Padding = new Thickness(14, 7, 14, 7),
                Margin = new Thickness(0, 0, 8, 0),
                IsDefault = isDefault,
                IsCancel = isCancel
            };
            if (owner?.TryFindResource(isDefault ? "PatriotBlueButton" : "SecondaryButton") is Style style)
                button.Style = style;
            button.Click += (_, _) => { result = value; dialog.Close(); };
            bar.Children.Add(button);
        }
        switch (buttons)
        {
            case MessageBoxButton.OK:
                AddButton("تأیید", MessageBoxResult.OK, true, true);
                break;
            case MessageBoxButton.OKCancel:
                AddButton("تأیید", MessageBoxResult.OK, true, false);
                AddButton("انصراف", MessageBoxResult.Cancel, false, true);
                break;
            case MessageBoxButton.YesNo:
                AddButton("بله", MessageBoxResult.Yes, true, false);
                AddButton("خیر", MessageBoxResult.No, false, true);
                break;
            case MessageBoxButton.YesNoCancel:
                AddButton("بله", MessageBoxResult.Yes, true, false);
                AddButton("خیر", MessageBoxResult.No, false, false);
                AddButton("انصراف", MessageBoxResult.Cancel, false, true);
                break;
        }
        content.Children.Add(bar);
        dialog.Content = content;
        dialog.ShowDialog();
        return result;
    }
}
