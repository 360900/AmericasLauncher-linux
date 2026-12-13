#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Automation;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher;

// Collapsible sidebar: the full menu (240 px) or an icon rail (68 px). Only the look changes; every
// nav item, handler and page stays the same. The choice is saved in AppConfig.SidebarCollapsed.
public partial class MainWindow
{
    private const double SidebarExpandedWidth = 256;
    private const double SidebarCollapsedWidth = 68;

    private void SidebarToggle_Click(object sender, RoutedEventArgs e)
    {
        _config.SidebarCollapsed = !_config.SidebarCollapsed;
        _configService.Save(_config);
        ApplySidebarState(animate: true);
    }

    private void LaunchGroupToggle_Click(object sender, RoutedEventArgs e)
    {
        _config.LaunchMenuCollapsed = !_config.LaunchMenuCollapsed;
        _configService.Save(_config);
        ApplyLaunchGroupState(animate: true);
    }

    // Folds the runner pages (CNF, Darner) under Launch; the chevron turns with it.
    private void ApplyLaunchGroupState(bool animate)
    {
        // The rail has no fold button. Keep the runner icons reachable while remembering the full menu preference.
        bool folded = !_config.SidebarCollapsed && _config.LaunchMenuCollapsed;
#if AVALONIA
        LaunchSubItems.IsVisible = !folded;
#else
        AnimateLaunchSubItems(folded, animate && SystemParameters.ClientAreaAnimation);
#endif
#if AVALONIA
        LaunchGroupChevron.Angle = folded ? 0 : 180;
#else
        double angle = folded ? 0 : 180;
        if (animate && SystemParameters.ClientAreaAnimation)
            LaunchGroupChevron.BeginAnimation(System.Windows.Media.RotateTransform.AngleProperty,
                new DoubleAnimation(angle, TimeSpan.FromMilliseconds(180)) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } });
        else
        {
            LaunchGroupChevron.BeginAnimation(System.Windows.Media.RotateTransform.AngleProperty, null);
            LaunchGroupChevron.Angle = angle;
        }
#endif
        var tip = Localizer.T(folded ? "Show runner pages" : "Hide runner pages");
        LaunchGroupToggle.ToolTip = tip;
        AutomationProperties.SetName(LaunchGroupToggle, tip);
    }

