// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Runtime.InteropServices;
#if !AVALONIA
using System.Runtime.InteropServices.ComTypes;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
#else
using SkiaSharp;
#endif

namespace AmericasLauncher.Services;

/// <summary>
/// Windows shortcuts (.lnk) that start the launcher with --play, and the game's own Xbox logo turned into an .ico for
/// them. Written with the shell's IShellLink, so no script host is involved.
/// </summary>
internal static class ShortcutService
{
    /// <summary>The window starts minimized and does not take the focus (SW_SHOWMINNOACTIVE).</summary>
    private const int ShowMinNoActive = 7;
    private const int ShowNormal = 1;

    /// <summary>The logo files the game ships next to its exe, sharpest first.</summary>
    private static readonly string[] LogoFiles = ["xbs_logo_480.png", "xbs_logo_150.png", "xbs_logo_store.png", "xbs_logo_44.png"];

    /// <summary>Sizes in the .ico: the shell picks the closest one for the desktop, Start and the taskbar.</summary>
    private static readonly int[] IconSizes = [256, 48, 32, 24, 16];

    /// <summary>Writes (or replaces) a shortcut at <paramref name="linkPath"/>.</summary>
    public static void CreateLink(string linkPath, string target, string arguments, string workingDir, string? iconPath,
        string description, bool minimized)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(linkPath)!);
#if AVALONIA
        var desktopPath = linkPath.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase)
            ? linkPath[..^4] + ".desktop"
            : linkPath;
        var name = Path.GetFileNameWithoutExtension(desktopPath);
        var exec = string.IsNullOrWhiteSpace(arguments) ? $"\"{target}\"" : $"\"{target}\" {arguments}";
        var lines = new List<string>
        {
            "[Desktop Entry]",
            "Type=Application",
            $"Name={name}",
            $"Exec={exec}",
            $"Path={workingDir}",
            $"Comment={description}",
            "Categories=Game;"
        };
        if (!string.IsNullOrEmpty(iconPath))
            lines.Add($"Icon={iconPath}");
        File.WriteAllLines(desktopPath, lines);
        if (!OperatingSystem.IsWindows())
            File.SetUnixFileMode(desktopPath, (UnixFileMode)0b111_101_101);
#else
        var link = (IShellLinkW)new ShellLink();
        try
        {
            link.SetPath(target);
            link.SetArguments(arguments);
            link.SetWorkingDirectory(workingDir);
            link.SetDescription(description.Length > 259 ? description[..259] : description);
            link.SetShowCmd(minimized ? ShowMinNoActive : ShowNormal);
            link.SetIconLocation(string.IsNullOrEmpty(iconPath) ? target : iconPath, 0);
            ((IPersistFile)link).Save(linkPath, true);
        }
        finally
        {
            Marshal.FinalReleaseComObject(link);
        }
#endif
    }

    /// <summary>The first of the game's logo files found in <paramref name="folders"/>, or null.</summary>
    public static string? FindGameLogo(IEnumerable<string?> folders) => FindGameImage(folders, LogoFiles);

    /// <summary>The game's 1920x1080 splash (the art with the logo in the middle), or null.</summary>
    public static string? FindGameSplash(IEnumerable<string?> folders) => FindGameImage(folders, ["xbs_splash.png"]);

    private static string? FindGameImage(IEnumerable<string?> folders, string[] names)
    {
        foreach (var folder in folders)
        {
            if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder)) continue;
            foreach (var name in names)
            {
                var path = Path.Combine(folder, name);
                if (File.Exists(path)) return path;
            }
        }
        return null;
    }

    /// <summary>
    /// Writes a <paramref name="width"/> x <paramref name="height"/> PNG from <paramref name="pngPath"/>: scaled to cover
    /// the whole size and cut from the middle (the splash keeps its logo there), as Steam's library images want.
    /// </summary>
