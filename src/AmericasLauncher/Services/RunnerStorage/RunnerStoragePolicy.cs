// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

// Path guards shared by the card, Storage, Cool Start and mod cleanup.
internal sealed class RunnerStoragePolicy(AppConfig config, RunnerStorageResolver paths, RunnerRegistry registry,
    LaunchOptionsStore launchStore, SharedSaves sharedSaves, Func<List<SharedSaves.Runner>> saveRunners,
    Func<(string? Previous, string? Redirected)> vodkaRoots)
{
    internal static void CheckMove(MovePlan plan, string expectedSource)
    {
        var source = plan.Source.Path;
        var target = plan.Destination;
        if (plan.Layout is MoveLayout.RenameFolder or MoveLayout.Release) expectedSource = Path.GetFullPath(expectedSource);
        if (string.IsNullOrWhiteSpace(source)
            || !Path.TrimEndingDirectorySeparator(expectedSource).Equals(source, StringComparison.OrdinalIgnoreCase))
            throw new MoveBlockedException(MoveBlockReason.Changed, "The runner folder changed. Refresh and try again.");
        if (plan.IsNoOp) return;
        if (!plan.Source.Exists && plan.Layout != MoveLayout.RenameFolder)
            throw new MoveBlockedException(MoveBlockReason.MissingSource, "The original folder is missing: " + source);

        switch (plan.Layout)
        {
            case MoveLayout.Executable:
                if (plan.Executable is { Exists: true } file && File.Exists(plan.DestinationExe))
                    throw new MoveBlockedException(MoveBlockReason.DestinationOccupied,
                        $"{Path.GetFileName(file.Path)} already exists in that folder. Remove it or pick another folder.");
                break;
            case MoveLayout.TransferFolder:
                var runner = RunnerRegistry.CnfFromId(plan.RunnerId)!.Value;
                if (RunnerRegistry.GetCnfDefinition(runner).ExistingInstallation.Kind != ExistingInstallationKind.Folder)
                    throw new MoveBlockedException(MoveBlockReason.Unsupported, "This runner uses a fixed folder.");
                if (AtOrUnder(plan.Selection, source))
                    throw new MoveBlockedException(MoveBlockReason.NestedDestination,
                        "Pick a place outside the CNF-Larp folder.");
                if (Directory.Exists(target) || File.Exists(target))
                    throw new MoveBlockedException(MoveBlockReason.DestinationOccupied,
                        $"A folder named {Path.GetFileName(target)} already exists in {plan.Selection}. Pick another place.");
                break;
            case MoveLayout.RenameFolder:
                var linked = MiniXsService.LinkedDir != "";
                if (linked || AtOrUnder(target, source))
                    throw new MoveBlockedException(linked ? MoveBlockReason.LinkedSource : MoveBlockReason.NestedDestination,
                        "Choose a separate folder for MiniXS.");
                if (Directory.Exists(target) && Directory.EnumerateFileSystemEntries(target).Any())
                    throw new MoveBlockedException(MoveBlockReason.DestinationOccupied,
                        "The minixs folder in that location is not empty. Pick another folder.");
                break;
            case MoveLayout.Contents:
                if (AtOrUnder(target, source))
                    throw new MoveBlockedException(MoveBlockReason.NestedDestination,
                        "Choose a folder outside the current folder.");
                break;
            case MoveLayout.Release:
                if (AtOrUnder(target, source))
                    throw new MoveBlockedException(MoveBlockReason.NestedDestination,
                        "Pick a place outside the Vodka folder.");
                if (Directory.Exists(target) && Directory.EnumerateFileSystemEntries(target).Any())
                    throw new MoveBlockedException(MoveBlockReason.DestinationOccupied,
                        "Pick an empty folder for the Vodka runner.");
                CheckPendingRelease(plan);
                break;
        }
    }

    internal static FileSystemInfo[] GetValidatedMoveEntries(string source, string destination)
    {
        var entries = new DirectoryInfo(source).GetFileSystemInfos();
        if (entries.Any(entry => Path.Exists(Path.Combine(destination, entry.Name))))
            throw new MoveBlockedException(MoveBlockReason.DestinationOccupied,
                "A file or folder already exists at the destination.");
        return entries;
    }

    internal static void CheckPendingRelease(MovePlan plan)
    {
        if (VodkaReleaseSwap.IsPending(plan.Source.Path) || VodkaReleaseSwap.IsPending(plan.Destination))
            throw new MoveBlockedException(MoveBlockReason.PendingUpdate,
                "Finish the interrupted Vodka update before moving its folder.");
    }

    internal static void CheckRenameDestination(CnfRenamePlan plan)
    {
        if (Directory.Exists(plan.Destination) || File.Exists(plan.Destination))
            throw new MoveBlockedException(MoveBlockReason.DestinationOccupied,
                $"A folder named CNF-Larp already exists in {Path.GetDirectoryName(plan.Destination)}. Rename or move it first.");
    }

    internal void CheckRenameSource(string source)
    {
        if (sharedSaves.Protects(source, saveRunners))
            throw new MoveBlockedException(MoveBlockReason.SharedSaves,
                "Cannot rename a folder that contains shared saves.");
    }

    internal StorageBlockReason CheckRemoval(RemovalPlan plan)
    {
        var request = plan.Request;
        // The gear menu has always supported confirmed removal of legacy executables.
        // The card is shown only when the launcher has a recorded download.
        if (plan.ExecutableResource is { } exe)
        {
            if (exe.Protection != ResourceProtection.None) return StorageBlockReason.PlayerCopy;
            var reason = CheckExecutable(exe.Path);
            if (reason != StorageBlockReason.None) return reason;
        }
        if (plan.DirectoryResource is not { Exists: true } directory)
            return plan.ExecutableResource?.Exists == true ? StorageBlockReason.None : StorageBlockReason.Missing;
        var protection = ProtectionReason(directory.Protection);
        if (protection != StorageBlockReason.None) return protection;
        var folder = directory.Path;
        if (request.Target is StorageTarget.Cache or StorageTarget.PipelineCache)
            return CheckCache(folder);

        var coroq = request is { RunnerId: RunnerIds.Coroq, Target: StorageTarget.Installation };
        var continued = request.Target == StorageTarget.Release
            && registry.FindProfile(request.RunnerId)?.Definition.Id == RunnerIds.VodkaContinued;
        if (coroq || continued)
        {
            // Vodka's release can move independently of the data root in InstallationRoots.
            var release = RunnerService.VodkaReleaseDir;
            if (AtOrUnder(folder, release) || AtOrUnder(release, folder)) return StorageBlockReason.Overlap;
            if (!paths.HasBuildFiles(request.RunnerId, folder)) return StorageBlockReason.Missing;
        }
        // A redirected release may exactly match a different runner's local installation.
        if ((!coroq && AtOrUnder(folder, paths.CoroqRoot)) || (!continued && AtOrUnder(folder, paths.ContinuedRoot)))
            return StorageBlockReason.Overlap;

        if (request.Target == StorageTarget.Installation)
        {
            if (RunnerRegistry.CnfFromId(request.RunnerId) != null && !RunnerStorageResolver.CnfFilesPresentIn(folder))
                return StorageBlockReason.Missing;
            if (request.RunnerId == RunnerIds.FoxHound && !File.Exists(paths.Executable(request.RunnerId)))
                return StorageBlockReason.Missing;
        }
        var blocked = CheckDirectory(folder);
        if (blocked != StorageBlockReason.None) return blocked;
        return OverlapsInstallationsOrCustomRoots(folder) ? StorageBlockReason.Overlap : StorageBlockReason.None;
    }

    private StorageBlockReason CheckExecutable(string exe)
    {
        if (!Path.IsPathFullyQualified(exe)) return StorageBlockReason.InvalidPath;
        if (paths.IsProtectedCopy(exe)) return StorageBlockReason.ProtectedExecutable;
        var full = Path.GetFullPath(exe);
        foreach (var other in new[] { config.GameExe, Environment.ProcessPath })
            if (!string.IsNullOrWhiteSpace(other) && full.Equals(Path.GetFullPath(other), StringComparison.OrdinalIgnoreCase))
                return StorageBlockReason.ProtectedExecutable;

        if (File.Exists(full) && (File.GetAttributes(full) & FileAttributes.ReparsePoint) != 0)
            return StorageBlockReason.Linked;
        for (var parent = new FileInfo(full).Directory; parent != null; parent = parent.Parent)
            if (parent.Exists && (parent.Attributes & FileAttributes.ReparsePoint) != 0)
                return StorageBlockReason.Linked;
        return StorageBlockReason.None;
    }

    private IEnumerable<string> InstallationRoots() =>
    [
        .. Enum.GetValues<CnfRunner>().Select(paths.CnfFolder),
        paths.FoxHoundRoot, paths.Local(RunnerIds.ReVictory), RunnerService.VodkaRootDirectory,
        paths.CoroqRoot, paths.ContinuedRoot,
        paths.Local("darner"), paths.Local("victory"), paths.Local("xcl")
    ];

    // A pending F1 move can leave two valid homes. Windows overrides postpone the
    // move, so check the file as well as the location in use for this launch.
    private bool OverlapsDarnerFiles(string folder)
    {
        var original = DarnerFolders.DefaultHome;
        var live = DarnerFolders.Read(config.DarnerFolder);
        var picked = DarnerFolders.Read(original, config.DarnerFolder, _ => null);
        if (picked.ChosenHome == null || live.ChosenHome == null) return true;
        bool Overlaps(string path) => AtOrUnder(path, folder) || AtOrUnder(folder, path);
        foreach (var path in new[] { live.ChosenHome, live.PreviousHome, picked.ChosenHome, picked.PreviousHome })
            if (path != null && !path.Equals(original, StringComparison.OrdinalIgnoreCase) && Overlaps(path)) return true;
        // The default home already has its own uninstall confirmation and Keep saves option.
        return live.Data is { } data && !data.Equals(Path.Combine(original, "data"), StringComparison.OrdinalIgnoreCase)
            && Overlaps(data);
    }

    private static StorageBlockReason ProtectionReason(ResourceProtection protection) => protection switch
    {
        ResourceProtection.None => StorageBlockReason.None,
        ResourceProtection.PlayerCopy => StorageBlockReason.PlayerCopy,
        ResourceProtection.FolderOverride => StorageBlockReason.FolderOverride,
        _ => throw new ArgumentOutOfRangeException(nameof(protection))
    };

    internal StorageBlockReason CheckDirectory(string folder)
    {
        if (string.IsNullOrWhiteSpace(folder) || !Path.IsPathFullyQualified(folder)) return StorageBlockReason.InvalidPath;
        var protection = ProtectionReason(paths.ProtectionForPath(folder));
        if (protection != StorageBlockReason.None) return protection;
        var dir = new DirectoryInfo(folder);
        if (dir.Parent == null) return StorageBlockReason.DriveRoot;
        if (sharedSaves.Protects(folder, saveRunners)) return StorageBlockReason.SharedSaves;
        for (var part = dir; part != null; part = part.Parent)
            if ((part.Attributes & FileAttributes.ReparsePoint) != 0) return StorageBlockReason.LinkedDirectory;

        var root = Path.TrimEndingDirectorySeparator(dir.FullName);
        if (OverlapsRunnerData(root)) return StorageBlockReason.RunnerData;
        if (OverlapsLaunchOptions(root)) return StorageBlockReason.LaunchOptions;
        if (OverlapsEnvironment(root)) return StorageBlockReason.EnvironmentPath;
        if (OverlapsSystemPaths(root)) return StorageBlockReason.SystemPath;
        return StorageBlockReason.None;
    }

    private bool OverlapsRunnerData(string root)
    {
        if (AtOrUnder(root, MiniXsService.Dir) || AtOrUnder(MiniXsService.Dir, root) || OverlapsDarnerFiles(root)) return true;
        var vodka = vodkaRoots();
        return VodkaDefaultSaves.ProtectsStorage(root, vodka.Previous, vodka.Redirected);
    }

    private bool OverlapsLaunchOptions(string root)
    {
        // Launch Options are also supplied to the runner as environment variables.
        foreach (var profile in registry.ConfiguredProfiles)
        {
            var options = launchStore.Get(profile.Id);
            if (options == null) continue;
            foreach (var key in new[] { "LARP_DATA_DIR", "LARP_MODS_DIR", "LARP_MNK_BINDINGS", "DARNER_DATA_DIR", "VICTORY_DATA_DIR" })
                if (options.Env.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value)
                    && (AtOrUnder(value, root) || AtOrUnder(root, value))) return true;
        }
        return false;
    }

    private static bool OverlapsEnvironment(string root)
    {
        // These paths can be outside the runner's standard data folder. A source or cache folder
        // must not silently take them with it, even if the user turned off "Keep saves".
        foreach (var key in new[] { "DARNER_HOME", "DARNER_MENU_FILE", "DARNER_DATA_DIR", "VICTORY_HOME", "VICTORY_DATA_DIR",
                     "LARP_DATA_DIR", "LARP_MODS_DIR", "LARP_MNK_BINDINGS" })
        {
            if (Environment.GetEnvironmentVariable(key) is not { Length: > 0 } path) continue;
            if (AtOrUnder(path, root)) return true;
            if ((key is "VICTORY_DATA_DIR" or "DARNER_DATA_DIR" or "LARP_DATA_DIR" or "LARP_MODS_DIR")
                && AtOrUnder(root, path)) return true;
        }
        return false;
    }

    private bool OverlapsSystemPaths(string root)
    {
        foreach (var path in new[] { config.GameFolder, config.GameExe, AppContext.BaseDirectory, Paths.Root,
                     config.DarnerFolder, config.ReVIctoryFolder, Path.Combine(Paths.Root, "saves"),
                     Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                     Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                     Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                     Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                     Environment.GetFolderPath(Environment.SpecialFolder.Windows) })
        {
            if (string.IsNullOrWhiteSpace(path)) continue;
            var full = Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
            if (full.Equals(root, StringComparison.OrdinalIgnoreCase)
                || full.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) return true;
        }
        foreach (var path in new[] { config.GameFolder, Path.Combine(Paths.Root, "saves"), Environment.GetFolderPath(Environment.SpecialFolder.Windows) })
        {
            if (string.IsNullOrWhiteSpace(path)) continue;
            var full = Path.GetFullPath(path).TrimEnd('\\', '/') + Path.DirectorySeparatorChar;
            if (root.StartsWith(full, StringComparison.OrdinalIgnoreCase)) return true;
        }
        return false;
    }

    internal static bool AtOrUnder(string path, string parent)
    {
        if (string.IsNullOrWhiteSpace(path) || string.IsNullOrWhiteSpace(parent)) return false;
        var root = Path.GetFullPath(parent).TrimEnd('\\', '/') + Path.DirectorySeparatorChar;
        return (Path.GetFullPath(path).TrimEnd('\\', '/') + Path.DirectorySeparatorChar)
            .StartsWith(root, StringComparison.OrdinalIgnoreCase);
    }

    // A custom pipeline cache can be set to any directory. Never treat a runner's
    // entire installation, its user data or the launcher's settings as a cache.
    private StorageBlockReason CheckCache(string folder)
    {
        var blocked = CheckDirectory(folder);
        if (blocked != StorageBlockReason.None) return blocked;
        if (AtOrUnder(folder, Paths.Root)
            || (AtOrUnder(folder, AppContext.BaseDirectory) && !(Paths.IsPortable && AtOrUnder(folder, paths.DataHome)))
            || AtOrUnder(folder, Path.Combine(RunnerService.EffectiveRunnersRoot, "sources"))) return StorageBlockReason.CacheLocation;
        foreach (var path in InstallationRoots().Append(Path.Combine(paths.DataHome, "victory")))
        {
            if (AtOrUnder(path, folder)) return StorageBlockReason.CacheLocation;
            if (AtOrUnder(folder, path) && !AtOrUnder(folder, Path.Combine(path, "cache"))) return StorageBlockReason.CacheLocation;
        }
        return StorageBlockReason.None;
    }

    private bool OverlapsInstallationsOrCustomRoots(string folder)
    {
        if (AtOrUnder(RunnerService.CustomCacheRoot, folder) || AtOrUnder(RunnerService.CustomRunnersRoot, folder)) return true;
        var ownRoot = false;
        foreach (var path in InstallationRoots().Concat(registry.ProfilesWithSourceFolders.Select(RunnerService.SourceDir)))
        {
            var inside = AtOrUnder(folder, path);
            var contains = AtOrUnder(path, folder);
            if (!inside && !contains) continue;
            // Only a single exact match can be the runner we're removing.
            if (ownRoot || !inside || !contains) return true;
            ownRoot = true;
        }
        return false;
    }

    internal bool CanResetDirectory(string path)
    {
        if (!Directory.Exists(path) || !AtOrUnder(path, paths.DataHome) || CheckDirectory(path) != StorageBlockReason.None) return false;
        foreach (var other in new[] { config.GameFolder, config.GameExe, config.DarnerFolder, config.ReVIctoryFolder,
                     RunnerService.CustomCacheRoot, RunnerService.CustomRunnersRoot, RunnerService.VodkaRoot })
        {
            if (AtOrUnder(path, other) || AtOrUnder(other, path)) return false;
        }
        return Paths.IsPortable || !AtOrUnder(path, AppContext.BaseDirectory);
    }
}
