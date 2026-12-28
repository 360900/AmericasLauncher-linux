// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
#if !AVALONIA
using System.Windows.Media.Imaging;
#else
#if !AVALONIA
using BitmapSource = Avalonia.Media.Imaging.Bitmap;
#endif
#endif

namespace AmericasLauncher.Services;

/// <summary>Read only known phone photo slots. Never rename the extensionless game files.</summary>
internal static class LarpPhotos
{
    private const int MaxBytes = 4 * 1024 * 1024;
    private const int MaxPixels = 4096 * 4096;
    private const int MaxEntries = 4096;

    private static bool IsSlot(string name) =>
        name.Length is >= 7 and <= 16 && name[..6] is "GA411_" or "GA412_" or "GA811_" or "GA812_" &&
        name.AsSpan(6).IndexOfAnyExceptInRange('0', '9') == -1;

    private static void CheckFolder(string folder)
    {
        if (!Path.IsPathFullyQualified(folder)) throw new InvalidDataException();
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + Path.DirectorySeparatorChar;
        // Links above the home folder are the system's own layout (Fedora Atomic, Bazzite: /home -> /var/home).
        for (var dir = new DirectoryInfo(folder);
             dir != null && !(OperatingSystem.IsLinux() && home.StartsWith(dir.FullName.TrimEnd('/') + '/', StringComparison.Ordinal));
             dir = dir.Parent)
            if ((File.GetAttributes(dir.FullName) & FileAttributes.ReparsePoint) != 0) throw new InvalidDataException();
    }

    internal static string[] List(string folder, CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();
        CheckFolder(folder);
        var files = new List<FileInfo>();
        var count = 0;
        foreach (var file in new DirectoryInfo(folder).EnumerateFiles("GA*"))
        {
            token.ThrowIfCancellationRequested();
            if (++count > MaxEntries) throw new InvalidDataException();
            if (IsSlot(file.Name) && (file.Attributes & FileAttributes.ReparsePoint) == 0)
                files.Add(file);
        }
        return files.OrderByDescending(file => file.LastWriteTimeUtc)
            .ThenBy(file => file.Name, StringComparer.Ordinal).Select(file => file.Name).ToArray();
    }

    internal static BitmapSource Preview(string folder, string name, CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();
        if (!IsSlot(name)) throw new InvalidDataException();
        CheckFolder(folder);
        var path = Path.Combine(folder, name);
        if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0) throw new InvalidDataException();
        using var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        if (file.Length is < 4 or > MaxBytes) throw new InvalidDataException();
        var bytes = new byte[(int)file.Length];
        file.ReadExactly(bytes);

        // A slot can have a game header and padding. Ask the JPEG decoder to validate
        // the image, and copy only the decoded pixels out of the game file.
        ReadOnlySpan<byte> start = [0xff, 0xd8, 0xff];
        ReadOnlySpan<byte> end = [0xff, 0xd9];
        var last = bytes.AsSpan().LastIndexOf(end);
        int offset = 0;
        for (int attempt = 0; attempt < 8 && offset < last; attempt++)
        {
            token.ThrowIfCancellationRequested();
            int found = bytes.AsSpan(offset, last - offset).IndexOf(start);
            if (found == -1) break;
            int index = offset + found;
            offset = index + 2;
            try
            {
#if AVALONIA
                // The size is read from the header first, so an oversized picture is never decoded.
                using (var header = new MemoryStream(bytes, index, last + 2 - index, false))
                using (var codec = SkiaSharp.SKCodec.Create(header))
                    if (codec is not { EncodedFormat: SkiaSharp.SKEncodedImageFormat.Jpeg } ||
                        codec.Info.Width is <= 0 or > 8192 || codec.Info.Height is <= 0 or > 8192 ||
                        (long)codec.Info.Width * codec.Info.Height > MaxPixels) continue;
                using var input = new MemoryStream(bytes, index, last + 2 - index, false);
                return new BitmapSource(input);
#else
                using var input = new MemoryStream(bytes, index, last + 2 - index, false);
                var decoder = new JpegBitmapDecoder(input, BitmapCreateOptions.IgnoreColorProfile,
                    BitmapCacheOption.None);
                var frame = decoder.Frames[0];
                if (frame.PixelWidth is <= 0 or > 8192 || frame.PixelHeight is <= 0 or > 8192 ||
                    (long)frame.PixelWidth * frame.PixelHeight > MaxPixels) continue;
                var pixels = new WriteableBitmap(frame);
                pixels.Freeze();
                return pixels;
#endif
            }
#if AVALONIA
            catch (Exception ex) when (ex is NotSupportedException or ArgumentException or InvalidOperationException)
#else
            catch (Exception ex) when (ex is FileFormatException or NotSupportedException or ArgumentException
                or InvalidOperationException or System.Runtime.InteropServices.COMException)
#endif
            {
                // A marker in the header can precede the actual picture.
            }
        }
        throw new InvalidDataException();
    }

    internal static void ExportPng(BitmapSource preview, string destination)
    {
        if (!Path.GetExtension(destination).Equals(".png", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException();
        using var encoded = new MemoryStream();
#if AVALONIA
        preview.Save(encoded);   // PNG
#else
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(preview));
        encoder.Save(encoded);
#endif
        using var output = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        encoded.WriteTo(output);
    }
}