#if !AVALONIA
    // The runner pages slide open/closed: height and opacity ease together, then the fixed height is
    // released so the list sizes itself again (a language change can alter its height).
    private void AnimateLaunchSubItems(bool fold, bool animate)
    {
        var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
        LaunchSubItems.BeginAnimation(HeightProperty, null);
        LaunchSubItems.BeginAnimation(OpacityProperty, null);
        if (!animate)
        {
            LaunchSubItems.Height = double.NaN;
            LaunchSubItems.Opacity = 1;
            LaunchSubItems.Visibility = fold ? Visibility.Collapsed : Visibility.Visible;
            return;
        }

        double from = LaunchSubItems.Visibility == Visibility.Visible ? LaunchSubItems.ActualHeight : 0;
        LaunchSubItems.Visibility = Visibility.Visible;
        LaunchSubItems.Height = double.NaN;
        LaunchSubItems.Measure(new Size(LaunchSubItems.ActualWidth > 0 ? LaunchSubItems.ActualWidth : double.PositiveInfinity, double.PositiveInfinity));
        double full = LaunchSubItems.DesiredSize.Height;
        double to = fold ? 0 : full;
        var duration = TimeSpan.FromMilliseconds(fold ? 160 : 220);

        var height = new DoubleAnimation(from, to, duration) { EasingFunction = ease };
        height.Completed += (_, _) =>
        {
            if ((!_config.SidebarCollapsed && _config.LaunchMenuCollapsed) != fold) return; // a newer toggle took over
            LaunchSubItems.BeginAnimation(HeightProperty, null);
            LaunchSubItems.Height = double.NaN;
            if (fold) LaunchSubItems.Visibility = Visibility.Collapsed;
        };
        LaunchSubItems.BeginAnimation(HeightProperty, height);
        LaunchSubItems.BeginAnimation(OpacityProperty,
            new DoubleAnimation(fold ? 1 : 0, fold ? 0 : 1, duration) { EasingFunction = ease });
    }

    // Ambient glows: four soft, stretched blobs (two pink, two violet) that hug the sidebar's edges.
    // Each one wanders a short way at a time and keeps changing its own stretch and angle, so the
    // shapes stay irregular and never settle into circles. Low alpha, long eases, 30 fps.
    private readonly Random _glowRandom = new();
    private System.Windows.Threading.DispatcherTimer? _glowTimer;
    private readonly List<(Ellipse Blob, bool LeftEdge)> _glows = new();

    private void StartSidebarGlow()
    {
        if (_glows.Count > 0) return;
        AddGlow(0xFF, 0x4F, 0xA3, 420, 260, leftEdge: true, yFraction: 0.18);
        AddGlow(0x7C, 0x5C, 0xFF, 460, 300, leftEdge: false, yFraction: 0.45);
        AddGlow(0xFF, 0x4F, 0xA3, 380, 240, leftEdge: false, yFraction: 0.85);
        AddGlow(0x7C, 0x5C, 0xFF, 400, 280, leftEdge: true, yFraction: 0.68);

        if (!SystemParameters.ClientAreaAnimation) return; // still shapes, no motion
        _glowTimer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(7) };
        _glowTimer.Tick += (_, _) => { foreach (var g in _glows) if (_glowRandom.NextDouble() < 0.6) Wander(g.Blob, g.LeftEdge); };
        _glowTimer.Start();
        foreach (var g in _glows) Wander(g.Blob, g.LeftEdge);
        // Drift only while the launcher is in front. A moving glow keeps the graphics card drawing, also behind a
        // running game; the shapes finish their last move and then rest.
        Deactivated += (_, _) => _glowTimer.Stop();
        Activated += (_, _) => _glowTimer.Start();
    }

    private void AddGlow(byte r, byte g, byte b, double w, double h, bool leftEdge, double yFraction)
    {
        var c = System.Windows.Media.Color.FromRgb(r, g, b);
        System.Windows.Media.Color A(byte a) => System.Windows.Media.Color.FromArgb(a, c.R, c.G, c.B);
        var brush = new System.Windows.Media.RadialGradientBrush
        {
            GradientOrigin = new Point(0.4 + _glowRandom.NextDouble() * 0.2, 0.4 + _glowRandom.NextDouble() * 0.2),
            GradientStops =
            {
                new System.Windows.Media.GradientStop(A(0x24), 0),
                new System.Windows.Media.GradientStop(A(0x10), 0.45),
                new System.Windows.Media.GradientStop(A(0x00), 1)
            }
        };
        var blob = new Ellipse { Width = w, Height = h, Fill = brush, RenderTransformOrigin = new Point(0.5, 0.5) };
        var group = new System.Windows.Media.TransformGroup();
        group.Children.Add(new System.Windows.Media.ScaleTransform(1, 1));
        group.Children.Add(new System.Windows.Media.RotateTransform(_glowRandom.Next(0, 360)));
        group.Children.Add(new System.Windows.Media.TranslateTransform(EdgeX(w, leftEdge), 900 * yFraction - h / 2));
        blob.RenderTransform = group;
        SidebarGlowCanvas.Children.Add(blob);
        _glows.Add((blob, leftEdge));
    }

    // The blob's centre sits just inside or just past its edge, so only its soft half shows.
    private double EdgeX(double w, bool leftEdge)
    {
        double panel = Math.Max(SidebarPanel.ActualWidth, 68);
        double centre = leftEdge ? -40 + _glowRandom.NextDouble() * 70 : panel - 30 + _glowRandom.NextDouble() * 70;
        return centre - w / 2;
    }

    private void Wander(Ellipse blob, bool leftEdge)
    {
        if (blob.RenderTransform is not System.Windows.Media.TransformGroup group) return;
        var scale = (System.Windows.Media.ScaleTransform)group.Children[0];
        var rotate = (System.Windows.Media.RotateTransform)group.Children[1];
        var move = (System.Windows.Media.TranslateTransform)group.Children[2];

        double h = Math.Max(SidebarPanel.ActualHeight, 400);
        // A short step up or down, kept on the sidebar; the edge side never changes.
        double y = Math.Clamp(move.Y + (_glowRandom.NextDouble() - 0.5) * h * 0.35, -blob.Height * 0.4, h - blob.Height * 0.6);
        var span = TimeSpan.FromSeconds(10 + _glowRandom.NextDouble() * 8);

        Animate(move, System.Windows.Media.TranslateTransform.XProperty, EdgeX(blob.Width, leftEdge), span);
        Animate(move, System.Windows.Media.TranslateTransform.YProperty, y, span);
        // Stretch one way, squeeze the other: the shape keeps changing as it drifts.
        double sx = 0.75 + _glowRandom.NextDouble() * 0.7;
        Animate(scale, System.Windows.Media.ScaleTransform.ScaleXProperty, sx, span);
        Animate(scale, System.Windows.Media.ScaleTransform.ScaleYProperty, 1.6 - sx * 0.6 + _glowRandom.NextDouble() * 0.2, span);
        Animate(rotate, System.Windows.Media.RotateTransform.AngleProperty, rotate.Angle + (_glowRandom.NextDouble() - 0.5) * 70, span);
    }

    private static void Animate(System.Windows.Media.Animation.IAnimatable target, DependencyProperty property, double to, TimeSpan span)
    {
        var anim = new DoubleAnimation(to, span) { EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut } };
        Timeline.SetDesiredFrameRate(anim, 30);
        target.BeginAnimation(property, anim);
    }
