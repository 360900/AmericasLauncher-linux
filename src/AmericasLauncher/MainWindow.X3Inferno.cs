// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Linq;
#if !AVALONIA
using System.Windows;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>x3Inferno (Alexr03): one DLL from a release zip in a runner's mods folder, for World Smith's runners.</summary>
public partial class MainWindow
{
    private const string InfernoCaption = "x3Inferno";
    private const string InfernoFile = "x3Inferno.dll";
    private const string InfernoPage = "https://github.com/Alexr03/x3Inferno";
    private const string InfernoLatestApi = "https://api.github.com/repos/Alexr03/x3Inferno/releases/latest";

    private string? _infernoLatestTag;
    private bool _infernoBusy;

    private Task<(string Tag, string Url)> InfernoLatestAsync() => ReadAssetReleaseAsync(InfernoLatestApi,
        n => n.StartsWith("x3Inferno-", StringComparison.OrdinalIgnoreCase) && n.EndsWith(".zip", StringComparison.OrdinalIgnoreCase),
        "x3Inferno zip");

    /// <summary>Takes only the DLL out of the zip. The player's x3inferno.ini beside it is left alone.</summary>
    private async Task InfernoInstallIntoAsync(string tag, string url, List<string> keys)
    {
        var temp = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName() + ".zip");
        try
        {
            await File.WriteAllBytesAsync(temp, await DownloadHttp.GetByteArrayAsync(url));
            await DownloadCheck.EnsureFileAsync(DownloadHttp, url, temp);
            using var dll = new MemoryStream();
            using (var zip = ZipFile.OpenRead(temp))
            {
                var entry = zip.Entries.FirstOrDefault(x => x.Name.Equals(InfernoFile, StringComparison.OrdinalIgnoreCase))
                    ?? throw new InvalidDataException($"The release zip has no {InfernoFile}.");
                using var input = entry.Open();
                input.CopyTo(dll);
            }
            ModPackage.CheckDll(dll, requireX64: true);
            foreach (var key in keys)
            {
                var folder = WorldSmithModsFolder(key);
                ModPackage.Install(dll, folder, InfernoFile, folder);
                _config.InfernoInstalled[key] = tag;
                _configService.Save(_config);
            }
        }
        finally
        {
            if (File.Exists(temp)) File.Delete(temp);
        }
    }

    private async void InfernoInstall_Click(object sender, RoutedEventArgs e)
    {
        if (_infernoBusy || GameRunningFor(InfernoCaption)) return;
        if (AskInstalledRunners(InfernoCaption, "Install x3Inferno.dll into:", InstalledKeys(_config.InfernoInstalled))
            is not { } chosen) return;
        AskDarnerMods(chosen, InfernoCaption);
        await RunNewModAsync(InfernoCaption, b => _infernoBusy = b, async () =>
        {
            var latest = await InfernoLatestAsync();
            _infernoLatestTag = latest.Tag;
            await InfernoInstallIntoAsync(latest.Tag, latest.Url, chosen);
        });
    }

    private async void InfernoCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_infernoBusy) return;
        await RunNewModAsync(InfernoCaption, b => _infernoBusy = b,
            async () => _infernoLatestTag = (await InfernoLatestAsync()).Tag);
    }

    private void InfernoGitHub_Click(object sender, RoutedEventArgs e) => ExternalLink.Open(InfernoPage);

    private void InfernoDelete_Click(object sender, RoutedEventArgs e)
    {
        if (!_infernoBusy)
            DeleteFolderMod(InfernoCaption, _config.InfernoInstalled, [InfernoFile], "Delete x3Inferno.dll from:");
    }

    private Task<ModUpdate?> CheckInfernoUpdate() =>
        CheckFolderModUpdate(InfernoCaption, _config.InfernoInstalled, InfernoLatestAsync, InfernoInstallIntoAsync);
}
