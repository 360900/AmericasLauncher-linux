// SPDX-License-Identifier: GPL-2.0-only
using System.ComponentModel;
using System.IO;
#if !AVALONIA
using System.Runtime.InteropServices;
using System.Text;
using Windows.Win32;
using Windows.Win32.Storage.FileSystem;
#endif

namespace AmericasLauncher.Services;

/// <summary>Build a directory junction next to the saves folder before moving any player files.
/// A local junction works without admin rights or Developer Mode.</summary>
internal static class SaveJunction
{
    internal static bool PointsTo(string folder, string target) =>
        new DirectoryInfo(folder).LinkTarget is { } link && Path.IsPathFullyQualified(link)
        && string.Equals(Path.TrimEndingDirectorySeparator(link), target,
            OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);

#if AVALONIA
    internal static void Remove(string folder, string target)
    {
        var info = new DirectoryInfo(folder);
        if (!info.Exists || info.LinkTarget == null || !PointsTo(folder, target))
            throw new IOException("The shared link changed. Check " + folder);
        Directory.Delete(folder, false);
    }

    internal static void Create(string folder, string target)
    {
        if (Path.GetDirectoryName(folder) is { Length: > 0 } parent)
            Directory.CreateDirectory(parent);
        Directory.CreateSymbolicLink(folder, target);
    }
#else
    internal static void Remove(string folder, string target)
    {
        // Open the link itself and prevent replacement while checking its target.
        // A read-only flag on the junction need not be cleared on either save folder.
        using var handle = PInvoke.CreateFile(folder, (uint)(FILE_ACCESS_RIGHTS.DELETE | FILE_ACCESS_RIGHTS.FILE_READ_ATTRIBUTES),
            FILE_SHARE_MODE.FILE_SHARE_READ, null, FILE_CREATION_DISPOSITION.OPEN_EXISTING,
            FILE_FLAGS_AND_ATTRIBUTES.FILE_FLAG_BACKUP_SEMANTICS | FILE_FLAGS_AND_ATTRIBUTES.FILE_FLAG_OPEN_REPARSE_POINT, null);
        if (handle.IsInvalid) throw RemovalError(Marshal.GetLastPInvokeError());
        const FileAttributes linkedFolder = FileAttributes.Directory | FileAttributes.ReparsePoint;
        if ((File.GetAttributes(handle) & linkedFolder) != linkedFolder || !PointsTo(folder, target))
            throw new IOException("The shared link changed. Check " + folder);

        // Every attempt uses the same verified handle, never a new lookup by path.
        int error = RemoveWithFallback(flags =>
        {
            bool removed;
            if (flags is { } value)
            {
                var info = new FILE_DISPOSITION_INFO_EX { Flags = value };
                removed = PInvoke.SetFileInformationByHandle(handle, FILE_INFO_BY_HANDLE_CLASS.FileDispositionInfoEx,
                    MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(ref info, 1)));
            }
            else
            {
                var info = new FILE_DISPOSITION_INFO { DeleteFile = true };
                removed = PInvoke.SetFileInformationByHandle(handle, FILE_INFO_BY_HANDLE_CLASS.FileDispositionInfo,
                    MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(ref info, 1)));
            }
            return removed ? 0 : Marshal.GetLastPInvokeError();
        });
        if (error != 0) throw RemovalError(error);

        IOException RemovalError(int code) =>
            new(new Win32Exception(code).Message + " " + folder, unchecked((int)0x80070000) | code);
    }

    // Prefer immediate name reuse even with a delete-sharing reader. Older volumes
    // may reject POSIX semantics or the extended class itself (null selects basic).
    internal static int RemoveWithFallback(Func<FILE_DISPOSITION_INFO_EX_FLAGS?, int> attempt)
    {
        static bool Unsupported(int error) => error is 1 or 50 or 87; // Invalid function, not supported, invalid parameter.
        const FILE_DISPOSITION_INFO_EX_FLAGS flags = FILE_DISPOSITION_INFO_EX_FLAGS.FILE_DISPOSITION_FLAG_DELETE
            | FILE_DISPOSITION_INFO_EX_FLAGS.FILE_DISPOSITION_FLAG_IGNORE_READONLY_ATTRIBUTE;
        int error = attempt(flags | FILE_DISPOSITION_INFO_EX_FLAGS.FILE_DISPOSITION_FLAG_POSIX_SEMANTICS);
        if (Unsupported(error)) error = attempt(flags);
        if (Unsupported(error)) error = attempt(null);
        return error;
    }

    internal static unsafe void Create(string folder, string target)
    {
        // The mount-point reparse buffer stores two UTF-16 names. Its offsets and lengths are in bytes,
        // relative to the first name. Neither length includes the terminating null.
        var substitute = Encoding.Unicode.GetBytes(@"\??\" + target);
        var display = Encoding.Unicode.GetBytes(target);
        using var buffer = new MemoryStream();
        using var writer = new BinaryWriter(buffer);
        writer.Write(PInvoke.IO_REPARSE_TAG_MOUNT_POINT);
        writer.Write(checked((ushort)(12 + substitute.Length + display.Length)));
        writer.Write((ushort)0);
        writer.Write((ushort)0);
        writer.Write((ushort)substitute.Length);
        writer.Write((ushort)(substitute.Length + 2));
        writer.Write((ushort)display.Length);
        writer.Write(substitute);
        writer.Write((ushort)0);
        writer.Write(display);
        writer.Write((ushort)0);

        Directory.CreateDirectory(folder);
        using var handle = PInvoke.CreateFile(folder, (uint)FILE_ACCESS_RIGHTS.FILE_GENERIC_WRITE,
            FILE_SHARE_MODE.FILE_SHARE_NONE, null, FILE_CREATION_DISPOSITION.OPEN_EXISTING,
            FILE_FLAGS_AND_ATTRIBUTES.FILE_FLAG_BACKUP_SEMANTICS | FILE_FLAGS_AND_ATTRIBUTES.FILE_FLAG_OPEN_REPARSE_POINT, null);
        if (handle.IsInvalid || !PInvoke.DeviceIoControl(handle, PInvoke.FSCTL_SET_REPARSE_POINT, buffer.ToArray(), default, out _, null))
            throw new IOException("Could not create a junction at " + folder + ". " + new Win32Exception().Message);
    }
#endif
}
