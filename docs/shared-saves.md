# Shared saves

Sharing starts off. A group uses one save folder for one game. Each runner keeps its own settings and its original saves.

## Use shared saves

1. Close the game. Open **Save → Folders** and turn on **Shared saves**. If a runner is missing, start it once to create its saves folder.
2. Choose at least two runners with the same title ID. Check the paths, progress and save versions. Select **Start here** beside the runner whose saves you want to use, then **Turn on**. The launcher copies that runner’s entire save folder. It keeps the original folders separate. It cannot combine saves or convert between versions such as v18 and v19.
3. Open **View saves** beside **Shared save folder** to see the last known runner, mission, progress, version, date and profile for each slot. **Unknown runner** means the launcher could not identify the writer. The same action on a shared backup shows the slots recorded when that backup was made.
4. To return to private saves, turn off **Shared saves** and confirm. Shared progress stays in its own folder. Turn sharing back on to review the previous selection, change runners if needed and choose **Resume**. Progress made privately stays with each runner.

If Windows cannot switch save folders, close any File Explorer tabs or apps using the selected runners’ save folders or their subfolders. If the launcher asks you to finish restoring the originals, turn sharing off again. If the switch is already off, each runner can use its own saves. Choose **Resume** only when you want to share again.

Turning off removes the launcher’s verified links, including read-only links. It leaves the shared folder, its contents and each private folder’s permissions alone.

To finish an interrupted move or restore, use **Finish** on the same page. Reconnect a missing drive before refreshing. Keep both copies if asked to review changed files.

## Launcher integration

Call these methods from the main window's dispatcher. Folder copying, verification and switching run on a worker thread.

```csharp
var status = await GetSharedSavesAsync();
```

| Value | How to use it |
| --- | --- |
| `status.Enabled` | Use this as the switch state. |
| `status.CanEnable` | Whether setup or resume has enough compatible choices. Use the default scan for setup. Viewing slots with `GetSharedSavesAsync(scanPersonal: false)` skips the private save scans. |
| `status.NeedsRecovery` | Show the affected paths. An interrupted move or restore can be finished from Save → Folders. Calling the off method also completes pending work before putting private saves back. A foreign link, missing drive or occupied folder needs attention first. |
| `status.Runners` | Each choice has a stable `Runner.Id`, display `Runner.Name`, exact `Runner.Folder`, game `Runner.Title` and private `Personal` save summary. Show `Problem` for unavailable choices. `Included` and `PreviouslyIncluded` distinguish current and previous selections. |
| `status.StartedFrom` | The runner whose save was first copied. A null value means setup is needed. |
| `status.Slots` | Show the slot's `Save.Title`, `Save.Container`, `Save.Version`, `Save.Progress`, `Save.SavedAtUtc` and `WrittenBy?.Name`. Use `WrittenBy?.Id` for comparisons. A null writer means the origin is unknown. New shared backups expose the same fields in `SaveBackupStore.Entry.SharedSlots`. |
| `status.Folder` | The location of the shared saves, including when sharing is off. |

For first use, let the player pick at least two available runners with the same title ID. One must supply the starting save and have `Personal.HasSaves`. Show the runner names, progress and exact paths before confirming. Pass the selected records from the status snapshot back unchanged.

```csharp
// selected contains the chosen SharedSaves.Runner records, including startingRunner.
await SetSharedSavesEnabledAsync(true, selected, startingRunner);

// Verify a backup of the current shared progress, then put the originals back.
await SetSharedSavesEnabledAsync(false);

// Resume the existing shared progress with the previous group.
await SetSharedSavesEnabledAsync(true);

// Or resume with a newly confirmed selection while sharing is off.
await SetSharedSavesEnabledAsync(true, selected);

// After setup, use the current status.Folder as the expected source.
await MoveSharedSavesAsync(status.Folder, chosenParent);
status = await GetSharedSavesAsync();
await MoveSharedSavesAsync(status.Folder, null); // Return to the default folder.

// The existing Restore action calls this after selecting Shared saves as the target.
// It asks for confirmation and returns false if the player declines.
status = await GetSharedSavesAsync();
bool restored = await RestoreSharedSavesAsync(backup, status.Folder);
```

Disable repeat clicks while awaiting the change. On failure, show the error and reload status. Re-read status after a switch, move, restore or game exit. A stale folder selection, active game, concurrent operation or changed link can prevent a change. Never send a new starting runner when resuming.

