// SPDX-License-Identifier: GPL-3.0-only
using System.ComponentModel;
using System.IO;
#if !AVALONIA
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
#endif
#if AVALONIA
using Polyline = Avalonia.Controls.Shapes.Polyline;
using PointCollection = System.Collections.Generic.List<Avalonia.Point>;
#endif
using AmericasLauncher.Services;
using Microsoft.Win32;
using Path = System.IO.Path;

namespace AmericasLauncher;

public partial class MainWindow
{
    // Kept only while the launcher is open so another runner can be started between A and B.
    private readonly FrameReport?[] _frameReports = new FrameReport?[2];
    private readonly string[] _frameLabels = ["", ""];

    private List<FrameCapture.Target> FrameTargets()
    {
        var targets = new List<FrameCapture.Target>();
        foreach (var (key, run) in _playRuns)
        {
            var (path, version) = key switch
            {
                "nvidia" => (NvidiaExe, _config.NvidiaTag),
                "revictory" => (ReVIctoryExe, _config.ReVIctoryTag),
                "minixs" => (MiniXsService.Exe, ""),
                "cnf:community" => (CnfCommunityFolder, _config.CnfCommunityTag),
                "cnf:amd" => (CnfAmdFolder, _config.CnfAmdTag),
                "cnf:gimzzy" => (CnfGimzzyFolder, _config.CnfGimzzyTag),
                "cnf:original" => (CnfOriginalFolder, _config.CnfTag),
                _ when _launchProfile?.Id == key =>
                    (RunnerService.ExePath(_launchProfile), _config.InstalledVersions.GetValueOrDefault(key, "")),
                _ => ("", "")
            };
            if (string.IsNullOrWhiteSpace(path)) continue;
            if (key.StartsWith("cnf:", StringComparison.Ordinal)) path = Path.Combine(path, "bin", "larp.exe");
            targets.AddRange(FrameCapture.Find($"{run.Name} {version}".Trim(), path));
        }
        return targets.DistinctBy(t => t.Pid).ToList();
    }

