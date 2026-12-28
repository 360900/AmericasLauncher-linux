// Windows only: src/AmericasLauncher.Linux has its own version.
#if !AVALONIA
// SPDX-License-Identifier: GPL-2.0-only
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using AmericasLauncher.Models;

namespace AmericasLauncher;

// How the cover art is used on the runner pages: whole and unobstructed beside each banner's text, as a portrait on
// every runner row. Text sits on a solid colour, never on the picture's detail.
public partial class MainWindow
{
    private const double ArtFeather = 0.26;   // the share of the picture that fades in from the banner's solid colour
    private bool _keyArtApplied;
    private ImageSource? _keyArtCover;   // the same key art, reused by the LMB panel

    private void ApplyKeyArt(ImageSource cover)
    {
        if (_keyArtApplied) return;
        _keyArtApplied = true;
        _keyArtCover = cover;

        foreach (var view in new FrameworkElement[] { RunnerView, DarnerView })
            view.Resources["Surface.BannerContent"] = Brushes.Transparent;
        AddKeyArt(LaunchBanner, LaunchBannerText, cover);
        AddKeyArt(CnfBanner, CnfBannerText, cover);
        AddKeyArt(DarnerBanner, DarnerBannerText, cover);
        RunnerRail.SetResourceReference(Border.BackgroundProperty, "Surface.CoverRail");

        foreach (var card in _launchGameCards.Values) card.ApplyCoverArt();
        RefreshRunnerCards(); // Apply the installed state to the newly visible portraits.
    }

    /// <summary>The whole picture at the banner's right, at the banner's height, fading into a solid ground that carries
    /// the text. A banner too narrow for both shows the picture only as a faint background.</summary>
    internal static void AddKeyArt(Border banner, FrameworkElement text, ImageSource cover)
    {
        var art = new Border
        {
            HorizontalAlignment = HorizontalAlignment.Right,
            CornerRadius = new CornerRadius(0, 16, 16, 0),
            IsHitTestVisible = false,
        };
        // In a right-to-left language the column mirrors (the fade still faces the text), the picture itself does not.
        var picture = new Border
        {
            FlowDirection = FlowDirection.LeftToRight,
            Background = new ImageBrush(cover) { Stretch = Stretch.UniformToFill },
        };
        art.Child = picture;
        RenderOptions.SetBitmapScalingMode(picture, BitmapScalingMode.HighQuality);
        var feather = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(1, 0) };
        feather.GradientStops.Add(new GradientStop(Colors.Transparent, 0));
        feather.GradientStops.Add(new GradientStop(Color.FromArgb(0x59, 0, 0, 0), ArtFeather / 2));
        feather.GradientStops.Add(new GradientStop(Colors.Black, ArtFeather));

        var content = banner.Child;
        banner.Child = null;
        var host = new Grid();
        host.Children.Add(art);
        host.Children.Add(content);
        banner.SetResourceReference(Border.BackgroundProperty, "Surface.CoverBanner");
        banner.Child = host;

        void Place()
        {
            double width = banner.ActualWidth, height = banner.ActualHeight;
            if (width <= 0 || height <= 0) return;
            var beside = width >= 640;
            // Sized from the banner's set height, not its current one: a runner with more rows of buttons must not
            // get a bigger picture than the next.
            var reference = banner.MinHeight > 0 ? banner.MinHeight : height;
            art.Width = beside ? Math.Min(reference * cover.Width / cover.Height, width * 0.62) : width;
            art.CornerRadius = beside ? new CornerRadius(0, 16, 16, 0) : new CornerRadius(16);
            // The picture is not mirrored, so its rounded side swaps in a right-to-left layout.
            var mirrored = banner.FlowDirection == FlowDirection.RightToLeft;
            picture.CornerRadius = !beside ? art.CornerRadius : mirrored ? new CornerRadius(16, 0, 0, 16) : art.CornerRadius;
            art.Opacity = beside ? 1 : 0.1;
            art.OpacityMask = beside ? feather : null;
            // The text may reach into the fade, where the picture is still nearly the ground colour.
            text.MaxWidth = beside ? Math.Max(440, width - art.Width * (1 - ArtFeather / 2) - 32) : Math.Max(0, width - 52);
        }
        banner.SizeChanged += (_, _) => Place();
        DependencyPropertyDescriptor.FromProperty(FrameworkElement.FlowDirectionProperty, typeof(Border)).AddValueChanged(banner, (_, _) => Place());
        Place();
    }
}

