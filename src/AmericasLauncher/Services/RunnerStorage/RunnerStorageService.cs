// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

// The UI presents plans and decisions. Recheck each confirmed plan before changing files.
internal sealed partial class RunnerStorageService
{
    private readonly AppConfig _config;
    private readonly RunnerRegistry _registry;
    private readonly RunnerStorageResolver _paths;
    private readonly RunnerStoragePolicy _policy;
    private readonly SharedSaves _shared;
    private readonly LaunchOptionsStore _options;

    internal RunnerStorageService(AppConfig config, RunnerStorageResolver paths, RunnerRegistry registry,
        LaunchOptionsStore options, SharedSaves shared, Func<List<SharedSaves.Runner>> saveRunners,
        Func<(string? Previous, string? Redirected)> vodkaRoots)
    {
        _config = config;
        _registry = registry;
        _paths = paths;
        _shared = shared;
        _options = options;
        _policy = new(config, paths, registry, options, shared, saveRunners, vodkaRoots);
    }

    // RunnerService and MiniXsService also serve existing static launch and install callers.
    // Keep their active settings in sync with the persisted configuration in one place.
    internal void ApplyLocations()
    {
        MiniXsService.BaseFolder = _config.MiniXsFolder;
        MiniXsService.LinkedDir = _config.MiniXsLinkedDir;
        foreach (var (id, exe) in _config.LinkedRunners) RunnerService.Linked[id] = exe;
        RunnerService.CustomRunnersRoot = _config.CustomRunnersDir;
        RunnerService.CustomCacheRoot = _config.CustomCacheDir;
        RunnerService.VodkaRoot = _config.VodkaRoot;
        RunnerService.VodkaInstallDir = _config.VodkaInstallDir;
        RunnerService.VodkaContinuedDir = _config.VodkaContinuedDir;
        LmbService.MovedDir = _config.LmbDir;
        // The player's own choice wins; without one the detected graphics card decides (0x10DE is NVIDIA).
        RunnerService.BogdyNvidia = _config.RunnerGpu.TryGetValue(RunnerIds.Bogdy, out var bogdyGpu)
            ? bogdyGpu == "nvidia"
            : HardwareDetect.Current.Gpu.VendorId == 0x10DE;
    }

    internal void SetRunnersRoot(string folder) => RunnerService.CustomRunnersRoot = _config.CustomRunnersDir = folder;
    internal void SetPipelineCache(string folder) => RunnerService.CustomCacheRoot = _config.CustomCacheDir = folder;

    internal void UseVodkaDataFolder(string folder)
    {
        var path = Path.TrimEndingDirectorySeparator(folder);
        _config.VodkaRoot = RunnerService.VodkaRoot = path.Equals(RunnerService.DefaultVodkaRoot, StringComparison.OrdinalIgnoreCase)
            ? "" : path;
    }

    internal void SetLinkedRunner(RunnerProfile profile, string? exe)
    {
        if (exe == null) RunnerService.Linked.Remove(profile.Id);
        else RunnerService.Linked[profile.Id] = exe;
        _config.LinkedRunners = new Dictionary<string, string>(RunnerService.Linked);
    }

    internal void UseCnfFolder(CnfRunner runner, string folder, bool adopted = false)
    {
        if (adopted) RememberPlayerFolder(folder);
        var value = Path.TrimEndingDirectorySeparator(folder).Equals(_paths.CnfDefault(runner),
            StringComparison.OrdinalIgnoreCase) ? "" : folder;
        switch (runner)
        {
            case CnfRunner.Original: _config.CnfFolder = value; break;
            case CnfRunner.Community: _config.CnfCommunityFolder = value; break;
            case CnfRunner.Amd: _config.CnfAmdFolder = value; break;
        }
    }

    private void RememberPlayerFolder(string folder)
    {
        if (!_config.PlayerRunnerFolders.Contains(folder, StringComparer.OrdinalIgnoreCase))
            _config.PlayerRunnerFolders.Add(folder);
    }

