// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace AmericasLauncher.Services;

/// <summary>Right-to-left launcher messages with Persian or Arabic buttons, including on an English Windows installation.</summary>
internal static class PersianMessageBox
{
    public static MessageBoxResult Show(Window? owner, string text, string caption, MessageBoxButton buttons, MessageBoxImage icon)
    {
        var arabic = Localizer.Language == Localizer.Arabic;
        string Label(string persian, string arabicText) => arabic ? arabicText : persian;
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
            Background = ThemeBrushes.Get("Surface.Dialog"),
            Foreground = ThemeBrushes.Get("Text.Primary"),
            FontFamily = new FontFamily("Segoe UI")
        };

        var content = new StackPanel { Margin = new Thickness(22) };
        var (label, color) = icon switch
        {
            MessageBoxImage.Error => (Label("خطا", "خطأ"), "Status.Danger"),
            MessageBoxImage.Warning => (Label("هشدار", "تحذير"), "Accent.Gold"),
            MessageBoxImage.Question => (Label("پرسش", "سؤال"), "Status.InfoSoft"),
            MessageBoxImage.Information => (Label("توجه", "تنبيه"), "Status.InfoSoft"),
            _ => ("", "Text.Primary")
        };
        if (label.Length > 0)
            content.Children.Add(new TextBlock
            {
                Text = label,
                Foreground = ThemeBrushes.Get(color),
                FontWeight = FontWeights.Bold,
                FontSize = 14,
                Margin = new Thickness(0, 0, 0, 8)
            });
        // A Windows path in its own final paragraph must wrap left to right even
        // when the surrounding instructions are Arabic or Persian.
        var message = new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, FontSize = 14, LineHeight = 24 };
        FrameworkElement body = message;
        int split = text.LastIndexOf("\n\n", StringComparison.Ordinal);
        if (split >= 0 && Path.IsPathFullyQualified(text.AsSpan(split + 2)) && !text.AsSpan(split + 2).Contains('\n'))
        {
            message.Text = text[..split];
            var path = new TextBlock
            {
                Text = text[(split + 2)..], Tag = "ProperName", FlowDirection = FlowDirection.LeftToRight,
                TextWrapping = TextWrapping.Wrap, TextAlignment = TextAlignment.Right, FontSize = 14, LineHeight = 24,
                Margin = new Thickness(0, 24, 0, 0)
            };
            body = new StackPanel { Children = { message, path } };
        }
        content.Children.Add(new ScrollViewer
        {
            MaxHeight = Math.Max(100, SystemParameters.WorkArea.Height - 220),
            MaxWidth = 620,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            Content = body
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
                AddButton(Label("تأیید", "موافق"), MessageBoxResult.OK, true, true);
                break;
            case MessageBoxButton.OKCancel:
                AddButton(Label("تأیید", "موافق"), MessageBoxResult.OK, true, false);
                AddButton(Label("انصراف", "إلغاء"), MessageBoxResult.Cancel, false, true);
                break;
            case MessageBoxButton.YesNo:
                AddButton(Label("بله", "نعم"), MessageBoxResult.Yes, true, false);
                AddButton(Label("خیر", "لا"), MessageBoxResult.No, false, true);
                break;
            case MessageBoxButton.YesNoCancel:
                AddButton(Label("بله", "نعم"), MessageBoxResult.Yes, true, false);
                AddButton(Label("خیر", "لا"), MessageBoxResult.No, false, false);
                AddButton(Label("انصراف", "إلغاء"), MessageBoxResult.Cancel, false, true);
                break;
        }
        content.Children.Add(bar);
        dialog.Content = content;
        ThemeService.ApplyWindowTheme(dialog);
        dialog.ShowDialog();
        return result;
    }
}
