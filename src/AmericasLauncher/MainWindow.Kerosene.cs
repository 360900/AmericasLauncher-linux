// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using System.Linq;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
#endif
using AmericasLauncher.Services;

using AmericasLauncher.Models;

namespace AmericasLauncher;

/// <summary>
/// Auto Mod Installer (Mods page): Kerosene (ACDevkit/Kerosene). Install asks which runner it is for, downloads the
/// release zip that runner needs (VIctory/darner, or larp), checks it against the release's SHA-256 list, and runs its
/// install.bat for that folder with /y /nopause in a console window. Update runs the release's update.bat, which updates
/// every copy the installer recorded. Delete removes Kerosene.asi, ViceHook.dll and the matching loader and keeps the Kerosene folder (settings).
/// </summary>
public partial class MainWindow
{
    private bool _keroseneBusy;

    /// <summary>
    /// A runner Kerosene can be installed into. Folder is the folder the installer is given (for larp: the folder that
    /// holds bin, for MiniXS: the mods come from %LOCALAPPDATA%\larp, so the installer is given "minixs").
    /// </summary>
    private sealed record KeroseneTarget(BuiltInRunner Runner, Func<string?> Folder, string Exe, KeroseneService.Kind Kind, bool ByName);

    private List<KeroseneTarget> KeroseneTargets() =>
    Offered<KeroseneTarget>(
    [
        new(BuiltInRunners.Vodka, () => RuntimeVodkaProfile() is { } profile ? VodkaOutputDir(profile) : null,
            "vodka.exe", KeroseneService.Kind.Larp, false),
            new(BuiltInRunners.VodkaContinued, () => RuntimeVodkaContinuedProfile() is { } profile ? VodkaOutputDir(profile) : null,
                "vodka-continued.exe", KeroseneService.Kind.Larp, false),
        new(BuiltInRunners.CnfCommunity, () => CnfCommunityFolder is { Length: > 0 } f ? f : null, Path.Combine("bin", "larp.exe"), KeroseneService.Kind.Larp, false),
        new(BuiltInRunners.Lmb, () => LmbService.IsInstalled ? LmbService.Root : null, Path.GetRelativePath(LmbService.Root, LmbService.EngineExe), KeroseneService.Kind.Larp, false),
        new(BuiltInRunners.CnfAmd, () => CnfAmdFolder is { Length: > 0 } f ? f : null, Path.Combine("bin", "larp.exe"), KeroseneService.Kind.Larp, false),
        new(BuiltInRunners.CnfOriginal, () => CnfOriginalFolder is { Length: > 0 } f ? f : null, Path.Combine("bin", "larp.exe"), KeroseneService.Kind.Larp, false),
        new(BuiltInRunners.CnfGimzzy, () => CnfGimzzyFolder is { Length: > 0 } f ? f : null, Path.Combine("bin", "larp.exe"), KeroseneService.Kind.Larp, false),
        new(BuiltInRunners.MiniXs, () => MiniXsService.Dir, "MiniXS.exe", KeroseneService.Kind.Larp, true),
        new(BuiltInRunners.Darner, () => _config.DarnerFolder, "darner.exe", KeroseneService.Kind.Victory, false),
        new(BuiltInRunners.ReVictory, () => _config.ReVIctoryFolder, "victory.exe", KeroseneService.Kind.Victory, false),
    ], target => target.Runner);

