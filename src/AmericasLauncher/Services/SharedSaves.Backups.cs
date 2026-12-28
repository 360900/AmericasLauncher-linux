// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using Backup = AmericasLauncher.Services.SaveBackupStore.Entry;

namespace AmericasLauncher.Services;

internal sealed partial class SharedSaves
{
    internal sealed record Replacement(Guid Id, string Before, string After,
        Dictionary<string, SaveBackupStore.SaveOrigin> Origins, bool KeepPrevious = false)
    {
        internal string Suffix => ".previous-" + Id.ToString("N");
    }

    // Keep this rotation beside the ordinary backups, even when the player moves the live folder.
    internal SaveBackupStore Backups { get; } = new(Path.Combine(Path.GetDirectoryName(root)!, "save-backups", "shared"));

    internal SaveBackupStore.Result BackUp(string snapshot, string source, SaveScanner.SaveSummary summary,
        string hash, bool manual, string note)
    {
        if (Read() is not { Enabled: true, Busy: false } state || !PathsEqual.Equals(source, DataFolder(state)))
            throw new IOException("The shared saves changed. Refresh and try again.");
        return StoreBackup(state, snapshot, summary, hash, manual, note);
    }

    private SaveBackupStore.Result StoreBackup(State state, string snapshot, SaveScanner.SaveSummary summary,
        string hash, bool manual, string note)
    {
        FolderTransfer.CheckPath(Backups.Root);
        var slots = AttributeSlots(state, summary.Slots);
        var label = slots.Count == 0 ? "Shared saves · Unreadable slots"
            : "Shared saves · " + (slots.MaxBy(s => s.Save.SavedAtUtc)!.WrittenBy?.Name ?? "Unknown runner");
        return Backups.Create(snapshot, label, hash, summary, manual, note, DataFolder(state), slots, state.Title);
    }

    // The game lock is held. Always check the bytes, regardless of the automatic backup
    // setting or the last periodic fingerprint. Create verifies both new and reused zips.
    private (string Hash, bool KeepPrevious) EnsureBackup(State state, string note)
    {
        var folder = DataFolder(state);
        FolderTransfer.Measure(folder);
        var hash = SaveScanner.ContentHash(folder);
        var summary = SaveScanner.Scan(folder, identifySlots: true);
        var keepPrevious = false;
        if (summary.FileCount != 0)
        {
            try
            {
                var result = StoreBackup(state, folder, summary, hash, manual: false, note);
                if (result.Entry == null)
                    throw new IOException("All shared backup slots are locked. Unlock or delete a shared backup and try again.");
            }
            catch (Exception ex) when (!summary.HasSaves && ex is IOException or UnauthorizedAccessException or InvalidDataException)
            {
                // A damaged save is precisely when Restore is needed. If even a raw ZIP is
                // unavailable, retain the entire verified original on disk. Off never removes it.
                keepPrevious = true;
            }
        }
        if (hash != SaveScanner.ContentHash(folder))
            throw new IOException("Shared saves changed during the backup. Close the game and try again.");
        return (hash, keepPrevious);
    }

    internal static bool CanRestore(State state, Backup entry) =>
        !state.Busy && PathsEqual.Equals(entry.SharedTitle, state.Title) && entry.SharedSlots is { Count: > 0 };

    // Only a confirmed, indexed backup of this title may bypass the normal shared-folder guard.
    // Restore the central directory once. Runner links and private originals never move.
    internal string? RestoreBackup(Backup selected, string expectedFolder)
    {
        using var gate = Lock();
        if (Read() is not { Busy: false } state || !PathsEqual.Equals(expectedFolder, DataFolder(state)))
            throw new IOException("The shared save folder changed. Refresh and try again.");
        var folder = DataFolder(state);
        foreach (var runner in state.Runners)
        {
            CheckOriginal(runner);
            if (!SaveJunction.PointsTo(runner.Folder, Folder))
                throw new IOException("The shared link changed. Check " + runner.Folder);
        }
        FolderTransfer.CheckPath(Backups.Root);
        var entry = Backups.List().SingleOrDefault(e => e.File == selected.File
            && e.Hash == selected.Hash && e.CreatedUtc == selected.CreatedUtc);
        if (entry == null || !CanRestore(state, entry))
            throw new IOException("Choose a shared backup for this game from the current history.");
        var archive = Backups.PathOf(entry);
        FolderTransfer.CheckPath(archive);
        string? retained = null;
        // Extract first. The recovery backup may rotate this very archive out of history.
        VerifiedZip.WithSaves(archive, folder, ready =>
        {
            var slots = SaveScanner.ReadSlots(ready);
            if (SaveScanner.ContentHash(ready) != entry.Hash ||
                !slots.Select(s => s.Identity).Order().SequenceEqual(entry.SharedSlots!.Select(s => s.Save.Identity).Order()))
                throw new InvalidDataException("The shared backup does not match its record.");
            var origins = entry.SharedSlots!.Where(s => s.WrittenBy != null)
                .ToDictionary(s => s.Save.Identity, s => s.WrittenBy!);
            var (before, keepPrevious) = EnsureBackup(state, "Before restoring shared saves");
            var change = new Replacement(Guid.NewGuid(), before, entry.Hash, origins, keepPrevious);
            var pending = state with { Restoring = change };
            Write(Index, pending);
            try { FolderSwap.Replace(ready, folder, change.Suffix, keepAside: true); }
            finally { FinishPendingChange(pending); }
            if (Directory.Exists(folder + change.Suffix)) retained = folder + change.Suffix;
        });
        return retained;
    }

    // A crash can land between the two renames or before the new writer map is published.
    // Resolve it from the actual files under the same lock used for the original operation.
    private State? FinishPendingChange(State? state, Recovery? accepted = null)
    {
        if (state?.Restoring is not { } change) return FinishMove(state, accepted);
        var folder = DataFolder(state);
        var previous = folder + change.Suffix;
        var current = Directory.Exists(folder) ? folder : previous;
        var keepNew = current == folder && Directory.Exists(previous);
        var hash = CheckContents(current);
        var priorHash = keepNew ? CheckContents(previous) : null;
        var changed = hash != (keepNew ? change.After : change.Before) || (keepNew && priorHash != change.Before);
        if (changed) ConfirmRecovery(new(current, hash, keepNew ? previous : null, priorHash), accepted);
        if (current == previous) Directory.Move(previous, folder);
        state = state with { Restoring = null, Origins = keepNew ? change.Origins : state.Origins };
        Write(Index, state);
        if (keepNew && !change.KeepPrevious && !changed)
        {
            try { RunnerService.DeleteDirectorySafe(previous); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* The old copy stays. */ }
        }
        return state;
    }
}
