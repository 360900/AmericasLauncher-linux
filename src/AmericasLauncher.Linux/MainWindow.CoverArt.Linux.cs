// SPDX-License-Identifier: GPL-2.0-only
using System.Globalization;
using AmericasLauncher.Models;
using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;

namespace AmericasLauncher;

// The cover art on the runner pages, as MainWindow.CoverArt.cs draws it on Windows: unobstructed beside each banner's
// text, and as a portrait on every runner row. Text sits on a solid colour, never on the picture's detail.
public partial class MainWindow
{
    private const double ArtFeather = 0.26;   // the share of the picture that fades in from the banner's solid colour
    private bool _keyArtApplied;
    private Bitmap? _keyArtCover;   // the same key art, reused by the LMB panel

    private void ApplyKeyArt(Bitmap cover)
    {
        if (_keyArtApplied) return;
        _keyArtApplied = true;
        _keyArtCover = cover;

        foreach (var view in new Control[] { RunnerView, DarnerView })
            view.Resources["Surface.BannerContent"] = Brushes.Transparent;
        AddKeyArt(LaunchBanner, LaunchBannerText, cover);
        AddKeyArt(CnfBanner, CnfBannerText, cover);
        AddKeyArt(DarnerBanner, DarnerBannerText, cover);
        RunnerRail.SetResourceReference(Border.BackgroundProperty, "Surface.CoverRail");

        foreach (var card in _launchGameCards.Values) card.ApplyCoverArt();
        RefreshRunnerCards(); // Apply the installed state to the newly visible portraits.
    }

    private static SolidColorBrush Solid(byte r, byte g, byte b) => new(Color.FromRgb(r, g, b));

    /// <summary>The whole picture at the banner's right, at the banner's height, fading into a solid ground that carries
    /// the text. A banner too narrow for both shows the picture only as a faint background.</summary>
    internal static void AddKeyArt(Border banner, Control text, Bitmap cover)
    {
        var art = new Border
        {
            HorizontalAlignment = HorizontalAlignment.Right,
            IsHitTestVisible = false,
        };
        // In a right-to-left language the column mirrors (the fade still faces the text), the picture itself does not.
        var picture = new Border
        {
            FlowDirection = FlowDirection.LeftToRight,
            Background = new ImageBrush(cover) { Stretch = Stretch.UniformToFill },
        };
        art.Child = picture;
        RenderOptions.SetBitmapInterpolationMode(picture, BitmapInterpolationMode.HighQuality);
        var feather = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Colors.Transparent, 0),
                new GradientStop(Color.FromArgb(0x59, 0, 0, 0), ArtFeather / 2),
                new GradientStop(Colors.Black, ArtFeather),
            },
        };

        var content = banner.Child!;
        banner.Child = null;
        var host = new Grid();
        host.Children.Add(art);
        host.Children.Add(content);
        banner.Background = Solid(0x18, 0x15, 0x20);
        banner.Child = host;

        void Place()
        {
            double width = banner.Bounds.Width, height = banner.Bounds.Height;
            if (width <= 0 || height <= 0) return;
            var beside = width >= 640;
            art.Width = beside ? Math.Min(height * cover.Size.Width / cover.Size.Height, width * 0.62) : width;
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
        banner.PropertyChanged += (_, e) => { if (e.Property == Visual.FlowDirectionProperty) Place(); };
        Place();
    }

    /// <summary>Turns a CNF version row's status tile into its portrait, with the state icon as a corner badge.</summary>
    private static void AddPortrait(TextBlock icon, Border tint, string key)
    {
        if (icon.Parent is not Grid tile || CoverPortraits.Brush(key) is not { } portrait) return;
        tile.Width = tile.Height = 44;
        tile.Children.Clear();
        tile.Children.Add(new Border { CornerRadius = new CornerRadius(10), Background = portrait, FlowDirection = FlowDirection.LeftToRight });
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
        badge.Children.Add(new Border { CornerRadius = new CornerRadius(9), Background = Solid(0x14, 0x12, 0x1A) });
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
        ["custom"] = 0, ["custom2"] = 1, ["custom3"] = 9, ["nvidia"] = 2, ["darner"] = 2, ["sandbar"] = 3, ["victory-bogdy"] = 7,
        ["vodka"] = 5, ["vodka-rdna"] = 5, ["vodka-continued"] = 5, ["foxhound"] = 4, ["revictory"] = 8,
        ["coroq"] = 8, ["pengvin"] = 1, ["tequila"] = 3, ["lmb"] = 6, ["xmem"] = 9, ["bazzite"] = 0,
        ["cnf-community"] = 6, ["cnf-amd"] = 9, ["cnf-gimzzy"] = 10, ["cnf-original"] = 0,
    };

    private static readonly Dictionary<string, ImageBrush> Cache = new(StringComparer.OrdinalIgnoreCase);

    public static bool HasArt => MainWindow.LoadCoverArt() != null;
    public static bool Plain => !HasArt;
    public static Visibility PlainVisibility => Plain ? Visibility.Visible : Visibility.Collapsed;
    public static Visibility ArtVisibility => HasArt ? Visibility.Visible : Visibility.Collapsed;
    public static IMultiValueConverter Converter { get; } = new RunnerPortraitConverter();

    public static ImageBrush? Brush(string key)
    {
        if (MainWindow.LoadCoverArt() is not { } cover) return null;
        if (Cache.TryGetValue(key, out var cached)) return cached;
        var (x, y, side) = Subjects[Known.TryGetValue(key, out var i) ? i : key.Sum(c => c) % Subjects.Length];
        return Cache[key] = new ImageBrush(cover)
        {
            SourceRect = new RelativeRect((x - side / 2) / 1672, (y - side / 2) / 941, side / 1672, side / 941, RelativeUnit.Relative),
            Stretch = Stretch.UniformToFill,
        };
    }

    /// <summary>The build's own picture from PortWatch, or else its cut of the cover.</summary>
    internal static IBrush? Brush(RunnerCard card, string key)
    {
        if (card.Logo is not Bitmap logo) return Brush(key);
        var tile = new RectangleGeometry(new Rect(0, 0, 44, 44));
        var drawing = new DrawingGroup();
        // Dark in both themes, so a see-through white logo stays visible.
        drawing.Children.Add(new GeometryDrawing { Brush = new SolidColorBrush(Color.FromRgb(0x2A, 0x2A, 0x30)), Geometry = tile });
        drawing.Children.Add(new GeometryDrawing { Brush = new ImageBrush(logo) { Stretch = Stretch.UniformToFill }, Geometry = tile });
        return new DrawingBrush(drawing);
    }

    // Bound to the card itself, and to its Logo so the square is drawn again when the picture arrives.
    private sealed class RunnerPortraitConverter : IMultiValueConverter
    {
        public object? Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture) => values[0] switch
        {
            RunnerCard card => Brush(card, card.RunnerId),
            RunnerProfile runner => Brush(runner.Id),
            _ => null,
        };
    }
}
