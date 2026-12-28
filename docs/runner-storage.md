# Runner storage

## Behaviour to preserve

A button identifies an operation on a resource. Re-resolve the resource after confirmation. A changed path, changed ownership, active operation or protected target cancels the request. The game folder is never the target of an executable removal.

| Runner or command | Resources and commands | Limits and retained data |
| --- | --- | --- |
| Original CNF, Larpcity Community, Larp-AMD | Install folder, child cache, move to a new parent, select or reset folder | Require launch files for uninstall. Keep player files by default. Existing overrides and adopted copies remain protected. Reset only changes the selected path. |
| Gimzzy | Fixed install folder | No folder picker or separate cache command. Exclude from portable reset. |
| FoxHound | Install folder, move contents | Keep player files by default. Protect custom or adopted copies. |
| Darner, ReVIctory | Card removes the recorded executable. Gear offers executable only or executable plus local folder. Move only the executable. | Gear supports older unrecorded executables after confirmation. Respect adopted folders. Keep local player files by default. Darner has a cache command. |
| Sandbar, custom and other source profiles | Source and release are separate confirmations. A linked executable can be disconnected without deleting files. | Keep player files by default. Protect linked copies and reject invalid IDs. |
| Vodka | Release, legacy source, separate data root and cache. Move release with rollback. | Mods follow the release. Data and cache can be redirected. Keep user files in release by default. |
| Vodka Continued | One release folder with data, mods and a separately removable cache | Count the release once. No source cleanup. Keep player files by default. |
| Coroq | Dedicated installation with a single Storage row and card uninstall | Keep player files by default. Both Coroq and Continued exclude retained player files alone from repeat uninstall. |
| Vodka-RDNA, legacy Kovak | Source with external data | As for legacy Vodka source, no retention checkbox for the source directory. |
| MiniXS | Move managed directory or disconnect a linked copy | No card uninstall. Reject nonempty move targets. |
| Bogdy, LMB | Dedicated packages | No generic package removal. Cool Start may clean a legacy Bogdy source directory. |
| Pipeline cache | Default or custom directory | Custom selection removes the whole directory after a warning. Protect other data and installation roots. |
| Cool Start | Batch of default builds and caches | Only confirmed eligible paths under the data home. Exclude custom roots, protect linked copies and preserve user files. |

Shared Saves owns its junctions and recovery state. Removing an installation containing a shared member remains blocked. An eligible sibling cache can be cleared independently. Mods, backup operations, package staging and updates retain their own lifecycles.

## Where to make changes

The module lives in [Services/RunnerStorage](../src/AmericasLauncher/Services/RunnerStorage). It keeps the existing config format. No migration infers ownership from a version string.

| Change | Entry point |
| --- | --- |
| Identify a resource or an installation layout | RunnerStorageResolver.Resolve, ResolveMove, Inventory and ProtectedFolders |
| Change a path or ownership guard | RunnerStoragePolicy.CheckRemoval, OverlapsInstallationsOrCustomRoots and CanResetDirectory |
| Change confirmation, revalidation or config cleanup | RunnerStorageService.PlanRemoval, CheckConfirmation, RemoveAsync, ClearRemovedResourceSettings, PlanReset and ResetAsync |
| Change file deletion | RunnerStorageExecutor and the existing RunnerCleanup and RunnerService primitives |
| Change move eligibility or derive a destination | RunnerStorageService.PlanMove, RunnerStorageResolver.ResolveMove and RunnerStoragePolicy.CheckMove and GetValidatedMoveEntries |
| Change file transfer or rollback | RunnerStorageExecutor and RunnerStorageExecutor.Vodka.cs |
| Apply a new location or update EXE ownership | RunnerStorageService.MoveAsync and ApplyMovedLocation |
| Change dialog text, progress or control bindings | See the MainWindow files below |

### MainWindow UI