    internal void UsePlayerFolder(string id, string folder)
    {
        if (id == RunnerIds.MiniXs)
        {
            MiniXsService.LinkedDir = _config.MiniXsLinkedDir = folder;
            return;
        }
        switch (id)
        {
            case RunnerIds.Darner:
                _config.LauncherInstalledDarnerExe = "";
                _config.DarnerFolder = folder;
                break;
            case RunnerIds.ReVictory:
                _config.LauncherInstalledReVIctoryExe = "";
                _config.ReVIctoryFolder = folder;
                break;
            case RunnerIds.FoxHound: _config.FoxHoundFolder = folder; break;
            default: throw new ArgumentOutOfRangeException(nameof(id));
        }
        RememberPlayerFolder(folder);
    }

    internal bool Protects(string folder) => _policy.CheckDirectory(folder) != StorageBlockReason.None;

    internal StorageDecision PlanRemoval(StorageRequest request)
    {
        try
        {
            var plan = _paths.Resolve(request, _registry);
            if (plan == null) return new(StorageBlockReason.Unsupported);
            return new(_policy.CheckRemoval(plan), plan);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            // Inaccessible or malformed paths must never make the UI offer a destructive action.
            return new(StorageBlockReason.InvalidPath);
        }
    }

    internal Task<List<StorageEntry>> InventoryAsync() => Task.Run(() => _paths.Inventory(_registry));

    private IEnumerable<StorageDecision> GetProfileRemovalDecisions(string id) =>
        RunnerStorageResolver.BuildRequests(id, _registry).Select(PlanRemoval);

    internal bool CanRemoveBuild(RunnerProfile profile) =>
        GetProfileRemovalDecisions(profile.Id).Any(decision => decision.Allowed);

    internal RemovalOptions GetProfileRemovalOptions(string id) =>
        GetRemovalOptions(GetProfileRemovalDecisions(id));

    internal RemovalOptions GetRowRemovalOptions(StorageEntry entry)
    {
        if (entry.Bytes == null) return new([], [new(StorageBlockReason.Missing)]);
        if (entry.RunnerId != RunnerIds.Coroq && RunnerRegistry.CnfFromId(entry.RunnerId) == null)
            return GetProfileRemovalOptions(entry.RunnerId);

        var decision = PlanRemoval(new(entry.RunnerId, StorageTarget.Installation));
        if (decision.Allowed && decision.Plan?.Location != entry.Location)
            decision = new(StorageBlockReason.Changed);
        return GetRemovalOptions([decision]);
    }

    // Evaluate each resource once. A protected checkout can coexist with a removable release.
    private static RemovalOptions GetRemovalOptions(IEnumerable<StorageDecision> decisions)
    {
        var available = new List<RemovalPlan>();
        var blocked = new List<StorageDecision>();
        foreach (var decision in decisions)
        {
            if (decision.Allowed) available.Add(decision.Plan!);
            else blocked.Add(decision);
        }
        return new(available.ToArray(), blocked.ToArray());
    }

    internal bool CanRemoveFromCard(StorageRequest request)
    {
        var decision = PlanRemoval(request);
        return decision.Allowed && (request.Target != StorageTarget.Executable
            || decision.Plan?.ExecutableResource?.Origin == ResourceOrigin.RecordedDownload);
    }

    // Closing the dialog cancels even if a game started while the prompt was open.
    internal static StorageBlockReason CheckConfirmation(bool confirmed, Func<bool> isBusy)
    {
        if (!confirmed) return StorageBlockReason.Cancelled;
        return isBusy() ? StorageBlockReason.Busy : StorageBlockReason.None;
    }

    // The path that failed the second check may differ from the path shown in the dialog.
    internal async Task<StorageDecision> RemoveAsync(RemovalPlan confirmed, RemovalMode mode)
    {
        var current = PlanRemoval(confirmed.Request);
        if (!current.Allowed) return current;
        if (current.Plan != confirmed) return new(StorageBlockReason.Changed, current.Plan);
        if (!confirmed.CanKeepPlayerFiles) mode = RemovalMode.RemoveAll;
        await Task.Run(() => RunnerStorageExecutor.Remove(_shared, confirmed, mode));
        ClearRemovedResourceSettings(confirmed, mode);
        return current;
    }

