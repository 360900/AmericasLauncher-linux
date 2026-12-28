// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using System.Linq;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Threading;
#endif
using AmericasLauncher.Services;

using AmericasLauncher.Models;

namespace AmericasLauncher;

/// <summary>
/// Auto Mod Installer (Mods page): Menyoo DX12. Install asks which runner it is for, downloads the newest release and
/// runs its Install-Menyoo.cmd for that runner's game exe folder, in its own console window (so its questions can be
/// answered). A log window shows the launcher's log with that console's output, and closes when the console closes.
/// Update, Delete and Allow Co-Op run the Update-Menyoo.cmd, Uninstall-Menyoo.cmd and Install-Menyoo.cmd -AllowCoopFirewall.
/// </summary>
public partial class MainWindow
{
    private bool _menyooBusy;

    /// <summary>A runner the mod can be installed into: its game exe (in ExeDir) is what the installer looks for.</summary>
    private sealed record MenyooTarget(BuiltInRunner Runner, Func<string?> ExeDir, string ExeName);

    private List<MenyooTarget> MenyooTargets() =>
    Offered<MenyooTarget>(
    [
        new(BuiltInRunners.Vodka, () => RuntimeVodkaProfile() is { } profile ? VodkaOutputDir(profile) : null, "vodka.exe"),
        new(BuiltInRunners.VodkaRdna, () => RuntimeVodkaRdnaProfile() is { } profile ? VodkaOutputDir(profile) : null, "vodka.exe"),
        new(BuiltInRunners.VodkaContinued, () => RuntimeVodkaContinuedProfile() is { } profile ? VodkaOutputDir(profile) : null, "vodka-continued.exe"),
        new(BuiltInRunners.Kovak, () => RuntimeKovakProfile() is { } profile ? VodkaOutputDir(profile) : null, "kovak.exe"),
        new(BuiltInRunners.Bogdy, () => BogdyPackage.Root, "victory-amd.exe"),
        new(BuiltInRunners.CnfCommunity, () => CnfCommunityFolder is { Length: > 0 } f ? Path.Combine(f, "bin") : null, "larp.exe"),
        new(BuiltInRunners.Lmb, () => LmbService.IsInstalled ? LmbService.EngineDir : null, "larp.exe"),
        new(BuiltInRunners.CnfAmd, () => CnfAmdFolder is { Length: > 0 } f ? Path.Combine(f, "bin") : null, "larp.exe"),
        new(BuiltInRunners.CnfOriginal, () => CnfOriginalFolder is { Length: > 0 } f ? Path.Combine(f, "bin") : null, "larp.exe"),
        new(BuiltInRunners.CnfGimzzy, () => CnfGimzzyFolder is { Length: > 0 } f ? Path.Combine(f, "bin") : null, "larp.exe"),
        new(BuiltInRunners.MiniXs, () => MiniXsService.Dir, "MiniXS.exe"),
        new(BuiltInRunners.Darner, () => _config.DarnerFolder, "darner.exe"),
        new(BuiltInRunners.ReVictory, () => _config.ReVIctoryFolder, "victory.exe"),
        new(BuiltInRunners.Tequila, () => TequilaService.Dir, "tequila.exe"),
    ], target => target.Runner);

    /// <summary>Runners where the given file is present in the runner's folder (the exe folder).</summary>
    private List<(MenyooTarget Target, string Dir)> MenyooWhere(Func<MenyooTarget, string, bool> usable)
    {
        var found = new List<(MenyooTarget, string)>();
        foreach (var r in MenyooTargets())
        {
            var dir = r.ExeDir();
            if (string.IsNullOrWhiteSpace(dir) || !Directory.Exists(dir)) continue;
            if (usable(r, dir)) found.Add((r, dir));
        }
        return found;
    }

    /// <summary>Asks which runner to use. Null when cancelled or when no runner qualifies (the user is told why).</summary>
    private (MenyooTarget Target, string Dir)? MenyooAskRunner(string title, Func<MenyooTarget, string, bool> usable, string noneText) =>
        AskRunnerFromRows(title, "Which runner is Menyoo for?", MenyooWhere(usable), noneText);

