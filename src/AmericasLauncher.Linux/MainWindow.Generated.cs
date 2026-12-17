// Generated with the AXAML from the Windows XAML.
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace AmericasLauncher;

public partial class MainWindow
{
    private void LimitStartupChecks_Changed_CheckedChanged(object? sender, RoutedEventArgs e) => LimitStartupChecks_Changed(sender, e);
    private void StartMaximized_Changed_CheckedChanged(object? sender, RoutedEventArgs e) => StartMaximized_Changed(sender, e);
    private void SteamShowGameName_Changed_CheckedChanged(object? sender, RoutedEventArgs e) => SteamShowGameName_Changed(sender, e);
    private void AutoUpdate_Changed_CheckedChanged(object? sender, RoutedEventArgs e) => AutoUpdate_Changed(sender, e);
    private void ControllerNav_Changed_CheckedChanged(object? sender, RoutedEventArgs e) => ControllerNav_Changed(sender, e);
    private void DiscordRpcShowBuild_Changed_CheckedChanged(object? sender, RoutedEventArgs e) => DiscordRpcShowBuild_Changed(sender, e);
    private void DiscordRpc_Changed_CheckedChanged(object? sender, RoutedEventArgs e) => DiscordRpc_Changed(sender, e);

    private void Nav_Checked_CheckedChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is Avalonia.Controls.Primitives.ToggleButton b && b.IsChecked == true) Nav_IsCheckedChanged(sender, e);
    }

    private void NvSetting_Changed_CheckedChanged(object? sender, RoutedEventArgs e) => NvSetting_Changed(sender, e);
    private void ReviewBeforeBuild_Changed_CheckedChanged(object? sender, RoutedEventArgs e) => ReviewBeforeBuild_Changed(sender, e);
    private void SharedSavesToggle_Changed_CheckedChanged(object? sender, RoutedEventArgs e) => SharedSavesToggle_Changed(sender, e);

    private void ModPick_Checked_CheckedChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is Avalonia.Controls.Primitives.ToggleButton b && b.IsChecked == true) ModPick_Checked(sender, e);
    }

    private void SettingsRail_Checked_CheckedChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is Avalonia.Controls.Primitives.ToggleButton b && b.IsChecked == true) SettingsRail_Checked(sender, e);
    }

    private void SaveTab_Checked_CheckedChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is Avalonia.Controls.Primitives.ToggleButton b && b.IsChecked == true) SaveTab_Checked(sender, e);
    }

    private void ModsTab_Checked_CheckedChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is Avalonia.Controls.Primitives.ToggleButton b && b.IsChecked == true) ModsTab_Checked(sender, e);
    }

    private RotateTransform LaunchGroupChevron => (RotateTransform)LaunchGroupChevronOwner.RenderTransform!;
    private TranslateTransform CnfConsoleThumbOffset => (TranslateTransform)CnfConsoleThumb.RenderTransform!;
    private TranslateTransform MiniXsConsoleThumbOffset => (TranslateTransform)MiniXsConsoleThumbOffsetOwner.RenderTransform!;
    private TranslateTransform VodkaConsoleThumbOffset => (TranslateTransform)VodkaConsoleThumb.RenderTransform!;
}
