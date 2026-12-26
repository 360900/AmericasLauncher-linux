// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Animation;
using Avalonia.Animation.Easings;

namespace AmericasLauncher;

/// <summary>Layout, scrolling and animation members the shared window code takes from WPF.</summary>
public static class WpfLayoutCompat
{
    extension(Control c)
    {
        public double ActualWidth => c.Bounds.Width;
        public double ActualHeight => c.Bounds.Height;
        public WpfTransformTo TransformToAncestor(Visual ancestor) => new(c, ancestor);

        public static AvaloniaProperty ForegroundProperty => TemplatedControl.ForegroundProperty;
        public static AvaloniaProperty BackgroundProperty => TemplatedControl.BackgroundProperty;
        public static AvaloniaProperty BorderBrushProperty => TemplatedControl.BorderBrushProperty;
    }

    extension(ScrollViewer s)
    {
        public double VerticalOffset => s.Offset.Y;
        public double ScrollableHeight => Math.Max(0, s.Extent.Height - s.Viewport.Height);
        public void ScrollToVerticalOffset(double y) => s.Offset = s.Offset.WithY(Math.Clamp(y, 0, s.ScrollableHeight));
        public void ScrollToTop() => s.ScrollToVerticalOffset(0);
    }
}

public readonly record struct WpfTransformTo(Visual From, Visual To)
{
    public Point Transform(Point p) => From.TranslatePoint(p, To) ?? p;
}

/// <summary>One-shot animations (WPF's BeginAnimation).</summary>
public static class Anim
{
    public static void Run(Animatable target, AvaloniaProperty<double> property, double? from, double to, int ms, Easing? easing = null)
    {
        target.Transitions = null;
        if (from is { } start) target.SetValue(property, start);
        target.Transitions = [new DoubleTransition { Property = property, Duration = TimeSpan.FromMilliseconds(ms), Easing = easing ?? new CubicEaseOut() }];
        Dispatcher.UIThread.Post(() => target.SetValue(property, to), DispatcherPriority.Background);
    }
}

public enum EasingMode { EaseIn, EaseOut, EaseInOut }

public interface IWpfEasing { Easing ToAvalonia(); }

public sealed class QuadraticEase : IWpfEasing
{
    public EasingMode EasingMode { get; set; } = EasingMode.EaseOut;
    public Easing ToAvalonia() => EasingMode switch
    {
        EasingMode.EaseIn => new QuadraticEaseIn(),
        EasingMode.EaseInOut => new QuadraticEaseInOut(),
        _ => new QuadraticEaseOut()
    };
}

public sealed class CubicEase : IWpfEasing
{
    public EasingMode EasingMode { get; set; } = EasingMode.EaseOut;
    public Easing ToAvalonia() => EasingMode switch
    {
        EasingMode.EaseIn => new CubicEaseIn(),
        EasingMode.EaseInOut => new CubicEaseInOut(),
        _ => new CubicEaseOut()
    };
}

public sealed class DoubleAnimation
{
    public double? From { get; set; }
    public double To { get; set; }
    public TimeSpan Duration { get; set; }
    public IWpfEasing? EasingFunction { get; set; }

    public DoubleAnimation(double to, TimeSpan duration) { To = to; Duration = duration; }
    public DoubleAnimation(double from, double to, TimeSpan duration) { From = from; To = to; Duration = duration; }
}

public static class WpfAnimationCompat
{
    extension(Animatable target)
    {
        public void BeginAnimation(AvaloniaProperty<double> property, DoubleAnimation animation) =>
            Anim.Run(target, property, animation.From, animation.To,
                Math.Max(1, (int)animation.Duration.TotalMilliseconds), animation.EasingFunction?.ToAvalonia());
    }
}
