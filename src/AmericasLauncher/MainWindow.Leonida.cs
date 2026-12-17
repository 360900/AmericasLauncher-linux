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
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Mods page: Leonida Exchange. Install (per runner, from a menu), Update (installed runners to the newest release),
/// Delete (icon only, removes what the launcher installed). The runner list is the runners the installer accepts.
/// </summary>
public partial class MainWindow
{
    /// <summary>The runners the card offers, by their names in MenyooRunners().</summary>
    private static readonly string[] LeonidaRunnerNames =
        ["Vodka", "Vodka-RDNA", "VIctory - Bogdy", "Larpcity (Community)", "Larp-AMD"];

    private bool _lxBusy;

    /// <summary>The runners that have an exe on this computer (the card's Install menu lists only these).</summary>
    private List<MenyooRunner> LeonidaUsableRunners() =>
        MenyooRunners()
            .Where(r => LeonidaRunnerNames.Contains(r.Name))
            .Where(r => ExeOf(r) is { } exe && File.Exists(exe))
            .ToList();

    private static string? ExeOf(MenyooRunner r)
    {
        var dir = r.ExeDir();
        return string.IsNullOrWhiteSpace(dir) ? null : Path.Combine(dir, r.ExeName);
    }

    private void RefreshLeonidaPanel()
    {
        if (LeonidaInstallButton == null) return;
        var installed = LeonidaService.InstalledRunners(LeonidaRunnerNames).ToList();
        LeonidaInstallButton.IsEnabled = !_lxBusy;
        LeonidaUpdateButton.IsEnabled = !_lxBusy && installed.Count > 0;
        LeonidaDeleteButton.IsEnabled = !_lxBusy && installed.Count > 0;
        LeonidaRunnersText.Text = installed.Count == 0
            ? "Not installed for any runner."
            : "Installed for: " + string.Join(", ", installed.Select(m => $"{m.Runner} ({m.Tag})"));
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
        foreach (var r in runners)
        {
            var label = LeonidaService.LoadManifest(r.Name) != null ? $"Update {r.Name}" : $"Install for {r.Name}";
            var item = new Button { Style = (Style)FindResource("MenuItemButton"), Content = label, Tag = r.Name };
            item.Click += LeonidaInstallTo_Click;
            LeonidaInstallMenuList.Children.Add(item);
        }
        LeonidaInstallMenu.IsOpen = true;
    }

    private async void LeonidaInstallTo_Click(object sender, RoutedEventArgs e)
    {
        LeonidaInstallMenu.IsOpen = false;
        if (sender is not Button { Tag: string name }) return;
        var runner = LeonidaUsableRunners().FirstOrDefault(r => r.Name == name);
        if (runner == null) return;
        await LeonidaInstallAsync(new[] { runner });
    }

    /// <summary>Installs the newest release into each runner (Install and Update both use this).</summary>
    private async Task LeonidaInstallAsync(IEnumerable<MenyooRunner> runners)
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
            var package = await LeonidaService.DownloadAndExtractAsync(http, release, work, Log);
            var failures = new List<string>();
            foreach (var runner in list)
            {
                var exe = ExeOf(runner);
                var dir = runner.ExeDir();
                if (exe == null || dir == null || !File.Exists(exe)) continue;
                LeonidaStatusText.Text = $"Installing {release.Tag} for {runner.Name}...";
                var (ok, detail) = await LeonidaService.InstallAsync(package, runner.Name, dir, exe, release.Tag, Log);
                if (!ok) failures.Add($"{runner.Name}:{Environment.NewLine}{detail}");
            }
            if (failures.Count > 0)
            {
                LocBox.Show(string.Join(Environment.NewLine + Environment.NewLine, failures),
                    "Leonida Exchange: install stopped", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        catch (Exception ex)
        {
            Log("ERROR: Leonida Exchange: " + ex.Message);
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
        var installed = LeonidaRunnerNames.Where(n => LeonidaService.LoadManifest(n) != null).ToList();
        var runners = MenyooRunners().Where(r => installed.Contains(r.Name)).Where(r => ExeOf(r) is { } x && File.Exists(x)).ToList();
        if (runners.Count == 0)
        {
            Log("Leonida Exchange: no installed runner was found to update.");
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
        var installed = LeonidaRunnerNames.Where(n => LeonidaService.LoadManifest(n) != null).ToList();
        if (installed.Count == 0) return;
        if (LocBox.Show("Remove Leonida Exchange from: " + string.Join(", ", installed) +
                "? Files it added are deleted and files it replaced are restored. Saves and LeonidaExchange.history are kept.",
                "Leonida Exchange", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;
        var errors = new List<string>();
        foreach (var name in installed)
        {
            var runner = MenyooRunners().FirstOrDefault(r => r.Name == name);
            var exe = runner == null ? null : ExeOf(runner);
            if (exe != null && Process.GetProcessesByName(Path.GetFileNameWithoutExtension(exe)).Length > 0)
            {
                errors.Add($"{name}: close the game first.");
                continue;
            }
            try { Log("Leonida Exchange: " + LeonidaService.Delete(name)); }
            catch (Exception ex) { errors.Add($"{name}: {ex.Message}"); }
        }
        RefreshLeonidaPanel();
        if (errors.Count > 0)
            LocBox.Show(string.Join(Environment.NewLine, errors), "Leonida Exchange", MessageBoxButton.OK, MessageBoxImage.Warning);
    }
}
