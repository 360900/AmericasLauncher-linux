// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher;

// Linux-only MainWindow parts: the window chrome WPF's WindowChrome gives, and WPF event semantics.
public partial class MainWindow
{
    private void TitleBar_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed && e.ClickCount == 1) BeginMoveDrag(e);
    }

    private void TitleBar_DoubleTapped(object? sender, TappedEventArgs e) =>
        WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;

    private void ResizeGrip_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (WindowState == WindowState.Normal && sender is Control { Tag: string edge } && e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            BeginResizeDrag(Enum.Parse<WindowEdge>(edge), e);
    }

    // WPF's Checked: Avalonia also raises this on uncheck, and before the group unchecks the previous page.
    private void Nav_IsCheckedChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is RadioButton { IsChecked: true } b)
            Dispatcher.UIThread.Post(() => { if (b.IsChecked == true) Nav_Checked(b, e); }, DispatcherPriority.Send);
    }

    // The Game Folder / Game Exe boxes take a typed or pasted path too, for when no file chooser opens.
    private void GamePathBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) { GamePathBox_Commit(sender, e); e.Handled = true; }
        else if (e.Key == Key.Escape && sender is TextBox box)
        {
            box.Text = box == GameFolderBox ? _config.GameFolder : _config.GameExe;
            e.Handled = true;
        }
    }

    private void GamePathBox_Commit(object? sender, RoutedEventArgs e)
    {
        if (sender is not TextBox box) return;
        var isFolder = box == GameFolderBox;
        var current = isFolder ? _config.GameFolder : _config.GameExe;
        var text = (box.Text ?? "").Trim().Trim('"', '\'');
        if (text.StartsWith("file://", StringComparison.Ordinal)) text = Uri.UnescapeDataString(new Uri(text).LocalPath);
        if (text == "~" || text.StartsWith("~/", StringComparison.Ordinal))
            text = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + text[1..];
        if (text.Length > 0) text = Path.GetFullPath(text);
        if (isFolder && text.Length > 1) text = text.TrimEnd('/');
        if (text == current) { box.Text = current; return; }

        if (text.Length > 0 && !(isFolder ? Directory.Exists(text) : File.Exists(text)))
        {
            LocBox.Show(string.Format(Localizer.T(isFolder ? "The game folder does not exist: {0}" : "The game exe does not exist: {0}"), text),
                "Settings", MessageBoxButton.OK, MessageBoxImage.Warning);
            box.Text = current;
            return;
        }

        if (isFolder) _config.GameFolder = text;
        else
        {
            _config.GameExe = text;
            // Same convenience as the picker: no folder yet, use the exe's folder.
            if (text.Length > 0 && string.IsNullOrWhiteSpace(_config.GameFolder))
                GameFolderBox.Text = _config.GameFolder = Path.GetDirectoryName(text) ?? "";
        }
        box.Text = text;
        _configService.Save(_config);
        UpdateMissingPathsBanner();
    }

    // No WindowChrome overhang to pad when maximized.
    protected override void OnStateChanged()
    {
        RootGrid.Margin = default;
        ResizeGrips.IsVisible = WindowState == WindowState.Normal;
    }
}