/// <summary>A square cut from the cover collage for each runner, so every row has a face of its own.</summary>
public static class CoverPortraits
{
    // Centre and side of each subject, in the pixels of the 1672x941 collage; another picture is cut at the same places.
    private static readonly (double X, double Y, double Side)[] Subjects =
    {
        (455, 245, 230), (645, 140, 230), (1430, 190, 240), (1060, 195, 300), (180, 185, 260),
        (170, 555, 240), (505, 725, 300), (855, 780, 260), (1185, 485, 250), (1505, 625, 300), (795, 490, 440),
    };

    private static readonly Dictionary<string, int> Known = new(StringComparer.OrdinalIgnoreCase)
    {
        [RunnerIds.Custom] = 0, [RunnerIds.Custom2] = 1, [RunnerIds.Custom3] = 9, [RunnerIds.Darner] = 2, [RunnerIds.Sandbar] = 3, [RunnerIds.Bogdy] = 7,
        [RunnerIds.Vodka] = 5, [RunnerIds.VodkaRdna] = 9, [RunnerIds.VodkaContinued] = 5, [RunnerIds.FoxHound] = 4, [RunnerIds.ReVictory] = 8,
        [RunnerIds.CnfCommunity] = 6, [RunnerIds.CnfAmd] = 9, [RunnerIds.CnfGimzzy] = 10, [RunnerIds.CnfOriginal] = 0,
    };

    private static readonly Dictionary<string, ImageBrush> Cache = new(StringComparer.OrdinalIgnoreCase);

    public static Visibility ArtVisibility => MainWindow.LoadCoverArt() != null ? Visibility.Visible : Visibility.Collapsed;
    public static Visibility PlainVisibility => MainWindow.LoadCoverArt() != null ? Visibility.Collapsed : Visibility.Visible;
    public static IMultiValueConverter Converter { get; } = new RunnerPortraitConverter();

    public static ImageBrush? Brush(string key)
    {
        if (MainWindow.LoadCoverArt() is not { } cover) return null;
        if (Cache.TryGetValue(key, out var cached)) return cached;
        var (x, y, side) = Subjects[Known.TryGetValue(key, out var i) ? i : key.Sum(c => c) % Subjects.Length];
        var brush = new ImageBrush(cover)
        {
            Viewbox = new Rect((x - side / 2) / 1672, (y - side / 2) / 941, side / 1672, side / 941),
            ViewboxUnits = BrushMappingMode.RelativeToBoundingBox,
            Stretch = Stretch.UniformToFill,
        };
        RenderOptions.SetBitmapScalingMode(brush, BitmapScalingMode.HighQuality);
        brush.Freeze();
        return Cache[key] = brush;
    }

    /// <summary>The build's own picture from PortWatch, or else its cut of the cover.</summary>
    internal static Brush? Brush(RunnerCard card, string key)
    {
        if (card.Logo is not ImageSource logo) return Brush(key);
        var tile = new RectangleGeometry(new Rect(0, 0, 44, 44));
        var drawing = new DrawingGroup();
        // Dark in both themes, so a see-through white logo stays visible.
        drawing.Children.Add(new GeometryDrawing(new SolidColorBrush(Color.FromRgb(0x2A, 0x2A, 0x30)), null, tile));
        drawing.Children.Add(new GeometryDrawing(new ImageBrush(logo) { Stretch = Stretch.UniformToFill }, null, tile));
        RenderOptions.SetBitmapScalingMode(drawing, BitmapScalingMode.HighQuality);
        return new DrawingBrush(drawing);
    }

    // Bound to the card itself, and to its Logo so the square is drawn again when the picture arrives.
    private sealed class RunnerPortraitConverter : IMultiValueConverter
    {
        public object? Convert(object[] values, Type targetType, object? parameter, CultureInfo culture) =>
            values[0] is RunnerCard card ? Brush(card, card.RunnerId) : null;

        public object[] ConvertBack(object value, Type[] targetTypes, object? parameter, CultureInfo culture) =>
            throw new NotSupportedException();
    }
}
#endif
