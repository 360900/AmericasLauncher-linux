// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
#if !AVALONIA
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
#endif
using AmericasLauncher.Controls;
using AmericasLauncher.Services;
#if !AVALONIA
using Microsoft.Win32;
#endif

namespace AmericasLauncher;

public partial class MainWindow
{
    private void ExportLog(AnsiLogBox log)
    {
        if (log.RunnerKey is not { } key) return;
        // The session may belong to a different runner than the selected card.
        var runnerName = _runnerRegistry.DisplayName(key);
        var snapshot = LogExport.WithHeader(log.Snapshot(), LauncherUpdateService.CurrentVersionString, runnerName);
        var text = LogExport.Preview(snapshot, _config.GameFolder, Paths.Root,
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));

        var win = NewDialog(Localizer.T("Copy or save log"), 740, 490);
        win.MinWidth = 390;
        win.MinHeight = 320;
        var panel = new DockPanel { Margin = new Thickness(18) };
        var note = Txt(Localizer.T("Common paths are hidden. Remove any remaining personal details before sharing."));
        DockPanel.SetDock(note, Dock.Top);
        panel.Children.Add(note);
        var footer = new StackPanel();
        var message = Txt("", 12);
        message.Name = "LogExportStatus";
        message.Margin = new Thickness(0, 8, 0, 0);
        message.TextTrimming = TextTrimming.CharacterEllipsis;
        message.TextWrapping = TextWrapping.NoWrap;
        footer.Children.Add(message);
        var bar = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Right };
        footer.Children.Add(bar);
        DockPanel.SetDock(footer, Dock.Bottom);
        panel.Children.Add(footer);

        var preview = new TextBox
        {
            Name = "LogExportPreview", Text = text, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap,
            FlowDirection = FlowDirection.LeftToRight, FontFamily = new FontFamily("Cascadia Mono, Consolas"),
            FontSize = 12, Padding = new Thickness(10), Background = Themed("Surface.Elevated"),
            Foreground = Themed("Text.Heading"), VerticalContentAlignment = VerticalAlignment.Top,
#if !AVALONIA
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto
#endif
        };
#if AVALONIA
        ScrollViewer.SetVerticalScrollBarVisibility(preview, ScrollBarVisibility.Auto);
#endif
        AutomationProperties.SetName(preview, Localizer.T("Log"));
        panel.Children.Add(preview);
        Button ActionButton(string name, string label)
        {
            var button = new Button
            {
                Name = name, Content = Localizer.T(label), Style = (Style)FindResource("SecondaryButton"),
                Margin = new Thickness(6, 6, 0, 0), Padding = new Thickness(12, 6, 12, 6)
            };
            bar.Children.Add(button);
            return button;
        }
        var copy = ActionButton("LogCopy", "Copy log");
        var save = ActionButton("LogSave", "Save log");
        ActionButton("LogClose", "Close").IsCancel = true;
        void UpdateActions()
        {
            copy.IsEnabled = save.IsEnabled = !string.IsNullOrWhiteSpace(preview.Text);
            message.Text = "";
        }
        preview.TextChanged += (_, _) => UpdateActions();
        UpdateActions();
        copy.Click += (_, _) =>
        {
            try
            {
                Clipboard.SetText(preview.Text);
                message.Text = Localizer.T("Log copied.");
            }
            catch (System.Runtime.InteropServices.ExternalException ex) { message.Text = ex.Message; }
        };
        save.Click += (_, _) =>
        {
            var picker = new SaveFileDialog
            {
                Title = Localizer.T("Save log"), FileName = $"AmericasLauncher-{DateTime.Now:yyyyMMdd-HHmmss}.txt",
                Filter = "TXT|*.txt", DefaultExt = ".txt", OverwritePrompt = false
            };
            if (picker.ShowDialog(win) != true) return;
            try
            {
                LogExport.Save(picker.FileName, preview.Text);
                message.Text = string.Format(Localizer.T("Exported {0}."), Path.GetFileName(picker.FileName));
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException
                or NotSupportedException or ArgumentException)
            {
                message.Text = string.Format(Localizer.T("Export failed: {0}"), ex.Message);
            }
        };
        win.Content = panel;
        win.Loaded += (_, _) => preview.Focus();
        win.ShowDialog();
    }
}