#if AVALONIA
    public static void WriteCover(string pngPath, string outPath, int width, int height)
    {
        using var source = SKBitmap.Decode(pngPath) ?? throw new InvalidDataException("Could not decode image: " + pngPath);
        double w = source.Width, h = source.Height;
        var scale = Math.Max(width / w, height / h);
        var destRect = SKRect.Create((float)((width - w * scale) / 2), (float)((height - h * scale) / 2),
            (float)(w * scale), (float)(h * scale));

        using var surface = SKSurface.Create(new SKImageInfo(width, height, SKColorType.Bgra8888, SKAlphaType.Premul));
        using (var canvas = surface.Canvas)
        {
            canvas.Clear(SKColors.Transparent);
            using var paint = new SKPaint { IsAntialias = true };
            canvas.DrawBitmap(source, destRect, paint);
        }
        using var image = surface.Snapshot();
        using var encoded = image.Encode(SKEncodedImageFormat.Png, 100);
        Directory.CreateDirectory(Path.GetDirectoryName(outPath)!);
        var temp = outPath + ".tmp";
        using (var file = File.Create(temp)) encoded.SaveTo(file);
        File.Move(temp, outPath, overwrite: true);
    }

    public static void WriteIcon(string pngPath, string icoPath)
    {
        using var source = SKBitmap.Decode(pngPath) ?? throw new InvalidDataException("Could not decode image: " + pngPath);
        var images = IconSizes.Select(size => (size, png: RenderPng(source, size))).ToList();

        Directory.CreateDirectory(Path.GetDirectoryName(icoPath)!);
        var temp = icoPath + ".tmp";
        using (var file = File.Create(temp))
        using (var w = new BinaryWriter(file))
        {
            w.Write((ushort)0);
            w.Write((ushort)1);
            w.Write((ushort)images.Count);
            var offset = 6 + 16 * images.Count;
            foreach (var (size, png) in images)
            {
                w.Write((byte)(size >= 256 ? 0 : size));
                w.Write((byte)(size >= 256 ? 0 : size));
                w.Write((byte)0);
                w.Write((byte)0);
                w.Write((ushort)1);
                w.Write((ushort)32);
                w.Write(png.Length);
                w.Write(offset);
                offset += png.Length;
            }
            foreach (var (_, png) in images) w.Write(png);
        }
        File.Move(temp, icoPath, overwrite: true);
    }

    private static byte[] RenderPng(SKBitmap source, int size)
    {
        double w = source.Width, h = source.Height;
        var scale = size / Math.Max(w, h);
        var destRect = SKRect.Create((float)((size - w * scale) / 2), (float)((size - h * scale) / 2),
            (float)(w * scale), (float)(h * scale));

        using var surface = SKSurface.Create(new SKImageInfo(size, size, SKColorType.Bgra8888, SKAlphaType.Premul));
        using (var canvas = surface.Canvas)
        {
            canvas.Clear(SKColors.Transparent);
            using var paint = new SKPaint { IsAntialias = true };
            canvas.DrawBitmap(source, destRect, paint);
        }
        using var image = surface.Snapshot();
        using var encoded = image.Encode(SKEncodedImageFormat.Png, 100);
        return encoded.ToArray();
    }
