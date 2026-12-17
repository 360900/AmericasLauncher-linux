// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;

namespace AmericasLauncher.Services;

internal static class VerifiedZip
{
    // Unpack beside the destination so the caller can publish with a rename. No caller
    // sees a partially extracted save, including when verifying a recovery backup.
    internal static void WithSaves(string zipPath, string destination, Action<string> use)
    {
        var staging = destination + "." + Guid.NewGuid().ToString("N") + ".new";
        Directory.CreateDirectory(staging);
        try
        {
            var root = Path.GetFullPath(staging) + Path.DirectorySeparatorChar;
            var files = 0;
            var buffer = new byte[81920];
            using (var zip = ZipFile.OpenRead(zipPath))
            {
                foreach (var entry in zip.Entries)
                {
                    var name = entry.FullName.Replace('\\', '/');
                    if (!name.StartsWith("saves/", StringComparison.OrdinalIgnoreCase)) continue;
                    var relative = name["saves/".Length..];
                    if (relative.Length == 0) continue;
                    var target = Path.GetFullPath(Path.Combine(staging, relative.Replace('/', Path.DirectorySeparatorChar)));
                    if (relative.Contains(':') || !target.StartsWith(root, StringComparison.OrdinalIgnoreCase))
                        throw new InvalidDataException("Unsafe path in the save: " + entry.FullName);
                    if (name.EndsWith('/'))
                    {
                        Directory.CreateDirectory(target);
                        continue;
                    }
                    Extract(entry, target, buffer);
                    files++;
                }
            }
            if (files == 0) throw new InvalidDataException("The save zip has no saves folder.");
            use(staging);
        }
        finally
        {
            if (Directory.Exists(staging)) Directory.Delete(staging, true);
        }
    }

    // ZipArchive on .NET 8 does not check the checksum when reading a stored entry.
    private static readonly uint[] CrcTable = Enumerable.Range(0, 256).Select(value =>
    {
        uint crc = (uint)value;
        for (int bit = 0; bit < 8; bit++)
            crc = (crc >> 1) ^ ((crc & 1) == 0 ? 0u : 0xedb88320u);
        return crc;
    }).ToArray();

    internal static void Extract(ZipArchiveEntry entry, string path, byte[] buffer)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        using (var input = entry.Open())
        using (var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            CopyChecked(entry, input, output, buffer);
        File.SetLastWriteTime(path, entry.LastWriteTime.LocalDateTime);
    }

    internal static void CopyChecked(ZipArchiveEntry entry, Stream input, Stream output, byte[] buffer)
    {
        uint crc = uint.MaxValue;
        int read;
        while ((read = input.Read(buffer)) != 0)
        {
            if (read > entry.Length - output.Position) throw new InvalidDataException("Unexpected length: " + entry.FullName);
            for (var i = 0; i < read; i++) crc = (crc >> 8) ^ CrcTable[(byte)(crc ^ buffer[i])];
            output.Write(buffer, 0, read);
        }
        if (output.Position != entry.Length || ~crc != entry.Crc32)
            throw new InvalidDataException("Damaged file in package: " + entry.FullName);
    }
}
