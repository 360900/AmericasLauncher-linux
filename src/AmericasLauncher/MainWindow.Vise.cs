// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using System.Linq;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// VISE card (Mods page, Trainers group). Install asks which runners to put VISE in; only runners that are installed
/// can be picked. The newest VISE Runner Bundle is downloaded (see RadioVise.cs) and its Install-VISE.cmd runs
/// non-interactively: /install "&lt;runner folder&gt;" (the trainer menu is installed by default). Delete runs /uninstall.
/// The installed version is read from vise-bundle.json next to vise_core.dll, as VISE's launcher guide describes.
/// </summary>
public partial class MainWindow
{
    private bool _viseBusy;
    private string? _viseLatestTag;   // null until "Check for updates" (or Install) has read the newest release

    /// <summary>One runner VISE can be installed into: the full path of its game exe, and the name shown in the picker.</summary>
    private sealed record ViseTarget(BuiltInRunner Runner, string? ExePath);

    private static string? ViseJoin(string? folder, params string[] parts) =>
        string.IsNullOrWhiteSpace(folder) ? null : Path.Combine(new[] { folder }.Concat(parts).ToArray());

    private List<ViseTarget> ViseTargets()
    {
        var vodka = RuntimeVodkaProfile();
        var vodkaRdna = RuntimeVodkaRdnaProfile();
        return Offered<ViseTarget>(
        [
            new(BuiltInRunners.Vodka, vodka == null ? null : ViseJoin(VodkaOutputDir(vodka), "vodka.exe")),
            new(BuiltInRunners.VodkaRdna, vodkaRdna == null ? null : ViseJoin(VodkaOutputDir(vodkaRdna), "vodka.exe")),
            new(BuiltInRunners.VodkaContinued, RuntimeVodkaContinuedProfile() is { } continued ? ViseJoin(VodkaOutputDir(continued), "vodka-continued.exe") : null),
            new(BuiltInRunners.CnfCommunity, ViseJoin(CnfCommunityFolder, "bin", "larp.exe")),
            new(BuiltInRunners.Lmb, LmbService.IsInstalled ? LmbService.EngineExe : null),
            new(BuiltInRunners.CnfAmd, ViseJoin(CnfAmdFolder, "bin", "larp.exe")),
            new(BuiltInRunners.MiniXs, string.IsNullOrWhiteSpace(MiniXsService.Exe) ? null : MiniXsService.Exe),
            new(BuiltInRunners.CnfGimzzy, ViseJoin(CnfGimzzyFolder, "bin", "larp.exe")),
            new(BuiltInRunners.Darner, ViseJoin(_config.DarnerFolder, "darner.exe")),
            new(BuiltInRunners.ReVictory, ViseJoin(_config.ReVIctoryFolder, "victory.exe")),
            new(BuiltInRunners.Bogdy, BogdyPackage.ExePath),
            new(BuiltInRunners.Tequila, TequilaService.EngineExe),
        ], target => target.Runner);
    }

    /// <summary>A runner is installed when its game exe is there. The folder is the one that holds the exe.</summary>
    private static bool ViseRunnerInstalled(ViseTarget t) => t.ExePath != null && File.Exists(t.ExePath);

    private static string? ViseRunnerDir(ViseTarget t) => ViseRunnerInstalled(t) ? Path.GetDirectoryName(t.ExePath!) : null;

