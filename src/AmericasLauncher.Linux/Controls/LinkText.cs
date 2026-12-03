// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace AmericasLauncher.Controls;

/// <summary>WPF's Hyperlink: underlined text that raises RequestNavigate with <see cref="NavigateUri"/>.</summary>
public sealed class LinkText : TextBlock
{
    public static readonly StyledProperty<string?> NavigateUriProperty = AvaloniaProperty.Register<LinkText, string?>(nameof(NavigateUri));
    public string? NavigateUri { get => GetValue(NavigateUriProperty); set => SetValue(NavigateUriProperty, value); }

    /// <summary>Underlined like WPF's Hyperlink unless set to false.</summary>
    public static readonly StyledProperty<bool> UnderlineProperty = AvaloniaProperty.Register<LinkText, bool>(nameof(Underline), true);
    public bool Underline { get => GetValue(UnderlineProperty); set => SetValue(UnderlineProperty, value); }

    public static readonly RoutedEvent<RequestNavigateEventArgs> RequestNavigateEvent =
        RoutedEvent.Register<LinkText, RequestNavigateEventArgs>(nameof(RequestNavigate), RoutingStrategies.Bubble);
    public event EventHandler<RequestNavigateEventArgs> RequestNavigate { add => AddHandler(RequestNavigateEvent, value); remove => RemoveHandler(RequestNavigateEvent, value); }

    protected override Type StyleKeyOverride => typeof(TextBlock);

    public LinkText()
    {
        Cursor = new Cursor(StandardCursorType.Hand);
        Foreground = Avalonia.Media.Brush.Parse("#60A5FA");
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        TextDecorations = Underline ? Avalonia.Media.TextDecorations.Underline : null;
    }

    protected override void OnPointerEntered(PointerEventArgs e)
    {
        base.OnPointerEntered(e);
        TextDecorations = Avalonia.Media.TextDecorations.Underline;
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        TextDecorations = Underline ? Avalonia.Media.TextDecorations.Underline : null;
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (e.InitialPressMouseButton != MouseButton.Left || string.IsNullOrEmpty(NavigateUri)) return;
        e.Handled = true;
        RaiseEvent(new RequestNavigateEventArgs(RequestNavigateEvent, new Uri(NavigateUri)));
    }
}
