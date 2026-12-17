// SPDX-License-Identifier: GPL-2.0-only
using System.IO;

namespace AmericasLauncher;

public partial class MainWindow
{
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
            RefreshWorldSmithPanel();
        }
        RebuildAutoSaveList();
    }
}
