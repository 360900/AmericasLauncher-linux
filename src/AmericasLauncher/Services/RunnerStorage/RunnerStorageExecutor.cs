// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

internal static partial class RunnerStorageExecutor
{
    internal static async Task<MoveResult> MoveAsync(MovePlan plan, FileSystemInfo[] entries, IProgress<(long Done, long Total)> progress,
        Action? commit = null)
    {
        var source = plan.Source.Path;
        var target = plan.Destination;
        switch (plan.Layout)
        {
            case MoveLayout.Executable:
                if (plan.Executable is { Exists: true } file) MoveFile(file.Path, plan.DestinationExe!);
                break;
            case MoveLayout.TransferFolder:
                try
                {
                    // Larpcity is always copied first, so the original stays whole until everything has arrived.
                    if (plan.RunnerId == RunnerIds.CnfCommunity)
                        await Task.Run(() => FolderTransfer.CopyThenRemove(source, target, progress, FolderTransfer.Measure(source),
                            commit: commit));
                    else await Task.Run(() => MoveFolder(source, target, progress, FolderTransfer.Measure(source)));
                }
                catch (FolderTransfer.LeftoverException ex)
                {
                    // The new copy is complete even if the old directory needs cleanup.
                    return new(target, [ex.Message]);
                }
                break;
            case MoveLayout.RenameFolder:
                if (plan.Source.Exists)
                {
                    Directory.CreateDirectory(plan.Selection);
                    if (Directory.Exists(target)) Directory.Delete(target);
                    RenameFolder(source, target);
                }
                break;
            case MoveLayout.Contents:
                MoveContents(entries, target);
                break;
            case MoveLayout.Release:
                return await MoveReleaseAsync(source, target, progress);
            default:
                throw new ArgumentOutOfRangeException(nameof(plan));
        }
        return new(target);
    }

    private static void MoveFile(string from, string to) => File.Move(from, to);

    internal static void RenameFolder(string from, string to) => Directory.Move(from, to);

    private static void MoveFolder(string from, string to, IProgress<(long Done, long Total)> progress, long size,
        bool allowEmpty = false) => FolderTransfer.Move(from, to, progress, size, allowEmpty);

    private static void MoveContents(FileSystemInfo[] entries, string target)
    {
        foreach (var entry in entries)
        {
            var destination = Path.Combine(target, entry.Name);
            if (entry is DirectoryInfo dir) dir.MoveTo(destination);
            else MoveFile(entry.FullName, destination);
        }
    }

    private static void DeleteFile(string path) => File.Delete(path);

    internal static void Remove(SharedSaves shared, RemovalPlan plan, RemovalMode mode)
    {
        // Hold the same lease as Shared Saves across the final check and both file operations.
        using var mutation = shared.BeginPrivateMutation();
        if (plan.ExecutableResource is { Exists: true } file) mutation.VerifyTarget(file.Path);
        if (plan.DirectoryResource is { Exists: true } directory)
        {
            mutation.VerifyTarget(directory.Path);
            FolderTransfer.CheckPath(directory.Path);
        }
        if (plan.ExecutableResource?.Exists == true) DeleteFile(plan.Executable);
        if (plan.DirectoryResource?.Exists == true) DeleteFolder(plan.Folder, mode);
    }

    internal static void RemoveFolder(SharedSaves shared, string path, RemovalMode mode)
    {
        using var mutation = shared.BeginPrivateMutation();
        mutation.VerifyTarget(path);
        DeleteFolder(path, mode);
    }

    private static void DeleteFolder(string path, RemovalMode mode)
    {
        if (mode == RemovalMode.KeepPlayerFiles) RunnerCleanup.RemoveBuild(path);
        else RunnerService.DeleteDirectorySafe(path);
    }
}
