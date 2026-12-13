// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls.Shapes;
using Avalonia.Media.Transformation;

namespace AmericasLauncher;

// The sidebar's ambient glows: the same four drifting blobs as the Windows build (MainWindow.Sidebar.cs),
// moved by Avalonia transitions.
public partial class MainWindow
{
    private readonly Random _glowRandom = new();
    private DispatcherTimer? _glowTimer;
    private readonly List<(Ellipse Blob, bool LeftEdge)> _glows = new();

    private void StartSidebarGlow()
    {
        if (_glows.Count > 0) return;
        AddGlow(Color.FromRgb(0xFF, 0x4F, 0xA3), 420, 260, leftEdge: true, yFraction: 0.18);
        AddGlow(Color.FromRgb(0x7C, 0x5C, 0xFF), 460, 300, leftEdge: false, yFraction: 0.45);
        AddGlow(Color.FromRgb(0xFF, 0x4F, 0xA3), 380, 240, leftEdge: false, yFraction: 0.85);
        AddGlow(Color.FromRgb(0x7C, 0x5C, 0xFF), 400, 280, leftEdge: true, yFraction: 0.68);

        _glowTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(7) };
        _glowTimer.Tick += (_, _) => { foreach (var g in _glows) if (_glowRandom.NextDouble() < 0.6) Wander(g.Blob, g.LeftEdge); };
        _glowTimer.Start();
        StateChanged += (_, _) =>
        {
            if (WindowState == WindowState.Minimized) _glowTimer.Stop(); else _glowTimer.Start();
        };
    }

    private void AddGlow(Color c, double w, double h, bool leftEdge, double yFraction)
    {
        var brush = new RadialGradientBrush
        {
            GradientStops =
            {
                new GradientStop(Color.FromArgb(0x24, c.R, c.G, c.B), 0),
                new GradientStop(Color.FromArgb(0x10, c.R, c.G, c.B), 0.45),
                new GradientStop(Color.FromArgb(0x00, c.R, c.G, c.B), 1),
            },
        };
        var blob = new Ellipse
        {
            Width = w, Height = h, Fill = brush,
            RenderTransform = Place(EdgeX(w, leftEdge), 900 * yFraction - h / 2, 1, 1, _glowRandom.Next(0, 360)),
        };
        SidebarGlowCanvas.Children.Add(blob);
        _glows.Add((blob, leftEdge));
    }

    private static TransformOperations Place(double x, double y, double sx, double sy, double angle) =>
        TransformOperations.Parse(FormattableString.Invariant($"translate({x}px,{y}px) rotate({angle}deg) scale({sx},{sy})"));

    // The blob's centre sits just inside or just past its edge, so only its soft half shows.
    private double EdgeX(double w, bool leftEdge)
    {
        var panel = Math.Max(SidebarPanel.Bounds.Width, 68);
        var centre = leftEdge ? -40 + _glowRandom.NextDouble() * 70 : panel - 30 + _glowRandom.NextDouble() * 70;
        return centre - w / 2;
    }

    private void Wander(Ellipse blob, bool leftEdge)
    {
        var h = Math.Max(SidebarPanel.Bounds.Height, 400);
        var y = Math.Clamp(_glowRandom.NextDouble() * h - blob.Height / 2, -blob.Height * 0.4, h - blob.Height * 0.6);
        var sx = 0.75 + _glowRandom.NextDouble() * 0.7;
        blob.Transitions ??= new Transitions
        {
            new TransformOperationsTransition
            {
                Property = Visual.RenderTransformProperty,
                Duration = TimeSpan.FromSeconds(10 + _glowRandom.NextDouble() * 8),
                Easing = new SineEaseInOut(),
            },
        };
        blob.RenderTransform = Place(EdgeX(blob.Width, leftEdge), y, sx, 1.6 - sx * 0.6, _glowRandom.Next(0, 360));
    }
}
