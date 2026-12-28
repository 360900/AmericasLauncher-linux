// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Services;

// One target per confirmation. Source and release may coexist and have different retention rules.
internal enum StorageTarget { Installation, Executable, Source, Release, Cache, PipelineCache }
internal enum ResourceOrigin { Unrecorded, RecordedDownload }
internal enum ResourceProtection { None, PlayerCopy, FolderOverride }
internal enum RemovalMode { KeepPlayerFiles, RemoveAll }
internal enum StorageBlockReason
{
    None, Missing, Unsupported, PlayerCopy, FolderOverride, Overlap, Linked, Changed, Busy, Cancelled,
    InvalidPath, ProtectedExecutable, DriveRoot, SharedSaves, LinkedDirectory, RunnerData,
    LaunchOptions, EnvironmentPath, SystemPath, CacheLocation
}

internal readonly record struct StorageRequest(string RunnerId, StorageTarget Target);

// An EXE in the game directory and a local data directory have independent ownership
// and can appear or disappear independently while the confirmation is open.
internal sealed record StorageResource(string Path, bool Exists, ResourceProtection Protection,
    ResourceOrigin Origin = ResourceOrigin.Unrecorded);

internal sealed record RemovalPlan(StorageRequest Request, StorageResource? DirectoryResource,
    StorageResource? ExecutableResource, bool CanKeepPlayerFiles)
{
    internal string Folder => DirectoryResource?.Path ?? "";
    internal string Executable => ExecutableResource?.Path ?? "";
    internal string Location => DirectoryResource?.Path ?? Executable;
    internal string DisplayPaths => string.Join("\n", new[] { Executable, Folder }.Where(p => p.Length > 0));
}

internal sealed record StorageDecision(StorageBlockReason Reason, RemovalPlan? Plan = null)
{
    internal bool Allowed => Reason == StorageBlockReason.None && Plan != null;
}

internal sealed record RemovalOptions(RemovalPlan[] Available, StorageDecision[] Blocked);

internal delegate void PersistMovedLocation(bool launchOptionsChanged);

internal enum MoveBlockReason
{
    Changed, MissingSource, Unsupported, InvalidDestination, DestinationOccupied,
    NestedDestination, LinkedSource, PendingUpdate, SharedSaves
}

internal sealed class MoveBlockedException(MoveBlockReason reason, string message) : System.IO.IOException(message)
{
    internal MoveBlockReason Reason { get; } = reason;
}

internal enum MoveLayout { Executable, TransferFolder, RenameFolder, Contents, Release }

// Selection is what the picker returned. Destination includes any required child folder.
internal sealed record MovePlan(string RunnerId, MoveLayout Layout, StorageResource Source, string Selection,
    string Destination, StorageResource? Executable = null)
{
    internal bool IsNoOp => Layout != MoveLayout.TransferFolder
        && Source.Path.Equals(Destination, StringComparison.OrdinalIgnoreCase);
    internal string? DestinationExe => Executable == null ? null : System.IO.Path.Combine(Destination, System.IO.Path.GetFileName(Executable.Path));
}

internal sealed record CnfRenamePlan(string Source, string Destination);

internal sealed record MoveResult(string Destination, IReadOnlyList<string> Warnings)
{
    internal MoveResult(string destination) : this(destination, []) { }
}

internal sealed record ResetTarget(string RunnerId, string Folder);

// A storage row can include both an old checkout and a separate installed release.
internal sealed record StorageEntry(string RunnerId, string Name, string Location, long? Bytes);
