// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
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
/// Superhero Mod (SuperGTA, a VISE mod). The release zip is unpacked into the launcher's data folder and its own
/// INSTALL.cmd / REMOVE.cmd run in a console window, one runner at a time, with -Folder set to the folder of the
/// runner's game exe so the script does not ask which folder to use. Only runners that already have VISE are offered.
/// </summary>
public partial class MainWindow
{
    private const string HeroCaption = "Superhero Mod";
    private const string HeroPage = "https://github.com/iDannyMZ/SuperGTA";
    private const string HeroLatestApi = "https://api.github.com/repos/iDannyMZ/SuperGTA/releases/latest";

    private string? _heroLatestTag;
    private bool _heroBusy;

    private static string HeroRoot => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AmericasLauncher", "supergta");

    private Task<(string Tag, string Url)> HeroLatestAsync() => ReadAssetReleaseAsync(HeroLatestApi,
        n => n.StartsWith("SuperGTA-", StringComparison.OrdinalIgnoreCase) && n.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)
             && !n.Contains("without-VISE", StringComparison.OrdinalIgnoreCase),
        "SuperGTA zip");

    private static bool HeroFilesIn(string dir) =>
        Directory.Exists(Path.Combine(dir, "packages", "superman")) ||
        Directory.Exists(Path.Combine(dir, "mods", "stream", "superman"));

    /// <summary>The runners that have the mod's files, read from disk so a removal outside the launcher shows too.</summary>
    private List<(ViseTarget T, string Dir)> HeroInstalledRows() => ViseTargets()
        .Select(t => (T: t, Dir: ViseRunnerDir(t)))
        .Where(r => r.Dir != null && HeroFilesIn(r.Dir))
        .Select(r => (r.T, r.Dir!))
        .ToList();

    private string HeroVersion(ViseTarget t) => _config.SuperheroInstalled.GetValueOrDefault(t.Runner.Id) ?? "?";

    private void RefreshHeroPanel()
    {
        if (HeroInstallButton == null) return;
        var rows = HeroInstalledRows();
        HeroInstallButton.IsEnabled = HeroCheckButton.IsEnabled = !_heroBusy;
        HeroDeleteButton.IsEnabled = !_heroBusy && rows.Count > 0;
        HeroRunnersText.Text = rows.Count == 0
            ? "Not installed for any runner."
            : "Installed for: " + string.Join(", ", rows.Select(r => $"{r.T.Runner.Title} ({HeroVersion(r.T)})"));
        HeroStatusText.Text = ModPanelStatus(_heroBusy, _heroLatestTag, rows.Select(r => HeroVersion(r.T)).ToList());
    }

    /// <summary>The unpacked release of <paramref name="tag"/>, downloading it when it is not there yet.</summary>
    private async Task<string> HeroPackageAsync(string tag, string url)
    {
        var folder = Path.Combine(HeroRoot, string.Concat(tag.Split(Path.GetInvalidFileNameChars())));
        if (File.Exists(Path.Combine(folder, "INSTALL.cmd"))) return folder;
        Directory.CreateDirectory(HeroRoot);
        var zip = Path.Combine(HeroRoot, Path.GetRandomFileName() + ".zip");
        var stage = Path.Combine(HeroRoot, Path.GetRandomFileName());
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
            if (!File.Exists(Path.Combine(stage, "INSTALL.cmd")) || !File.Exists(Path.Combine(stage, "REMOVE.cmd")))
                throw new InvalidDataException("The release zip has no INSTALL.cmd and REMOVE.cmd.");
            if (Directory.Exists(folder)) Directory.Delete(folder, recursive: true);
            Directory.Move(stage, folder);
            return folder;
        }
        finally
        {
            if (File.Exists(zip)) File.Delete(zip);
            if (Directory.Exists(stage)) Directory.Delete(stage, recursive: true);
        }
    }

    /// <summary>Runs one of the mod's scripts for a runner folder in its own console window, where the player answers
    /// its questions. Returns the exit code: 0 means the script finished its job.</summary>
    private static async Task<int> HeroRunScriptAsync(string script, string runnerDir)
    {
        var psi = new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "cmd.exe"))
        {
            Arguments = $"/d /s /c \"\"{script}\" -Folder \"{runnerDir.TrimEnd('\\')}\"\"",
            UseShellExecute = false,
            WorkingDirectory = Path.GetDirectoryName(script)!,
        };
        psi.Environment.Remove("SM_NOPAUSE");   // keep the window open so the result can be read
        using var process = Process.Start(psi) ?? throw new InvalidOperationException("The mod's script did not start.");
        await process.WaitForExitAsync();
        return process.ExitCode;
    }

    private async Task HeroInstallIntoAsync(string tag, string url, List<(ViseTarget T, string Dir)> targets)
    {
        var script = Path.Combine(await HeroPackageAsync(tag, url), "INSTALL.cmd");
        var failed = new List<string>();
        foreach (var (t, dir) in targets)
        {
            var code = await HeroRunScriptAsync(script, dir);
            _runnerLogs.Get(t.Runner.Id).Write($"[SuperGTA] install into {dir}: exit {code}");
            if (code != 0 || !HeroFilesIn(dir)) { failed.Add(t.Runner.Title); continue; }
            _config.SuperheroInstalled[t.Runner.Id] = tag;
            _configService.Save(_config);
        }
        if (failed.Count > 0)
            throw new InvalidOperationException("The mod was not installed for: " + string.Join(", ", failed));
    }

    private List<(ViseTarget T, string Dir)>? HeroAskRunners()
    {
        var installed = ViseTargets()
            .Select(t => (T: t, Dir: ViseRunnerDir(t)))
            .Where(r => r.Dir != null)
            .Select(r => (r.T, Dir: r.Dir!, Vise: ViseInstalledVersion(r.Dir!) != null))
            .ToList();
        if (!installed.Any(r => r.Vise))
        {
            LocBox.Show("VISE is not installed. Install Vise Mod (Trainers group) into a runner first.",
                HeroCaption, MessageBoxButton.OK, MessageBoxImage.Warning);
            return null;
        }
        var boxes = installed.Select(r => new CheckBox
        {
            Content = r.Vise ? r.T.Runner.Title : $"{r.T.Runner.Title} (VISE not installed)",
            IsEnabled = r.Vise,
            IsChecked = r.Vise && HeroFilesIn(r.Dir),
            Margin = new Thickness(0, 0, 0, 8),
            FontSize = 13,
            Foreground = ThemeBrushes.Get("Text.Primary"),
        }).ToList();
        var ok = new Button { Content = "Install", Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(18, 8, 18, 8), IsDefault = true };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        var win = NewDialog(HeroCaption, 480, 200 + boxes.Count * 32);
        var picked = false;
        ok.Click += (_, _) =>
        {
            if (boxes.All(b => b.IsChecked != true))
            {
                LocBox.Show(win, "Choose at least one runner.", HeroCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            picked = true;
            win.Close();
        };
        var body = new List<UIElement> { Txt("Install the Superhero Mod into:", 14, "Text.Heading") };
        body.AddRange(boxes);
        win.Content = DialogLayout(body, ok, cancel);
        win.ShowDialog();
        return picked ? installed.Where((_, i) => boxes[i].IsChecked == true).Select(r => (r.T, r.Dir)).ToList() : null;
    }

    private async void HeroInstall_Click(object sender, RoutedEventArgs e)
    {
        if (_heroBusy || GameRunningFor(HeroCaption)) return;
        if (HeroAskRunners() is not { } chosen) return;
        await RunNewModAsync(HeroCaption, b => { _heroBusy = b; RefreshHeroPanel(); }, async () =>
        {
            var latest = await HeroLatestAsync();
            _heroLatestTag = latest.Tag;
            await HeroInstallIntoAsync(latest.Tag, latest.Url, chosen);
        });
    }

    private async void HeroCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_heroBusy) return;
        await RunNewModAsync(HeroCaption, b => { _heroBusy = b; RefreshHeroPanel(); },
            async () => _heroLatestTag = (await HeroLatestAsync()).Tag);
    }

    private void HeroGitHub_Click(object sender, RoutedEventArgs e) => ExternalLink.Open(HeroPage);

    /// <summary>Runs REMOVE.cmd for each runner that has the mod; the script itself asks before it removes anything.</summary>
    private async void HeroDelete_Click(object sender, RoutedEventArgs e)
    {
        if (_heroBusy || GameRunningFor(HeroCaption)) return;
        var rows = HeroInstalledRows();
        if (rows.Count == 0) return;
        await RunNewModAsync(HeroCaption, b => { _heroBusy = b; RefreshHeroPanel(); }, async () =>
        {
            var kept = new List<string>();
            var package = Directory.Exists(HeroRoot)
                ? Directory.GetDirectories(HeroRoot).Where(d => File.Exists(Path.Combine(d, "REMOVE.cmd")))
                    .OrderByDescending(Directory.GetCreationTimeUtc).FirstOrDefault()
                : null;
            if (package == null)
            {
                var latest = await HeroLatestAsync();
                package = await HeroPackageAsync(latest.Tag, latest.Url);
            }
            foreach (var (t, dir) in rows)
            {
                var code = await HeroRunScriptAsync(Path.Combine(package, "REMOVE.cmd"), dir);
                _runnerLogs.Get(t.Runner.Id).Write($"[SuperGTA] remove from {dir}: exit {code}");
                if (HeroFilesIn(dir)) { kept.Add(t.Runner.Title); continue; }
                _config.SuperheroInstalled.Remove(t.Runner.Id);
                _configService.Save(_config);
            }
            if (kept.Count > 0)
                throw new InvalidOperationException("The mod is still installed for: " + string.Join(", ", kept));
        });
    }

    private async Task<ModUpdate?> CheckSuperheroUpdate()
    {
        if (HeroInstalledRows().Count == 0) return null;
        var (tag, url) = await HeroLatestAsync();
        _heroLatestTag = tag;
        var behind = HeroInstalledRows().Where(r => !SameTag(HeroVersion(r.T), tag)).ToList();
        return Behind(HeroCaption, tag, behind.Select(r => r.T.Runner.Title), () => HeroInstallIntoAsync(tag, url, behind));
    }
}
