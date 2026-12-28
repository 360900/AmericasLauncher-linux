// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Linq;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// VISE mods that are plain files: No Star Glare (one script), AllGarages99 (one .asi from a zip) and Help Me 911
/// (a script and its folder from a zip). They go into scripts or plugins next to vise_core.dll.
/// </summary>
public partial class MainWindow
{
    private sealed class ViseFileMod
    {
        public required string Caption { get; init; }
        public required string Page { get; init; }
        public required string Repo { get; init; }
        public required Func<string, bool> Asset { get; init; }
        /// <summary>"scripts" or "plugins".</summary>
        public required string Folder { get; init; }
        /// <summary>The files and folders the mod owns there. The first one marks it as installed.</summary>
        public required string[] Items { get; init; }
        // None of these carries a readable version, so the installed release tag is kept beside vise_core.dll.
        public required string VersionFile { get; init; }
        public string? DeleteWarning { get; init; }
        public string? LatestTag { get; set; }

        public bool In(string dir) => File.Exists(Path.Combine(dir, Folder, Items[0]));

        public string Version(string dir)
        {
            var file = Path.Combine(dir, VersionFile);
            return File.Exists(file) ? File.ReadAllText(file).Trim() : "?";
        }
    }

    private const string GlareCaption = "No Star Glare";
    private const string GaragesCaption = "All Garages99";
    private const string HelpMeCaption = "Help Me-911";

    private static readonly ViseFileMod GlareMod = new()
    {
        Caption = GlareCaption,
        Page = "https://github.com/FeelFried/No-star-glare-GTA6",
        Repo = "FeelFried/No-star-glare-GTA6",
        Asset = n => n.Equals("no_star_glare.luau", StringComparison.OrdinalIgnoreCase),
        Folder = "scripts",
        Items = ["no_star_glare.luau"],
        VersionFile = "no_star_glare.version",
    };

    private static readonly ViseFileMod GaragesMod = new()
    {
        Caption = GaragesCaption,
        Page = "https://github.com/psd8p9czyk-lang/AllGarages99",
        Repo = "psd8p9czyk-lang/AllGarages99",
        Asset = n => n.StartsWith("AllGarages99-", StringComparison.OrdinalIgnoreCase) && n.EndsWith(".zip", StringComparison.OrdinalIgnoreCase),
        Folder = "plugins",
        Items = ["AllGarages99.asi"],
        VersionFile = "allgarages99.version",
        DeleteWarning = "Back up your save first: without this mod the game may drop vehicles above its normal garage limit.",
    };

    private static readonly ViseFileMod HelpMeMod = new()
    {
        Caption = HelpMeCaption,
        Page = "https://github.com/keiranross/HelpMe",
        Repo = "keiranross/HelpMe",
        Asset = n => n.StartsWith("HelpMe-", StringComparison.OrdinalIgnoreCase) && n.EndsWith(".zip", StringComparison.OrdinalIgnoreCase),
        Folder = "scripts",
        Items = ["helpme.luau", "helpme"],
        VersionFile = "helpme.version",
    };

    private bool _viseFileBusy;

    private Task<(string Tag, string Url)> ViseFileLatestAsync(ViseFileMod m) => ReadAssetReleaseAsync(
        $"https://api.github.com/repos/{m.Repo}/releases/latest", m.Asset, m.Caption + " download");

    private void ViseFileBusy(bool busy)
    {
        _viseFileBusy = busy;
        RefreshViseFilePanels();
    }

    private void RefreshViseFilePanels()
    {
        if (GlareInstallButton == null) return;
        RefreshViseFilePanel(GlareMod, GlareInstallButton, GlareCheckButton, GlareDeleteButton, GlareRunnersText, GlareStatusText);
        RefreshViseFilePanel(GaragesMod, GaragesInstallButton, GaragesCheckButton, GaragesDeleteButton, GaragesRunnersText, GaragesStatusText);
        RefreshViseFilePanel(HelpMeMod, HelpMeInstallButton, HelpMeCheckButton, HelpMeDeleteButton, HelpMeRunnersText, HelpMeStatusText);
    }

    private void RefreshViseFilePanel(ViseFileMod m, Button install, Button check, Button delete, TextBlock runners, TextBlock status)
    {
        var rows = ViseRowsWhere(m.In);
        install.IsEnabled = check.IsEnabled = !_viseFileBusy;
        delete.IsEnabled = !_viseFileBusy && rows.Count > 0;
        runners.Text = rows.Count == 0
            ? "Not installed for any runner."
            : "Installed for: " + string.Join(", ", rows.Select(r => $"{r.T.Runner.Title} ({m.Version(r.Dir)})"));
        status.Text = ModPanelStatus(_viseFileBusy, m.LatestTag, rows.Select(r => m.Version(r.Dir)).ToList());
    }

