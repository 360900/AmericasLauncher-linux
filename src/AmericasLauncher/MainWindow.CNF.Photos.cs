// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
#if !AVALONIA
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;
#if !AVALONIA
using Microsoft.Win32;
#endif

namespace AmericasLauncher;

public partial class MainWindow
{
    private void CnfPhotos_Click(object sender, RoutedEventArgs e)
    {
        CnfGearMenu.IsOpen = false;
        if (CnfActive != CnfRunner.Community) return;
        var folder = Path.Combine(CnfCommunityFolder, "data", "7952987A", "storage");
        var win = NewDialog("LarpCity · " + Localizer.T("Phone photos"), 760, 560);
        win.MinWidth = 480;
        win.MinHeight = 380;
        using var lifetime = new CancellationTokenSource();
        var token = lifetime.Token;
        win.Closed += (_, _) => lifetime.Cancel();

        var layout = new DockPanel { Margin = new Thickness(18) };
        var path = Txt("", 12);
        path.FlowDirection = FlowDirection.LeftToRight;
        path.TextWrapping = TextWrapping.NoWrap;
        path.TextTrimming = TextTrimming.CharacterEllipsis;
        DockPanel.SetDock(path, Dock.Top);
        layout.Children.Add(path);

        var actions = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Right };
        Button ActionButton(string name, string caption)
        {
            var button = new Button
            {
                Name = name, Content = Localizer.T(caption), Style = (Style)FindResource("SecondaryButton"),
                Padding = new Thickness(12, 6, 12, 6), Margin = new Thickness(6, 6, 0, 0)
            };
            actions.Children.Add(button);
            return button;
        }
        var choose = ActionButton("PhotoFolder", "Choose folder");
        var refresh = ActionButton("PhotoRefresh", "Refresh");
        var export = ActionButton("PhotoExport", "Export PNG");
        export.IsEnabled = false;
        var close = ActionButton("PhotoClose", "Close");
        close.IsCancel = true;
        DockPanel.SetDock(actions, Dock.Bottom);
        layout.Children.Add(actions);

        var status = Txt("", 13, "Text.Heading");
        status.Name = "PhotoStatus";
        status.Margin = new Thickness(0, 10, 0, 0);
        DockPanel.SetDock(status, Dock.Bottom);
        layout.Children.Add(status);

        var slots = new ListBox
        {
            Name = "PhotoSlots", Width = 170, Margin = new Thickness(0, 0, 12, 0),
            FlowDirection = FlowDirection.LeftToRight, Background = Themed("Surface.Card"),
            Foreground = Themed("Text.Heading"), BorderBrush = Themed("Border.Subtle")
        };
        AutomationProperties.SetName(slots, Localizer.T("Phone photos"));
        DockPanel.SetDock(slots, Dock.Left);
        layout.Children.Add(slots);
        var image = new Image { Name = "PhotoPreview", Stretch = Stretch.Uniform };
        layout.Children.Add(image);
        win.Content = layout;

        // Invalidate an outstanding decode even when Refresh selects the same name.
        int generation = 0;
        var decode = new SemaphoreSlim(1, 1);
        void ClearPreview()
        {
            generation++;
            export.IsEnabled = false;
            image.Source = null;
            status.FlowDirection = win.FlowDirection;
            status.Text = Localizer.T("Loading...");
        }

        async Task ShowPhotoAsync()
        {
            ClearPreview();
            if (slots.SelectedItem is not string name) return;
            var current = generation;
            var selectedFolder = folder;
            try
            {
                // Scrolling quickly through a large list must not allocate one full bitmap per keypress.
                await decode.WaitAsync(token);
                BitmapSource preview;
                try
                {
                    if (current != generation) return;
                    preview = await Task.Run(() => LarpPhotos.Preview(selectedFolder, name, token), token);
                }
                finally { decode.Release(); }
                if (current != generation || token.IsCancellationRequested) return;
                image.Source = preview;
                status.FlowDirection = FlowDirection.LeftToRight;
#if AVALONIA
                status.Text = $"{slots.SelectedIndex + 1} / {slots.Items.Count}   ·   {preview.PixelSize.Width} × {preview.PixelSize.Height}";
#else
                status.Text = $"{slots.SelectedIndex + 1} / {slots.Items.Count}   ·   {preview.PixelWidth} × {preview.PixelHeight}";
#endif
                export.IsEnabled = true;
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested) { }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException
                or ArgumentException or NotSupportedException)
            {
                if (current == generation) status.Text = Localizer.T("Cannot read this photo. Try another file or refresh.");
            }
        }

        async Task ReloadAsync()
        {
            if (!refresh.IsEnabled) return;
            var selected = slots.SelectedItem as string;
            choose.IsEnabled = refresh.IsEnabled = false;
            slots.ItemsSource = null;
            ClearPreview();
            path.ToolTip = path.Text = folder;
            try
            {
                var names = await Task.Run(() => LarpPhotos.List(folder, token), token);
                if (token.IsCancellationRequested) return;
                slots.ItemsSource = names;
                if (names.Length == 0) status.Text = Localizer.T("No phone photos found. Choose the game's storage folder.");
                else slots.SelectedItem = names.FirstOrDefault(n => n == selected) ?? names[0];
            }
            catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
            {
                status.Text = Localizer.T("No phone photos found. Choose the game's storage folder.");
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested) { }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException
                or ArgumentException or NotSupportedException)
            {
                status.Text = Localizer.T("Cannot read this folder. Choose the game's storage folder.");
            }
            finally { choose.IsEnabled = refresh.IsEnabled = true; }
        }

        slots.SelectionChanged += async (_, _) => await ShowPhotoAsync();
        refresh.Click += async (_, _) => await ReloadAsync();
        choose.Click += async (_, _) =>
        {
            var picker = new OpenFolderDialog { Title = Localizer.T("Choose folder") };
            if (Directory.Exists(folder)) picker.InitialDirectory = folder;
            if (picker.ShowDialog(win) != true) return;
            folder = picker.FolderName;
            await ReloadAsync();
        };
        export.Click += async (_, _) =>
        {
            if (slots.SelectedItem is not string name || image.Source is not BitmapSource preview) return;
            var save = new SaveFileDialog
            {
                Title = Localizer.T("Export PNG"), FileName = name + ".png", Filter = "PNG|*.png",
                DefaultExt = ".png", OverwritePrompt = false
            };
            if (save.ShowDialog(win) != true) return;
            var destination = save.FileName;
            var current = generation;
            export.IsEnabled = false;
            status.FlowDirection = win.FlowDirection;
            status.Text = Localizer.T("Working...");
            try
            {
                await Task.Run(() => LarpPhotos.ExportPng(preview, destination));
                if (current == generation) status.Text = string.Format(Localizer.T("Exported {0}."), Path.GetFileName(destination));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException
                or ArgumentException or NotSupportedException or System.Runtime.InteropServices.COMException)
            {
                if (current == generation) status.Text = Localizer.T("Could not export. Choose a new PNG file name.");
            }
            finally { if (current == generation) export.IsEnabled = true; }
        };
        win.ContentRendered += async (_, _) => await ReloadAsync();
        win.ShowDialog();
    }
}
