// SPDX-License-Identifier: GPL-2.0-only
#if !AVALONIA
using System.Windows;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>VI-Snow (IkBrian): one DLL in a runner's mods folder, for the same runners as World Smith Trainer.</summary>
public partial class MainWindow
{
    private const string SnowCaption = "VI Snow";
    private const string SnowFile = "VI-Snow.dll";
    private const string SnowPage = "https://github.com/IkBrian/VI-Snow";
    private const string SnowLatestApi = "https://api.github.com/repos/IkBrian/VI-Snow/releases/latest";

    private string? _snowLatestTag;
    private bool _snowBusy;

    private Task<(string Tag, string Url)> SnowLatestAsync() =>
        ReadAssetReleaseAsync(SnowLatestApi, n => n.Equals(SnowFile, StringComparison.OrdinalIgnoreCase), SnowFile);

    private async Task SnowInstallIntoAsync(string tag, string url, List<string> keys)
    {
        using var dll = await ModPackage.DownloadAsync(DownloadHttp, url);
        foreach (var key in keys)
        {
            var folder = WorldSmithModsFolder(key);
            ModPackage.Install(dll, folder, SnowFile, folder);
            _config.SnowInstalled[key] = tag;
            _configService.Save(_config);
        }
    }

    private async void SnowInstall_Click(object sender, RoutedEventArgs e)
    {
        if (_snowBusy || GameRunningFor(SnowCaption)) return;
        if (AskInstalledRunners(SnowCaption, "Install VI-Snow.dll into:", InstalledKeys(_config.SnowInstalled))
            is not { } chosen) return;
        AskDarnerMods(chosen, SnowCaption);
        await RunNewModAsync(SnowCaption, b => _snowBusy = b, async () =>
        {
            var latest = await SnowLatestAsync();
            _snowLatestTag = latest.Tag;
            await SnowInstallIntoAsync(latest.Tag, latest.Url, chosen);
        });
    }

    private async void SnowCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_snowBusy) return;
        await RunNewModAsync(SnowCaption, b => _snowBusy = b, async () => _snowLatestTag = (await SnowLatestAsync()).Tag);
    }

    private void SnowGitHub_Click(object sender, RoutedEventArgs e) => ExternalLink.Open(SnowPage);

    private void SnowDelete_Click(object sender, RoutedEventArgs e)
    {
        if (!_snowBusy)
            DeleteFolderMod(SnowCaption, _config.SnowInstalled, [SnowFile], "Delete VI-Snow.dll from:");
    }

    private Task<ModUpdate?> CheckSnowUpdate() =>
        CheckFolderModUpdate(SnowCaption, _config.SnowInstalled, SnowLatestAsync, SnowInstallIntoAsync);
}
