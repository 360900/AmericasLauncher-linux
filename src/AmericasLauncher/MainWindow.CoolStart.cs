// SPDX-License-Identifier: GPL-2.0-only
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher;

public partial class MainWindow
{
    private async void CoolStart_Click(object sender, RoutedEventArgs e)
    {
        if (!CanResetStorage()) return;
        try
        {
            var targets = _storage.PlanReset();
            if (targets.Count == 0)
            {
                LocBox.Show("No default builds or caches to remove. Custom folders are kept.", "Cool Start",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (!ConfirmCoolStart(targets.Select(t => t.Folder)) || !CanResetStorage()) return;
            _storageDeleting = true;
            IsEnabled = false;
            try
            {
                foreach (var target in targets)
                {
                    if (!await _storage.ResetAsync(target)) continue;
                    _configService.Save(_config);
                }
            }
            finally
            {
                _storageDeleting = false;
                IsEnabled = true;
                RefreshLocationBars();
                RefreshCnfPaths();
                UpdateCnfState();
                UpdateFoxHoundState();
                LoadLaunchOptionsEditor();
                _ = RefreshStorageAsync();
                _ = CheckAllRunnersHealthAsync();
                _ = RefreshVersionAsync();
            }
            LocBox.Show("Cool Start finished. Your save exports, data, mods and custom folders were kept.",
                "Cool Start", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            LocBox.Show("Cool Start failed: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private bool CanResetStorage()
    {
        if (IsEnabled && !LauncherBusy) return true;
        LocBox.Show("Wait for the current operation or game to finish before resetting storage.",
            "Cool Start", MessageBoxButton.OK, MessageBoxImage.Information);
        return false;
    }

    private bool ConfirmCoolStart(IEnumerable<string> targets)
    {
        var win = NewDialog("Cool Start", 560, 390);
        win.SizeToContent = SizeToContent.Height;
        win.ResizeMode = ResizeMode.NoResize;
        var remove = new Button { Content = "Delete", Style = (Style)FindResource("QuietDangerButton"),
            Padding = new Thickness(18, 8, 18, 8), Margin = new Thickness(0, 0, 8, 0) };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"),
            Padding = new Thickness(18, 8, 18, 8), IsDefault = true, IsCancel = true };
        remove.Click += (_, _) => win.DialogResult = true;
        var paths = Txt(string.Join("\n\n", targets), 12, "Text.Secondary");
        paths.FlowDirection = FlowDirection.LeftToRight;
        win.Content = DialogLayout(new UIElement[]
        {
            Txt("Remove the builds and caches listed below?", 15, "Text.Heading"),
            Txt("This deletes files in these folders except data, saves and mods. Your local save exports, custom folders and game files are kept."),
            new ScrollViewer { Content = paths, MaxHeight = 220, VerticalScrollBarVisibility = ScrollBarVisibility.Auto }
        }, remove, cancel);
        win.Loaded += (_, _) => cancel.Focus();
        return win.ShowDialog() == true;
    }
}
