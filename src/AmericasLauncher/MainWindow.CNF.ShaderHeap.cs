// SPDX-License-Identifier: GPL-2.0-only
using System.Collections.Concurrent;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Controls;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

public partial class MainWindow
{
    private bool _applyingShaderHeap;

    private void AddShaderHeap(LarpCitySettingsTabs tabs)
    {
        var bin = Path.Combine(CnfFolderPath, "bin");
        var exe = Path.Combine(bin, "larp.exe");
        // The NVIDIA driver profile is Windows-only: larp.exe reads it through Windows.
        if (OperatingSystem.IsLinux() || !File.Exists(exe)) return;
        var (row, caption) = CnfLabel(tabs.For("shader_heap"), "NVIDIA shader heap",
            "Changes the NVIDIA driver profile for larp.exe. Windows asks for administrator access when you apply a change.");
        var status = new TextBlock { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 4) };
        status.SetResourceReference(TextBlock.ForegroundProperty, "Text.Secondary");
        var scope = new TextBlock { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 4) };
        scope.SetResourceReference(TextBlock.ForegroundProperty, "Text.Primary");
        var picker = new ComboBox { MinWidth = 110 };
        LabelCnfInput(picker, caption);
        if (TryFindResource("ModernComboBox") is Style style) picker.Style = style;
        foreach (var mb in new[] { 1024, 2048 })
            picker.Items.Add(new ComboBoxItem { Tag = mb, Content = $"{mb} MiB" });
        var apply = new Button { Content = "Apply", Margin = new Thickness(6, 0, 0, 0) };
        NameCnfButton(apply, caption);
        var line = new DockPanel { IsEnabled = false };
        DockPanel.SetDock(apply, Dock.Right);
        line.Children.Add(apply);
        line.Children.Add(picker);
        row.Children.Add(status);
        row.Children.Add(scope);
        row.Children.Add(line);

        LarpCityShaderHeap? current = null;
        bool reading = false;
        async Task ReadAsync()
        {
            if (reading) return;
            reading = true;
            line.IsEnabled = false;
            current = null;
            scope.Text = "";
            status.Text = "Reading NVIDIA driver profile...";
            try
            {
                using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
                var lines = new ConcurrentQueue<string>();
                var code = await ProcessRunner.RunAsync(exe, "nv-profile", bin, lines.Enqueue, timeout.Token);
                var reports = lines.Where(s => s.StartsWith("larp.exe:", StringComparison.OrdinalIgnoreCase)).Take(2).ToArray();
                var report = reports.Length == 1 ? reports[0] : null;
                current = code == 0 && report != null ? LarpCityShaderHeap.Parse(report) : null;
                if (current == null)
                {
                    status.Text = "NVIDIA shader heap unavailable.";
                    status.ToolTip = string.Join(Environment.NewLine, lines);
                    return;
                }
                scope.Text = current.ApplyScope;
                status.ToolTip = report;
                status.Text = current.SizeMiB is int mb ? $"Current: {mb} MiB" : "Current: driver default (512 MiB)";
                picker.SelectedItem = picker.Items.Cast<ComboBoxItem>().FirstOrDefault(item => Equals(item.Tag, current.SizeMiB));
                apply.IsEnabled = false;
                line.IsEnabled = true;
            }
            catch (OperationCanceledException) { status.Text = "NVIDIA profile query timed out."; }
            catch (Win32Exception ex) { status.Text = ex.Message; }
            catch (IOException ex) { status.Text = ex.Message; }
            finally { reading = false; }
        }

        picker.SelectionChanged += (_, _) => apply.IsEnabled = current != null && picker.SelectedItem is ComboBoxItem { Tag: int mb } && mb != current.SizeMiB;
        row.Loaded += async (_, _) => await ReadAsync();
        apply.Click += async (_, _) =>
        {
            if (_applyingShaderHeap || current == null || picker.SelectedItem is not ComboBoxItem { Tag: int size } || size == current.SizeMiB) return;
            var displayed = current;
            _applyingShaderHeap = true;
            try
            {
                await ReadAsync();
                if (current == null) return;
                if (current != displayed)
                {
                    status.Text += " The driver settings changed. Review the profile and select a size again.";
                    return;
                }
                line.IsEnabled = false;
                var start = new ProcessStartInfo(exe) { WorkingDirectory = bin, UseShellExecute = true, Verb = "runas" };
                start.ArgumentList.Add("nv-profile");
                start.ArgumentList.Add("--mb");
                start.ArgumentList.Add(size.ToString(System.Globalization.CultureInfo.InvariantCulture));
                using var process = Process.Start(start) ?? throw new InvalidOperationException("Could not start LarpCity.");
                await process.WaitForExitAsync();
                await ReadAsync();
                if (process.ExitCode != 0) status.Text += $" (command failed, exit {process.ExitCode})";
                else if (current?.SizeMiB == size) status.Text += " — applies on next game start.";
            }
            catch (Win32Exception ex) when (ex.NativeErrorCode == 1223) { await ReadAsync(); }
            catch (Exception ex) { status.Text = ex.Message; line.IsEnabled = current != null; }
            finally { _applyingShaderHeap = false; }
        };
    }
}
