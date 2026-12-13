// SPDX-License-Identifier: GPL-3.0-only
// Drop a runner's folder (or its .exe) on the window to use the copy already on the PC (MainWindow.Installs.cs).
using System.IO;
using Avalonia.Input;
using Avalonia.Platform.Storage;

namespace AmericasLauncher;

public partial class MainWindow
{
    private void WireFolderDrop()
    {
        DragDrop.SetAllowDrop(this, true);
        AddHandler(DragDrop.DragOverEvent, Window_DragOver);
        AddHandler(DragDrop.DragLeaveEvent, Window_DragLeave);
        AddHandler(DragDrop.DropEvent, Window_Drop);
    }

    private static string? DroppedFolder(DragEventArgs e)
    {
        if (e.DataTransfer.TryGetFiles() is not { Length: 1 } items || items[0].TryGetLocalPath() is not { } path) return null;
        return Directory.Exists(path) ? path
            : path.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ? Path.GetDirectoryName(path) : null;
    }

    private void Window_DragOver(object? sender, DragEventArgs e)
    {
        var folder = DroppedFolder(e);
        e.DragEffects = folder == null || InstallsBusy ? DragDropEffects.None : DragDropEffects.Link;
        e.Handled = true;
        DropOverlay.IsVisible = e.DragEffects != DragDropEffects.None;
    }

    private void Window_DragLeave(object? sender, DragEventArgs e) => DropOverlay.IsVisible = false;

    private void Window_Drop(object? sender, DragEventArgs e)
    {
        DropOverlay.IsVisible = false;
        if (DroppedFolder(e) is not { } folder) return;
        e.Handled = true;
        // Let the drag finish before any message opens.
        Dispatcher.BeginInvoke(() => _ = OfferFolder(folder));
    }
}
