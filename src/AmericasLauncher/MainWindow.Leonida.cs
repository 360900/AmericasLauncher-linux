// SPDX-License-Identifier: GPL-2.0-only
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Mods page: Leonida Exchange. Install (per runner, from a menu), Update (installed runners to the newest release),
/// Delete (icon only, removes what the launcher installed). The runner list is the runners the installer accepts.
/// </summary>
public partial class MainWindow
{
    private readonly LeonidaService _leonida = new(new LeonidaManifestStore(ModInstallRecords.Root));

    private static readonly BuiltInRunner[] LeonidaRunners =
    new BuiltInRunner[]
    {
        BuiltInRunners.Vodka, BuiltInRunners.VodkaRdna, BuiltInRunners.Bogdy,
        BuiltInRunners.VodkaContinued,
        BuiltInRunners.CnfCommunity, BuiltInRunners.Lmb, BuiltInRunners.CnfAmd
    }.Where(runner => RunnerRegistry.IsOffered(runner.Id)).ToArray();

    // The card lists every supported runner. The menu narrows that list to
    // executables found on this machine, so it can be empty on a fresh install.
    public static string LeonidaCompatibility =>
        "Works with: " + string.Join(", ", LeonidaRunners.Select(runner => runner.Title));

    private List<LeonidaManifest> InstalledLeonidaManifests() =>
        LeonidaRunners.Select(runner => _leonida.LoadManifest(runner.Id)).OfType<LeonidaManifest>().ToList();

    private bool _lxBusy;

    /// <summary>The runners that have an exe on this computer (the card's Install menu lists only these).</summary>
    private List<MenyooTarget> LeonidaUsableRunners() =>
        MenyooTargets()
            .Where(target => LeonidaRunners.Any(runner => runner.Id == target.Runner.Id))
            .Where(r => ExeOf(r) is { } exe && File.Exists(exe))
            .ToList();

    private static string? ExeOf(MenyooTarget r)
    {
        var dir = r.ExeDir();
        return string.IsNullOrWhiteSpace(dir) ? null : Path.Combine(dir, r.ExeName);
    }

    private void RefreshLeonidaPanel()
    {
        if (LeonidaInstallButton == null) return;
        var installed = InstalledLeonidaManifests();
        LeonidaInstallButton.IsEnabled = !_lxBusy;
        LeonidaUpdateButton.IsEnabled = !_lxBusy && installed.Count > 0;
        LeonidaDeleteButton.IsEnabled = !_lxBusy && installed.Count > 0;
        LeonidaRunnersText.Text = installed.Count == 0
            ? "Not installed for any runner."
            : "Installed for: " + string.Join(", ", installed.Select(m => $"{BuiltInRunners.TitleFor(m.RunnerId)} ({m.Tag})"));
        if (_lxBusy) LeonidaStatusText.Text = "Working...";
        else LeonidaStatusText.Text = installed.Count == 0 ? "Install it for a runner from the Install menu." : "";
    }

    private void LeonidaInstallMenu_Click(object sender, RoutedEventArgs e)
    {
        if (_lxBusy) return;
        LeonidaInstallMenuList.Children.Clear();
        var runners = LeonidaUsableRunners();
        if (runners.Count == 0)
        {
            LeonidaInstallMenuList.Children.Add(new TextBlock
            {
                Text = "No supported runner was found on this computer.",
                Margin = new Thickness(12, 8, 12, 8),
                TextWrapping = TextWrapping.Wrap,
                MaxWidth = 260,
            });
        }
        foreach (var target in runners)
        {
            var runner = target.Runner;
            var label = _leonida.LoadManifest(runner.Id) != null ? $"Update {runner.Title}" : $"Install for {runner.Title}";
            var item = new Button { Style = (Style)FindResource("MenuItemButton"), Content = label, Tag = runner.Id };
            item.Click += LeonidaInstallTo_Click;
            LeonidaInstallMenuList.Children.Add(item);
        }
        LeonidaInstallMenu.IsOpen = true;
    }

    private async void LeonidaInstallTo_Click(object sender, RoutedEventArgs e)
    {
        LeonidaInstallMenu.IsOpen = false;
        if (sender is not Button { Tag: string id }) return;
        var target = LeonidaUsableRunners().FirstOrDefault(r => r.Runner.Id == id);
        if (target == null) return;
        await LeonidaInstallAsync(new[] { target });
    }