## Backups and restore

- With automatic backups on, each check tries both the shared folder and the best independent save. The two histories each have ten slots. A locked or failed history does not prevent the other backup. MiniXS also triggers a check after exit. When sharing is off, automatic checks cover ordinary sources only.
- The launcher keeps shared backups in `Paths.Root/save-backups/shared`. Their ZIP files use the usual `saves/` layout. The index records the game title ID, source path and each slot's profile, version, header identity and writer. Existing ordinary backups stay in their original history.
- Turning off or restoring readable shared progress requires a verified backup even when scheduled backups are off. The launcher reads the archive back, checks the ZIP entries and compares a hash of all relative paths and file contents. A verified matching copy can be reused. If the backup fails or every slot is locked without a match, the operation stops before changing the saves. Unlock a shared backup to make room.
- An empty folder needs no ZIP. If the files are readable but every slot header is damaged, the launcher tries to back up the raw files. If that cannot be done, turning off keeps the shared folder as usual. Restore keeps the verified old folder under a unique `.previous-` name and shows its path. A raw backup can be inspected in the backups folder. Only a backup with readable slots is offered for restoring to the group.
- Under Save → Backups, choose Restore on a shared backup and select Shared saves. This replaces the whole shared folder for all members after confirmation. When sharing is off, it replaces only the retained progress. Only an indexed shared backup with the matching title and slot identities is eligible. The launcher extracts and verifies the selected ZIP before the safety backup can rotate it out. A restored slot keeps its recorded writer, including an unknown writer.
- The launcher records a pending restore before swapping folders. After an interruption it checks the files before recovering the previous folder or committing the restored writers. If files changed, open Save → Folders and use the move button beside Shared saves. Review the paths before confirming which copy to use. The other copy stays on disk. Declining leaves the operation pending. Auto Save installation, Re-Save and ordinary restores still cannot overwrite shared locations or private originals.

## Moving the shared folder

After initial setup, Save → Folders → Shared saves can open the folder, move it or return it to the default location. Choose a parent on a local drive. The launcher uses a new `AmericasLauncher Shared Saves` subfolder and never merges with an existing destination. The confirmation shows the full path. Moves work with sharing on or off, while games are closed.

The launcher keeps the original runner links pointed at `Paths.Root/shared-saves/saves`. A custom location adds one junction there to the physical folder returned by `status.Folder`. Moving leaves the original runner folders, sharing record, lock and both backup histories in place. A same-drive move uses a rename. A different drive uses a staged copy verified before removing the source. An interrupted move records both paths and the expected content hash. Leave the original and destination in place and retry from Folders. Reconnect an unavailable drive before continuing. The launcher uses a unique temporary name for each move so files left by an interrupted transfer never block a later move.

## What changes on disk

- The first switch copies and verifies the entire selected `saves` folder under `Paths.Root/shared-saves/saves`. It preserves the games' version directories as written. It does not merge profiles or convert save formats. Only select runners that can read the same game saves.
- Each selected runner's own `saves` directory is renamed to `saves.before-sharing` beside it. A local Windows directory junction takes its place. Settings, mods and caches remain separate. Existing links, overlapping paths and occupied original names are refused.
- Turning off removes only the launcher's runner links and restores the original directories. Shared progress stays available for the next session. A switch interrupted by a crash can be finished by calling the off method again. Turn off before moving the launcher or a participating runner.
- The launcher records the runner that wrote each changed slot during a tracked game session. Unchanged slots retain their original labels. Sandbar and Bogdy use one VIctory folder, but their tracked writes carry individual runner IDs.
- Vodka, Vodka-RDNA and Project-Kovak use separate data folders by default. The launcher follows each runner’s launch options (`LARP_DATA_DIR` for Vodka and Vodka-RDNA, `KOVAK_DATA_DIR` for Project-Kovak). If several profiles use the same folder, it appears once and the launcher records which profile saved each slot. All three support ordinary backups and restores while independent. MiniXS is available for sharing and stays out of the ordinary Save Backup and Restore lists.
- Custom profiles (`custom`, `custom2`, `custom3`) can use `%LOCALAPPDATA%\victory` without a tracked session or lock. Avoid running them alongside a shared game. Saves made by these profiles or outside the launcher may have an unknown writer.
- The shared folder, any pending move or restore and private originals remain protected from storage cleanup.

Run `dotnet run --project tests/SharedSaves -c Release` on Windows for the isolated filesystem checks.
