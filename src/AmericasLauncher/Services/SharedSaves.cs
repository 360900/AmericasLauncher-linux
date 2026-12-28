// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Text.Json;
using Source = AmericasLauncher.Services.SaveBackupStore.SaveOrigin;
using Slot = AmericasLauncher.Services.SaveBackupStore.SharedSlot;

using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

/// <summary>One local saves folder, shared by explicit opt-in. Only junctions are removed.
/// Each runner's original directory stays on its own drive until it is put back.</summary>
internal sealed partial class SharedSaves(string root)
{
    internal sealed record Runner(string Id, string Name, string Folder)
    {
        internal string Original => Folder + ".before-sharing";
        internal string Title => Directory.GetParent(Folder)!.Name;
    }

    internal sealed record State(string Title, Source StartedFrom, List<Runner> Runners,
        Dictionary<string, Source> Origins, bool Switching = false, List<Runner>? Previous = null,
        string? Location = null, Relocation? Moving = null, Replacement? Restoring = null)
    {
        internal bool Enabled => Runners.Count != 0;
        internal bool Busy => Switching || Moving != null || Restoring != null;
    }

    internal sealed record Choice(Runner Runner, bool Included, bool PreviouslyIncluded, SaveScanner.SaveSummary? Personal, string? Problem);
    internal sealed record Status(bool Enabled, bool NeedsRecovery, string Folder, string? Title, Source? StartedFrom,
        IReadOnlyList<Choice> Runners, IReadOnlyList<Slot> Slots)
    {
        // An empty folder may join a group. Only the first setup needs a readable private save.
        internal bool CanEnable => !Enabled && !NeedsRecovery && Runners.Where(c => c.Problem == null)
            .GroupBy(c => c.Runner.Title, PathsEqual)
            .Any(g => g.Count() >= 2 && (StartedFrom != null || g.Any(c => c.Personal?.HasSaves == true)));
    }

    internal Status Describe(List<Runner> available, bool scanPersonal = true)
    {
        var state = Read();
        var members = state?.Runners ?? [];
        var choices = new List<Choice>();
        foreach (var runner in members.Concat(available).DistinctBy(r => r.Id, PathsEqual).DistinctBy(r => r.Folder, PathsEqual))
        {
            var included = members.Contains(runner);
            var previous = state?.Previous?.Contains(runner) == true;
            var privateFolder = included ? runner.Original : runner.Folder;
            try
            {
                SaveScanner.SaveSummary? summary = null;
                if (scanPersonal)
                {
                    FolderTransfer.Measure(privateFolder);
                    summary = SaveScanner.Scan(privateFolder);
                }
                string? problem = null;
                if (included && (!available.Contains(runner) || !SaveJunction.PointsTo(runner.Folder, Folder) || !Directory.Exists(privateFolder)))
                    problem = "The selected runner folder or its shared link changed.";
                else if (!included && Path.Exists(runner.Original)) problem = "A saved original already exists.";
                else if (state != null && !PathsEqual.Equals(state.Title, runner.Title)) problem = "Different game title.";
                choices.Add(new Choice(runner, included, previous, summary, problem));
            }
            catch (Exception ex) when (IsPathError(ex))
            {
                choices.Add(new Choice(runner, included, previous, null, ex.Message));
            }
        }
        var folder = DataFolder(state);
        var slots = new List<Slot>();
        if (state != null && state.Moving == null && state.Restoring == null && Directory.Exists(folder))
        {
            FolderTransfer.Measure(folder);
            slots = AttributeSlots(state, SaveScanner.ReadSlots(folder));
        }
        var recovery = state != null && (state.Busy || !Directory.Exists(folder) || choices.Any(c => c.Included && c.Problem != null));
        return new Status(state?.Enabled == true, recovery, folder, state?.Title, state?.StartedFrom, choices, slots);
    }

    private volatile PlaySession? _active;

