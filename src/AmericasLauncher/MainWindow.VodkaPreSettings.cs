// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Use Pre-Settings: one pop-up sets Vodka or Vodka-RDNA up for an AMD or an NVIDIA card. It downloads the runtime files
/// that are missing, adds Ultimate Edition, applies the NVIDIA profile (NVIDIA only), sets the launch options and the game's
/// graphics settings. The game creates settings.ini on its first run, so when it is not there yet the values are written
/// as soon as it appears.
/// </summary>
public partial class MainWindow
{
    private System.Threading.CancellationTokenSource? _preSettingsWait;

    private static readonly string[] PreSettingsAmdRuntimes = ["D3D12", "FSR", "XeSS"];
    private static readonly string[] PreSettingsNvidiaRuntimes =
        ["D3D12", "DLSS", "DLSSRR", "DLSSINT8", "Streamline", "MFG", "FSR", "XeSS", "DLSSLATEWARP"];

    private void VodkaPreSettings_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedProfile is not { } profile || !profile.Supports(RunnerCapability.VodkaSettings)) return;
        ShowVodkaPreSettings(profile);
    }

    private void ShowVodkaPreSettings(RunnerProfile profile)
    {
        var win = NewDialog("Use Pre-Settings - " + profile.DisplayName, 500, 250);
        var status = Txt("Choose your graphics card. The runtime files, launch options and game settings are set for it.",
            13, "Text.Body");
        status.TextWrapping = TextWrapping.Wrap;
        var amd = new Button
        {
            Content = "Use Pre-Settings for AMD", Style = (Style)FindResource("SecondaryButton"),
            Padding = new Thickness(14, 6, 14, 6), Margin = new Thickness(0, 0, 10, 0)
        };
        var nvidia = new Button
        {
            Content = "Use Pre-Settings for Nvidia", Style = (Style)FindResource("SecondaryButton"),
            Padding = new Thickness(14, 6, 14, 6)
        };
        var close = new Button
        {
            Content = "Close", Style = (Style)FindResource("SecondaryButton"),
            Padding = new Thickness(14, 6, 14, 6), IsCancel = true
        };

        void SetBusy(bool busy)
        {
            amd.IsEnabled = !busy;
            nvidia.IsEnabled = !busy;
            close.IsEnabled = !busy;
        }

        amd.Click += async (_, _) => await ApplyPreSettingsAsync(win, profile, nvidia: false, status, SetBusy);
        nvidia.Click += async (_, _) => await ApplyPreSettingsAsync(win, profile, nvidia: true, status, SetBusy);
        win.Closing += (_, args) => { if (!close.IsEnabled) args.Cancel = true; };

        win.Content = DialogLayout(new UIElement[]
        {
            status,
            new WrapPanel { Margin = new Thickness(0, 16, 0, 0), Children = { amd, nvidia } },
        }, close);
        win.ShowDialog();
    }

    private async Task ApplyPreSettingsAsync(Window owner, RunnerProfile profile, bool nvidia, TextBlock status, Action<bool> setBusy)
    {
        var log = _runnerLogs.WriterFor(profile.Id);
        setBusy(true);
        try
        {
            // 1. Runtime files: only the ones that are not there yet.
            var dir = VodkaOutputDir(profile);
            var wanted = nvidia ? PreSettingsNvidiaRuntimes : PreSettingsAmdRuntimes;
            var missing = wanted.Where(key =>
            {
                var runtime = VodkaRuntimes.First(r => r.Key == key);
                return dir == null || !RuntimeInstalled(dir, runtime);
            }).ToArray();
            if (missing.Length > 0)
            {
                status.Text = "Setting up Pre-Settings. Downloading: " + string.Join(", ", missing) + "…";
                var ok = await DownloadVodkaRuntimesAsync(profile, missing,
                    line => status.Dispatcher.BeginInvoke(new Action(() => status.Text = line)));
                if (!ok)
                {
                    status.Text = "The runtime download did not finish. Nothing else was changed. Check the log, then try again.";
                    return;
                }
            }

            // 2. Launch options: the Vodka toggles, Ultimate Edition and Skip intro.
            status.Text = "Setting up Pre-Settings. Writing launch options…";
            ApplyPreSettingsLaunchOptions(profile);

            // 3. NVIDIA profile (NVIDIA only). A cancelled or failed profile step does not stop the rest.
            if (nvidia)
            {
                status.Text = "Setting up Pre-Settings. Applying the NVIDIA profile…";
                try { status.Text = await ApplyVodkaProfileAsync(owner, profile); }
                catch (System.ComponentModel.Win32Exception ex) when (ex.NativeErrorCode == 1223) { log("Pre-settings: NVIDIA profile cancelled."); }
                catch (Exception ex) { log("Pre-settings: NVIDIA profile was not applied: " + ex.Message); }
            }

            // 4. Game settings (settings.ini): now if the file exists, otherwise as soon as the game creates it.
            var values = PreSettingsGameValues(nvidia);
            var path = VodkaSettingsFile(profile, pending: true);
            var redirected = RedirectedVodkaRoot(profile);
            bool Confirmed(bool pending) =>
                string.Equals(redirected, RedirectedVodkaRoot(profile), StringComparison.OrdinalIgnoreCase)
                && string.Equals(path, VodkaSettingsFile(profile, pending), StringComparison.OrdinalIgnoreCase);
            if (path == null)
            {
                status.Text = "Could not find the Vodka data folder. Check LARP_DATA_DIR in Launch Options.";
                return;
            }
            if (File.Exists(path))
            {
                if (!Confirmed(false)) throw new IOException("The selected Vodka settings file changed.");
                WriteWithVodkaLease(profile, path, () => Confirmed(false), () => WritePreSettingsValues(path, values));
                status.Text = "Setup complete. You can start the game now.";
            }
            else
            {
                StartPreSettingsWait(profile, path, values, Confirmed, log);
                status.Text = "Setup complete. Start the game once: its graphics settings are written as soon as the game creates its settings file.";
            }
        }
        catch (Exception ex)
        {
            log("ERROR: Pre-settings: " + ex.Message);
            status.Text = "Pre-Settings did not finish: " + ex.Message;
        }
        finally
        {
            setBusy(false);
        }
    }

    /// <summary>The Vodka toggles on (weather fix, ray tracing, tearing allowed, async compute, rain fix, fix road loading) plus Ultimate Edition and Skip intro.</summary>
    private void ApplyPreSettingsLaunchOptions(RunnerProfile profile)
    {
        var options = _launchStore.Get(profile.Id);
        var env = new Dictionary<string, string>(options?.Env ?? new(), StringComparer.OrdinalIgnoreCase);
        var prefix = EnvPrefix(profile);
        foreach (var toggle in VodkaToggles)
        {
            // Ultrawide and VSync are not part of the pre-settings. Fix road loading is on for AMD and NVIDIA alike.
            if (toggle.Key is "LARP_ULTRAWIDE" or "LARP_VSYNC") continue;
            // The rain fix box is only shown for Vodka, so it is left alone for Vodka-RDNA.
            if (toggle.Key == "LARP_RAIN_FIX" && profile.Id != RunnerIds.Vodka) continue;
            // VarIable Weather Everywhere is installed for Vodka: its weather would fight the weather fix, so that one stays as it is.
            if (toggle.Key == "LARP_WEATHER_FIX" && VarIableLocksVodkaWeatherFix()) continue;
            var key = ToggleVar(toggle, prefix);
            if (toggle.OnValue == "") env.Remove(key);
            else env[key] = toggle.OnValue;
        }
        env[prefix + "OWNED"] = VodkaOwnedIds;

        var args = VodkaArgs(options?.ExtraArgs ?? "").Where(a => a != VodkaSkipIntroArg).ToList();
        args.Add(VodkaSkipIntroArg);
        SaveVodkaOptions(profile, env, string.Join(' ', args));
    }

    private static Dictionary<string, string> PreSettingsGameValues(bool nvidia)
    {
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["display_mode"] = "borderless",
            ["upscaler"] = nvidia ? "dlss" : "fsr",
            ["upscaler_mode"] = "quality",
            ["frame_generation"] = "2x",
            ["frame_generator"] = nvidia ? "dlss" : "fsr",
            ["frame_rate"] = "60",
            ["crowd_density"] = "75%",
            ["traffic_density"] = "75%",
            ["motion_blur"] = "off",
            ["depth_of_field"] = "off",
            ["vignette"] = "off",
        };
        if (nvidia) values["reflex"] = "on";
        return values;
    }

    private static void WritePreSettingsValues(string path, Dictionary<string, string> values)
    {
        foreach (var (key, value) in values) WriteGameValue(path, key, value);
    }

    private void StartPreSettingsWait(RunnerProfile profile, string path, Dictionary<string, string> values, Func<bool, bool> confirmed, Action<string> log)
    {
        _preSettingsWait?.Cancel();
        var cts = new System.Threading.CancellationTokenSource();
        _preSettingsWait = cts;
        _ = WaitForPreSettingsFileAsync(profile, path, values, confirmed, log, cts.Token);
    }

    private async Task WaitForPreSettingsFileAsync(RunnerProfile profile, string path, Dictionary<string, string> values, Func<bool, bool> confirmed, Action<string> log, System.Threading.CancellationToken token)
    {
        try
        {
            while (!File.Exists(path))
            {
                if (!confirmed(true)) throw new IOException("The selected Vodka settings file changed.");
                await Task.Delay(2000, token);
            }
            // Give the game a moment to finish writing its first file, then change the values.
            await Task.Delay(3000, token);
            for (var attempt = 1; ; attempt++)
            {
                if (!confirmed(false)) throw new IOException("The selected Vodka settings file changed.");
                try
                {
                    WriteWithVodkaLease(profile, path, () => confirmed(false), () => WritePreSettingsValues(path, values));
                    log("Pre-settings: the graphics settings are written to the game's settings.ini.");
                    return;
                }
                catch (IOException) when (attempt < 15)
                {
                    // The game may have the file open for a moment: try again shortly.
                    await Task.Delay(2000, token);
                }
            }
        }
        catch (OperationCanceledException) { }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log("Pre-settings: could not write settings.ini: " + ex.Message);
        }
    }
}