    /// <summary>Installs the newest release into each runner (Install and Update both use this).</summary>
    private async Task LeonidaInstallAsync(IEnumerable<MenyooTarget> runners)
    {
        if (_lxBusy) return;
        var list = runners.ToList();
        if (list.Count == 0) return;
        if (BlockedByRunningGame()) return;
        _lxBusy = true;
        RefreshLeonidaPanel();
        try
        {
            using var http = new HttpClient();
            http.DefaultRequestHeaders.UserAgent.ParseAdd("AmericasLauncher");
            var release = await LeonidaService.LatestAsync(http);
            var work = Path.Combine(Path.GetTempPath(), "AmericasLauncher", "leonida");
            var package = await LeonidaService.DownloadAndExtractAsync(http, release, work, line =>
            {
                foreach (var target in list) _runnerLogs.Get(target.Runner.Id).Write(line);
            });
            var failures = new List<string>();
            foreach (var target in list)
            {
                var exe = ExeOf(target);
                var dir = target.ExeDir();
                if (exe == null || dir == null || !File.Exists(exe)) continue;
                LeonidaStatusText.Text = $"Installing {release.Tag} for {target.Runner.Title}...";
                var (ok, detail) = await _leonida.InstallAsync(package, target.Runner.Id, dir, exe, release.Tag, _runnerLogs.Get(target.Runner.Id).Write);
                if (!ok) failures.Add($"{target.Runner.Title}:{Environment.NewLine}{detail}");
            }
            if (failures.Count > 0)
            {
                LocBox.Show(string.Join(Environment.NewLine + Environment.NewLine, failures),
                    "Leonida Exchange: install stopped", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        catch (Exception ex)
        {
            LocBox.Show("Leonida Exchange could not be installed:" + Environment.NewLine + ex.Message,
                "Leonida Exchange", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        finally
        {
            _lxBusy = false;
            RefreshLeonidaPanel();
        }
    }

    /// <summary>Update: the installed runners get the newest release.</summary>
    private async void LeonidaUpdate_Click(object sender, RoutedEventArgs e)
    {
        var runners = LeonidaUsableRunners()
            .Where(target => _leonida.LoadManifest(target.Runner.Id) != null)
            .ToList();
        if (runners.Count == 0)
        {
            LeonidaStatusText.Text = "Leonida Exchange: no installed runner was found to update.";
            return;
        }
        await LeonidaInstallAsync(runners);
    }

    private void LeonidaGitHub_Click(object sender, RoutedEventArgs e) =>
        ExternalLink.Open(LeonidaService.PageUrl);

    /// <summary>Delete: removes only the files the launcher installed and restores what it replaced. Saves and history stay.</summary>
    private void LeonidaDelete_Click(object sender, RoutedEventArgs e)
    {
        if (_lxBusy) return;
        var installed = InstalledLeonidaManifests();
        if (installed.Count == 0) return;
        var titles = installed.Select(manifest => BuiltInRunners.TitleFor(manifest.RunnerId));
        if (LocBox.Show("Remove Leonida Exchange from: " + string.Join(", ", titles) +
                "? Files it added are deleted and files it replaced are restored. Saves and LeonidaExchange.history are kept.",
                "Leonida Exchange", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;
        var errors = new List<string>();
        foreach (var manifest in installed)
        {
            var name = BuiltInRunners.TitleFor(manifest.RunnerId);
            var target = MenyooTargets().FirstOrDefault(r => r.Runner.Id == manifest.RunnerId);
            var exe = target == null ? null : ExeOf(target);
            if (exe != null && Process.GetProcessesByName(Path.GetFileNameWithoutExtension(exe)).Length > 0)
            {
                errors.Add($"{name}: close the game first.");
                continue;
            }
            try
            {
                var message = "Leonida Exchange: " + _leonida.Delete(manifest.RunnerId);
                _runnerLogs.Get(manifest.RunnerId).Write(message);
            }
            catch (Exception ex) { errors.Add($"{name}: {ex.Message}"); }
        }
        RefreshLeonidaPanel();
        if (errors.Count > 0)
            LocBox.Show(string.Join(Environment.NewLine, errors), "Leonida Exchange", MessageBoxButton.OK, MessageBoxImage.Warning);
    }
}
