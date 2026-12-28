// SPDX-License-Identifier: GPL-2.0-only
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher;

// First-start welcome: a short intro (logo, "Welcome to", the launcher's name) over the launcher's skyline art,
// then the welcome setup window opens on top of the dimmed art. A click or a key skips the intro. Only opacity and
// transforms are animated, so it stays light.
public partial class MainWindow
{
    /// <summary>True until the welcome setup has been finished (or was never due on an existing install).</summary>
    private bool WelcomePending => _config.WelcomeSetupDone != true;

    private void StartWelcomeIntroIfPending()
    {
        if (WelcomePending) StartWelcomeIntro();
    }

#if AVALONIA
    private void StartWelcomeIntro()
    {
        Dispatcher.BeginInvoke(DispatcherPriority.Background, () =>
        {
            var setup = new WelcomeSetupWindow(this, _config);
            setup.ShowDialog();
            SyncLanguageBox();
            setup.AfterClose?.Invoke();
        });
    }
#else
    private void StartWelcomeIntro()
    {
        var animate = SystemParameters.ClientAreaAnimation;   // false when animations are turned off in Windows
        var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
        var display = (FontFamily)FindResource("Font.Display");

        var art = new Image
        {
            Source = new BitmapImage(new Uri("pack://application:,,,/AmericasLauncher;component/assets/background.jpg")),
            Stretch = Stretch.UniformToFill,
            Opacity = 0.75,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
        };
        var vignette = new Rectangle
        {
            Fill = Frozen(new RadialGradientBrush
            {
                RadiusX = 0.75,
                RadiusY = 0.75,
                GradientStops =
                {
                    new GradientStop(Color.FromArgb(0x8C, 0x0B, 0x0B, 0x10), 0.0),
                    new GradientStop(Color.FromArgb(0xD9, 0x0B, 0x0B, 0x10), 1.0),
                },
            }),
        };

        var logo = new Image
        {
            Source = new BitmapImage(new Uri("pack://application:,,,/AmericasLauncher;component/assets/logo.png")),
            Width = 148,
            FlowDirection = FlowDirection.LeftToRight,
        };
        RenderOptions.SetBitmapScalingMode(logo, BitmapScalingMode.HighQuality);
        var kicker = new TextBlock
        {
            Text = Localizer.T("Welcome to"),
            FontFamily = display,
            FontSize = 22,
            Foreground = ThemeBrushes.Get("Text.Secondary"),
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 28, 0, 0),
        };
        var name = new TextBlock
        {
            Text = "Americas Launcher",
            FontFamily = display,
            FontSize = 64,
            FontWeight = FontWeights.SemiBold,
            Foreground = Brushes.White,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 4, 0, 0),
        };
        var rule = new Rectangle
        {
            Width = 240,
            Height = 3,
            RadiusX = 1.5,
            RadiusY = 1.5,
            Margin = new Thickness(0, 20, 0, 0),
            Fill = Frozen(new LinearGradientBrush
            {
                StartPoint = new Point(0, 0),
                EndPoint = new Point(1, 0),
                GradientStops =
                {
                    new GradientStop(Color.FromRgb(0xE0, 0x30, 0x3F), 0.0),
                    new GradientStop(Color.FromRgb(0x9B, 0x46, 0x80), 0.55),
                    new GradientStop(Color.FromRgb(0x62, 0x69, 0xC0), 1.0),
                },
            }),
        };
        var content = new StackPanel
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Children = { logo, kicker, name, rule },
        };

        // An opaque layer over the whole window: the art hides the launcher and takes every click.
        var layer = new Grid
        {
            Background = Frozen(new SolidColorBrush(Color.FromRgb(0x0B, 0x0B, 0x10))),
            Focusable = true,
            FocusVisualStyle = null,
            ClipToBounds = true,
            Children = { art, vignette, content },
        };
        Grid.SetRowSpan(layer, Math.Max(1, RootGrid.RowDefinitions.Count));
        Grid.SetColumnSpan(layer, Math.Max(1, RootGrid.ColumnDefinitions.Count));
        Panel.SetZIndex(layer, 1000);
        RootGrid.Children.Add(layer);
        layer.Focus();

        var opened = false;
        void OpenSetup()
        {
            if (opened) return;
            opened = true;
            content.BeginAnimation(OpacityProperty, null);
            content.Visibility = Visibility.Collapsed;
            // Posted, so the modal window does not open from inside an animation or input callback.
            Dispatcher.BeginInvoke(DispatcherPriority.Background, () => ShowWelcomeSetup(layer));
        }
        layer.MouseDown += (_, _) => OpenSetup();
        layer.KeyDown += (_, _) => OpenSetup();

        // Each part fades in and rises a little, one after the other.
        void Reveal(FrameworkElement part, int delay)
        {
            if (!animate) return;
            var begin = TimeSpan.FromMilliseconds(delay);
            var time = TimeSpan.FromMilliseconds(650);
            var offset = new TranslateTransform(0, 18);
            part.RenderTransform = offset;
            part.Opacity = 0;
            part.BeginAnimation(OpacityProperty, new DoubleAnimation(1, time) { BeginTime = begin, EasingFunction = ease });
            offset.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(0, time) { BeginTime = begin, EasingFunction = ease });
        }
        Reveal(logo, 150);
        Reveal(kicker, 500);
        Reveal(name, 650);
        if (animate)
        {
            var grow = new ScaleTransform(0, 1);
            rule.RenderTransformOrigin = new Point(0.5, 0.5);
            rule.RenderTransform = grow;
            grow.BeginAnimation(ScaleTransform.ScaleXProperty,
                new DoubleAnimation(1, TimeSpan.FromMilliseconds(800)) { BeginTime = TimeSpan.FromMilliseconds(900), EasingFunction = ease });
        }

        var leave = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(450)) { BeginTime = TimeSpan.FromMilliseconds(2600) };
        leave.Completed += (_, _) => OpenSetup();
        content.BeginAnimation(OpacityProperty, leave);
    }

    private static T Frozen<T>(T brush) where T : Freezable
    {
        brush.Freeze();
        return brush;
    }

    private void ShowWelcomeSetup(Grid layer)
    {
        var setup = new WelcomeSetupWindow(this, _config);
        setup.ShowDialog();
        // The launcher's language box follows the language picked in the setup.
        SyncLanguageBox();

        var fade = new DoubleAnimation(0, TimeSpan.FromMilliseconds(SystemParameters.ClientAreaAnimation ? 300 : 0));
        fade.Completed += (_, _) => RootGrid.Children.Remove(layer);
        layer.IsHitTestVisible = false;
        layer.BeginAnimation(OpacityProperty, fade);

        // A runner picked in the setup that is installed from its own page starts now, with the launcher usable.
        setup.AfterClose?.Invoke();
    }

#endif

    /// <summary>Called by the welcome setup: saves the language and updates the launcher.</summary>
    internal void SetupLanguage(string language)
    {
        _config.Language = language;
        _configService.Save(_config);
        Localizer.SetLanguage(language);
        SyncLanguageBox();
        UpdateTitleSection(_titleNav);
        UpdatePlayTimeViews();
    }

    internal void SaveSetupProgress() => _configService.Save(_config);

    private void SyncLanguageBox()
    {
        _languageInit = true;
        LanguageBox.SelectedValue = Localizer.Language;
        _languageInit = false;
    }
}
