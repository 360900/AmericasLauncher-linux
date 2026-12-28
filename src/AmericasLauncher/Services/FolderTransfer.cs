// SPDX-License-Identifier: GPL-2.0-only
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
#if !AVALONIA
using Windows.Win32;
using Windows.Win32.Storage.FileSystem;
#endif

namespace AmericasLauncher.Services;

/// <summary>Move only into an unused location. Only a private staging folder can be removed recursively.</summary>
internal static class FolderTransfer
{
    internal sealed class LeftoverException(string message) : IOException(message);

    private sealed record Entry(string RelativePath, bool Directory, long Length, DateTime Modified, bool ReadOnly);
    private readonly record struct FileId(uint Volume, ulong Index);

    internal static void CheckPath(string path)
    {
        if (!Path.IsPathFullyQualified(path) || Directory.GetParent(Path.TrimEndingDirectorySeparator(path)) == null)
            throw new IOException("Choose a folder below the drive root.");
        for (var dir = new DirectoryInfo(path); dir != null; dir = OperatingSystem.IsWindows() ? dir.Parent : null)
            if (dir.LinkTarget != null || (dir.Exists && (dir.Attributes & FileAttributes.ReparsePoint) != 0))
                throw new IOException("Cannot move a linked folder: " + dir.FullName);
    }

    private static IEnumerable<Entry> ReadTree(string source)
    {
        CheckPath(source);
        var pending = new Stack<DirectoryInfo>();
        pending.Push(new DirectoryInfo(source));
        while (pending.TryPop(out var dir))
        {
            foreach (var item in dir.EnumerateFileSystemInfos())
            {
                // NTFS parent listings can report a stale directory timestamp on immediate rollback.
                if (item is DirectoryInfo) item.Refresh();
                if ((item.Attributes & FileAttributes.ReparsePoint) != 0)
                    throw new IOException("Cannot move a linked file or folder: " + item.FullName);
                if (item is DirectoryInfo child) pending.Push(child);
                yield return new Entry(Path.GetRelativePath(source, item.FullName), item is DirectoryInfo,
                    item is FileInfo file ? file.Length : 0, item.LastWriteTimeUtc, item is FileInfo { IsReadOnly: true });
            }
        }
    }

    internal static long Measure(string source) => ReadTree(source).Sum(entry => entry.Length);

    private static void CheckTarget(string source, string target, bool allowEmpty)
    {
        CheckPath(source);
        CheckPath(target);
        if (!Directory.Exists(source)) throw new DirectoryNotFoundException("The original folder is missing: " + source);
        var from = Path.GetFullPath(source).TrimEnd('\\', '/') + Path.DirectorySeparatorChar;
        var to = Path.GetFullPath(target).TrimEnd('\\', '/') + Path.DirectorySeparatorChar;
        if (to.StartsWith(from, StringComparison.OrdinalIgnoreCase) || from.StartsWith(to, StringComparison.OrdinalIgnoreCase))
            throw new IOException("Choose a folder outside the current folder.");
        if (File.Exists(target) || (Directory.Exists(target) && (!allowEmpty || Directory.EnumerateFileSystemEntries(target).Any())))
            throw new IOException("The destination is already in use: " + target);
    }

    internal static void Move(string source, string target, IProgress<(long Done, long Total)> progress, long total,
        bool allowEmpty = false, Action<string>? verifyCopy = null)
    {
        CheckTarget(source, target, allowEmpty);
        if (!string.Equals(Path.GetPathRoot(source), Path.GetPathRoot(target), StringComparison.OrdinalIgnoreCase))
        {
            CopyThenRemove(source, target, progress, total, allowEmpty, verifyCopy);
            return;
        }
        // A same-volume rename that fails (locked file, concurrent writer, etc.) is not a request to merge.
        if (allowEmpty && Directory.Exists(target)) Directory.Delete(target);
        try { Directory.Move(source, target); }
        catch (IOException ex) when (!OperatingSystem.IsWindows() && ex.HResult == 18)   // EXDEV: another drive
        {
            CopyThenRemove(source, target, progress, total, allowEmpty, verifyCopy);
            return;
        }
        progress.Report((total, total));
    }