| File | Responsibility |
| --- | --- |
| `MainWindow.CNF.Storage.cs` | CNF installation paths and presence, location menu, adoption, move, reset, uninstall and cache removal |
| `MainWindow.Darner.Storage.cs` | Darner executable path and presence, folder selection, saves and mods menu, uninstall and cache removal |
| `MainWindow.ReVIctory.Storage.cs` | ReVIctory paths and presence, folder selection and uninstall |
| `MainWindow.FoxHound.Storage.cs` | FoxHound paths and presence, folder selection and move |
| `MainWindow.MiniXs.Storage.cs` | MiniXS folder selection, unlink and move |
| `MainWindow.Vodka.Storage.cs` | Vodka folder menu, data folder selection and reset without moving files, release move with progress, and cache removal |
| `MainWindow.Folders.cs` | Shared folder pickers, CNF and Vodka progress dialog, command to open saves and mods, runner and cache roots, and single executable moves |
| `MainWindow.Storage.cs` | Storage rows and tooltips, shared removal dialogs and routing, and pipeline cache removal |
| `MainWindow.CoolStart.cs` | Cool Start confirmation, batch reset and refresh |
| `MainWindow.Installs.cs` | Shared location bars and installation discovery |
| `MainWindow.PageRunnerActions.cs` | Uninstall requests for dedicated runner cards |
| `MainWindow.RunnerList.cs` | Uninstall visibility for dedicated and profile cards |
| `MainWindow.RunnerFolderActions.cs` | Folder command registration, profile menu routing and lookup of current installation paths |

## Removal and protection

A `StorageRequest` identifies a runner and one resource kind. A dedicated card reuses the same request for visibility and execution. For Darner and ReVIctory, `CanRemoveFromCard` requires a recorded EXE download to show the button. Execution uses the same confirmation and revalidation as the gear command, which supports legacy executables.

The resolver records existence, origin and protection independently. A matching recorded EXE can still be protected. A directory has no download record, even in the default location. Player folders and ambiguous overrides remain protected. The resolver never treats a version tag as proof of ownership.

`RunnerStoragePolicy.CheckRemoval` verifies the required CNF or FoxHound launch files before checking an installation directory. `CheckDirectory` checks the path, protection, drive root, Shared Saves, links, runner data, launch options, environment and system locations in order. Checks for overlapping installations and cache-specific restrictions follow the directory checks. Keep the direction of each overlap test when changing these guards.

After the dialog, `CheckConfirmation` gives cancellation priority over a busy launcher. Only a confirmed, idle operation reaches `RemoveAsync` with `RemovalMode.KeepPlayerFiles` or `RemovalMode.RemoveAll`. The service re-evaluates the complete plan before deleting files and forces `RemoveAll` when `CanKeepPlayerFiles` is false. The executor holds the Shared Saves lock while verifying targets and deleting files.

## Removal messages

`MainWindow.Storage.cs` maps each refusal reason to an English explanation shared by dialogs and disabled buttons. Add Russian translations in `Localizer.Ru.cs`. Keep tooltips in English at the binding site so the language switch can restore the original text. Cancellation and successful checks are silent.

`GetRowRemovalOptions` returns available plans and blocked decisions together. For profiles it delegates to `GetProfileRemovalOptions`, which evaluates source and release in that order. Card visibility stops at the first allowed decision. Missing resources do not obscure a blocked source or release. The service returns the current decision after confirmation so a protected executable can be identified even when the request also covers a data directory. A changed plan requires a fresh review.

## Moves

Use the three planning and execution pairs on `RunnerStorageService`. `PlanRemoval` and `RemoveAsync` return the full decision. `PlanReset` lists eligible targets and `ResetAsync` rechecks each selected item. `PlanMove` takes the runner ID, the source shown in the picker and the selected path. Planning has no side effects. `MoveBlockedException` carries the policy or revalidation failure in `Reason`. File system and Shared Saves errors retain their own exception types. A same-folder selection returns a no-op for executables, FoxHound, MiniXS and Vodka. CNF warns when its destination already exists.