    private (MenyooTarget Target, string Dir)? AskRunnerFromRows(string title, string prompt,
        List<(MenyooTarget Target, string Dir)> rows, string noneText)
    {
        if (rows.Count == 0)
        {
            LocBox.Show(noneText, title, MessageBoxButton.OK, MessageBoxImage.Information);
            return null;
        }
        var radios = rows.Select((row, i) => new RadioButton
        {
            Content = $"{row.Target.Runner.Title}   ({row.Dir})",
            GroupName = "MenyooTarget",
            IsChecked = i == 0,
            Margin = new Thickness(0, 0, 0, 8),
            FontSize = 13,
            Foreground = ThemeBrushes.Get("Text.Primary")
        }).ToList();
        var ok = new Button { Content = "Continue", Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(18, 8, 18, 8), IsDefault = true };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        var win = NewDialog(title, 640, 180 + rows.Count * 40);
        (MenyooTarget, string)? chosen = null;
        ok.Click += (_, _) =>
        {
            var idx = radios.FindIndex(r => r.IsChecked == true);
            if (idx >= 0) chosen = rows[idx];
            win.Close();
        };
        var body = new List<UIElement> { Txt(prompt, 14, "Text.Heading") };
        body.AddRange(radios);
        win.Content = DialogLayout(body, ok, cancel);
        win.ShowDialog();
        return chosen;
    }

    /// <summary>
    /// Install: one window with two columns. Left: the runner. Right: the installer's 1 / 2 / 3 mode (Trainer, Online
    /// Co-Op, Both). Null when cancelled or when no runner has its game exe.
    /// </summary>
    private (MenyooTarget Target, string Dir, string Mode)? MenyooAskInstall()
    {
        const string title = "Install Menyoo DX12";
        var rows = MenyooWhere((r, dir) => File.Exists(Path.Combine(dir, r.ExeName)));
        if (rows.Count == 0)
        {
            LocBox.Show("No runner with its game exe was found. Install the runner first, then try again.", title, MessageBoxButton.OK, MessageBoxImage.Information);
            return null;
        }
        var modes = new[]
        {
            ("trainer", "1   Trainer (solo mod menu)"),
            ("online", "2   Online Co-Op (shared world)"),
            ("both", "3   Both (Trainer + Online Co-Op)"),
        };

        var runnerRadios = rows.Select((row, i) => new RadioButton
        {
            Content = row.Target.Runner.Title,
            ToolTip = row.Dir,
            GroupName = "MenyooTarget",
            IsChecked = i == 0,
            Margin = new Thickness(0, 0, 0, 8),
            FontSize = 13,
            Foreground = ThemeBrushes.Get("Text.Primary")
        }).ToList();
        var modeRadios = modes.Select((m, i) => new RadioButton
        {
            Content = m.Item2,
            GroupName = "MenyooMode",
            IsChecked = i == 2,   // Both: the installer's own default
            Margin = new Thickness(0, 0, 0, 8),
            FontSize = 13,
            Foreground = ThemeBrushes.Get("Text.Primary")
        }).ToList();

        var left = new StackPanel();
        left.Children.Add(Txt("Runner", 14, "Text.Heading"));
        left.Children.Add(new Border { Height = 10 });
        foreach (var r in runnerRadios) left.Children.Add(r);

        var right = new StackPanel();
        right.Children.Add(Txt("Install mode", 14, "Text.Heading"));
        right.Children.Add(new Border { Height = 10 });
        foreach (var m in modeRadios) right.Children.Add(m);

        var divider = new Border { Width = 1, Background = ThemeBrushes.Get("Border.Divider"), Margin = new Thickness(20, 0, 20, 0) };
        var columns = new Grid();
        columns.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        columns.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        columns.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        Grid.SetColumn(left, 0);
        Grid.SetColumn(divider, 1);
        Grid.SetColumn(right, 2);
        columns.Children.Add(left);
        columns.Children.Add(divider);
        columns.Children.Add(right);

        var ok = new Button { Content = "Install", Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(18, 8, 18, 8), IsDefault = true };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        var win = NewDialog(title, 760, 150 + Math.Max(rows.Count, modes.Length) * 40);
        (MenyooTarget, string, string)? chosen = null;
        ok.Click += (_, _) =>
        {
            var ri = runnerRadios.FindIndex(r => r.IsChecked == true);
            var mi = modeRadios.FindIndex(r => r.IsChecked == true);
            if (ri >= 0 && mi >= 0) chosen = (rows[ri].Target, rows[ri].Dir, modes[mi].Item1);
            win.Close();
        };
        win.Content = DialogLayout(new UIElement[] { columns }, ok, cancel);
        win.ShowDialog();
        return chosen;
    }