    /// <summary>Downloads the release once and copies the mod's files into each runner.</summary>
    private async Task ViseFileInstallIntoAsync(ViseFileMod m, string tag, string url, List<(ViseTarget T, string Dir)> targets)
    {
        var work = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        try
        {
            Directory.CreateDirectory(work);
            var isZip = url.EndsWith(".zip", StringComparison.OrdinalIgnoreCase);
            var download = Path.Combine(work, isZip ? "release.zip" : m.Items[0]);
            await File.WriteAllBytesAsync(download, await DownloadHttp.GetByteArrayAsync(url));
            await DownloadCheck.EnsureFileAsync(DownloadHttp, url, download);
            var source = work;
            if (isZip)
            {
                var stage = Path.Combine(work, "files");
                ZipFile.ExtractToDirectory(download, stage);
                var first = Directory.EnumerateFiles(stage, m.Items[0], SearchOption.AllDirectories).FirstOrDefault()
                    ?? throw new InvalidDataException($"The release zip has no {m.Items[0]}.");
                source = Path.GetDirectoryName(first)!;
            }
            foreach (var item in m.Items)
                if (!File.Exists(Path.Combine(source, item)) && !Directory.Exists(Path.Combine(source, item)))
                    throw new InvalidDataException($"The release has no {item}.");

            foreach (var (t, dir) in targets)
            {
                var folder = Path.Combine(dir, m.Folder);
                Directory.CreateDirectory(folder);
                // The marker goes last, so an interrupted copy does not show as installed.
                foreach (var item in m.Items.Reverse())
                {
                    var from = Path.Combine(source, item);
                    if (File.Exists(from))
                    {
                        File.Copy(from, Path.Combine(folder, item), overwrite: true);
                        continue;
                    }
                    foreach (var file in Directory.EnumerateFiles(from, "*", SearchOption.AllDirectories))
                    {
                        var to = Path.Combine(folder, item, Path.GetRelativePath(from, file));
                        Directory.CreateDirectory(Path.GetDirectoryName(to)!);
                        File.Copy(file, to, overwrite: true);
                    }
                }
                File.WriteAllText(Path.Combine(dir, m.VersionFile), tag);
                _runnerLogs.Get(t.Runner.Id).Write($"[{m.Caption}] installed {tag} into {folder}");
            }
        }
        finally
        {
            if (Directory.Exists(work)) Directory.Delete(work, recursive: true);
        }
    }

    private async Task ViseFileInstallAsync(ViseFileMod m)
    {
        if (_viseFileBusy || GameRunningFor(m.Caption)) return;
        if (ViseAskRunners(m.Caption, m.In) is not { } chosen) return;
        await RunNewModAsync(m.Caption, ViseFileBusy, async () =>
        {
            var latest = await ViseFileLatestAsync(m);
            m.LatestTag = latest.Tag;
            await ViseFileInstallIntoAsync(m, latest.Tag, latest.Url, chosen);
        });
    }

    private async Task ViseFileCheckAsync(ViseFileMod m)
    {
        if (_viseFileBusy) return;
        await RunNewModAsync(m.Caption, ViseFileBusy, async () => m.LatestTag = (await ViseFileLatestAsync(m)).Tag);
    }

    private async Task ViseFileDeleteAsync(ViseFileMod m)
    {
        if (_viseFileBusy || GameRunningFor(m.Caption)) return;
        var rows = ViseRowsWhere(m.In);
        if (rows.Count == 0) return;
        if (m.DeleteWarning != null &&
            LocBox.Show(m.DeleteWarning, m.Caption, MessageBoxButton.OKCancel, MessageBoxImage.Warning) != MessageBoxResult.OK) return;
        await RunNewModAsync(m.Caption, ViseFileBusy, () =>
        {
            foreach (var (t, dir) in rows)
            {
                foreach (var item in m.Items)
                {
                    var path = Path.Combine(dir, m.Folder, item);
                    if (Directory.Exists(path)) Directory.Delete(path, recursive: true);
                    else File.Delete(path);
                }
                File.Delete(Path.Combine(dir, m.VersionFile));
                _runnerLogs.Get(t.Runner.Id).Write($"[{m.Caption}] removed from {dir}");
            }
            return Task.CompletedTask;
        });
    }

    private async Task<ModUpdate?> CheckViseFileUpdate(ViseFileMod m)
    {
        if (ViseRowsWhere(m.In).Count == 0) return null;
        var (tag, url) = await ViseFileLatestAsync(m);
        m.LatestTag = tag;
        var behind = ViseRowsWhere(m.In).Where(r => !SameTag(m.Version(r.Dir), tag)).ToList();
        return Behind(m.Caption, tag, behind.Select(r => r.T.Runner.Title), () => ViseFileInstallIntoAsync(m, tag, url, behind));
    }

    private Task<ModUpdate?> CheckGlareUpdate() => CheckViseFileUpdate(GlareMod);
    private Task<ModUpdate?> CheckGaragesUpdate() => CheckViseFileUpdate(GaragesMod);
    private Task<ModUpdate?> CheckHelpMeUpdate() => CheckViseFileUpdate(HelpMeMod);

    private async void GlareInstall_Click(object sender, RoutedEventArgs e) => await ViseFileInstallAsync(GlareMod);
    private async void GlareCheck_Click(object sender, RoutedEventArgs e) => await ViseFileCheckAsync(GlareMod);
    private void GlareGitHub_Click(object sender, RoutedEventArgs e) => ExternalLink.Open(GlareMod.Page);
    private async void GlareDelete_Click(object sender, RoutedEventArgs e) => await ViseFileDeleteAsync(GlareMod);

    private async void GaragesInstall_Click(object sender, RoutedEventArgs e) => await ViseFileInstallAsync(GaragesMod);
    private async void GaragesCheck_Click(object sender, RoutedEventArgs e) => await ViseFileCheckAsync(GaragesMod);
    private void GaragesGitHub_Click(object sender, RoutedEventArgs e) => ExternalLink.Open(GaragesMod.Page);
    private async void GaragesDelete_Click(object sender, RoutedEventArgs e) => await ViseFileDeleteAsync(GaragesMod);

    private async void HelpMeInstall_Click(object sender, RoutedEventArgs e) => await ViseFileInstallAsync(HelpMeMod);
    private async void HelpMeCheck_Click(object sender, RoutedEventArgs e) => await ViseFileCheckAsync(HelpMeMod);
    private void HelpMeGitHub_Click(object sender, RoutedEventArgs e) => ExternalLink.Open(HelpMeMod.Page);
    private async void HelpMeDelete_Click(object sender, RoutedEventArgs e) => await ViseFileDeleteAsync(HelpMeMod);
}