#endif

    private void ApplySidebarState(bool animate)
    {
        ApplyLaunchGroupState(animate: false);
        bool collapsed = _config.SidebarCollapsed;
        double target = collapsed ? SidebarCollapsedWidth : SidebarExpandedWidth;

        // Labels go away before the rail narrows, and come back once it is wide again.
        if (collapsed) SetSidebarLabels(true);

#if AVALONIA
        SidebarPanel.Width = target;   // the width transition is in MainWindow.axaml
        if (!collapsed) SetSidebarLabels(false);
#else
        if (animate && SystemParameters.ClientAreaAnimation)
        {
            var anim = new DoubleAnimation(target, TimeSpan.FromMilliseconds(collapsed ? 160 : 220))
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };
            if (!collapsed) anim.Completed += (_, _) => { if (!_config.SidebarCollapsed) SetSidebarLabels(false); };
            SidebarPanel.BeginAnimation(WidthProperty, anim);
        }
        else
        {
            SidebarPanel.BeginAnimation(WidthProperty, null);
            SidebarPanel.Width = target;
            if (!collapsed) SetSidebarLabels(false);
        }
#endif

        var tip = collapsed ? "Expand menu" : "Collapse menu";
        SidebarToggleButton.ToolTip = Localizer.T(tip);
        AutomationProperties.SetName(SidebarToggleButton, Localizer.T(tip));
    }

    private void SetSidebarLabels(bool collapsed)
    {
        // Brand: only the toggle stays in the rail, centred.
        SidebarLogo.Visibility = collapsed ? Visibility.Collapsed : Visibility.Visible;
        SidebarBrandText.Visibility = collapsed ? Visibility.Collapsed : Visibility.Visible;
        SidebarBrand.Margin = collapsed ? new Thickness(0) : new Thickness(8, 0, 0, 0);
        Grid.SetColumn(SidebarToggleButton, collapsed ? 0 : 2);
        Grid.SetColumnSpan(SidebarToggleButton, collapsed ? 3 : 1);
        SidebarToggleButton.HorizontalAlignment = collapsed ? HorizontalAlignment.Center : HorizontalAlignment.Right;

#if AVALONIA
        _railDot?.Dispose();
        _railDot = collapsed ? SettingsRailDot.Bind(IsVisibleProperty, SettingsUpdateDot.GetObservable(IsVisibleProperty)) : null;
        if (!collapsed) SettingsRailDot.IsVisible = false;
#else
        if (collapsed) SettingsRailDot.SetBinding(VisibilityProperty, new Binding(nameof(Visibility)) { Source = SettingsUpdateDot });
        else { BindingOperations.ClearBinding(SettingsRailDot, VisibilityProperty); SettingsRailDot.Visibility = Visibility.Collapsed; }
#endif

        LaunchSubLine.Visibility = collapsed ? Visibility.Collapsed : Visibility.Visible;
        LaunchGroupToggle.Visibility = collapsed ? Visibility.Collapsed : Visibility.Visible;
        // Leave the scrollbar outside the tiles, even in a short window.
        SidebarPanel.Padding = collapsed ? new Thickness(0, 16, 0, 16) : new Thickness(14, 16, 14, 16);
        SidebarContent.MaxWidth = collapsed ? 48 : double.PositiveInfinity;

        // Category labels in the full menu; plain dividers between the same groups in the rail.
        foreach (UIElement label in new UIElement[] { NavPlayLabel, NavLibraryLabel, NavMoreLabel })
            label.Visibility = collapsed ? Visibility.Collapsed : Visibility.Visible;
        foreach (var divider in new[] { NavPlayDivider, NavLibraryDivider, NavMoreDivider })
            divider.Visibility = collapsed ? Visibility.Visible : Visibility.Collapsed;

        // Toolbar: a row when expanded, a column in the rail.
        foreach (UIElement child in SidebarToolbar.Children)
        {
            var dock = collapsed ? Dock.Top : (ReferenceEquals(child, QuitButton) ? Dock.Right : Dock.Left);
            DockPanel.SetDock(child, dock);
            if (child is FrameworkElement fe) fe.HorizontalAlignment = collapsed ? HorizontalAlignment.Center : HorizontalAlignment.Stretch;
        }

        foreach (var item in SidebarNavItems())
            SetNavItemCollapsed(item, collapsed);

        // Discord: in the rail, just the logo.
        DiscordButtonLabel.Visibility = collapsed ? Visibility.Collapsed : Visibility.Visible;
        DiscordButton.Margin = collapsed ? new Thickness(0, 4, 0, 4) : new Thickness(6, 0, 0, 0);

        // Coffee: in the rail, just the cup centred in its tile.
        if (CoffeeButton.Content is StackPanel coffee && coffee.Children.Count > 1)
        {
            coffee.Children[1].Visibility = collapsed ? Visibility.Collapsed : Visibility.Visible;
            if (coffee.Children[0] is FrameworkElement cup) cup.Margin = collapsed ? new Thickness(0) : new Thickness(2, 0, 12, 0);
        }
        CoffeeButton.HorizontalContentAlignment = collapsed ? HorizontalAlignment.Center : HorizontalAlignment.Left;
        CoffeeButton.Padding = collapsed ? new Thickness(0) : new Thickness(7, 0, 10, 0);
    }

    private IEnumerable<ContentControl> SidebarNavItems() => new ContentControl[]
    {
        HomeNavButton, ReleaseNotesNavButton, LaunchNavButton, CnfNavButton, NvidiaNavButton,
        SaveNavButton, SaveBackupNavButton, ModsNavButton, RuntimeNavButton, DownloadGameNavButton, PortStatusNavButton,
        SettingsNavButton
    };

    // Icon items keep their icon (and the Settings update dot); every other child is the label.
    // Launch sub-pages swap their name for a short monogram. The label's text stays the tooltip,
    // bound live so a language change still shows up.
    private readonly Dictionary<ContentControl, object?> _navOriginalTips = new();