    /// <summary>Asks which runner to install Kerosene for. Null when cancelled or when no runner has its game exe.</summary>
    private (KeroseneTarget Target, string Folder)? KeroseneAskTarget()
    {
        var rows = new List<(KeroseneTarget T, string F)>();
        foreach (var t in KeroseneTargets())
        {
            var f = t.Folder();
            if (string.IsNullOrWhiteSpace(f) || !File.Exists(Path.Combine(f, t.Exe))) continue;
            rows.Add((t, f));
        }
        if (rows.Count == 0)
        {
            LocBox.Show("No runner with its game exe was found. Set the runner's folder first (under its Play button).",
                "Install Kerosene", MessageBoxButton.OK, MessageBoxImage.Information);
            return null;
        }

        var radios = rows.Select((row, i) => new RadioButton
        {
            Content = $"{row.T.Runner.Title}   ({row.F})",
            GroupName = "KeroseneRunner",
            IsChecked = i == 0,
            Margin = new Thickness(0, 0, 0, 8),
            FontSize = 13,
            Foreground = ThemeBrushes.Get("Text.Primary")
        }).ToList();
        var ok = new Button { Content = "Install", Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(18, 8, 18, 8), IsDefault = true };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        var win = NewDialog("Install Kerosene", 640, 180 + rows.Count * 40);
        (KeroseneTarget, string)? chosen = null;
        ok.Click += (_, _) =>
        {
            var idx = radios.FindIndex(r => r.IsChecked == true);
            if (idx >= 0) chosen = rows[idx];
            win.Close();
        };
        var body = new List<UIElement> { Txt("Which runner is Kerosene for?", 14, "Text.Heading") };
        body.AddRange(radios);
        win.Content = DialogLayout(body, ok, cancel);
        win.ShowDialog();
        return chosen;
    }

#if !AVALONIA
    /// <summary>
    /// Runs a cmd file of the release in its own console window (visible, so its prompts can be answered). The
    /// console's output goes to a transcript, which the log window follows and closes when the console closes.
    /// </summary>
    private void KeroseneRun(string folder, string script, string[] scriptArgs, string title, string status)
    {
        Directory.CreateDirectory(MenyooService.LogDir);
        var log = Path.Combine(MenyooService.LogDir, $"kerosene-{DateTime.Now:yyyyMMdd-HHmmss}.log");
        var argText = string.Join(" ", scriptArgs.Select(MenyooQuote));
        var command = $"Start-Transcript -Path {MenyooQuote(log)} -Force | Out-Null; " +
                      $"& {MenyooQuote(Path.Combine(folder, script))} {argText}; Stop-Transcript | Out-Null";
        var psi = new ProcessStartInfo("powershell.exe") { UseShellExecute = true, WorkingDirectory = folder };
        psi.ArgumentList.Add("-NoProfile");
        psi.ArgumentList.Add("-ExecutionPolicy");
        psi.ArgumentList.Add("Bypass");
        psi.ArgumentList.Add("-Command");
        psi.ArgumentList.Add(command);

        _keroseneBusy = true;
        KeroseneStatusText.Text = status;
        RefreshKerosenePanel();
        Process proc;
        try { proc = Process.Start(psi)!; }
        catch (Exception ex)
        {
            KeroseneFinished(null);
            LocBox.Show("Could not start the Kerosene script: " + ex.Message, "Kerosene", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        ShowKeroseneLog(proc, log, title);
    }

    private void ShowKeroseneLog(Process proc, string logPath, string title)
    {
        var box = new TextBox
        {
            IsReadOnly = true,
            FontFamily = new FontFamily("Consolas"),
            FontSize = 12,
            TextWrapping = TextWrapping.NoWrap,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
            BorderThickness = new Thickness(0),
            Background = Brushes.Transparent,
            Foreground = ThemeBrushes.Get("Text.Body")
        };
        var win = NewDialog("Kerosene log", 840, 480);
        win.Content = new Border { Padding = new Thickness(16), Child = box };

        string header = $"Americas Launcher: {title}\r\n\r\n";
        void Refresh()
        {
            try
            {
                using var fs = new FileStream(logPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                using var sr = new StreamReader(fs);
                var text = header + sr.ReadToEnd();
                if (box.Text != text) { box.Text = text; box.ScrollToEnd(); }
            }
            catch (IOException) { box.Text = header; }   // the transcript is created a moment after the console starts
        }

        // Closing the window doesn't end the job: the console keeps running, so keep watching it until it exits.
        var closed = false;
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(400) };
        timer.Tick += (_, _) =>
        {
            if (!closed) Refresh();
            if (!proc.HasExited) return;
            timer.Stop();
            if (closed) { KeroseneFinished(proc); return; }
            Refresh();
            box.AppendText($"\r\n[Launcher] The Kerosene window was closed (exit code {SafeKeroseneExitCode(proc)}).\r\n");
            box.ScrollToEnd();
            KeroseneFinished(proc);
            win.Close();
        };
        win.Closed += (_, _) => closed = true;
        Refresh();
        timer.Start();
        win.Show();
    }
#endif

    private static string SafeKeroseneExitCode(Process p)
    {
        try { return p.ExitCode.ToString(); } catch (InvalidOperationException) { return "unknown"; }
    }

    private void KeroseneFinished(Process? proc)
    {
        _keroseneBusy = false;
        KeroseneStatusText.Text = proc == null ? "Could not start the Kerosene script." : "Finished.";
        RefreshKerosenePanel();
    }

    private void RefreshKerosenePanel()
    {
        if (KeroseneInstallButton == null) return;
        var entries = KeroseneService.InstalledEntries();
        KeroseneInstallButton.IsEnabled = !_keroseneBusy;
        KeroseneUpdateButton.IsEnabled = !_keroseneBusy && entries.Count > 0;
        KeroseneDeleteButton.IsEnabled = !_keroseneBusy && entries.Count > 0;
        KeroseneRunnersText.Text = entries.Count == 0
            ? "Not installed for any runner."
            : $"Installed in {entries.Count} place(s) (listed in %LOCALAPPDATA%\\Kerosene\\installs.txt).";
        if (_keroseneBusy) KeroseneStatusText.Text = "Working...";
    }

    private async void KeroseneInstall_Click(object sender, RoutedEventArgs e)
    {
        if (_keroseneBusy) return;
        var pick = KeroseneAskTarget();
        if (pick == null) return;
        var (target, folder) = pick.Value;

        _keroseneBusy = true;
        KeroseneStatusText.Text = "Downloading the newest Kerosene...";
        RefreshKerosenePanel();
        string dir;
        KeroseneService.Release release;
        try
        {
            release = await KeroseneService.FetchLatestAsync();
            dir = await KeroseneService.PrepareAsync(release, target.Kind);
        }
        catch (Exception ex)
        {
            KeroseneFinished(null);
            LocBox.Show("Could not download Kerosene: " + ex.Message, "Kerosene", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        _keroseneBusy = false;   // KeroseneRun sets it again while the console runs
        var arg = target.ByName ? "minixs" : folder;
        KeroseneRun(dir, "install.bat", new[] { arg, "/y", "/nopause" },
            $"Install Kerosene {release.Tag} for {target.Runner.Title} ({folder})", "Running the Kerosene installer...");
    }

    /// <summary>
    /// Removes what the installer put into each recorded mods folder (Kerosene.asi, ViceHook.dll), and the larp loader
    /// (xinput1_4.dll) beside each runner's exe when it is the same file as the release's. The Kerosene folder is kept:
    /// it holds your settings, bookmarks and saved outfits.
    /// </summary>
    private async void KeroseneDelete_Click(object sender, RoutedEventArgs e)
    {
        if (_keroseneBusy) return;
        var installs = KeroseneService.InstalledEntries();
        var mods = installs.Select(l => l.Split('|')).Where(p => p.Length == 4 && p[3].Trim().Length > 0)
            .Select(p => p[3].Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        if (mods.Count == 0)
        {
            LocBox.Show("Kerosene is not installed for any runner.", "Delete Kerosene", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (LocBox.Show($"Remove Kerosene from {mods.Count} mods folder(s)?\r\n\r\n" +
                        "Kerosene.asi, ViceHook.dll and the larp loader (xinput1_4.dll) are deleted.\r\n" +
                        "The Kerosene folder (settings, bookmarks, outfits) is kept.",
                "Delete Kerosene", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        _keroseneBusy = true;
        KeroseneStatusText.Text = "Removing Kerosene...";
        RefreshKerosenePanel();

        // The loader is removed only when it is the release's own file (the larp zip's bin\xinput1_4.dll).
        string? loaderWarning = null;
        string? loaderHash = null;
        try
        {
            var release = await KeroseneService.FetchLatestAsync();
            var pkg = await KeroseneService.PrepareAsync(release, KeroseneService.Kind.Larp);
            var bundled = Path.Combine(pkg, "bin", "xinput1_4.dll");
            if (File.Exists(bundled))
            {
                using var fs = File.OpenRead(bundled);
                loaderHash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(fs));
            }
        }
        catch (Exception ex) { loaderWarning = $"[Kerosene] Could not read the release loader; xinput1_4.dll is kept: {ex.Message}"; }

        var errors = new List<string>();
        var removed = 0;
        foreach (var dir in mods)
        {
            foreach (var name in new[] { "Kerosene.asi", "ViceHook.dll" })
            {
                var file = Path.Combine(dir, name);
                try { if (File.Exists(file)) { File.Delete(file); removed++; } }
                catch (IOException ex) { errors.Add($"{file}: {ex.Message}"); }
                catch (UnauthorizedAccessException ex) { errors.Add($"{file}: {ex.Message}"); }
            }
        }

        if (loaderHash != null)
        {
            foreach (var t in KeroseneTargets())
            {
                var f = t.Folder();
                if (string.IsNullOrWhiteSpace(f)) continue;
                var loader = Path.Combine(Path.GetDirectoryName(Path.Combine(f, t.Exe)) ?? f, "xinput1_4.dll");
                if (!File.Exists(loader)) continue;
                try
                {
                    using var fs = File.OpenRead(loader);
                    if (!string.Equals(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(fs)), loaderHash, StringComparison.OrdinalIgnoreCase)) continue;
                }
                catch (IOException) { continue; }
                try { File.Delete(loader); removed++; }
                catch (IOException ex) { errors.Add($"{loader}: {ex.Message}"); }
                catch (UnauthorizedAccessException ex) { errors.Add($"{loader}: {ex.Message}"); }
            }
        }

        // Forget the copies that were removed; keep any line that is not one of them.
        try
        {
            var kept = installs.Where(l => { var p = l.Split('|'); return !(p.Length == 4 && mods.Contains(p[3].Trim(), StringComparer.OrdinalIgnoreCase)); }).ToList();
            if (kept.Count == 0) { if (File.Exists(KeroseneService.InstallsFile)) File.Delete(KeroseneService.InstallsFile); }
            else File.WriteAllLines(KeroseneService.InstallsFile, kept);
        }
        catch (IOException ex) { errors.Add($"installs.txt: {ex.Message}"); }

        var summary = $"Removed {removed} file(s). The Kerosene folder (settings, bookmarks, outfits) was kept.";
        if (loaderWarning != null) summary += Environment.NewLine + loaderWarning;
        if (errors.Count > 0) summary += "\r\n\r\nCould not remove:\r\n" + string.Join("\r\n", errors) + "\r\n\r\nClose the game and try again.";
        _keroseneBusy = false;
        KeroseneStatusText.Text = errors.Count == 0 ? "Removed." : "Some files could not be removed.";
        RefreshKerosenePanel();
        LocBox.Show(summary, "Delete Kerosene", MessageBoxButton.OK, errors.Count == 0 ? MessageBoxImage.Information : MessageBoxImage.Warning);
    }

    private async void KeroseneUpdate_Click(object sender, RoutedEventArgs e)
    {
        if (_keroseneBusy) return;
        _keroseneBusy = true;
        KeroseneStatusText.Text = "Downloading the newest Kerosene...";
        RefreshKerosenePanel();
        string dir;
        KeroseneService.Release release;
        try
        {
            release = await KeroseneService.FetchLatestAsync();
            dir = await KeroseneService.PrepareAsync(release, KeroseneService.Kind.Larp);
        }
        catch (Exception ex)
        {
            KeroseneFinished(null);
            LocBox.Show("Could not download Kerosene: " + ex.Message, "Kerosene", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        _keroseneBusy = false;
        KeroseneRun(dir, "update.bat", new[] { "/y", "/nopause" },
            $"Update Kerosene to {release.Tag}", "Running the Kerosene updater...");
    }

#if !AVALONIA
    private void KeroseneLink_RequestNavigate(object sender, System.Windows.Navigation.RequestNavigateEventArgs e)
    {
        try { AmericasLauncher.Services.ExternalLink.Open(e.Uri.AbsoluteUri); }
        catch (System.ComponentModel.Win32Exception) { }
        e.Handled = true;
    }
#endif

    private void KeroseneGitHub_Click(object sender, RoutedEventArgs e)
    {
        try { AmericasLauncher.Services.ExternalLink.Open("https://github.com/ACDevkit/Kerosene"); }
        catch (System.ComponentModel.Win32Exception) { }
    }
}