    internal List<Slot> AttributeSlots(State state, IReadOnlyList<SaveScanner.SaveSlot> slots)
    {
        // A periodic backup can run before the game exits and the index is updated.
        var active = _active;
        return slots.Select(slot => new Slot(slot, active?.NewSave(slot) ?? state.Origins.GetValueOrDefault(slot.Identity))).ToList();
    }

    // A damaged or locked record must not block unrelated games or folders. Only use this
    // fallback for checks that can identify our junctions on disk. Switches require Read().
    internal State? ReadAvailable()
    {
        try { return Read(); }
        catch (Exception ex) when (IsPathError(ex) || ex is JsonException or InvalidDataException)
        {
            return null;
        }
    }

    private static bool IsPathError(Exception ex) =>
        ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException;

    // Read once per list. A storage reset of a whole runner would also take its private saves
    // with it, so check the known runner paths when the record cannot identify the members.
    internal bool Protects(string path, Func<List<Runner>>? discover = null) => Protection(discover)(path);

    internal Func<string, bool> Protection(Func<List<Runner>>? discover = null) => ProtectionFor(ReadAvailable(), discover);

    internal Func<string, bool> ProtectionFor(State? state, Func<List<Runner>>? discover = null)
    {
        var members = state?.Runners;
        List<Runner>? candidates = null;
        return path =>
        {
            try
            {
                var full = Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
                bool Affects(Runner r) => Overlap(full, r.Folder) || Overlap(full, r.Original);
                if (Overlap(full, root) || members?.Any(Affects) == true) return true;
                var location = state?.Location;
                if (state == null && Directory.Exists(root)) location = new DirectoryInfo(Folder).LinkTarget;
                if ((location != null && Overlap(full, location)) || (state?.Moving is { } move && Overlap(full, move.To))) return true;
                if (state?.Restoring is { } restore && Overlap(full, DataFolder(state) + restore.Suffix)) return true;
                if (members == null && discover != null && Directory.Exists(root))
                {
                    // Only inspect links this operation could touch. Another runner may be inaccessible.
                    candidates ??= discover();
                    if (candidates.Any(r => Affects(r) && SaveJunction.PointsTo(r.Folder, Folder))) return true;
                }
                // Includes custom backup folders inside a live link or its saved original.
                for (var dir = new DirectoryInfo(full); dir != null; dir = dir.Parent)
                {
                    if (PathsEqual.Equals(dir.Name, "saves") && SaveJunction.PointsTo(dir.FullName, Folder)) return true;
                    if (PathsEqual.Equals(dir.Name, "saves.before-sharing") && dir.Parent != null
                        && SaveJunction.PointsTo(Path.Combine(dir.Parent.FullName, "saves"), Folder)) return true;
                }
                return false;
            }
            catch (Exception ex) when (IsPathError(ex))
            {
                // A failed check is never permission to replace or delete this folder.
                return true;
            }
        };
    }

    // Recheck after any prompts, downloads or archive extraction, immediately before the swap.
    internal void Replace(string ready, string target, string asideSuffix)
    {
        using var mutation = BeginPrivateMutation();
        mutation.Replace(ready, target, asideSuffix);
    }

    // All automatic save targets use the same lease. A custom source or another
    // runner can name the same folder, and another launcher can use different options.
    internal PrivateMutation BeginPrivateMutation() => new(this, Lock());

    internal sealed class ProtectedTargetException(string target)
        : IOException("Cannot replace a shared saves folder. " + target);

    internal sealed class PrivateMutation(SharedSaves store, FileStream gate) : IDisposable
    {
        internal void VerifyVodkaMigration()
        {
            ObjectDisposedException.ThrowIf(!gate.CanRead, this);
            if (store.Read() is { } state && (state.Enabled || state.Busy))
                throw new IOException("Turn Shared Saves off and finish any pending recovery before moving Vodka saves.");
        }