    internal static void CopyThenRemove(string source, string target, IProgress<(long Done, long Total)> progress, long total,
        bool allowEmpty = false, Action<string>? verifyCopy = null, Action? commit = null)
    {
        CheckTarget(source, target, allowEmpty);
        var snapshot = ReadTree(source).OrderBy(entry => entry.RelativePath, StringComparer.Ordinal).ToArray();
        var readOnlyFiles = new Dictionary<string, FileId>();
        var staging = Path.TrimEndingDirectorySeparator(target) + "." + Guid.NewGuid().ToString("N") + ".partial";
        Directory.CreateDirectory(staging);
        try
        {
            var buffer = new byte[1024 * 1024];
            long done = 0;
            foreach (var item in snapshot)
            {
                var path = Path.Combine(staging, item.RelativePath);
                if (item.Directory)
                {
                    Directory.CreateDirectory(path);
                    continue;
                }
                using var input = File.OpenRead(Path.Combine(source, item.RelativePath));
                if (item.ReadOnly) readOnlyFiles.Add(item.RelativePath, Identity(input.SafeFileHandle, input.Name));
                using (var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    int read;
                    while ((read = input.Read(buffer, 0, buffer.Length)) != 0)
                    {
                        output.Write(buffer, 0, read);
                        done += read;
                        progress.Report((done, total));
                    }
                    if (output.Length != item.Length) throw new IOException("File size changed during the move: " + item.RelativePath);
                }
                if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(path, File.GetUnixFileMode(input.SafeFileHandle));
                File.SetLastWriteTimeUtc(path, item.Modified);
                if (item.ReadOnly) new FileInfo(path).IsReadOnly = true;
            }

            verifyCopy?.Invoke(staging);
            if (!snapshot.SequenceEqual(ReadTree(source).OrderBy(item => item.RelativePath, StringComparer.Ordinal)))
                throw new IOException("The source folder changed while copying. No files were moved.");
            CheckTarget(source, target, allowEmpty);
            if (allowEmpty && Directory.Exists(target)) Directory.Delete(target);
            Directory.Move(staging, target);
        }
        catch
        {
            RunnerService.DeleteDirectorySafe(staging);
            throw;
        }

        // The caller records the new location here. If that fails, the original is still whole: drop the copy.
        try { commit?.Invoke(); }
        catch
        {
            RunnerService.DeleteDirectorySafe(target);
            throw;
        }

        // Leave any late arrivals alone. After publication, a cleanup failure must keep
        // the complete destination active and tell the player where the old copy remains.
        try
        {
            foreach (var item in snapshot.Reverse())
            {
                var path = Path.Combine(source, item.RelativePath);
                CheckPath(Path.GetDirectoryName(path)!);
                if (item.Directory) Directory.Delete(path);
                else if (item.ReadOnly) DeleteReadOnlyOriginal(path, item, readOnlyFiles[item.RelativePath]);
                else
                {
                    var file = new FileInfo(path);
                    if ((file.Attributes & (FileAttributes.ReparsePoint | FileAttributes.ReadOnly)) != 0
                        || file.Length != item.Length || file.LastWriteTimeUtc != item.Modified)
                        throw new IOException("File changed: " + path);
                    File.Delete(path);
                }
            }
            Directory.Delete(source);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new LeftoverException("The complete copy is at " + target + ". Some original files remain at " + source + ". " + ex.Message);
        }
    }

#if !AVALONIA
    private static FileId Identity(SafeFileHandle handle, string path)
    {
        if (handle.IsInvalid || !PInvoke.GetFileInformationByHandle(handle, out var info))
            throw new IOException(new Win32Exception().Message + " " + path);
        return new(info.dwVolumeSerialNumber, ((ulong)info.nFileIndexHigh << 32) | info.nFileIndexLow);
    }

    // Git marks its object packs read-only. Delete only the verified name without
    // changing attributes on a locked file or any hard links in another checkout.
    private static void DeleteReadOnlyOriginal(string path, Entry item, FileId copied)
    {
        using var handle = PInvoke.CreateFile(path, (uint)(FILE_ACCESS_RIGHTS.DELETE | FILE_ACCESS_RIGHTS.FILE_READ_ATTRIBUTES),
            FILE_SHARE_MODE.FILE_SHARE_READ, null, FILE_CREATION_DISPOSITION.OPEN_EXISTING,
            FILE_FLAGS_AND_ATTRIBUTES.FILE_FLAG_OPEN_REPARSE_POINT, null);
        if (Identity(handle, path) != copied
            || (File.GetAttributes(handle) & (FileAttributes.ReadOnly | FileAttributes.ReparsePoint)) != FileAttributes.ReadOnly
            || RandomAccess.GetLength(handle) != item.Length || File.GetLastWriteTimeUtc(handle) != item.Modified)
            throw new IOException("File changed: " + path);
        var disposition = new FILE_DISPOSITION_INFO_EX
        {
            Flags = FILE_DISPOSITION_INFO_EX_FLAGS.FILE_DISPOSITION_FLAG_DELETE
                | FILE_DISPOSITION_INFO_EX_FLAGS.FILE_DISPOSITION_FLAG_IGNORE_READONLY_ATTRIBUTE
        };
        if (!PInvoke.SetFileInformationByHandle(handle, FILE_INFO_BY_HANDLE_CLASS.FileDispositionInfoEx,
                MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(ref disposition, 1))))
            throw new IOException(new Win32Exception().Message + " " + path);
    }
#else
    // Linux has no file id in .NET: the size and time checks stand in for it, and a read-only file can be
    // deleted as it is.
    private static FileId Identity(SafeFileHandle handle, string path) => default;

    private static void DeleteReadOnlyOriginal(string path, Entry item, FileId copied)
    {
        var file = new FileInfo(path);
        if (file.LinkTarget != null || file.Length != item.Length || file.LastWriteTimeUtc != item.Modified)
            throw new IOException("File changed: " + path);
        File.Delete(path);
    }
#endif
}
