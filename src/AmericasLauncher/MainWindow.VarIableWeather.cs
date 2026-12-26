// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Auto Mod Installer (Mods page): VarIable Weather Everywhere. Two files go into the runner's mods folder:
/// VarIableWeather.dll and VarIableWeather.ini. Weather Settings opens the ini. Under Vodka its own Weather fix
/// is turned off while this mod is installed, because the two would fight over the weather.
/// </summary>
public partial class MainWindow
{
    private const string VarIablePage = "https://github.com/Adstar123/VarIable-Weather-Everywhere";
    private const string VarIableLatestApi = "https://api.github.com/repos/Adstar123/VarIable-Weather-Everywhere/releases/latest";
    private const string VarIableReleasesApi = "https://api.github.com/repos/Adstar123/VarIable-Weather-Everywhere/releases?per_page=20";
    private const string VarIableDll = "VarIableWeather.dll";
    private const string VarIableIni = "VarIableWeather.ini";

    private bool _varIableBusy;

    private static bool IsVarIableIn(string modsDir) => File.Exists(Path.Combine(modsDir, VarIableDll));

    private List<string> VarIableInstalledRunners() =>
        MenyooTargets().Where(r => ModsDirFor(r.Runner.Id) is { } dir && IsVarIableIn(dir))
            .Select(r => r.Runner.Title).ToList();

    private void RefreshVarIableState()
    {
        if (VarIableRunnersText == null) return;
        var installed = VarIableInstalledRunners();
        VarIableRunnersText.Text = installed.Count == 0
            ? "Not installed for any runner."
            : "Installed for: " + string.Join(", ", installed);
        SyncVodkaWeatherFix();
    }

    /// <summary>While VarIable is installed for Vodka, Vodka's own Weather fix is turned off (and locked in Game Settings).</summary>
    private void SyncVodkaWeatherFix()
    {
        var toggle = VodkaToggles.First(t => t.Key == "LARP_WEATHER_FIX");
        foreach (var vodka in VarIableVodkaProfiles())
        {
            if (!IsVarIableIn(VarIableVodkaModsDir(vodka))) continue;
            var env = _launchStore.Get(vodka.Id)?.Env ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (IsVodkaToggleOn(toggle, env, EnvPrefix(vodka))) SetVodkaToggle(vodka, toggle, false);
        }
    }

    /// <summary>Vodka and Vodka Continued, whichever is installed.</summary>
    private IEnumerable<RunnerProfile> VarIableVodkaProfiles()
    {
        if (RuntimeVodkaProfile() is { } vodka) yield return vodka;
        if (RuntimeVodkaContinuedProfile() is { } continued) yield return continued;
    }

    private static string VarIableVodkaModsDir(RunnerProfile profile) =>
        profile.Definition.Id == RunnerIds.VodkaContinued
            ? RunnerService.VodkaModsFor(profile)
            : RunnerService.VodkaModsDirectory;

    /// <summary>True when VarIable is installed for Vodka or Vodka Continued, so the Weather fix checkbox must be locked.</summary>
    private bool VarIableLocksVodkaWeatherFix() =>
        VarIableVodkaProfiles().Any(p => IsVarIableIn(VarIableVodkaModsDir(p)));

    private void VarIableGitHub_Click(object sender, RoutedEventArgs e) =>
        Process.Start(new ProcessStartInfo(VarIablePage) { UseShellExecute = true });

    private void VarIableInstallMenu_Click(object sender, RoutedEventArgs e)
    {
        if (_varIableBusy) return;
        VarIableInstallMenu.IsOpen = !VarIableInstallMenu.IsOpen;
    }