    /// <summary>The VISE version in a runner folder, or "installed" when VISE's core is there without its version file.</summary>
    private static string? ViseInstalledVersion(string dir)
    {
        if (!File.Exists(Path.Combine(dir, "vise_core.dll"))) return null;
        try
        {
            using var doc = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, "vise-bundle.json")));
            if (doc.RootElement.TryGetProperty("version", out var v) && v.GetString() is { Length: > 0 } s) return s;
        }
        catch (Exception) { }
        return "installed";
    }

    /// <summary>Version text without a leading "v", so "v0.5.0" and "0.5.0" compare equal.</summary>
    private static string ViseNorm(string? v) => (v ?? "").TrimStart('v', 'V');

    private List<(ViseTarget T, string Dir)> ViseInstalledRows()
    {
        var rows = new List<(ViseTarget T, string Dir)>();
        foreach (var t in ViseTargets())
        {
            var dir = ViseRunnerDir(t);
            if (dir != null && ViseInstalledVersion(dir) != null) rows.Add((t, dir));
        }
        return rows;
    }

    private void RefreshVisePanel()
    {
        if (ViseInstallButton == null) return;
        var rows = ViseInstalledRows();
        var installed = rows.Select(r => r.T.Runner.Title).ToList();
        var versions = rows.Select(r => ViseInstalledVersion(r.Dir)).Distinct().ToList();
        var hasUpdate = _viseLatestTag != null && rows.Any(r =>
            !string.Equals(ViseNorm(ViseInstalledVersion(r.Dir)), ViseNorm(_viseLatestTag), StringComparison.OrdinalIgnoreCase));

        ViseRunnersText.Text = installed.Count == 0 ? "Not installed" : string.Join(", ", installed);
        ViseInstallButton.IsEnabled = !_viseBusy;
        ViseCheckButton.IsEnabled = !_viseBusy;
        ViseDeleteButton.IsEnabled = !_viseBusy && installed.Count > 0;

        string status;
        if (_viseBusy) status = "Working...";
        else if (installed.Count == 0) status = _viseLatestTag == null ? "Not installed." : $"Not installed. Latest version: {_viseLatestTag}.";
        else
        {
            var v = versions.Count == 1 ? versions[0] : "different versions";
            status = $"Installed in {string.Join(", ", installed)}: {v}.";
            if (_viseLatestTag != null)
                status += hasUpdate ? $" Update available: {_viseLatestTag}." : " Up to date.";
        }
        ViseStatusText.Text = status;
    }

    private async Task<string?> ViseLatestTagAsync()
    {
        using var resp = await ApiHttp.GetAsync(ViseApi);
        resp.EnsureSuccessStatusCode();
        using var doc = System.Text.Json.JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
        return doc.RootElement.TryGetProperty("tag_name", out var t) ? t.GetString() : null;
    }

    private async void ViseCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_viseBusy) return;
        _viseBusy = true;
        RefreshVisePanel();
        try { _viseLatestTag = await ViseLatestTagAsync(); }
        catch (Exception ex)
        {
            _viseLatestTag = null;
            LocBox.Show("Could not read the VISE release page: " + ex.Message, "Vise Mod", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        finally { _viseBusy = false; }
        RefreshVisePanel();
    }

    private void ViseGitHub_Click(object sender, RoutedEventArgs e) =>
        AmericasLauncher.Services.ExternalLink.Open("https://github.com/letilav0/VISE");

    /// <summary>Asks which runners to install VISE in. Runners that are not installed are shown but cannot be picked.</summary>
    private List<ViseTarget>? ViseAskRunners()
    {
        var rows = new List<(ViseTarget T, CheckBox Box)>();
        foreach (var t in ViseTargets())
        {
            var installed = ViseRunnerInstalled(t);
            var box = new CheckBox
            {
                Content = installed ? $"{t.Runner.Title}   ({Path.GetDirectoryName(t.ExePath!)})" : $"{t.Runner.Title}   (not installed)",
                IsEnabled = installed,
                IsChecked = installed,
                Margin = new Thickness(0, 0, 0, 8),
                FontSize = 13,
                Foreground = ThemeBrushes.Get("Text.Primary")
            };
            rows.Add((t, box));
        }
        if (!rows.Any(r => r.T.ExePath != null && ViseRunnerInstalled(r.T)))
        {
            LocBox.Show("No runner with its game exe was found. Set the runner's folder first (under its Play button).",
                "Vise Mod", MessageBoxButton.OK, MessageBoxImage.Information);
            return null;
        }

        var ok = new Button { Content = "Install", Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(18, 8, 18, 8), IsDefault = true };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        var win = NewDialog("Vise Mod", 520, 240 + rows.Count * 36);
        var picked = false;
        ok.Click += (_, _) =>
        {
            if (rows.All(r => r.Box.IsChecked != true))
            {
                LocBox.Show(win, "Choose at least one installed runner.", "Vise Mod", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            picked = true;
            win.Close();
        };
        var body = new List<UIElement> { Txt("Install VISE into the runners you pick. Runners that are not installed cannot be picked.", 14, "Text.Heading") };
        body.AddRange(rows.Select(r => (UIElement)r.Box));
        win.Content = DialogLayout(body, ok, cancel);
        win.ShowDialog();
        if (!picked) return null;
        return rows.Where(r => r.Box.IsChecked == true).Select(r => r.T).ToList();
    }

    /// <summary>Runs Install-VISE.cmd with the given arguments, hidden, and writes its output to a log. Returns the exit code.</summary>
    private static async Task<int> ViseRunScriptAsync(string script, string[] args, string logName)
    {
        Directory.CreateDirectory(MenyooService.LogDir);
        var log = Path.Combine(MenyooService.LogDir, $"{logName}-{DateTime.Now:yyyyMMdd-HHmmss}.log");
        var psi = new ProcessStartInfo(script)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            WorkingDirectory = Path.GetDirectoryName(script)!
        };
        foreach (var a in args) psi.ArgumentList.Add(a);
        using var proc = Process.Start(psi) ?? throw new InvalidOperationException("the VISE installer did not start.");
        var stdout = proc.StandardOutput.ReadToEndAsync();
        var stderr = proc.StandardError.ReadToEndAsync();
        await proc.WaitForExitAsync();
        await File.WriteAllTextAsync(log, await stdout + Environment.NewLine + await stderr);
        return proc.ExitCode;
    }

    private static string ViseCodeText(int code) => code switch
    {
        0 => "installed",
        2 => "the VISE download is incomplete. Try again.",
        3 => "the runner is open or its files are locked. Close the game and try again.",
        4 => "nothing to remove (VISE was not there).",
        _ => $"the VISE installer stopped with code {code}. See the log in the launcher's log folder."
    };

    private async void ViseInstall_Click(object sender, RoutedEventArgs e)
    {
        if (_viseBusy) return;
        var chosen = ViseAskRunners();
        if (chosen == null || chosen.Count == 0) return;

        _viseBusy = true;
        RefreshVisePanel();
        var results = new List<string>();
        try
        {
            var script = await ViseUninstallerAsync();   // downloads the newest VISE Runner Bundle when needed
            foreach (var t in chosen)
            {
                var dir = ViseRunnerDir(t)!;
                var code = await ViseRunScriptAsync(script, new[] { "/install", dir }, "vise-install");
                _runnerLogs.Get(t.Runner.Id).Write($"[VISE] install into {dir}: exit {code}");
                results.Add($"{t.Runner.Title}: {ViseCodeText(code)}");
            }
        }
        catch (Exception ex)
        {
            results.Add("Could not install VISE: " + ex.Message);
        }
        finally
        {
            _viseBusy = false;
            RefreshVisePanel();
        }
        LocBox.Show(string.Join(Environment.NewLine, results), "Vise Mod", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private async void ViseDelete_Click(object sender, RoutedEventArgs e)
    {
        if (_viseBusy) return;
        var rows = ViseInstalledRows();
        if (rows.Count == 0) return;

        var others = rows.Select(r => (r.T.Runner.Title, Others: ViseOtherMods(r.Dir))).Where(o => o.Others.Count > 0).ToList();
        var text = "Remove VISE from: " + string.Join(", ", rows.Select(r => r.T.Runner.Title)) + "." + Environment.NewLine +
                   "Settings you changed are kept.";
        if (others.Count > 0)
            text += Environment.NewLine + Environment.NewLine + "Other mods in these runners use VISE and may stop working:" +
                    Environment.NewLine + string.Join(Environment.NewLine, others.Select(o => $"{o.Title}: " + string.Join(", ", o.Others)));
        if (LocBox.Show(text, "Vise Mod", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;

        _viseBusy = true;
        RefreshVisePanel();
        var results = new List<string>();
        try
        {
            var script = await ViseUninstallerAsync();
            foreach (var r in rows)
            {
                var code = await ViseRunScriptAsync(script, new[] { "/uninstall", r.Dir }, "vise-uninstall");
                _runnerLogs.Get(r.T.Runner.Id).Write($"[VISE] uninstall from {r.Dir}: exit {code}");
                results.Add($"{r.T.Runner.Title}: " + (code == 0 || code == 4 ? "removed" : ViseCodeText(code)));
            }
        }
        catch (Exception ex)
        {
            results.Add("Could not remove VISE: " + ex.Message);
        }
        finally
        {
            _viseBusy = false;
            RefreshVisePanel();
        }
        LocBox.Show(string.Join(Environment.NewLine, results), "Vise Mod", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