#else
    public static void WriteCover(string pngPath, string outPath, int width, int height)
    {
        var source = LoadFrozen(pngPath);
        double w = source.PixelWidth, h = source.PixelHeight;
        var scale = Math.Max(width / w, height / h);
        var rect = new Rect((width - w * scale) / 2, (height - h * scale) / 2, w * scale, h * scale);

        var visual = new DrawingVisual();
        RenderOptions.SetBitmapScalingMode(visual, BitmapScalingMode.HighQuality);
        using (var dc = visual.RenderOpen())
        {
            dc.PushClip(new RectangleGeometry(new Rect(0, 0, width, height)));
            dc.DrawImage(source, rect);
            dc.Pop();
        }
        var target = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
        target.Render(visual);

        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(target));
        Directory.CreateDirectory(Path.GetDirectoryName(outPath)!);
        var temp = outPath + ".tmp";
        using (var file = File.Create(temp)) encoder.Save(file);
        File.Move(temp, outPath, overwrite: true);
    }

    /// <summary>
    /// Writes <paramref name="icoPath"/> from a PNG: one PNG-compressed image per size in <see cref="IconSizes"/>
    /// (Windows Vista and later read those), scaled with high quality and centred on a square if the PNG is not one.
    /// </summary>
    public static void WriteIcon(string pngPath, string icoPath)
    {
        var source = LoadFrozen(pngPath);
        var images = IconSizes.Select(size => (size, png: RenderPng(source, size))).ToList();

        Directory.CreateDirectory(Path.GetDirectoryName(icoPath)!);
        var temp = icoPath + ".tmp";
        using (var file = File.Create(temp))
        using (var w = new BinaryWriter(file))
        {
            // ICONDIR: reserved, type 1 (icon), count.
            w.Write((ushort)0);
            w.Write((ushort)1);
            w.Write((ushort)images.Count);
            var offset = 6 + 16 * images.Count;
            foreach (var (size, png) in images)
            {
                // ICONDIRENTRY: 0 means 256 for width and height.
                w.Write((byte)(size >= 256 ? 0 : size));
                w.Write((byte)(size >= 256 ? 0 : size));
                w.Write((byte)0);     // no palette
                w.Write((byte)0);     // reserved
                w.Write((ushort)1);   // colour planes
                w.Write((ushort)32);  // bits per pixel
                w.Write(png.Length);
                w.Write(offset);
                offset += png.Length;
            }
            foreach (var (_, png) in images) w.Write(png);
        }
        File.Move(temp, icoPath, overwrite: true);
    }

    private static BitmapSource LoadFrozen(string path)
    {
        var image = new BitmapImage();
        image.BeginInit();
        image.CacheOption = BitmapCacheOption.OnLoad;   // the file is not kept open
        image.CreateOptions = BitmapCreateOptions.IgnoreColorProfile;
        image.UriSource = new Uri(path, UriKind.Absolute);
        image.EndInit();
        image.Freeze();
        return image;
    }

    private static byte[] RenderPng(BitmapSource source, int size)
    {
        double w = source.PixelWidth, h = source.PixelHeight;
        var scale = size / Math.Max(w, h);
        var rect = new Rect((size - w * scale) / 2, (size - h * scale) / 2, w * scale, h * scale);

        var visual = new DrawingVisual();
        RenderOptions.SetBitmapScalingMode(visual, BitmapScalingMode.HighQuality);
        using (var dc = visual.RenderOpen()) dc.DrawImage(source, rect);
        var target = new RenderTargetBitmap(size, size, 96, 96, PixelFormats.Pbgra32);
        target.Render(visual);

        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(target));
        using var stream = new MemoryStream();
        encoder.Save(stream);
        return stream.ToArray();
    }

    // ---- Shell link COM ------------------------------------------------------------------------------------------

    [ComImport, Guid("00021401-0000-0000-C000-000000000046")]
    private class ShellLink;

    [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("000214F9-0000-0000-C000-000000000046")]
    private interface IShellLinkW
    {
        void GetPath([Out, MarshalAs(UnmanagedType.LPWStr)] System.Text.StringBuilder file, int maxPath, IntPtr findData, uint flags);
        void GetIDList(out IntPtr idList);
        void SetIDList(IntPtr idList);
        void GetDescription([Out, MarshalAs(UnmanagedType.LPWStr)] System.Text.StringBuilder name, int maxName);
        void SetDescription([MarshalAs(UnmanagedType.LPWStr)] string name);
        void GetWorkingDirectory([Out, MarshalAs(UnmanagedType.LPWStr)] System.Text.StringBuilder dir, int maxPath);
        void SetWorkingDirectory([MarshalAs(UnmanagedType.LPWStr)] string dir);
        void GetArguments([Out, MarshalAs(UnmanagedType.LPWStr)] System.Text.StringBuilder args, int maxPath);
        void SetArguments([MarshalAs(UnmanagedType.LPWStr)] string args);
        void GetHotkey(out short hotkey);
        void SetHotkey(short hotkey);
        void GetShowCmd(out int showCmd);
        void SetShowCmd(int showCmd);
        void GetIconLocation([Out, MarshalAs(UnmanagedType.LPWStr)] System.Text.StringBuilder iconPath, int maxPath, out int iconIndex);
        void SetIconLocation([MarshalAs(UnmanagedType.LPWStr)] string iconPath, int iconIndex);
        void SetRelativePath([MarshalAs(UnmanagedType.LPWStr)] string relPath, uint reserved);
        void Resolve(IntPtr hwnd, uint flags);
        void SetPath([MarshalAs(UnmanagedType.LPWStr)] string file);
    }
#endif
}
