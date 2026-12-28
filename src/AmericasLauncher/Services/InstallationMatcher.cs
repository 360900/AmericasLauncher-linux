// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

// Selecting an empty download destination is different from adopting an existing
// installation. An incompatible build must never become an empty destination.
internal abstract record FolderSelection
{
    public sealed record Match(FoundInstall Install) : FolderSelection;
    public sealed record Destination(string Folder) : FolderSelection;
    public sealed record ChooseProgram(IReadOnlyList<string> Programs) : FolderSelection;
    public sealed record Incompatible : FolderSelection;
    public sealed record NotFound : FolderSelection;
}

internal sealed class InstallationMatcher(RunnerRegistry registry)
{
    public InstallFinder Finder { get; } = new(RunnerRegistry.DetectableExecutables);

    public bool CanAdopt(FoundInstall install)
    {
        if (install.RunnerId == null) return Choices(install).Count > 0;
        return registry.FindDefinition(install.RunnerId) is { } definition && Accepts(definition, install);
    }

    private static bool Accepts(RunnerDefinition definition, FoundInstall install)
    {
        var layout = definition.ExistingInstallation;
        if (layout.Kind == ExistingInstallationKind.None || !File.Exists(install.Exe)) return false;

        if (layout.Kind == ExistingInstallationKind.Executable)
        {
            // Custom slots and hand-edited profiles may have their own program names.
            return (layout.RelativeExe == null || Path.GetFileName(install.Exe).Equals(layout.RelativeExe, StringComparison.OrdinalIgnoreCase))
                && SameFolder(InstallFinder.RootOf(install.Exe), install.Folder);
        }

        // A folder-based runner starts a particular file relative to the chosen
        // directory. ReVIctory cannot start a SandBar build under target\release.
        if (layout.RelativeExe == null ||
            !install.Exe.Equals(Path.Combine(install.Folder, layout.RelativeExe), StringComparison.OrdinalIgnoreCase)) return false;
        return definition.Cnf == null || InstallFinder.HasCnfScript(install.Folder);
    }

    private static bool SameFolder(string left, string right) =>
        Path.TrimEndingDirectorySeparator(left).Equals(Path.TrimEndingDirectorySeparator(right), StringComparison.OrdinalIgnoreCase);

    public IReadOnlyList<string> Choices(FoundInstall install)
    {
        if (install.RunnerId != null) return [];
        return registry.ImportTargets
            .Where(target => target.ExistingInstallation.RelativeExe != null && Accepts(target, install))
            .OrderByDescending(target => target.ExistingInstallation.Kind == ExistingInstallationKind.Folder)
            .Select(target => target.Id)
            .ToArray();
    }

    // An explicit choice applies only to builds whose files did not identify a runner.
    // For example, an unmarked vodka.exe defaults to Vodka unless the user chose RDNA.
    public FoundInstall Resolve(FoundInstall install, string? preferredId = null)
    {
        if (install.RunnerId != null) return install;
        var choices = Choices(install);
        var selected = choices.FirstOrDefault(id => id.Equals(preferredId, StringComparison.OrdinalIgnoreCase))
            ?? choices.FirstOrDefault(id => registry.FindDefinition(id)?.ExistingInstallation.PreferredForUnknownBuild == true);
        return selected == null ? install : install with { RunnerId = selected };
    }

    public FolderSelection SelectFolder(string runnerId, string folder, IReadOnlyDictionary<string, string> gitUrls)
    {
        var target = registry.FindDefinition(runnerId);
        if (target == null || target.ExistingInstallation.Kind == ExistingInstallationKind.None)
            return new FolderSelection.Incompatible();
        if (!Directory.Exists(folder)) return new FolderSelection.NotFound();

        var detected = false;
        foreach (var directory in InstallFinder.CandidateFolders(folder))
        {
            var installs = Finder.Identify(directory, gitUrls);
            detected |= installs.Count > 0;
            foreach (var install in installs)
            {
                var selected = Resolve(install, runnerId);
                if (runnerId.Equals(selected.RunnerId, StringComparison.OrdinalIgnoreCase) && CanAdopt(selected))
                    return new FolderSelection.Match(selected);
            }
        }

        // Only a manually selected custom slot can take an arbitrary program.
        // Never guess a slot during a scan or when a folder is dropped.
        if (RunnerIds.IsCustomSlot(runnerId) && InstallFinder.Programs(folder) is { Count: > 0 } programs)
        {
            var victory = programs.FirstOrDefault(path => Path.GetFileName(path).Equals("victory.exe", StringComparison.OrdinalIgnoreCase));
            if (victory != null) return new FolderSelection.Match(new(runnerId, InstallFinder.RootOf(victory), victory));
            return new FolderSelection.ChooseProgram(programs);
        }

        if (detected) return new FolderSelection.Incompatible();
        return CanUseDestination(runnerId, folder) ? new FolderSelection.Destination(folder) : new FolderSelection.NotFound();
    }

    public bool CanUseDestination(string runnerId, string folder)
    {
        if (registry.FindDefinition(runnerId)?.ExistingInstallation.AllowEmptyFolder != true) return false;
        try { return !Directory.EnumerateFileSystemEntries(folder).Any(); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return false; }
    }
}
