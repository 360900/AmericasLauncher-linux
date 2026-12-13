// SPDX-License-Identifier: GPL-2.0-only
using System.IO;

namespace AmericasLauncher;

public partial class MainWindow
{
    // A manually selected folder can hold unrelated files. Even after confirmation
    // it must never go through the recursive directory removal path.
    private string? CnfRemovalTarget(string folder, string name)
    {
        var runners = Enum.GetValues<CnfRunner>().Where(r => string.Equals(CnfFolderFor(r), folder,
            StringComparison.OrdinalIgnoreCase)).ToArray();
        if (runners.Length != 1 || CnfDisplayName(runners[0]) != name || !CnfFilesPresentIn(folder)
            || !Path.IsPathFullyQualified(folder) || Directory.GetParent(folder) == null)
            throw new IOException("Check the runner paths under each runner's Play button before removing this installation.");
        var runner = runners[0];
        var custom = runner switch
        {
            CnfRunner.Community => CnfCommunityFolderOverride,
            CnfRunner.Amd => CnfAmdFolderOverride,
            CnfRunner.Original => CnfFolderOverride,
            _ => ""
        };
        var executable = Path.Combine(folder, "bin", "larp.exe");
        for (var dir = new FileInfo(executable).Directory; dir != null; dir = dir.Parent)
            if ((dir.Attributes & FileAttributes.ReparsePoint) != 0)
                throw new IOException("Cannot remove a runner through a linked folder: " + dir.FullName);
        if (string.IsNullOrWhiteSpace(custom)) return null;
        if (!File.Exists(executable) || (File.GetAttributes(executable) & FileAttributes.ReparsePoint) != 0
            || new[] { _config.GameExe, Environment.ProcessPath }.Any(p => !string.IsNullOrWhiteSpace(p)
                && Path.GetFullPath(p).Equals(Path.GetFullPath(executable), StringComparison.OrdinalIgnoreCase)))
            throw new IOException("Check the executable in the selected runner folder: " + executable);
        return executable;
    }

    private void ForgetCnfInstall(string folder)
    {
        var removedData = !Directory.Exists(folder);
        if (folder == CnfCommunityFolder)
        {
            _config.CnfCommunityTag = "";
            if (removedData) ForgetPlayerFiles(AutoSaveCommunity, WorldSmithKeyCommunity);
        }
        else if (folder == CnfAmdFolder)
        {
            _config.CnfAmdTag = "";
            if (removedData) ForgetPlayerFiles(AutoSaveAmd, WorldSmithKeyAmd);
        }
        else if (folder == CnfGimzzyFolder)
        {
            _config.CnfGimzzyTag = "";
            if (removedData) ForgetPlayerFiles("Gimzzy");
        }
        else if (folder == CnfOriginalFolder)
        {
            _config.CnfTag = _config.CnfFixTag = "";
            if (removedData) ForgetPlayerFiles(AutoSaveCnf);
        }
        if (folder == CnfFolderPath) _cnfNote = null;
    }

    private void ForgetPlayerFiles(string label, string? mods = null)
    {
        _config.AutoSaveInstalled.Remove(label);
        if (mods != null)
        {
            _config.WorldSmithInstalled.Remove(mods);
            _config.MfgUnlockerInstalled.Remove(mods);
            RefreshWorldSmithPanel();
            RefreshMfgPanel();
        }
        RebuildAutoSaveList();
    }
}
