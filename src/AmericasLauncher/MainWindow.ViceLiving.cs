// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.RegularExpressions;
#if !AVALONIA
using System.Windows;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Vice Living (pictoe). The release zip is unpacked into the launcher's data folder and its own install.ps1 does the
/// work: it decides between mods\ and plugins\, backs up what the player owns, and keeps it on removal.
/// </summary>
public partial class MainWindow
{
    private const string LivingCaption = "Vice Living";
    private const string LivingPage = "https://github.com/pictoe/vice-living";
    private const string LivingLatestApi = "https://api.github.com/repos/pictoe/vice-living/releases/latest";

    private string? _livingLatestTag;
    private bool _livingBusy;

    private static string LivingRoot => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AmericasLauncher", "vice-living");

    private Task<(string Tag, string Url)> LivingLatestAsync() => ReadAssetReleaseAsync(LivingLatestApi,
        n => n.Equals("ViceLiving.zip", StringComparison.OrdinalIgnoreCase), "ViceLiving.zip");

    /// <summary>The mod's mods\ or plugins\ folder. larp keeps VISE in bin\ with mods\ beside it.</summary>
    private static string? LivingFolder(string dir)
    {
        var roots = new List<string> { dir };
        var trimmed = dir.TrimEnd('\\', '/');
        if (Path.GetFileName(trimmed).Equals("bin", StringComparison.OrdinalIgnoreCase) && Path.GetDirectoryName(trimmed) is { } parent)
            roots.Add(parent);
        return roots.SelectMany(r => new[] { Path.Combine(r, "mods"), Path.Combine(r, "plugins") })
            .FirstOrDefault(f => File.Exists(Path.Combine(f, "ViceLiving.asi")));
    }

    private static bool LivingIn(string dir) => LivingFolder(dir) != null;

    /// <summary>The installer writes its version into install-report.txt.</summary>
    private static string LivingVersion(string dir)
    {
        if (LivingFolder(dir) is not { } folder) return "?";
        var report = Path.Combine(folder, "ViceLiving", "install-report.txt");
        if (!File.Exists(report)) return "?";
        var match = Regex.Match(File.ReadAllText(report), @"Vice Living: ([^;\r\n]+)");
        return match.Success ? match.Groups[1].Value.Trim() : "?";
    }

    private void RefreshLivingPanel()
    {
        if (LivingInstallButton == null) return;
        var rows = ViseRowsWhere(LivingIn);
        LivingInstallButton.IsEnabled = LivingCheckButton.IsEnabled = !_livingBusy;
        LivingDeleteButton.IsEnabled = !_livingBusy && rows.Count > 0;
        LivingRunnersText.Text = rows.Count == 0
            ? "Not installed for any runner."
            : "Installed for: " + string.Join(", ", rows.Select(r => $"{r.T.Runner.Title} ({LivingVersion(r.Dir)})"));
        LivingStatusText.Text = ModPanelStatus(_livingBusy, _livingLatestTag, rows.Select(r => LivingVersion(r.Dir)).ToList());
    }

    private void LivingBusy(bool busy)
    {
        _livingBusy = busy;
        RefreshLivingPanel();
    }

    private static string? LivingScriptFolder(string root) =>
        Directory.EnumerateFiles(root, "install.ps1", SearchOption.AllDirectories).Select(Path.GetDirectoryName).FirstOrDefault();

    private async Task<string> LivingPackageAsync(string tag, string url)
    {
        var folder = Path.Combine(LivingRoot, string.Concat(tag.Split(Path.GetInvalidFileNameChars())));
        if (Directory.Exists(folder) && LivingScriptFolder(folder) is { } ready) return ready;
        Directory.CreateDirectory(LivingRoot);
        var zip = Path.Combine(LivingRoot, Path.GetRandomFileName() + ".zip");
        var stage = Path.Combine(LivingRoot, Path.GetRandomFileName());
        try
        {
            await using (var output = File.Create(zip))
            {
                using var response = await DownloadHttp.GetAsync(url, System.Net.Http.HttpCompletionOption.ResponseHeadersRead);
                response.EnsureSuccessStatusCode();
                await response.Content.CopyToAsync(output);
            }
            await DownloadCheck.EnsureFileAsync(DownloadHttp, url, zip);
            await Task.Run(() => ZipFile.ExtractToDirectory(zip, stage));
            if (LivingScriptFolder(stage) == null) throw new InvalidDataException("The release zip has no install.ps1.");
            if (Directory.Exists(folder)) Directory.Delete(folder, recursive: true);
            Directory.Move(stage, folder);
            return LivingScriptFolder(folder)!;
        }
        finally
        {
            if (File.Exists(zip)) File.Delete(zip);
            if (Directory.Exists(stage)) Directory.Delete(stage, recursive: true);
        }
    }

