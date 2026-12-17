// SPDX-License-Identifier: GPL-2.0-only
using System.Collections.Generic;
using System.Linq;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Vodka's game options as checkboxes. Each one writes the same launch option (environment variable or
/// start argument) that the Launch options editor shows, so both stay in step.
/// When the variable is missing, the state is DefaultOn (what Vodka's own launcher does).
/// </summary>
public partial class MainWindow
{
    private sealed record VodkaToggle(string Label, string Key, string OnValue, string OffValue, bool DefaultOn);

    private static readonly VodkaToggle[] VodkaToggles =
    {
        // Project-Kovak always renders with hardware ray tracing (the launcher sends it), so no switch is shown for it.
        new("Hardware ray tracing", "LARP_RT", "hardware", "off", true),
        new("Ultrawide", "LARP_ULTRAWIDE", "1", "0", false),
        new("Weather fix", "LARP_WEATHER_FIX", "1", "", false),
        new("VSync", "LARP_VSYNC", "1", "", false),
        // Written as "1" when tearing is off; removed when it is on.
        new("Allow tearing", "LARP_NO_TEARING", "", "1", true),
        // Written as "0" when async compute is off; removed when it is on.
        new("Async compute", "LARP_ASYNC_COMPUTE", "", "0", true),
        // Written as "1" when rain fix is on; removed when it is off (Vodka 0.7.4+).
        new("Rain fix", "LARP_RAIN_FIX", "1", "", false),
        // Written as LARP_DSTORAGE_WORKERS=6 when on; removed when off, so the game picks its own worker count.
        new("Fix road loading", "LARP_DSTORAGE_WORKERS", "6", "", false),
    };

    private const string VodkaSkipIntroArg = "-skipToIIS";

    /// <summary>Adds the Vodka launch option checkboxes to the Game Settings dialog (2x3 grid + Skip intro below).</summary>
    private void AddVodkaToggles(StackPanel panel, RunnerProfile profile)
    {
        var options = _launchStore.Get(profile.Id);
        var env = options?.Env ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        var grid = new UniformGrid
        {
            Columns = 2,
            Margin = new Thickness(0, 12, 0, 4),
        };

        foreach (var toggle in VodkaToggles.Where(t =>
                     !(IsKovak(profile) && t.Key == "LARP_RT") &&
                     !(t.Key == "LARP_RAIN_FIX" && profile.Id != "vodka")))
        {
            var current = toggle;
            var box = new CheckBox
            {
                Content = current.Label,
                IsChecked = IsVodkaToggleOn(current, env, EnvPrefix(profile)),
                Margin = new Thickness(0, 0, 12, 8),
                Foreground = Themed("Text.Body"),
            };
            // VarIable Weather Everywhere is installed for Vodka: its own weather would fight Vodka's Weather fix, so it stays off and locked.
            if (current.Key == "LARP_WEATHER_FIX" && VarIableLocksVodkaWeatherFix())
            {
                box.IsChecked = false;
                box.IsEnabled = false;
                box.ToolTip = "Turned off while VarIable Weather Everywhere is installed for Vodka (Mods page).";
            }
            box.Click += (_, _) => SetVodkaToggle(profile, current, box.IsChecked == true);
            grid.Children.Add(box);
        }
        // Skip intro sits in the free cell of the grid after the toggles.
        var skip = new CheckBox
        {
            Content = "Skip intro",
            IsChecked = VodkaArgs(options?.ExtraArgs ?? "").Contains(VodkaSkipIntroArg),
            Margin = new Thickness(0, 0, 12, 8),
            Foreground = Themed("Text.Body"),
        };
        skip.Click += (_, _) => SetVodkaSkipIntro(profile, skip.IsChecked == true);
        grid.Children.Add(skip);

        panel.Children.Add(grid);
    }

    /// <summary>The variable a toggle writes for this runner: LARP_X for Vodka, KOVAK_X for Project-Kovak.</summary>
    private static string ToggleVar(VodkaToggle toggle, string prefix) => prefix + toggle.Key["LARP_".Length..];

    private static bool IsVodkaToggleOn(VodkaToggle toggle, IDictionary<string, string> env, string prefix) =>
        env.TryGetValue(ToggleVar(toggle, prefix), out var value) ? value == toggle.OnValue : toggle.DefaultOn;

    private void SetVodkaToggle(RunnerProfile profile, VodkaToggle toggle, bool on)
    {
        var options = _launchStore.Get(profile.Id);
        var env = new Dictionary<string, string>(options?.Env ?? new(), StringComparer.OrdinalIgnoreCase);
        var value = on ? toggle.OnValue : toggle.OffValue;
        var key = ToggleVar(toggle, EnvPrefix(profile));
        if (value == "") env.Remove(key);
        else env[key] = value;
        SaveVodkaOptions(profile, env, options?.ExtraArgs ?? "");
    }

    private void SetVodkaSkipIntro(RunnerProfile profile, bool on)
    {
        var options = _launchStore.Get(profile.Id);
        var args = VodkaArgs(options?.ExtraArgs ?? "").Where(a => a != VodkaSkipIntroArg).ToList();
        if (on) args.Add(VodkaSkipIntroArg);
        SaveVodkaOptions(profile, new Dictionary<string, string>(options?.Env ?? new(), StringComparer.OrdinalIgnoreCase), string.Join(' ', args));
    }

    private static List<string> VodkaArgs(string extra) =>
        extra.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();

    private void SaveVodkaOptions(RunnerProfile profile, Dictionary<string, string> env, string args)
    {
        _launchStore.Set(profile.Id, new RunnerLaunchOptions { Env = env, ExtraArgs = args });
        if (_launchStore.Save() is { } saveError)
        {
            LocBox.Show("Not saved: " + saveError, "Vodka", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (_launchOptionsRunner is { } open && SameId(open.Id, profile.Id)) ShowLaunchOptions(open);
    }
}