    private void ClearRemovedResourceSettings(RemovalPlan plan, RemovalMode mode)
    {
        var (id, target) = plan.Request;
        if (target is StorageTarget.Cache or StorageTarget.PipelineCache) return;
        if (target is StorageTarget.Source or StorageTarget.Release)
        {
            _config.InstalledVersions.Remove(id);
            return;
        }
        ClearTag(id);
        if (id == RunnerIds.CnfOriginal) _config.CnfFixTag = "";
        switch (id)
        {
            case RunnerIds.Darner:
                _config.LauncherInstalledDarnerExe = "";
                if (target == StorageTarget.Installation)
                {
                    _config.DarnerFolder = "";
                    if (plan.CanKeepPlayerFiles && mode == RemovalMode.RemoveAll) _config.AutoSaveInstalled.Remove(id);
                }
                break;
            case RunnerIds.ReVictory:
                _config.LauncherInstalledReVIctoryExe = "";
                if (target == StorageTarget.Installation) _config.ReVIctoryFolder = "";
                break;
            case RunnerIds.CnfOriginal:
            case RunnerIds.CnfGimzzy:
            case RunnerIds.CnfCommunity:
            case RunnerIds.CnfAmd:
                if (Directory.Exists(plan.Folder)) break;
                _config.AutoSaveInstalled.Remove(id);
                if (id is RunnerIds.CnfCommunity or RunnerIds.CnfAmd) _config.WorldSmithInstalled.Remove(id);
                break;
        }
    }

    private void ClearTag(string id)
    {
        switch (id)
        {
            case RunnerIds.Darner: _config.DarnerTag = ""; break;
            case RunnerIds.ReVictory: _config.ReVIctoryTag = ""; break;
            case RunnerIds.FoxHound: _config.FoxHoundTag = ""; break;
            case RunnerIds.CnfOriginal: _config.CnfTag = ""; break;
            case RunnerIds.CnfCommunity: _config.CnfCommunityTag = ""; break;
            case RunnerIds.CnfAmd: _config.CnfAmdTag = ""; break;
            case RunnerIds.CnfGimzzy: _config.CnfGimzzyTag = ""; break;
        }
    }

    internal List<ResetTarget> PlanReset()
    {
        var targets = new Dictionary<string, ResetTarget>(StringComparer.OrdinalIgnoreCase);
        void Add(string id, string folder)
        {
            if (_policy.CanResetDirectory(folder)) targets[folder] = new(id, folder);
        }

        if (string.IsNullOrWhiteSpace(RunnerService.CustomRunnersRoot))
            foreach (var profile in _registry.ProfilesWithSourceFolders)
                if (RunnerService.LinkedExe(profile) == null && RunnerStorageResolver.IsValidRunnerId(profile.Id))
                    Add(profile.Id, RunnerService.SourceDir(profile));

        if (string.IsNullOrWhiteSpace(_config.FoxHoundFolder) && File.Exists(_paths.Executable(RunnerIds.FoxHound)))
            Add(RunnerIds.FoxHound, _paths.FoxHoundRoot);
        foreach (var runner in Enum.GetValues<CnfRunner>())
        {
            if (runner == CnfRunner.Gimzzy && Paths.IsPortable) continue;
            var folder = _paths.CnfFolder(runner);
            if (string.IsNullOrWhiteSpace(_paths.CnfOverride(runner)) && RunnerStorageResolver.CnfFilesPresentIn(folder))
                Add(RunnerRegistry.CnfId(runner), folder);
        }

        var defaults = Paths.IsPortable ? new[] { "victory" } : new[] { "darner", "victory", "xcl", "revictory" };
        foreach (var name in defaults) Add("", Path.Combine(_paths.DataHome, name, "cache"));
        if (string.IsNullOrWhiteSpace(RunnerService.VodkaRoot)) Add("", _paths.Cache(RunnerIds.Vodka));
        return targets.Values.ToList();
    }

    internal async Task<bool> ResetAsync(ResetTarget confirmed)
    {
        if (!PlanReset().Contains(confirmed)) return false;
        await Task.Run(() => RunnerStorageExecutor.RemoveFolder(_shared, confirmed.Folder, RemovalMode.KeepPlayerFiles));
        if (confirmed.RunnerId != "")
        {
            if (RunnerRegistry.CnfFromId(confirmed.RunnerId) != null || confirmed.RunnerId == RunnerIds.FoxHound)
                ClearTag(confirmed.RunnerId);
            else _config.InstalledVersions.Remove(confirmed.RunnerId);
        }
        return true;
    }
}
