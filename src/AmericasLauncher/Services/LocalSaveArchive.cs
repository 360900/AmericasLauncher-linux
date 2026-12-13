// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
#if !AVALONIA
using Windows.Win32;
using Windows.Win32.Storage.FileSystem;
#endif

namespace AmericasLauncher.Services;

// Capture a local list item's identity before the player chooses an action. Recheck
// it after any dialog so a replaced ZIP or redirected library needs a new selection.
internal sealed record LocalSaveArchive(string FilePath, long Length, DateTime Created, DateTime Written,
    uint Volume, ulong FileId)
{
    internal static void CheckLibrary(string library)
    {
        if (!Path.IsPathFullyQualified(library)) throw new IOException("Invalid save library.");
        for (var dir = new DirectoryInfo(library); dir != null; dir = OperatingSystem.IsWindows() ? dir.Parent : null)
            if (dir.LinkTarget != null || (dir.Exists && (dir.Attributes & FileAttributes.ReparsePoint) != 0))
                throw new IOException("Cannot use a linked save library: " + dir.FullName);
    }

    internal static LocalSaveArchive? Inspect(string library, string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || !uri.IsFile) return null;
        try
        {
            var file = new FileInfo(uri.LocalPath);
            if (!string.Equals(file.DirectoryName, library, StringComparison.OrdinalIgnoreCase)
                || !file.Name.StartsWith("saves.", StringComparison.OrdinalIgnoreCase)
                || !file.Extension.Equals(".zip", StringComparison.OrdinalIgnoreCase)
                || file.Name.Length <= "saves..zip".Length) return null;
            CheckLibrary(library);
            if (!file.Exists || (file.Attributes & FileAttributes.ReparsePoint) != 0) return null;
            using var handle = File.OpenHandle(file.FullName, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
#if !AVALONIA
            if (!PInvoke.GetFileInformationByHandle(handle, out var info)) return null;
            return new(file.FullName, file.Length, file.CreationTimeUtc, file.LastWriteTimeUtc,
                info.dwVolumeSerialNumber, ((ulong)info.nFileIndexHigh << 32) | info.nFileIndexLow);
#else
            return new(file.FullName, file.Length, file.CreationTimeUtc, file.LastWriteTimeUtc, 0, 0);
#endif
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            return null;
        }
    }

    internal static string CheckedPath(string library, string url, LocalSaveArchive? selected)
    {
        if (selected == null || Inspect(library, url) != selected)
            throw new IOException("The selected save changed or is unavailable. Refresh the list and choose it again.");
        return selected.FilePath;
    }

#if !AVALONIA
    private static void CheckHandle(SafeFileHandle handle, LocalSaveArchive selected)
    {
        if (handle.IsInvalid || !PInvoke.GetFileInformationByHandle(handle, out var info))
            throw new IOException("The selected save is in use or unavailable.");
        if ((info.dwFileAttributes & (uint)FileAttributes.ReparsePoint) != 0 || info.dwVolumeSerialNumber != selected.Volume
            || (((ulong)info.nFileIndexHigh << 32) | info.nFileIndexLow) != selected.FileId)
            throw new IOException("The selected save changed. Refresh the list and choose it again.");
    }

#else
    private static void CheckHandle(SafeFileHandle handle, LocalSaveArchive selected) { }
#endif

    internal static async Task CopyToAsync(string library, string url, LocalSaveArchive? selected, string destination)
    {
        var path = CheckedPath(library, url, selected);
        await using var source = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, useAsync: true);
        CheckHandle(source.SafeFileHandle, selected!);
        await using var output = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true);
        await source.CopyToAsync(output);
    }

    // Delete the same file that was checked, even if a replacement has identical timestamps and length.
    internal static void Delete(string library, string url, LocalSaveArchive? selected)
    {
        var path = CheckedPath(library, url, selected);
#if !AVALONIA
        using var handle = PInvoke.CreateFile(path, (uint)(FILE_ACCESS_RIGHTS.DELETE | FILE_ACCESS_RIGHTS.FILE_READ_ATTRIBUTES),
            FILE_SHARE_MODE.FILE_SHARE_READ, null, FILE_CREATION_DISPOSITION.OPEN_EXISTING,
            FILE_FLAGS_AND_ATTRIBUTES.FILE_FLAG_OPEN_REPARSE_POINT, null);
        CheckHandle(handle, selected!);
        var disposition = new FILE_DISPOSITION_INFO { DeleteFile = true };
        if (!PInvoke.SetFileInformationByHandle(handle, FILE_INFO_BY_HANDLE_CLASS.FileDispositionInfo,
                MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(ref disposition, 1))))
            throw new IOException("Windows could not delete the selected save.");
#else
        File.Delete(path);
#endif
    }
}