    private async void VarIableCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_varIableBusy) return;
        _varIableBusy = true;
        VarIableStatusText.Text = "Checking for updates...";
        try
        {
            using var client = ModHttpClient();
            using var doc = JsonDocument.Parse(await client.GetStringAsync(VarIableLatestApi));
            var tag = TagOfRelease(doc.RootElement);
            VarIableStatusText.Text = string.IsNullOrWhiteSpace(tag) ? "Could not read latest version." : $"Latest release: {tag}";
        }
        catch (Exception ex)
        {
            VarIableStatusText.Text = "Check failed: " + ex.Message;
        }
        finally
        {
            _varIableBusy = false;
        }
    }

    private async void VarIableInstallLatest_Click(object sender, RoutedEventArgs e)
    {
        VarIableInstallMenu.IsOpen = false;
        if (_varIableBusy || ModBusy()) return;
        var target = PickModRunner("Install VarIable Weather Everywhere", (r, dir) => File.Exists(Path.Combine(dir, r.ExeName)),
            "No runner with its game exe was found. Install a runner first.");
        if (target is not { } picked) return;

        _varIableBusy = true;
        VarIableStatusText.Text = "Fetching latest release...";
        try
        {
            using var client = ModHttpClient();
            using var doc = JsonDocument.Parse(await client.GetStringAsync(VarIableLatestApi));
            await InstallVarIableAsync(doc.RootElement, ModsDirFor(picked.Target.Runner.Id)!);
        }
        catch (Exception ex)
        {
            VarIableStatusText.Text = "Install failed: " + ex.Message;
        }
        finally
        {
            _varIableBusy = false;
            RefreshVarIableState();
        }
    }

    private async void VarIableInstallOld_Click(object sender, RoutedEventArgs e)
    {
        VarIableInstallMenu.IsOpen = false;
        if (_varIableBusy || ModBusy()) return;
        var target = PickModRunner("Install VarIable Weather Everywhere (Old)", (r, dir) => File.Exists(Path.Combine(dir, r.ExeName)),
            "No runner with its game exe was found. Install a runner first.");
        if (target is not { } picked) return;

        _varIableBusy = true;
        VarIableStatusText.Text = "Fetching releases...";
        try
        {
            using var client = ModHttpClient();
            using var doc = JsonDocument.Parse(await client.GetStringAsync(VarIableReleasesApi));
            var releases = doc.RootElement.EnumerateArray()
                .Where(r => FindAssetUrl(r, n => n.Equals(VarIableDll, StringComparison.OrdinalIgnoreCase)) != null)
                .ToList();
            if (releases.Count == 0) { VarIableStatusText.Text = "No releases found."; return; }
            if (PickRelease("Select VarIable Weather Version", releases, "VarIableVer") is { } sel)
                await InstallVarIableAsync(sel.Release, ModsDirFor(picked.Target.Runner.Id)!);
        }
        catch (Exception ex)
        {
            VarIableStatusText.Text = "Install failed: " + ex.Message;
        }
        finally
        {
            _varIableBusy = false;
            RefreshVarIableState();
        }
    }

    /// <summary>Copies the release's DLL into the mods folder. The ini is written only when there is none yet, so the player's settings stay.</summary>
    private async Task InstallVarIableAsync(JsonElement release, string modsDir)
    {
        var tag = TagOfRelease(release);
        var dllUrl = FindAssetUrl(release, n => n.Equals(VarIableDll, StringComparison.OrdinalIgnoreCase));
        var iniUrl = FindAssetUrl(release, n => n.Equals(VarIableIni, StringComparison.OrdinalIgnoreCase));
        if (dllUrl == null) { VarIableStatusText.Text = $"No {VarIableDll} in {tag}."; return; }

        using var client = ModHttpClient();
        Directory.CreateDirectory(modsDir);
        VarIableStatusText.Text = $"Downloading {tag}...";
        await File.WriteAllBytesAsync(Path.Combine(modsDir, VarIableDll), await client.GetByteArrayAsync(dllUrl));

        var ini = Path.Combine(modsDir, VarIableIni);
        if (!File.Exists(ini) && iniUrl != null)
            await File.WriteAllBytesAsync(ini, await client.GetByteArrayAsync(iniUrl));

        VarIableStatusText.Text = $"Installed {tag} to {modsDir}.";
    }

    private void VarIableSettings_Click(object sender, RoutedEventArgs e)
    {
        if (_varIableBusy) return;
        var target = PickModRunner("VarIable Weather Settings", (_, dir) => IsVarIableIn(dir),
            "VarIable Weather Everywhere is not installed for any runner.");
        if (target is not { } picked) return;

        var ini = Path.Combine(ModsDirFor(picked.Target.Runner.Id)!, VarIableIni);
        if (!File.Exists(ini))
        {
            VarIableStatusText.Text = $"No {VarIableIni} in {ModsDirFor(picked.Target.Runner.Id)}.";
            return;
        }
        Process.Start(new ProcessStartInfo(ini) { UseShellExecute = true });
    }

    private void VarIableDelete_Click(object sender, RoutedEventArgs e)
    {
        if (_varIableBusy) return;
        var target = PickModRunner("Delete VarIable Weather Everywhere", (_, dir) => IsVarIableIn(dir),
            "VarIable Weather Everywhere is not installed for any runner.");
        if (target is not { } picked) return;

        var modsDir = ModsDirFor(picked.Target.Runner.Id)!;
        if (LocBox.Show($"Delete VarIable Weather Everywhere from {picked.Target.Runner.Title}? Its VarIableWeather.ini settings are deleted too.",
                "Delete VarIable Weather Everywhere", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;
        try
        {
            foreach (var name in new[] { VarIableDll, VarIableIni })
            {
                var path = Path.Combine(modsDir, name);
                if (File.Exists(path)) File.Delete(path);
            }
            VarIableStatusText.Text = $"Removed from {picked.Target.Runner.Title}.";
        }
        catch (Exception ex)
        {
            VarIableStatusText.Text = "Delete failed: " + ex.Message;
        }
        RefreshVarIableState();
    }
}