`MoveAsync` rebuilds the plan and verifies the source, layout, destination, file presence and ownership before transferring anything. Directory measurements run off the UI thread. The executor handles files and progress. `ApplyMovedLocation` updates configuration and launch options by runner ID on the caller's context. `MoveAsync` invokes the optional `PersistMovedLocation` callback before releasing the save lock and returns a `MoveResult` with the destination folder and any warnings. The UI saves the configuration and presents the result. `PlanOriginalCnfRename` and `RenameOriginalCnf` prepare a sibling folder before adoption. Selection follows separately. A completed CNF copy with leftover source files activates the destination and reports the cleanup warning.

The folder picker and the file operation do not always use the same path. Each configured move verifies that the source still matches the active location, ignoring case and a trailing separator. The UI handles cancellation and existing busy guards.

| Operation | Selection and destination | Checks and transfer | Result |
| --- | --- | --- | --- |
| Darner and ReVIctory | Select the destination folder directly. Keep the executable name. | With an existing source EXE, reject a file collision and use `File.Move` for that EXE alone. Leave game files in place. | Only an existing recorded, unprotected EXE carries its download record. A moved player copy remains protected. With a missing EXE, select the folder, clear the record and leave any destination EXE untouched. |
| CNF Original, Community and AMD | Select a parent. Append the name of the variant's default folder, even for a renamed source. Gimzzy has no move operation. | Under the Shared Saves lock verify both paths. `FolderTransfer` rejects links, nested paths in either direction and existing destinations, including empty directories. Report progress. | Select the completed destination. Clear the override at the default path. A cleanup warning still activates a complete copy. A failed transfer preserves the selection. |
| Original CNF import rename | Rename in place to `CNF-Larp` after separate consent. | The service checks for collisions before consent and again on execution. It checks Shared Saves with runner discovery after consent and verifies both paths under the save lock before `Directory.Move`. | Return the renamed folder. Adoption records the selection and player ownership separately. |
| MiniXS | Select a parent and use its `minixs` child. | Reject linked installations, targets inside the source and nonempty target directories. With an existing source, remove an empty target and use `Directory.Move`. | Store the parent. With a missing source, change the setting without moving files. The existing nonempty-directory check does not detect a regular file named `minixs` in this case. |
| FoxHound | Select the destination directly. Unrelated files may already exist. | Reject targets inside the source. Check all top-level names before moving any entry and transfer that same snapshot. Move each file or directory directly without merging. | Change the folder only on success. A later I/O failure can leave some entries moved. No rollback is performed. |
| Vodka release | Select an empty destination outside the release. Separate data roots stay in place. | Reject pending updates at either end. Verify both paths under the save lock. Move files individually and directories with `FolderTransfer`, reporting aggregate progress. | Publish the new release root. Repoint environment values equal to or below the old root, ignoring case. Preserve arguments and unrelated values. |

Keep each operation's existing volume constraints. `FolderTransfer` renames on one volume and stages a copy across volumes. Direct directory moves retain the same-volume restriction. File moves follow the runtime's `File.Move` semantics.

Vodka tracks each entry through transfer. Rollback restores moved entries in reverse order and leaves complete copies with partially removed sources at the destination. The Shared Saves lock covers transfer, rollback and the publication callback that saves the new location and launch options. If saving fails after publication, the completed transfer stays at the new location.

When adding a runner, start with RunnerRegistry, validate the ID with `IsValidRunnerId` and reuse a supported transfer layout. Add the configuration update for that ID in `ApplyMovedLocation`. Decide separately whether the card, Storage and Cool Start can remove each resource. Add a positive case and a protected case to the storage checks. Keep release and source confirmations independent.

## Verification

The console entry point in `tests/RunnerStorage` runs named scenarios grouped into protection, removal and move checks. Each scenario creates its own `StorageFixture`. Run them sequentially because launcher paths include process-wide settings. Check the specific failure reason or underlying file error in refusal scenarios. The Vodka rollback check waits for a successful file transfer report across two attempts with different locked files.

Run the Release build and the console projects under tests/RunnerStorage, tests/RunnerCleanup, tests/FolderTransfer, tests/SharedSaves and tests/RunnerList. Exercise both card and Storage entry points when manually testing. Use disposable folders and verify retained files as well as deleted ones.
