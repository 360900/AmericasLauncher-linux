// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

internal sealed partial class RunnerStorageService
{
    internal StorageResource MoveSource(string runnerId) => _paths.MoveSource(runnerId);

    internal MovePlan PlanMove(string runnerId, string expectedSource, string selection) =>
        PrepareMove(runnerId, expectedSource, selection).Plan;

    private (MovePlan Plan, FileSystemInfo[] Contents) PrepareMove(string runnerId, string expectedSource, string selection)
    {
        var plan = _paths.ResolveMove(runnerId, selection);
        RunnerStoragePolicy.CheckMove(plan, expectedSource);
        // Use the exact entries checked for collisions. A fresh enumeration during
        // execution could pick up a new conflicting file after earlier files moved.
        var entries = plan.Layout == MoveLayout.Contents && !plan.IsNoOp
            ? RunnerStoragePolicy.GetValidatedMoveEntries(plan.Source.Path, plan.Destination) : [];
        return (plan, entries);
    }

    internal async Task<MoveResult> MoveAsync(MovePlan confirmed, IProgress<(long Done, long Total)>? progress = null,
        PersistMovedLocation? persistLocation = null, Action? commit = null)
    {
        var (plan, entries) = PrepareMove(confirmed.RunnerId, confirmed.Source.Path, confirmed.Selection);
        if (plan != confirmed)
            throw new MoveBlockedException(MoveBlockReason.Changed, "The runner folder changed. Refresh and try again.");
        if (plan.IsNoOp) return new(plan.Source.Path);

        // A release move may need rollback. Keep the lease through rollback and through
        // publication, including the caller's config save. Never roll back a published move.
        using var mutation = plan.Layout is MoveLayout.TransferFolder or MoveLayout.Release ? _shared.BeginPrivateMutation() : null;
        if (plan.Layout == MoveLayout.Release) RunnerStoragePolicy.CheckPendingRelease(plan);
        mutation?.VerifyTarget(plan.Source.Path);
        mutation?.VerifyTarget(plan.Destination);
        var result = await RunnerStorageExecutor.MoveAsync(plan, entries, progress ?? new Progress<(long, long)>(), commit);
        var launchOptionsChanged = ApplyMovedLocation(plan);
        persistLocation?.Invoke(launchOptionsChanged);
        return result;
    }

    // Runs on the caller's context after the transfer has completed.
    private bool ApplyMovedLocation(MovePlan plan)
    {
        var target = plan.Destination;
        switch (plan.RunnerId)
        {
            case RunnerIds.Darner:
                _config.DarnerFolder = target;
                _config.LauncherInstalledDarnerExe = MovedExecutableRecord(plan);
                break;
            case RunnerIds.ReVictory:
                _config.ReVIctoryFolder = target;
                _config.LauncherInstalledReVIctoryExe = MovedExecutableRecord(plan);
                break;
            case var id when RunnerRegistry.CnfFromId(id) is { } runner:
                UseCnfFolder(runner, target);
                break;
            case RunnerIds.MiniXs:
                MiniXsService.BaseFolder = _config.MiniXsFolder = plan.Selection;
                break;
            case RunnerIds.FoxHound:
                _config.FoxHoundFolder = target;
                break;
            case RunnerIds.Vodka:
                RunnerService.VodkaInstallDir = _config.VodkaInstallDir = target;
                return RepointVodkaPaths(plan.Source.Path, target);
            default:
                throw new ArgumentOutOfRangeException(nameof(plan.RunnerId));
        }
        if (plan.Executable?.Exists == true && plan.Source.Protection != ResourceProtection.None)
            RememberPlayerFolder(target);
        return false;
    }

    private static string MovedExecutableRecord(MovePlan plan) =>
        plan.Executable is { Exists: true, Origin: ResourceOrigin.RecordedDownload, Protection: ResourceProtection.None }
            ? plan.DestinationExe! : "";

    // Import prepares a sibling folder before adoption. The active installation is unrelated.
    internal CnfRenamePlan? PlanOriginalCnfRename(string source)
    {
        var plan = RunnerStorageResolver.OriginalCnfRename(source);
        if (plan != null) RunnerStoragePolicy.CheckRenameDestination(plan);
        return plan;
    }

    internal MoveResult RenameOriginalCnf(CnfRenamePlan confirmed)
    {
        var plan = PlanOriginalCnfRename(confirmed.Source);
        if (plan == null || plan != confirmed)
            throw new MoveBlockedException(MoveBlockReason.Changed, "The runner folder changed. Refresh and try again.");
        _policy.CheckRenameSource(plan.Source);
        using var mutation = _shared.BeginPrivateMutation();
        mutation.VerifyTarget(plan.Source);
        mutation.VerifyTarget(plan.Destination);
        RunnerStorageExecutor.RenameFolder(plan.Source, plan.Destination);
        return new(plan.Destination);
    }

    /// <summary>Points every Vodka launch-option value that was inside the old runner folder into the new one.</summary>
    private bool RepointVodkaPaths(string oldRoot, string newRoot)
    {
        var options = _options.Get(RunnerIds.Vodka);
        if (options == null || options.Env.Count == 0) return false;
        var env = new Dictionary<string, string>(options.Env, StringComparer.OrdinalIgnoreCase);
        var changed = false;
        foreach (var key in env.Keys.ToList())
        {
            var value = env[key];
            if (value.Equals(oldRoot, StringComparison.OrdinalIgnoreCase) || value.StartsWith(oldRoot + "\\", StringComparison.OrdinalIgnoreCase))
            {
                env[key] = newRoot + value[oldRoot.Length..];
                changed = true;
            }
        }
        if (!changed) return false;
        _options.Set(RunnerIds.Vodka, new RunnerLaunchOptions { Env = env, ExtraArgs = options.ExtraArgs });
        return true;
    }
}