    private static string MenyooQuote(string s) => "'" + s.Replace("'", "''") + "'";

    /// <summary>
    /// Runs a cmd file of the mod in its own console window (visible, so its questions can be answered). The console's
    /// output is written to a transcript, which the log window follows. The log window closes when the console closes.
    /// </summary>
#if !AVALONIA
    private void MenyooRun(string folder, string script, string[] scriptArgs, string title, string status)
    {
        Directory.CreateDirectory(MenyooService.LogDir);
        var log = Path.Combine(MenyooService.LogDir, $"menyoo-{DateTime.Now:yyyyMMdd-HHmmss}.log");
        var argText = string.Join(" ", scriptArgs.Select(MenyooQuote));
        var command = $"Start-Transcript -Path {MenyooQuote(log)} -Force | Out-Null; " +
                      $"& {MenyooQuote(Path.Combine(folder, script))} {argText}; Stop-Transcript | Out-Null";
        var psi = new ProcessStartInfo("powershell.exe") { UseShellExecute = true, WorkingDirectory = folder };
        psi.ArgumentList.Add("-NoProfile");
        psi.ArgumentList.Add("-ExecutionPolicy");
        psi.ArgumentList.Add("Bypass");
        psi.ArgumentList.Add("-Command");
        psi.ArgumentList.Add(command);

        _menyooBusy = true;
        MenyooStatusText.Text = status;
        RefreshMenyooPanel();
        Process proc;
        try { proc = Process.Start(psi)!; }
        catch (Exception ex)
        {
            MenyooFinished(null);
            LocBox.Show("Could not start the Menyoo installer: " + ex.Message, "Menyoo DX12", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        ShowMenyooLog(proc, log, title);
    }
#endif

#if !AVALONIA
    private void ShowMenyooLog(Process proc, string logPath, string title)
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
        var win = NewDialog("Menyoo DX12 log", 840, 480);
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
            if (closed) { MenyooFinished(proc); return; }
            Refresh();
            box.AppendText($"\r\n[Launcher] The Menyoo window was closed (exit code {SafeExitCode(proc)}).\r\n");
            box.ScrollToEnd();
            MenyooFinished(proc);
            win.Close();
        };
        win.Closed += (_, _) => closed = true;
        Refresh();
        timer.Start();
        win.Show();
    }

    private static string SafeExitCode(Process p)
    {
        try { return p.ExitCode.ToString(); } catch (InvalidOperationException) { return "unknown"; }
    }
#endif

    private void MenyooFinished(Process? proc)
    {
        _menyooBusy = false;
        MenyooStatusText.Text = proc == null ? "Could not start the installer." : "Finished.";
        RefreshMenyooPanel();
        SyncPageRunnerStates();
    }

    private void RefreshMenyooPanel()
    {
        if (MenyooInstallButton == null) return;
        var installed = MenyooWhere((r, dir) => File.Exists(Path.Combine(dir, "Uninstall-Menyoo.cmd")))
            .Select(row => row.Target.Runner.Title).ToList();
        MenyooInstallButton.IsEnabled = !_menyooBusy;
        MenyooUpdateButton.IsEnabled = !_menyooBusy && installed.Count > 0;
        MenyooDeleteButton.IsEnabled = !_menyooBusy && installed.Count > 0;
        MenyooCoopButton.IsEnabled = !_menyooBusy;
        MenyooRunnersText.Text = installed.Count == 0
            ? "Not installed for any runner."
            : "Installed for: " + string.Join(", ", installed);
        if (_menyooBusy) MenyooStatusText.Text = "Working...";
    }

#if !AVALONIA
    private void MenyooLink_RequestNavigate(object sender, System.Windows.Navigation.RequestNavigateEventArgs e)
    {
        try { AmericasLauncher.Services.ExternalLink.Open(e.Uri.AbsoluteUri); }
        catch (System.ComponentModel.Win32Exception) { }
        e.Handled = true;
    }
#endif