        internal void VerifyTarget(string target)
        {
            ObjectDisposedException.ThrowIf(!gate.CanRead, this);
            var protects = store.Protection();
            if (protects(target) || protects(RunnerCleanup.ResolveFolderAliases(target)))
                throw new ProtectedTargetException(target);
        }

        internal void Replace(string ready, string target, string asideSuffix)
        {
            VerifyTarget(target);
            VerifyTarget(target + asideSuffix);
            FolderSwap.Replace(ready, target, asideSuffix, keepAside: true);
        }

        public void Dispose() => gate.Dispose();
    }

    // Runner junctions always point here. Only this one path changes when moving the data.
    internal string Folder => Path.Combine(root, "saves");
    internal string DataFolder(State? state) => state?.Location ?? Folder;
    private string Index => Path.Combine(root, "sharing.json");
    private static readonly StringComparer PathsEqual = StringComparer.OrdinalIgnoreCase;
    // Even with FileShare.Delete, an open reader can block an overwrite move on Windows.
    // Serialize just the record read and publication, not the switch or the disk flush.
    private static readonly object RecordGate = new();

    // Hold the same lock across a game and across a switch, including in a second launcher window.
    internal FileStream Lock()
    {
        FolderTransfer.CheckPath(root);
        Directory.CreateDirectory(Path.GetDirectoryName(root)!);
        try { return File.Open(root + ".lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None); }
        catch (IOException ex) { throw new IOException("Shared saves are in use. Close the other game or wait for the switch to finish.", ex); }
    }

    internal State? Read()
    {
        State? state;
        lock (RecordGate)
        {
            if (!File.Exists(Index)) return null;
            FolderTransfer.CheckPath(Index);
            using var file = File.Open(Index, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
            state = JsonSerializer.Deserialize<State>(file);
        }
        if (state?.Runners == null || state.Origins == null || state.StartedFrom == null || string.IsNullOrWhiteSpace(state.Title)
            || state.Runners.Any(r => r == null || !ValidPath(r.Folder) || !PathsEqual.Equals(r.Title, state.Title)))
            throw new InvalidDataException("The shared saves record is damaged. The original folders have not been removed.");
        ValidateLocation(state);
        return state;
    }

    private static bool ValidPath(string path) =>
        !string.IsNullOrWhiteSpace(path) && Path.IsPathFullyQualified(path)
        && !path.StartsWith(@"\\", StringComparison.Ordinal) && PathsEqual.Equals(Path.GetFullPath(path), path)
        && PathsEqual.Equals(Path.GetFileName(path), "saves") && Directory.GetParent(path)?.Parent != null;

    private static void Write(string index, State state)
    {
        var temp = index + "." + Guid.NewGuid().ToString("N");
        try
        {
            using (var file = File.Open(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                JsonSerializer.Serialize(file, state);
                file.Flush(flushToDisk: true);
            }
            // Another launcher process may still be finishing a read.
            WithFileRetry(() =>
            {
                lock (RecordGate) File.Move(temp, index, overwrite: true);
            }, delayMs: 10);
        }
        finally { if (File.Exists(temp)) File.Delete(temp); }
    }

    private State Start(Runner from)
    {
        var stage = root + "." + Guid.NewGuid().ToString("N");
        var copy = Path.Combine(stage, "saves");
        try
        {
            var hash = SaveScanner.ContentHash(from.Folder);
            SaveBackupStore.CopySnapshot(from.Folder, copy);
            if (SaveScanner.ContentHash(copy) != hash || SaveScanner.ContentHash(from.Folder) != hash)
                throw new IOException("The starting save changed during the copy. Close the game and try again.");
            var summary = SaveScanner.Scan(copy, identifySlots: true);
            if (!summary.HasSaves) throw new IOException("Choose a runner with a readable save first.");
            var source = new Source(from.Id, from.Name);
            var state = new State(from.Title, source, [], summary.Slots.ToDictionary(s => s.Identity, _ => source));
            Write(Path.Combine(stage, "sharing.json"), state);
            Directory.Move(stage, root);
            return state;
        }
        finally { if (Directory.Exists(stage)) Directory.Delete(stage, true); }
    }

    internal void Enable(List<Runner> runners, Runner? from, Action? confirm = null)
    {
        using var gate = Lock();
        confirm?.Invoke();
        var saved = FinishPendingChange(Read());
        if (saved == null && Path.Exists(root))
            throw new IOException("The shared saves directory already exists without its sharing record. Keep its contents and check " + root);
        if (saved?.Enabled == true || (saved == null) != (from != null))
            throw new IOException("The shared save changed. Refresh the page and try again.");
        if (runners.Count < 2 || runners.Select(r => r.Folder).Distinct(PathsEqual).Count() != runners.Count
            || runners.Select(r => r.Id).Distinct(PathsEqual).Count() != runners.Count || (from != null && !runners.Contains(from)))
            throw new IOException("Choose at least two different runners, including the starting runner.");
        var title = saved?.Title ?? from!.Title;
        foreach (var runner in runners)
        {
            var path = runner.Folder;
            if (!ValidPath(path) || !PathsEqual.Equals(runner.Title, title) || Overlap(path, root)
                || Overlap(path, DataFolder(saved)) || Overlap(runner.Original, DataFolder(saved))
                || runners.Any(other => other != runner && Overlap(path, other.Folder)))
                throw new IOException("Choose separate local saves folders for the same title.");
            FolderTransfer.Measure(path); // Reject existing links, including links inside a saves folder.
            if (Path.Exists(runner.Original) || new DirectoryInfo(runner.Original).LinkTarget != null)
                throw new IOException("An original save already exists. Nothing was replaced at " + runner.Original);
        }
        if (saved != null) FolderTransfer.Measure(DataFolder(saved));

        // Write the full undo list before the first rename. If the launcher closes during either
        // transition, Turn off can finish it without guessing which runners had already switched.
        var retained = saved ?? Start(from!);
        confirm?.Invoke();
        var state = retained with { Runners = runners, Switching = true, Previous = null };
        Write(Index, state);
        try
        {
            foreach (var runner in runners) Connect(runner);
            Write(Index, state with { Switching = false });
        }
        catch (Exception error)
        {
            try { Restore(state); }
            catch (Exception undo)
            {
                throw new IOException("Turn off sharing to finish restoring the original saves.\n\n" + undo.Message, error);
            }
            throw;
        }
    }

    private static bool Overlap(string a, string b) => PathsEqual.Equals(a, b)
        || a.StartsWith(b + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
        || b.StartsWith(a + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);

    private void Connect(Runner runner)
    {
        var link = runner.Folder + "." + Guid.NewGuid().ToString("N");
        try
        {
            SaveJunction.Create(link, Folder);
            if (!SaveJunction.PointsTo(link, Folder)) throw new IOException("Could not verify shared saves for " + runner.Name);
            WithFolderRetry(runner, runner.Folder, () =>
            {
                FolderTransfer.CheckPath(runner.Folder);
                Directory.Move(runner.Folder, runner.Original);
            });
            Directory.Move(link, runner.Folder);
        }
        finally
        {
            if (Directory.Exists(link)) Directory.Delete(link); // Never recursive. The target belongs to the player.
        }
    }

    private static bool IsAccessOrSharingError(Exception ex)
    {
        const uint accessDenied = 0x80070005, sharingViolation = 0x80070020, lockViolation = 0x80070021;
        return unchecked((uint)ex.HResult) is accessDenied or sharingViolation or lockViolation;
    }

    private static void WithFileRetry(Action change, int delayMs)
    {
        for (int attempt = 0; ; attempt++)
        {
            try
            {
                change();
                return;
            }
            catch (Exception ex) when (attempt < 2 && IsAccessOrSharingError(ex))
            {
                Thread.Sleep(delayMs);
            }
        }
    }

    private static void WithFolderRetry(Runner runner, string path, Action change)
    {
        // Windows can report access denied when Explorer has a subfolder open.
        try { WithFileRetry(change, delayMs: 125); }
        catch (Exception ex) when (IsAccessOrSharingError(ex))
        {
            throw new IOException($"Windows could not switch save folders for {runner.Name}. "
                + "Close File Explorer tabs and apps using the save folders or their subfolders, then try again.\n\n" + path, ex);
        }
    }

    internal void Disable()
    {
        using var gate = Lock();
        if (FinishPendingChange(Read()) is not { Enabled: true } state) return;
        if (!state.Switching)
        {
            foreach (var runner in state.Runners)
            {
                CheckOriginal(runner);
                if ((Path.Exists(runner.Folder) || new DirectoryInfo(runner.Folder).LinkTarget != null)
                    && !SaveJunction.PointsTo(runner.Folder, Folder))
                    throw new IOException("The shared link changed. Check " + runner.Folder);
            }
            EnsureBackup(state, "Before turning off shared saves");
            Write(Index, state with { Switching = true });
        }
        Restore(state);
    }

    private static void CheckOriginal(Runner runner)
    {
        FolderTransfer.CheckPath(runner.Original);
        if (!Directory.Exists(runner.Original))
            throw new IOException("Could not find the original saves at " + runner.Original);
    }

    private void Restore(State state)
    {
        foreach (var runner in state.Runners)
        {
            if (!Path.Exists(runner.Original) && Directory.Exists(runner.Folder))
            {
                FolderTransfer.CheckPath(runner.Folder); // Not switched yet or already restored.
                continue;
            }
            WithFolderRetry(runner, runner.Folder, () =>
            {
                CheckOriginal(runner);
                if (SaveJunction.PointsTo(runner.Folder, Folder)) SaveJunction.Remove(runner.Folder, Folder);
            });
            WithFolderRetry(runner, runner.Original, () =>
            {
                CheckOriginal(runner);
                Directory.Move(runner.Original, runner.Folder);
            });
        }
        Write(Index, state with { Runners = [], Switching = false, Previous = state.Runners });
    }

    // Record only writes from a known launcher session. Merely starting a runner must not
    // claim the other runners' slots, or changes made while the launcher was closed.
    internal IDisposable? BeginPlay(string runnerId, string name, Func<string, string?> resolveFolder, bool requireLease = false)
    {
        var sourceId = SaveSourceIds.ForRunner(runnerId);
        if (requireLease)
        {
            var required = Lock();
            try
            {
                var state = Read();
                if (state == null || !state.Enabled) return required;
                if (state.Busy) throw new IOException("Finish shared saves recovery before playing.");
                var endpoint = resolveFolder(sourceId);
                var leasedMember = state.Runners.FirstOrDefault(r => r.Id == sourceId)
                    ?? state.Runners.FirstOrDefault(r => PathsEqual.Equals(r.Folder, endpoint));
                if (leasedMember != null) return StartMemberPlay(state, leasedMember.Id, name, endpoint, runnerId, required);
                if (endpoint == null || ProtectionFor(state)(endpoint)
                    || ProtectionFor(state)(RunnerCleanup.ResolveFolderAliases(endpoint)))
                    throw new IOException("Cannot verify the Vodka saves folder while using shared saves.");
                return required;
            }
            catch
            {
                required.Dispose();
                throw;
            }
        }

        var saved = ReadAvailable();
        if (saved == null)
        {
            if (Directory.Exists(root) && resolveFolder(sourceId) is { } path && SaveJunction.PointsTo(path, Folder))
                throw new IOException("Cannot read the record for this shared folder. Check " + Index);
            return null;
        }
        if (!saved.Enabled) return null;
        // Launch options can make two profiles use one folder. Offer the folder once
        // during setup, but track and lock writes under the actual playing profile.
        var member = saved.Runners.FirstOrDefault(r => r.Id == sourceId);
        if (member == null)
        {
            var folder = resolveFolder(sourceId);
            member = saved.Runners.FirstOrDefault(r => PathsEqual.Equals(r.Folder, folder));
            if (member == null) return null;
        }
        var gate = Lock();
        try { return StartMemberPlay(Read()!, member.Id, name, resolveFolder(sourceId), runnerId, gate); }
        catch
        {
            gate.Dispose();
            throw;
        }
    }

    // Used for ordinary default Vodka, including another launcher whose discovery already agrees. Keep the lock even
    // for a private writer so a second launcher cannot enable sharing mid-game.
    internal IDisposable BeginVerifiedPlay(string runnerId, string name, string? endpoint)
    {
        var sourceId = SaveSourceIds.ForRunner(runnerId);
        var gate = Lock();
        try
        {
            var state = Read();
            if (state == null)
            {
                if (!DefinitelyMissing(root) || !DefinitelyMissing(Index))
                    throw new IOException("Cannot verify the shared saves record. Check " + Index);
                if (endpoint != null) FolderTransfer.CheckPath(endpoint);
                return gate;
            }

            if (state.Busy || !Directory.Exists(DataFolder(state)))
                throw new IOException("Finish shared saves recovery before playing.");
            var member = state.Runners.FirstOrDefault(r => r.Id == sourceId)
                ?? state.Runners.FirstOrDefault(r => PathsEqual.Equals(r.Folder, endpoint));
            if (member != null) return StartMemberPlay(state, member.Id, name, endpoint, runnerId, gate);

            if (endpoint == null || ProtectionFor(state)(endpoint))
                throw new IOException("Cannot verify the Vodka saves folder while using shared saves.");
            // Refuse an unmatched alias. Check both sides so a shared location
            // reached through a parent junction cannot look independent.
            FolderTransfer.CheckPath(endpoint);
            FolderTransfer.CheckPath(DataFolder(state));
            return gate;
        }
        catch
        {
            gate.Dispose();
            throw;
        }
    }

    private static bool DefinitelyMissing(string path)
    {
        try { File.GetAttributes(path); return false; }
        catch (FileNotFoundException) { return true; }
        catch (DirectoryNotFoundException) { return true; }
    }

    private PlaySession StartMemberPlay(State state, string memberId, string name, string? endpoint,
        string runnerId, FileStream gate)
    {
        var runner = state.Runners.Single(r => r.Id == memberId);
        if (state.Moving != null || state.Restoring != null)
            throw new IOException("Open Save → Folders and use the move button beside Shared saves to finish the interrupted operation.");
        if (state.Switching || !PathsEqual.Equals(endpoint, runner.Folder)
            || !SaveJunction.PointsTo(runner.Folder, Folder) || !Directory.Exists(DataFolder(state)))
            throw new IOException("Check the shared save folder for " + name + ". " + runner.Folder);
        var before = SaveScanner.ReadSlots(DataFolder(state)).Select(s => s.Identity).ToHashSet();
        return _active = new PlaySession(this, gate, state, before, new Source(runnerId, name));
    }

    private sealed class PlaySession(SharedSaves store, FileStream gate, State state, HashSet<string> before, Source source) : IDisposable
    {
        internal Source? NewSave(SaveScanner.SaveSlot slot) => before.Contains(slot.Identity) ? null : source;

        public void Dispose()
        {
            if (!gate.CanRead) return;
            try
            {
                var slots = SaveScanner.ReadSlots(store.DataFolder(state));
                if (before.SetEquals(slots.Select(s => s.Identity))) return;
                var origins = store.AttributeSlots(state, slots).Where(s => s.WrittenBy != null)
                    .ToDictionary(s => s.Save.Identity, s => s.WrittenBy!);
                Write(store.Index, state with { Origins = origins });
            }
            finally
            {
                store._active = null;
                gate.Dispose();
            }
        }
    }
}
