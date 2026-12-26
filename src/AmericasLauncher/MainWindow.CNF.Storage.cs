// SPDX-License-Identifier: GPL-2.0-only
using System.IO;

using AmericasLauncher.Models;

namespace AmericasLauncher;

public partial class MainWindow
{
    private void ForgetCnfInstall(string folder)
    {
        var removedData = !Directory.Exists(folder);
        if (folder == CnfCommunityFolder)
        {
            _config.CnfCommunityTag = "";
            if (removedData) ForgetPlayerFiles(RunnerIds.CnfCommunity, clearMods: true);
        }
        else if (folder == CnfAmdFolder)
        {
            _config.CnfAmdTag = "";
            if (removedData) ForgetPlayerFiles(RunnerIds.CnfAmd, clearMods: true);
        }
        else if (folder == CnfGimzzyFolder)
        {
            _config.CnfGimzzyTag = "";
            if (removedData) ForgetPlayerFiles(RunnerIds.CnfGimzzy);
        }
        else if (folder == CnfOriginalFolder)
        {
            _config.CnfTag = _config.CnfFixTag = "";
            if (removedData) ForgetPlayerFiles(RunnerIds.CnfOriginal);
        }
        if (folder == CnfFolderPath) _cnfNote = null;
    }

    private void ForgetPlayerFiles(string runnerId, bool clearMods = false)
    {
        _config.AutoSaveInstalled.Remove(runnerId);
        if (clearMods)
        {
            _config.WorldSmithInstalled.Remove(runnerId);
            RefreshWorldSmithPanel();
        }
        RebuildAutoSaveList();
    }
}