#if AVALONIA
    private IDisposable? _railDot;
#endif

    private void SetNavItemCollapsed(ContentControl item, bool collapsed)
    {
        TextBlock? label = null;
        item.Tag = collapsed ? "Rail" : null;
        if (item.Content is Panel row and not Grid)
        {
            // The first child is the icon and always stays; the rest is the label (and badge / update dot).
            for (int i = 1; i < row.Children.Count; i++)
            {
                var child = row.Children[i];
                if (child is TextBlock tb && label == null) label = tb;
                child.Visibility = collapsed ? Visibility.Collapsed : Visibility.Visible;
            }
        }
        else if (item.Content is Grid sub)
        {
            // The monogram shows in the rail and everything else in the full menu. The name is a TextBlock, or
            // (Larp Based) a row with the name and its "New" badge: that row has to go too, or it sits under the monogram.
            foreach (UIElement child in sub.Children)
            {
                bool mono = child is TextBlock { Tag: "Monogram" };
                if (!mono) label ??= child as TextBlock ?? (child as Panel)?.Children.OfType<TextBlock>().FirstOrDefault();
                child.Visibility = mono == collapsed ? Visibility.Visible : Visibility.Collapsed;
            }
        }

#if AVALONIA
        if (label == null) return;
        if (collapsed)
        {
            if (!_navOriginalTips.ContainsKey(item)) _navOriginalTips[item] = item.ToolTip;
            Avalonia.Controls.ToolTip.SetPlacement(item, PlacementMode.Right);
            item.ToolTip = label.Text;
        }
        else if (_navOriginalTips.Remove(item, out var original)) item.ToolTip = original;
#else
        if (label == null) return;
        if (collapsed)
        {
            if (!_navOriginalTips.ContainsKey(item)) _navOriginalTips[item] = item.ReadLocalValue(ToolTipProperty);
            var tip = new ToolTip { Placement = System.Windows.Controls.Primitives.PlacementMode.Right };
            tip.SetBinding(ContentControl.ContentProperty, new Binding(nameof(TextBlock.Text)) { Source = label });
            item.ToolTip = tip;
            item.SetBinding(AutomationProperties.NameProperty, new Binding(nameof(TextBlock.Text)) { Source = label });
        }
        else if (_navOriginalTips.Remove(item, out var original))
        {
            if (original == DependencyProperty.UnsetValue) item.ClearValue(ToolTipProperty);
            else item.ToolTip = original;
            BindingOperations.ClearBinding(item, AutomationProperties.NameProperty);
        }
#endif
    }
}