    private void MeasurePerformance_Click(object sender, RoutedEventArgs e)
    {
        var win = NewDialog(Localizer.T("Measure performance"), 780, 590);
        win.MinWidth = 520;
        win.MinHeight = 420;
        var layout = new DockPanel { Margin = new Thickness(18) };
        var panel = new StackPanel();
        var body = new ScrollViewer { Content = panel, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        var bottom = new StackPanel();
        DockPanel.SetDock(bottom, Dock.Bottom);
        layout.Children.Add(bottom);
        layout.Children.Add(body);
        win.Content = layout;
        var status = Txt("", 13);
        status.Name = "MeasureStatus";
        status.Margin = new Thickness(0, 8, 0, 0);
        var footer = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Right };
        bottom.Children.Add(status);
        bottom.Children.Add(footer);
        var title = "Measure performance";
        Button ActionButton(Panel parent, string name, string text)
        {
            var button = new Button
            {
                Name = name, Content = Localizer.T(text), Style = (Style)FindResource("SecondaryButton"),
                Padding = new Thickness(11, 6, 11, 6), Margin = new Thickness(0, 6, 6, 0)
            };
            parent.Children.Add(button);
            return button;
        }
        var copy = ActionButton(footer, "MeasureCopy", "Copy report");
        var save = ActionButton(footer, "MeasureSave", "Export JSON");
        var clear = ActionButton(footer, "MeasureClear", "Clear results");
        var cancel = ActionButton(footer, "MeasureCancel", "Cancel");
        var close = ActionButton(footer, "MeasureClose", "Close");
        close.IsCancel = true;
        panel.Children.Add(Txt(Localizer.T(OperatingSystem.IsLinux()
            ? "Use the same route and settings. FPS is based on frame times."
            : "Use the same route and settings. FPS is based on PresentMon intervals.")));
        var tools = new WrapPanel { Margin = new Thickness(0, 0, 0, 10) };
        var noGame = Txt(Localizer.T("Start a game or import a PresentMon CSV."), 13, "Text.Heading");
        noGame.Name = "MeasureNoGame";
        noGame.MaxWidth = 330;
        noGame.Margin = new Thickness(0, 6, 12, 0);
        noGame.VerticalAlignment = VerticalAlignment.Center;
        tools.Children.Add(noGame);
        var games = new ComboBox { Name = "MeasureGame", Width = 260, Margin = new Thickness(0, 6, 8, 0) };
        AutomationProperties.SetName(games, Localizer.T("Game"));
        tools.Children.Add(games);
        var duration = new ComboBox
        {
            Name = "MeasureSeconds", Width = 100, ItemsSource = new[] { 10, 30, 60, 120, 300, 600 }, SelectedIndex = 2,
#if AVALONIA
            Margin = new Thickness(0, 6, 8, 0), FlowDirection = FlowDirection.LeftToRight
#else
            ItemStringFormat = "{0} s", Margin = new Thickness(0, 6, 8, 0), FlowDirection = FlowDirection.LeftToRight
#endif
        };
        AutomationProperties.SetName(duration, Localizer.T("Duration (s)"));
        tools.Children.Add(duration);
        var refresh = ActionButton(tools, "MeasureRefresh", "Refresh");
        panel.Children.Add(tools);

        var grid = new Grid();
        for (int i = 0; i < 3; i++) grid.ColumnDefinitions.Add(new ColumnDefinition());
        panel.Children.Add(grid);
        void Cell(int row, int column, FrameworkElement child)
        {
            while (grid.RowDefinitions.Count <= row) grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            Grid.SetRow(child, row);
            Grid.SetColumn(child, column);
            grid.Children.Add(child);
        }
        string Low(string percent) => string.Format(Localizer.T("Slowest {0} · FPS"), percent);
        var rows = new[] { "Average FPS", Low("1%"), Low("0.1%"), "P50 / P95 / P99 · ms",
            "> 100 / 250 / 500 ms", "Duration (s)", "Frame count", "Swap chains" };
        for (int i = 0; i < rows.Length; i++)
        {
            var caption = Txt(Localizer.T(rows[i]));
            caption.VerticalAlignment = VerticalAlignment.Center;
            if (i is 3 or 4) caption.FlowDirection = FlowDirection.LeftToRight;
            Cell(i + 2, 0, caption);
        }
        var values = new TextBlock[2, rows.Length];
        var labels = new TextBox[2];
        var plots = new Polyline[2];
        var record = new Button[2];
        var axis = Txt("", 12);
        axis.FlowDirection = FlowDirection.LeftToRight;
        Cell(rows.Length + 2, 0, axis);
        CancellationTokenSource? operation = null;
        bool closing = false;

        void Render()
        {
            var busy = operation != null;
            var hasData = _frameReports.Any(r => r != null);
            copy.IsEnabled = save.IsEnabled = clear.IsEnabled = !busy && hasData;
            cancel.Visibility = busy ? Visibility.Visible : Visibility.Collapsed;
            panel.IsEnabled = !busy;
            double max = Math.Max(1, _frameReports.Max(r => r?.MaxMs ?? 0));
            axis.Text = hasData ? $"0 – {max:F1} ms" : "";
            for (int slot = 0; slot < 2; slot++)
            {
                record[slot].IsEnabled = games.SelectedItem != null;
                var r = _frameReports[slot];
                string[] cells = r == null ? [] :
                    [r.AverageFps.ToString("F2"), r.Low1Fps?.ToString("F2") ?? "—", r.Low01Fps?.ToString("F2") ?? "—",
                    $"{r.MedianMs:F1} / {r.P95Ms:F1} / {r.P99Ms:F1}", $"{r.Over100Ms} / {r.Over250Ms} / {r.Over500Ms}",
                    r.Seconds.ToString("F1"), r.Intervals.ToString(), r.SwapChains.ToString()];
                for (int row = 0; row < rows.Length; row++)
                    values[slot, row].Text = r == null ? "—" : cells[row];
                var points = new PointCollection();
                if (r != null)
                    for (int i = 0; i < r.PeakFrameTimes.Length; i++)
                        points.Add(new Point(i * 200d / (r.PeakFrameTimes.Length - 1), 60 - r.PeakFrameTimes[i] / max * 58));
                plots[slot].Points = points;
            }
        }

        void RefreshGames()
        {
#if AVALONIA
            noGame.Text = Localizer.T("Turn on MangoHud in Settings, press Left Shift + F2 in the game to start and stop logging, then import the log here.");
            noGame.IsVisible = true;
            games.IsVisible = duration.IsVisible = refresh.IsVisible = false;
            foreach (var button in record) button.IsVisible = false;
            status.Text = _frameReports.Any(r => r != null) ? Localizer.T("Reports include measurements only.") : "";
            Render();
        }

        void RefreshGamesOnWindows()
        {
#endif
            games.ItemsSource = FrameTargets();
            games.SelectedIndex = games.Items.Count == 0 ? -1 : 0;
            noGame.Visibility = games.Items.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            games.Visibility = duration.Visibility = games.Items.Count == 0 ? Visibility.Collapsed : Visibility.Visible;
            status.Text = _frameReports.Any(r => r != null) ? Localizer.T("Reports include measurements only.") : "";
            Render();
        }

        async Task MeasureAsync(int slot, string? csv)
        {
            if (operation != null) return;
            var target = games.SelectedItem as FrameCapture.Target;
            string tool = "";
            if (csv == null)
            {
                if (target == null) return;
                var picker = new OpenFileDialog { Title = "PresentMon", Filter = "PresentMon|PresentMon*.exe" };
                if (picker.ShowDialog(win) != true) return;
                tool = picker.FileName;
                var question = Localizer.T("Run this PresentMon console? Capture starts after 5 seconds.");
                if (LocBox.Show(win, $"{question}\n\n{tool}\n{target}", title, MessageBoxButton.YesNo,
                    MessageBoxImage.Question) != MessageBoxResult.Yes) return;
                if (!FrameTargets().Contains(target)) { RefreshGames(); return; }
            }

            using var active = new CancellationTokenSource();
            operation = active;
            status.Text = Localizer.T("Working...");
            Render();
            try
            {
                var report = csv == null
                    ? await FrameCapture.RunAsync(tool, target!, (int)duration.SelectedItem, active.Token)
                    : await Task.Run(() => FrameReport.ReadFile(csv, active.Token), active.Token);
                active.Token.ThrowIfCancellationRequested();
                _frameReports[slot] = report;
                labels[slot].Text = csv == null ? target!.Label : Path.GetFileNameWithoutExtension(csv);
                status.Text = Localizer.T("Reports include measurements only.");
            }
            catch (OperationCanceledException) when (active.IsCancellationRequested) { status.Text = ""; }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException
                or ArgumentException or NotSupportedException or Win32Exception or InvalidOperationException or OperationCanceledException)
            {
                status.Text = Localizer.T(csv == null ? "Capture failed. Check the game and PresentMon."
                    : "Choose a CSV for one process with MsBetweenPresents.");
            }
            finally
            {
                operation = null;
                Render();
                if (closing) win.Close();
            }
        }

