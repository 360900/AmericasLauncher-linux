// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

// Resolve from the current configuration on every request. Never infer ownership from a version tag.
internal sealed class RunnerStorageResolver(AppConfig config, string? dataHome = null, string? localHome = null)
{
    internal string DataHome => dataHome ?? Paths.DataHome;
    internal string Local(string name) =>
        Path.Combine(localHome ?? Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), name);

    internal string CnfDefault(CnfRunner runner) => runner switch
    {
        CnfRunner.Original => Path.Combine(DataHome, "CNF-Larp"),
        CnfRunner.Community => Path.Combine(DataHome, "CNF-Larp-Community"),
        CnfRunner.Amd => Path.Combine(DataHome, "CNF-Larp-AMD"),
        CnfRunner.Gimzzy => Local("gimzzylarp"),
        _ => throw new ArgumentOutOfRangeException(nameof(runner))
    };

    internal string CnfOverride(CnfRunner runner) => runner switch
    {
        CnfRunner.Original => config.CnfFolder,
        CnfRunner.Community => config.CnfCommunityFolder,
        CnfRunner.Amd => config.CnfAmdFolder,
        _ => ""
    };

    internal string CnfFolder(CnfRunner runner) =>
        string.IsNullOrWhiteSpace(CnfOverride(runner)) ? CnfDefault(runner) : CnfOverride(runner);

    internal string FoxHoundRoot => string.IsNullOrWhiteSpace(config.FoxHoundFolder)
        ? Path.Combine(DataHome, "AmericasLauncher", "foxhound") : config.FoxHoundFolder;

    internal string Executable(string id) => id switch
    {
        RunnerIds.Darner => InFolder(config.DarnerFolder, "darner.exe"),
        RunnerIds.ReVictory => InFolder(config.ReVIctoryFolder, "victory.exe"),
        RunnerIds.FoxHound => Path.Combine(FoxHoundRoot, "Foxhound.exe"),
        _ => throw new ArgumentOutOfRangeException(nameof(id))
    };

    private static string InFolder(string folder, string name) =>
        string.IsNullOrWhiteSpace(folder) ? "" : Path.Combine(folder, name);

    private string LocalInstallation(string path)
    {
        if (localHome == null) return path;
        var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var relative = Path.GetRelativePath(local, path);
        if (Path.IsPathRooted(relative) || relative == ".."
            || relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal))
            throw new InvalidOperationException("The installation path is outside LocalApplicationData.");
        return Local(relative);
    }

    internal string CoroqRoot => LocalInstallation(CoroqService.Dir);
    internal string ContinuedRoot => LocalInstallation(RunnerService.VodkaContinuedRoot);

    // Only scan for partial installations or retained player files if the usual EXE is absent.
    internal bool HasBuildFiles(string id, string folder)
    {
        var exe = RunnerRegistry.FindBuiltInDefinition(id) switch
        {
            { Id: RunnerIds.Coroq } => LocalInstallation(CoroqService.EngineExe),
            { Id: RunnerIds.VodkaContinued, ExistingInstallation.RelativeExe: { } name } => Path.Combine(folder, name),
            _ => null
        };
        return File.Exists(exe) || (Directory.Exists(folder) && !RunnerCleanup.IsKeptLeftover(folder));
    }

    internal string Cache(string id) => Path.Combine(id switch
    {
        RunnerIds.Vodka => RunnerService.VodkaRootDirectory,
        RunnerIds.VodkaContinued => ContinuedRoot,
        RunnerIds.Darner => Local("darner"),
        _ when RunnerRegistry.CnfFromId(id) is { } cnf => CnfFolder(cnf),
        _ => throw new ArgumentOutOfRangeException(nameof(id))
    }, "cache");

    /// <summary>CNF files are present. The launcher's own Install also records a tag in the
    /// config, but a manual zip extract (see the manual-install hint) may not have one.</summary>
    internal static bool CnfFilesPresentIn(string folder) => Directory.Exists(folder)
        && ((File.Exists(Path.Combine(folder, "bin", "larp.exe"))
            && InstallFinder.HasCnfScript(folder))
            // Gimzzy starts with play.cmd and has no series-*.cmd
            || (File.Exists(Path.Combine(folder, "bin", "launch.ps1")) && File.Exists(Path.Combine(folder, "play.cmd"))));

    internal StorageResource MoveSource(string id)
    {
        var path = id switch
        {
            RunnerIds.Darner => config.DarnerFolder,
            RunnerIds.ReVictory => config.ReVIctoryFolder,
            RunnerIds.FoxHound => FoxHoundRoot,
            RunnerIds.MiniXs => MiniXsService.Dir,
            RunnerIds.Vodka => RunnerService.VodkaReleaseDir,
            _ when RunnerRegistry.CnfFromId(id) is { } runner => CnfFolder(runner),
            _ => throw new MoveBlockedException(MoveBlockReason.Unsupported,
                "This runner does not support moving its folder.")
        };
        if (string.IsNullOrWhiteSpace(path)) return new("", false, ResourceProtection.None);
        if (id is RunnerIds.Vodka or RunnerIds.MiniXs) path = Path.GetFullPath(path);
        path = Path.TrimEndingDirectorySeparator(path);
        return new(path, Directory.Exists(path), ProtectionForPath(path));
    }

    internal MovePlan ResolveMove(string id, string selection)
    {
        var source = MoveSource(id);
        if (!Path.IsPathFullyQualified(selection))
            throw new MoveBlockedException(MoveBlockReason.InvalidDestination, "Choose a full destination path.");
        var picked = Path.TrimEndingDirectorySeparator(selection);
        return id switch
        {
            RunnerIds.Darner or RunnerIds.ReVictory =>
                new(id, MoveLayout.Executable, source, picked, picked, ExecutableResource(id)),
            RunnerIds.FoxHound => new(id, MoveLayout.Contents, source, picked, picked),
            RunnerIds.MiniXs => new(id, MoveLayout.RenameFolder, source, picked, Path.GetFullPath(Path.Combine(picked, "minixs"))),
            RunnerIds.Vodka => new(id, MoveLayout.Release, source, picked, Path.GetFullPath(picked)),
            _ when RunnerRegistry.CnfFromId(id) is { } runner =>
                new(id, MoveLayout.TransferFolder, source, picked, Path.Combine(picked, Path.GetFileName(CnfDefault(runner)))),
            _ => throw new MoveBlockedException(MoveBlockReason.Unsupported,
                "This runner does not support moving its folder.")
        };
    }

    internal static CnfRenamePlan? OriginalCnfRename(string folder)
    {
        var source = Path.TrimEndingDirectorySeparator(folder);
        if (Path.GetFileName(source).Equals("CNF-Larp", StringComparison.OrdinalIgnoreCase)) return null;
        var parent = Path.GetDirectoryName(source)
            ?? throw new MoveBlockedException(MoveBlockReason.InvalidDestination,
                "Choose a folder below the drive root.");
        return new(source, Path.Combine(parent, "CNF-Larp"));
    }

    private StorageResource? ExecutableResource(string id)
    {
        var exe = Executable(id);
        if (exe.Length == 0) return null;
        var recorded = id == RunnerIds.Darner ? config.LauncherInstalledDarnerExe : config.LauncherInstalledReVIctoryExe;
        var origin = MatchesRecordedDownload(exe, recorded) ? ResourceOrigin.RecordedDownload : ResourceOrigin.Unrecorded;
        return new(exe, File.Exists(exe), ProtectionForPath(exe), origin);
    }

    private IEnumerable<string> PlayerFolders() =>
        RunnerService.Linked.Values.Select(InstallFinder.RootOf)
            .Concat([MiniXsService.LinkedDir,
                config.CnfTag == "manual" ? CnfDefault(CnfRunner.Original) : "",
                config.CnfCommunityTag == "manual" ? CnfDefault(CnfRunner.Community) : "",
                config.CnfAmdTag == "manual" ? CnfDefault(CnfRunner.Amd) : ""])
            .Concat(config.PlayerRunnerFolders).Where(f => !string.IsNullOrWhiteSpace(f));

    // Older configurations do not distinguish a moved folder from an imported one.
    // Keep both protected, including for reset and mod cleanup.
    private IEnumerable<string> Overrides() =>
        [config.FoxHoundFolder, config.CnfFolder, config.CnfCommunityFolder, config.CnfAmdFolder];

    internal IEnumerable<string> ProtectedFolders() => PlayerFolders().Concat(Overrides())
        .Where(f => !string.IsNullOrWhiteSpace(f));

    internal bool IsProtectedCopy(string path) => ProtectionForPath(path) != ResourceProtection.None;

    private static bool MatchesRecordedDownload(string exe, string recorded) =>
        !string.IsNullOrWhiteSpace(exe) && string.Equals(exe, recorded, StringComparison.OrdinalIgnoreCase);

    internal ResourceProtection ProtectionForPath(string path)
    {
        if (RunnerCleanup.OverlapsPlayerCopy(path, PlayerFolders())) return ResourceProtection.PlayerCopy;
        return RunnerCleanup.OverlapsPlayerCopy(path, Overrides()) ? ResourceProtection.FolderOverride : ResourceProtection.None;
    }

    internal static bool IsValidRunnerId(string id) => !string.IsNullOrWhiteSpace(id) && id is not ("." or "..")
        && id.IndexOfAny(Path.GetInvalidFileNameChars()) < 0;

    internal static IEnumerable<StorageRequest> BuildRequests(string id, RunnerRegistry registry)
    {
        if (registry.FindProfile(id)?.Definition.Id != RunnerIds.VodkaContinued)
            yield return new(id, StorageTarget.Source);
        yield return new(id, StorageTarget.Release);
    }

    // Reading sizes may involve large checkouts. Keep it independent of WPF and the live save UI.
    internal List<StorageEntry> Inventory(RunnerRegistry registry)
    {
        var profiles = registry.ConfiguredProfiles.Where(p => p.Definition.Id != RunnerIds.Coroq);
        var entries = profiles.Where(p => !p.IsCustom).Select(ProfileEntry).ToList();
        foreach (var runner in Enum.GetValues<CnfRunner>())
        {
            var folder = CnfFolder(runner);
            entries.Add(new(RunnerRegistry.CnfId(runner), RunnerRegistry.CnfDisplayName(runner), folder,
                CnfFilesPresentIn(folder) ? RunnerService.GetDirectorySize(folder) : null));
        }
        if (RunnerRegistry.IsOffered(RunnerIds.Coroq))
            entries.Add(LocalBuildEntry(RunnerIds.Coroq, BuiltInRunners.Coroq.Title, CoroqRoot));
        entries.AddRange(profiles.Where(p => p.IsCustom && !string.IsNullOrWhiteSpace(p.GitUrl)).Select(ProfileEntry));
        return entries;
    }

    private StorageEntry LocalBuildEntry(string id, string name, string folder) =>
        new(id, name, folder, HasBuildFiles(id, folder) ? RunnerService.GetDirectorySize(folder) : null);

    private StorageEntry ProfileEntry(RunnerProfile profile)
    {
        if (profile.Definition.Id == RunnerIds.VodkaContinued)
            return LocalBuildEntry(profile.Id, profile.DisplayName, ContinuedRoot);
        if (profile.Definition.Id == RunnerIds.Bogdy)
            return new(profile.Id, profile.DisplayName, BogdyPackage.Root,
                File.Exists(BogdyPackage.ExePath) ? RunnerService.GetDirectorySize(BogdyPackage.Root) : null);
        if (!IsValidRunnerId(profile.Id)) return new(profile.Id, profile.DisplayName, "", null);
        var source = RunnerService.SourceDir(profile);
        var folders = new[] { source, RunnerService.ReleaseDir(profile) }.Where(Directory.Exists).ToList();
        return new(profile.Id, profile.DisplayName, folders.FirstOrDefault() ?? source,
            folders.Count > 0 ? folders.Sum(RunnerService.GetDirectorySize) : null);
    }

    internal RemovalPlan? Resolve(StorageRequest request, RunnerRegistry registry)
    {
        var (id, target) = request;
        if (target == StorageTarget.PipelineCache && id == "")
            return Folder(RunnerService.PipelineCacheDir, canKeepPlayerFiles: false);
        if (!IsValidRunnerId(id)) return null;
        var cnf = RunnerRegistry.CnfFromId(id);
        switch (target)
        {
            case StorageTarget.Cache when id is RunnerIds.Darner or RunnerIds.Vodka or RunnerIds.VodkaContinued
                || cnf is CnfRunner.Original or CnfRunner.Community or CnfRunner.Amd:
                return Folder(Cache(id), canKeepPlayerFiles: false);
            case StorageTarget.Source:
            case StorageTarget.Release:
                var profile = registry.FindProfile(id);
                if (profile == null || profile.Definition.Id is RunnerIds.Bogdy or RunnerIds.Coroq
                    || !registry.ConfiguredProfiles.Contains(profile)) return null;
                var linked = RunnerService.LinkedExe(profile) != null;
                if (profile.Definition.Id == RunnerIds.VodkaContinued)
                    return target == StorageTarget.Release
                        ? Folder(ContinuedRoot, canKeepPlayerFiles: true, linked: linked) : null;
                return target == StorageTarget.Source
                    ? Folder(RunnerService.SourceDir(profile),
                        canKeepPlayerFiles: RunnerService.SeparateDataRoot(profile) == null, linked: linked)
                    : Folder(RunnerService.ReleaseDir(profile), canKeepPlayerFiles: true, linked: linked);
            case StorageTarget.Installation when id == RunnerIds.Coroq:
                return Folder(CoroqRoot, canKeepPlayerFiles: true);
            case StorageTarget.Installation when cnf.HasValue:
                return Folder(CnfFolder(cnf.Value), canKeepPlayerFiles: true);
            case StorageTarget.Installation when id == RunnerIds.FoxHound:
                return Folder(FoxHoundRoot, canKeepPlayerFiles: true);
            case StorageTarget.Executable or StorageTarget.Installation when id is RunnerIds.Darner or RunnerIds.ReVictory:
                var local = target == StorageTarget.Installation ? DirectoryAt(Local(id)) : null;
                return new(request, local, ExecutableResource(id), CanKeepPlayerFiles: local?.Exists == true);
            default:
                return null;
        }

        StorageResource DirectoryAt(string path, bool linked = false) =>
            new(path, Directory.Exists(path), linked ? ResourceProtection.PlayerCopy : ProtectionForPath(path));

        RemovalPlan Folder(string path, bool canKeepPlayerFiles, bool linked = false) =>
            new(request, DirectoryAt(path, linked: linked), null, CanKeepPlayerFiles: canKeepPlayerFiles);
    }
}