    private async void MenyooInstall_Click(object sender, RoutedEventArgs e)
    {
        if (_menyooBusy) return;
        var pick = MenyooAskInstall();
        if (pick == null) return;
        var (target, dir, mode) = pick.Value;

        _menyooBusy = true;
        MenyooStatusText.Text = "Downloading the newest Menyoo DX12...";
        RefreshMenyooPanel();
        string scriptDir;
        MenyooService.Release release;
        try
        {
            release = await MenyooService.FetchLatestAsync();
            scriptDir = await MenyooService.PrepareAsync(release);
        }
        catch (Exception ex)
        {
            MenyooFinished(null);
            LocBox.Show("Could not download Menyoo DX12: " + ex.Message, "Menyoo DX12", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        _menyooBusy = false;   // MenyooRun sets it again while the console runs
        MenyooRun(scriptDir, "Install-Menyoo.cmd", new[] { "-GameDir", dir, "-Mode", mode },
            $"Install Menyoo DX12 {release.Tag} ({mode}) for {target.Runner.Title} ({dir})", "Running the Menyoo installer...");
    }

    private void MenyooUpdate_Click(object sender, RoutedEventArgs e)
    {
        if (_menyooBusy) return;
        var pick = MenyooAskRunner("Update Menyoo DX12",
            (r, dir) => File.Exists(Path.Combine(dir, "Update-Menyoo.cmd")),
            "Menyoo DX12 is not installed for any runner. Use Install first.");
        if (pick == null) return;
        var (target, dir) = pick.Value;
        MenyooRun(dir, "Update-Menyoo.cmd", Array.Empty<string>(),
            $"Update Menyoo DX12 for {target.Runner.Title} ({dir})", "Running the Menyoo updater...");
    }

    private void MenyooDelete_Click(object sender, RoutedEventArgs e)
    {
        if (_menyooBusy) return;
        var pick = MenyooAskRunner("Delete Menyoo DX12",
            (r, dir) => File.Exists(Path.Combine(dir, "Uninstall-Menyoo.cmd")),
            "Menyoo DX12 is not installed for any runner.");
        if (pick == null) return;
        var (target, dir) = pick.Value;
        if (LocBox.Show($"Remove Menyoo DX12 from {target.Runner.Title}?", "Delete Menyoo DX12",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        MenyooRun(dir, "Uninstall-Menyoo.cmd", Array.Empty<string>(),
            $"Delete Menyoo DX12 from {target.Runner.Title} ({dir})", "Running the Menyoo uninstaller...");
    }

    /// <summary>Allow Co-Op: the installer's own firewall step, the same as choosing 5 in its menu.</summary>
    private async void MenyooCoop_Click(object sender, RoutedEventArgs e)
    {
        if (_menyooBusy) return;
        _menyooBusy = true;
        MenyooStatusText.Text = "Preparing the Menyoo package...";
        RefreshMenyooPanel();
        string scriptDir;
        MenyooService.Release release;
        try
        {
            release = await MenyooService.FetchLatestAsync();
            scriptDir = await MenyooService.PrepareAsync(release);
        }
        catch (Exception ex)
        {
            MenyooFinished(null);
            LocBox.Show("Could not download Menyoo DX12: " + ex.Message, "Menyoo DX12", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        _menyooBusy = false;
        MenyooRun(scriptDir, "Install-Menyoo.cmd", new[] { "-AllowCoopFirewall" },
            $"Allow Co-Op firewall (Menyoo DX12 {release.Tag})", "Opening the Co-Op firewall rule...");
    }

    private void MenyooGitHub_Click(object sender, RoutedEventArgs e)
    {
        try { AmericasLauncher.Services.ExternalLink.Open("https://github.com/joeplenty/menyoo-dx12"); }
        catch (System.ComponentModel.Win32Exception) { }
    }
}
