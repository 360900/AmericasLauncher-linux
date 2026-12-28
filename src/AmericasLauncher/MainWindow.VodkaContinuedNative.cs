// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
#if !AVALONIA
using System.Windows.Controls;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>Vodka Continued's "Experimental: Native PC renderer" switch and what Play does first when it is on.</summary>
public partial class MainWindow
{
    private static string? VodkaContinuedNativeRefusal() =>
        VodkaContinuedNative.Refusal(HardwareDetect.Current.Gpu.ArchLabel, Environment.OSVersion.Version.Build);

    private CheckBox VodkaContinuedNativeBox(RunnerProfile profile)
    {
        var chosen = VodkaContinuedNative.IsChosen(profile, _launchStore.Get(profile.Id));
        var refusal = VodkaContinuedNativeRefusal();
        var box = new CheckBox
        {
            Content = "Experimental: Native PC renderer",
            IsChecked = chosen,
            // A choice made on other hardware can still be turned off.
            IsEnabled = refusal == null || chosen,
            Margin = new Thickness(0, 0, 12, 8),
            Foreground = Themed("Text.Body"),
            ToolTip = refusal ?? "Needs Vodka Continued 1.1.2 or newer. HDR, Ray Reconstruction, FSR, XeSS and mods do not work with it yet, and it crashes on some cards. Your saves are backed up before it starts.",
        };
        ToolTipService.SetShowOnDisabled(box, true);
        box.Click += (_, _) =>
        {
            var options = _launchStore.Get(profile.Id);
            var env = new Dictionary<string, string>(options?.Env ?? new(), StringComparer.OrdinalIgnoreCase);
            if (box.IsChecked == true) env[VodkaContinuedNative.OptionName] = VodkaContinuedNative.OptionValue;
            else env.Remove(VodkaContinuedNative.OptionName);
            SaveVodkaOptions(profile, env, options?.ExtraArgs ?? "");
        };
        return box;
    }

    /// <summary>
    /// The native renderer is an experiment on the same saves, so they are backed up before it starts. False, with the
    /// reason in the log, when this PC cannot run it, it is not there, or the saves could not be backed up.
    /// </summary>
    private async Task<bool> ReadyVodkaContinuedNativeAsync(RunnerProfile profile, Action<string> log)
    {
        if (VodkaContinuedNativeRefusal() is { } refusal)
        {
            log("[!!] " + refusal + " Turn it off in Game Settings.");
            return false;
        }
        var folder = Path.GetDirectoryName(RunnerService.ExePath(profile)) ?? "";
        if (!File.Exists(VodkaContinuedNative.ExePath(folder)))
        {
            log("[!!] The native renderer is missing. Install Vodka Continued 1.1.2 or newer, or turn it off in Game Settings.");
            return false;
        }
        var saves = FindSavesFolderIn(VodkaDataHome(profile));
        if (saves == null) return true;   // nothing saved yet

        if (!await _saveBackupGate.WaitAsync(TimeSpan.FromSeconds(30)))
        {
            log("[!!] Another save backup is still running. Press Play again in a moment.");
            return false;
        }
        _saveBackupBusy = true;
        try
        {
            var source = _sharedSaves.Protects(saves)
                ? SaveBackupSources().FirstOrDefault(s => s.Shared != null)
                : new BackupSource(BuiltInRunners.VodkaContinued.Title, saves, saves, false, SaveSourceId: RunnerIds.VodkaContinued);
            var secured = false;
            var line = source == null ? "The shared saves are busy."
                : await BackupSourceCoreAsync(source, manual: true, secured: () => secured = true);
            log(line);
            if (!secured) log("[!!] Your saves could not be backed up, so the native renderer was not started.");
            return secured;
        }
        catch (Exception ex)
        {
            log("[!!] Your saves could not be backed up, so the native renderer was not started: " + ex.Message);
            return false;
        }
        finally
        {
            _saveBackupBusy = false;
            _saveBackupGate.Release();
        }
    }
}