        void AddRun(int slot, string tag)
        {
            int col = slot + 1;
            var name = new TextBox { Name = "MeasureLabel" + tag, Text = _frameLabels[slot], MaxLength = 100,
                Margin = new Thickness(0, 0, 8, 0), Padding = new Thickness(6, 4, 6, 4) };
            AutomationProperties.SetName(name, tag);
            labels[slot] = name;
            name.TextChanged += (_, _) => _frameLabels[slot] = name.Text;
            var header = new DockPanel();
            var id = Txt(tag, 16, "Text.Heading");
            id.Margin = new Thickness(0, 4, 8, 0);
            header.Children.Add(id);
            header.Children.Add(name);
            Cell(0, col, header);
            var actions = new WrapPanel { Margin = new Thickness(0, 0, 0, 12) };
            var import = ActionButton(actions, "MeasureImport" + tag, "Import CSV");
            import.Click += async (_, _) =>
            {
                var open = new OpenFileDialog { Title = Localizer.T("Import CSV"), Filter = "CSV|*.csv" };
#if AVALONIA
                if (Directory.Exists(MangoHudLogs)) open.InitialDirectory = MangoHudLogs;
#endif
                if (open.ShowDialog(win) == true) await MeasureAsync(slot, open.FileName);
            };
#if AVALONIA
            DragDrop.SetAllowDrop(import, true);
            import.AddHandler(DragDrop.DropEvent, async (_, args) =>
            {
                if (args.DataTransfer.TryGetFiles() is [var file] && file.Path.LocalPath is var path &&
                    Path.GetExtension(path).Equals(".csv", StringComparison.OrdinalIgnoreCase))
                {
                    args.Handled = true;
                    await MeasureAsync(slot, path);
                }
            });
#else
            import.AllowDrop = true;
            import.Drop += async (_, args) =>
            {
                if (args.Data.GetData(DataFormats.FileDrop) is string[] { Length: 1 } files &&
                    Path.GetExtension(files[0]).Equals(".csv", StringComparison.OrdinalIgnoreCase))
                {
                    args.Handled = true;
                    await MeasureAsync(slot, files[0]);
                }
            };
#endif
            record[slot] = ActionButton(actions, "MeasureRecord" + tag, "Record run");
            record[slot].Click += async (_, _) => await MeasureAsync(slot, null);
            Cell(1, col, actions);
            for (int i = 0; i < rows.Length; i++)
            {
                var value = Txt("", i == 0 ? 16 : 13, i == 0 ? "Accent.Light" : "Text.Heading");
                value.Name = $"Frame{tag}{i}";
                value.FlowDirection = FlowDirection.LeftToRight;
                AutomationProperties.SetName(value, $"{tag} {Localizer.T(rows[i])}");
                values[slot, i] = value;
                Cell(i + 2, col, value);
            }
            var plot = new Polyline { StrokeThickness = 2, Stroke = Themed(slot == 0 ? "Accent.Light" : "Status.Attention") };
            plots[slot] = plot;
            var canvas = new Canvas { Width = 200, Height = 62, Background = Themed("Surface.Card"),
                FlowDirection = FlowDirection.LeftToRight, Children = { plot } };
            Cell(rows.Length + 2, col, new Viewbox { Child = canvas, Stretch = Stretch.Fill, Height = 64,
                Margin = new Thickness(0, 0, 10, 0) });
        }
        AddRun(0, "A");
        AddRun(1, "B");
        refresh.Click += (_, _) => RefreshGames();
        clear.Click += (_, _) =>
        {
            Array.Clear(_frameReports);
            foreach (var label in labels) label.Clear();
            RefreshGames();
        };
        string Json() => FrameReport.Export(_frameReports[0], _frameReports[1]);
        copy.Click += (_, _) =>
        {
            try { Clipboard.SetText(Json()); status.Text = Localizer.T("Report copied."); }
            catch (System.Runtime.InteropServices.ExternalException ex) { status.Text = ex.Message; }
        };
        save.Click += (_, _) =>
        {
            var dialog = new SaveFileDialog { Title = Localizer.T("Export JSON"), FileName = "performance.json",
                DefaultExt = ".json", Filter = "JSON|*.json", OverwritePrompt = false };
            if (dialog.ShowDialog(win) != true) return;
            try
            {
                using var output = new FileStream(dialog.FileName, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                using var writer = new StreamWriter(output);
                writer.Write(Json());
                status.Text = string.Format(Localizer.T("Exported {0}."), Path.GetFileName(dialog.FileName));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
            { status.Text = string.Format(Localizer.T("Export failed: {0}"), ex.Message); }
        };
        cancel.Click += (_, _) => operation?.Cancel();
        win.Closing += (_, args) =>
        {
            if (operation == null) return;
            args.Cancel = true;
            closing = true;
            operation.Cancel();
        };
        win.Loaded += (_, _) => RefreshGames();
        win.ShowDialog();
    }
}