    /// <summary>
    /// Installing keeps the console's questions (bringing old homes along, reading the notes). Removal was already
    /// confirmed in the launcher, so it runs without any.
    /// </summary>
    private static async Task<int> LivingRunScriptAsync(string package, string runnerDir, bool uninstall)
    {
        var psi = new ProcessStartInfo("powershell.exe") { UseShellExecute = false, WorkingDirectory = package };
        foreach (var arg in new[] { "-NoProfile", "-ExecutionPolicy", "Bypass", "-STA", "-File", Path.Combine(package, "install.ps1"),
                     "-Runner", runnerDir.TrimEnd('\\'), "-NoUpdateCheck" })
            psi.ArgumentList.Add(arg);
        if (uninstall)
        {
            psi.ArgumentList.Add("-Uninstall");
            psi.Environment["VL_NO_PAUSE"] = "1";
        }
        using var process = Process.Start(psi) ?? throw new InvalidOperationException("The mod's installer did not start.");
        await process.WaitForExitAsync();
        return process.ExitCode;
    }

    private async Task LivingInstallIntoAsync(string tag, string url, List<(ViseTarget T, string Dir)> targets)
    {
        var package = await LivingPackageAsync(tag, url);
        var failed = new List<string>();
        foreach (var (t, dir) in targets)
        {
            // Exit 2 is "installed, but something it needs is missing"; the console has said what.
            var code = await LivingRunScriptAsync(package, dir, uninstall: false);
            _runnerLogs.Get(t.Runner.Id).Write($"[Vice Living] install into {dir}: exit {code}");
            if (code is not (0 or 2) || !LivingIn(dir)) failed.Add(t.Runner.Title);
        }
        if (failed.Count > 0)
            throw new InvalidOperationException("The mod was not installed for: " + string.Join(", ", failed));
    }

    private async void LivingInstall_Click(object sender, RoutedEventArgs e)
    {
        if (_livingBusy || GameRunningFor(LivingCaption)) return;
        if (ViseAskRunners(LivingCaption, LivingIn) is not { } chosen) return;
        await RunNewModAsync(LivingCaption, LivingBusy, async () =>
        {
            var latest = await LivingLatestAsync();
            _livingLatestTag = latest.Tag;
            await LivingInstallIntoAsync(latest.Tag, latest.Url, chosen);
        });
    }

    private async void LivingCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_livingBusy) return;
        await RunNewModAsync(LivingCaption, LivingBusy, async () => _livingLatestTag = (await LivingLatestAsync()).Tag);
    }

    private void LivingGitHub_Click(object sender, RoutedEventArgs e) => ExternalLink.Open(LivingPage);

    private async void LivingDelete_Click(object sender, RoutedEventArgs e)
    {
        if (_livingBusy || GameRunningFor(LivingCaption)) return;
        var rows = ViseRowsWhere(LivingIn);
        if (rows.Count == 0) return;
        if (LocBox.Show("Remove " + LivingCaption + " from: " + string.Join(", ", rows.Select(r => r.T.Runner.Title)) + "? Your homes, cars and outfits are kept.",
                LivingCaption, MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        await RunNewModAsync(LivingCaption, LivingBusy, async () =>
        {
            var package = Directory.Exists(LivingRoot)
                ? Directory.GetDirectories(LivingRoot).OrderByDescending(Directory.GetCreationTimeUtc)
                    .Select(LivingScriptFolder).FirstOrDefault(f => f != null)
                : null;
            if (package == null)
            {
                var latest = await LivingLatestAsync();
                package = await LivingPackageAsync(latest.Tag, latest.Url);
            }
            var kept = new List<string>();
            foreach (var (t, dir) in rows)
            {
                var code = await LivingRunScriptAsync(package, dir, uninstall: true);
                _runnerLogs.Get(t.Runner.Id).Write($"[Vice Living] remove from {dir}: exit {code}");
                if (code != 0 || LivingIn(dir)) kept.Add(t.Runner.Title);
            }
            if (kept.Count > 0)
                throw new InvalidOperationException("The mod is still installed for: " + string.Join(", ", kept));
        });
    }

    private async Task<ModUpdate?> CheckLivingUpdate()
    {
        if (ViseRowsWhere(LivingIn).Count == 0) return null;
        var (tag, url) = await LivingLatestAsync();
        _livingLatestTag = tag;
        var behind = ViseRowsWhere(LivingIn).Where(r => !SameTag(LivingVersion(r.Dir), tag)).ToList();
        return Behind(LivingCaption, tag, behind.Select(r => r.T.Runner.Title), () => LivingInstallIntoAsync(tag, url, behind));
    }
}
