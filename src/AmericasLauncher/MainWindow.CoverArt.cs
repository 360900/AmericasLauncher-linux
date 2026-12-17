// Windows only: src/AmericasLauncher.Linux has its own version.
#if !AVALONIA
// SPDX-License-Identifier: GPL-2.0-only
using System.Globalization;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
#endif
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

        foreach (var view in new FrameworkElement[] { LaunchView, CnfView, NvidiaView })
            view.Resources["Surface.BannerContent"] = Brushes.Transparent;
        AddKeyArt(LaunchBanner, LaunchBannerText, cover);
        AddKeyArt(CnfBanner, CnfBannerText, cover);
        AddKeyArt(NvidiaBanner, NvidiaBannerText, cover);
        LaunchRail.SetResourceReference(Border.BackgroundProperty, "Surface.CoverRail");
        CnfRail.SetResourceReference(Border.BackgroundProperty, "Surface.CoverRail");

        AddPortrait(CnfCardVodkaIcon, CnfCardVodkaTint, "vodka");
        AddPortrait(CnfCardVodkaRdnaIcon, CnfCardVodkaRdnaTint, "vodka-rdna");
        AddPortrait(CnfCardCommunityIcon, CnfCardCommunityTint, "cnf-community");
        AddPortrait(CnfCardAmdIcon, CnfCardAmdTint, "cnf-amd");
        AddPortrait(CnfCardGimzzyIcon, CnfCardGimzzyTint, "cnf-gimzzy");
        AddPortrait(CnfCardLmbIcon, CnfCardLmbTint, "revictory");   // LMB uses the ReVIctory picture
        AddPortrait(CnfCardBogdyIcon, CnfCardBogdyTint, "foxhound");   // VIctory - Bogdy uses the FoxHound picture
        AddPortrait(CnfCardOriginalIcon, CnfCardOriginalTint, "cnf-original");
        UpdateCnfCards();   // the rows may have been coloured before they had portraits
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
            Background = new ImageBrush(cover) { Stretch = Stretch.UniformToFill },
        };
        RenderOptions.SetBitmapScalingMode(art, BitmapScalingMode.HighQuality);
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
            art.Opacity = beside ? 1 : 0.1;
            art.OpacityMask = beside ? feather : null;
            // The text may reach into the fade, where the picture is still nearly the ground colour.
            text.MaxWidth = beside ? Math.Max(440, width - art.Width * (1 - ArtFeather / 2) - 32) : Math.Max(0, width - 52);
        }
        banner.SizeChanged += (_, _) => Place();
        Place();
    }

    /// <summary>Turns a CNF version row's status tile into its portrait, with the state icon as a corner badge.</summary>
    private static void AddPortrait(TextBlock icon, Border tint, string key)
    {
        if (icon.Parent is not Grid tile || CoverPortraits.Brush(key) is not { } portrait) return;
        tile.Width = tile.Height = 44;
        tile.Children.Clear();
        tile.Children.Add(new Border { CornerRadius = new CornerRadius(10), Background = portrait });
        icon.FontSize = 9;
        icon.HorizontalAlignment = HorizontalAlignment.Center;
        icon.VerticalAlignment = VerticalAlignment.Center;
        // The same badge as a Launch runner card: a dark disc, the state's colour on it, the state's icon on top.
        var badge = new Grid
        {
            Width = 18, Height = 18,
            HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom,
            Margin = new Thickness(0, 0, -4, -4),
        };
        tint.Margin = new Thickness(2);
        tint.CornerRadius = new CornerRadius(7);
        tint.Opacity = 0.55;
        var disc = new Border { CornerRadius = new CornerRadius(9) };
        disc.SetResourceReference(Border.BackgroundProperty, "Surface.PortraitBadge");
        badge.Children.Add(disc);
        badge.Children.Add(tint);
        badge.Children.Add(icon);
        tile.Children.Add(badge);
    }

    /// <summary>A version that is not installed has a dimmed portrait, as on Launch.</summary>
    private static void DimPortrait(Border tint, bool installed)
    {
        if (tint.Parent is Grid { Parent: Grid tile } && tile.Children[0] is Border portrait)
            portrait.Opacity = installed ? 1 : 0.6;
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
        ["custom"] = 0, ["custom2"] = 1, ["custom3"] = 9, ["nvidia"] = 2, ["sandbar"] = 3, ["victory-bogdy"] = 7,
        ["vodka"] = 5, ["vodka-rdna"] = 9, ["foxhound"] = 4, ["revictory"] = 8,
        ["cnf-community"] = 6, ["cnf-amd"] = 9, ["cnf-gimzzy"] = 10, ["cnf-original"] = 0,
    };

    private static readonly Dictionary<string, ImageBrush> Cache = new(StringComparer.OrdinalIgnoreCase);

    public static Visibility ArtVisibility => MainWindow.LoadCoverArt() != null ? Visibility.Visible : Visibility.Collapsed;
    public static Visibility PlainVisibility => MainWindow.LoadCoverArt() != null ? Visibility.Collapsed : Visibility.Visible;
    public static IValueConverter Converter { get; } = new RunnerPortraitConverter();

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

    private sealed class RunnerPortraitConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
            value is RunnerProfile runner ? Brush(runner.Id) : null;

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
            Binding.DoNothing;
    }
}
#endif
