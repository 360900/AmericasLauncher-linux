// SPDX-License-Identifier: GPL-2.0-only
using System.IO;

namespace AmericasLauncher.Services;

internal static partial class RunnerStorageExecutor
{
    private enum TransferState { Pending, Moving, Moved, CopiedWithLeftovers }

    private sealed class VodkaEntry(string source, string destination)
    {
        internal string Source => source;
        internal string Destination => destination;
        internal long Size { get; set; }
        internal TransferState State { get; set; }
        internal string? Warning { get; set; }
    }

    private static async Task<MoveResult> MoveReleaseAsync(string root, string picked, IProgress<(long Done, long Total)> progress)
    {
        var entries = Directory.EnumerateFileSystemEntries(root)
            .Select(path => new VodkaEntry(path, Path.Combine(picked, Path.GetFileName(path)))).ToList();
        try
        {
            await TransferVodkaAsync(entries, picked, progress);
        }
        catch (Exception ex)
        {
            throw await RollbackVodkaAsync(entries, root, ex);
        }

        return new(picked, Warnings(entries));
    }

    private static List<string> Warnings(List<VodkaEntry> entries) =>
        entries.Select(entry => entry.Warning).OfType<string>().ToList();

    private static async Task TransferVodkaAsync(List<VodkaEntry> entries, string picked, IProgress<(long Done, long Total)> progress)
    {
        await Task.Run(() =>
        {
            foreach (var entry in entries) entry.Size = EntrySize(entry.Source);
        });
        var total = entries.Sum(entry => entry.Size);
        long before = 0;
        Directory.CreateDirectory(picked);
        foreach (var entry in entries)
        {
            entry.State = TransferState.Moving;
            var offset = before;
            var partProgress = new Progress<(long Done, long Total)>(p => progress.Report((offset + p.Done, total)));
            try
            {
                await MoveEntryAsync(entry.Source, entry.Destination, partProgress, entry.Size);
                entry.State = TransferState.Moved;
            }
            catch (FolderTransfer.LeftoverException ex)
            {
                entry.Warning = ex.Message;
                entry.State = TransferState.CopiedWithLeftovers;
            }
            before += entry.Size;
        }
    }

    private static async Task<IOException> RollbackVodkaAsync(List<VodkaEntry> entries, string root, Exception cause)
    {
        // Never move a complete copy back over a partly removed source.
        var stuck = entries.Where(e => e.State == TransferState.CopiedWithLeftovers).Select(e => e.Destination).ToList();
        foreach (var entry in entries.Where(e => e.State == TransferState.Moved).Reverse())
        {
            try { await MoveEntryAsync(entry.Destination, entry.Source, new Progress<(long Done, long Total)>(), 0); }
            catch (Exception) { stuck.Add(entry.Destination); }
        }
        var error = cause.Message;
        if (stuck.Count > 0)
            error += "\n\nThese folders are complete in the new place and were not put back. Vodka still uses " + root
                + ": move them back by hand. " + string.Join(", ", stuck);
        var leftovers = Warnings(entries);
        if (leftovers.Count > 0) error += "\n\n" + string.Join(" ", leftovers);
        var current = entries.FirstOrDefault(e => e.State == TransferState.Moving);
        if (current != null && Directory.Exists(current.Destination))
            error += "\n\nA copy of the " + Path.GetFileName(current.Source) + " folder may be left in " + current.Destination + ".";
        return new IOException(error, cause);
    }

    private static long EntrySize(string path) => File.Exists(path) ? new FileInfo(path).Length : FolderTransfer.Measure(path);

    /// <summary>A file moves as a file; a folder moves with its contents (FolderTransfer).</summary>
    private static async Task MoveEntryAsync(string from, string to, IProgress<(long Done, long Total)> progress, long size)
    {
        if (File.Exists(from))
        {
            await Task.Run(() => MoveFile(from, to));
            progress.Report((size, size));
            return;
        }
        await Task.Run(() => MoveFolder(from, to, progress, size, allowEmpty: true));
    }
}
