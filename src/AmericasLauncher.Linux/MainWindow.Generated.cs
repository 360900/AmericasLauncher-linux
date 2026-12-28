// Generated with the AXAML from the Windows XAML.
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace AmericasLauncher;

public partial class MainWindow
{
    private void LimitStartupChecks_Changed_CheckedChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is not Avalonia.Controls.Primitives.ToggleButton b) return;
        LimitStartupChecks_Changed(sender, e);
    }

    private void StartMaximized_Changed_CheckedChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is not Avalonia.Controls.Primitives.ToggleButton b) return;
        StartMaximized_Changed(sender, e);
    }

    private void SteamShowGameName_Changed_CheckedChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is not Avalonia.Controls.Primitives.ToggleButton b) return;
        SteamShowGameName_Changed(sender, e);
    }

    private void AutoUpdate_Changed_CheckedChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is not Avalonia.Controls.Primitives.ToggleButton b) return;
        AutoUpdate_Changed(sender, e);
    }

    private void ControllerNav_Changed_CheckedChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is not Avalonia.Controls.Primitives.ToggleButton b) return;
        ControllerNav_Changed(sender, e);
    }

    private void DiscordRpcShowBuild_Changed_CheckedChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is not Avalonia.Controls.Primitives.ToggleButton b) return;
        DiscordRpcShowBuild_Changed(sender, e);
    }

    private void DiscordRpc_Changed_CheckedChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is not Avalonia.Controls.Primitives.ToggleButton b) return;
        DiscordRpc_Changed(sender, e);
    }

    private void Nav_Checked_CheckedChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is not Avalonia.Controls.Primitives.ToggleButton b) return;
        if (b.IsChecked == true) Nav_IsCheckedChanged(sender, e);
    }

    private void NvSetting_Changed_CheckedChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is not Avalonia.Controls.Primitives.ToggleButton b) return;
        NvSetting_Changed(sender, e);
    }

    private void ReviewBeforeBuild_Changed_CheckedChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is not Avalonia.Controls.Primitives.ToggleButton b) return;
        ReviewBeforeBuild_Changed(sender, e);
    }

    private RotateTransform LaunchGroupChevron => (RotateTransform)LaunchGroupChevronOwner.RenderTransform!;
    private TranslateTransform CnfConsoleThumbOffset => (TranslateTransform)CnfConsoleThumb.RenderTransform!;
    private TranslateTransform MiniXsConsoleThumbOffset => (TranslateTransform)MiniXsConsoleThumbOffsetOwner.RenderTransform!;
    private TranslateTransform VodkaConsoleThumbOffset => (TranslateTransform)VodkaConsoleThumbOwner.RenderTransform!;
    private TranslateTransform VodkaConsole3ThumbOffset => (TranslateTransform)VodkaConsole3ThumbOwner.RenderTransform!;
    private TranslateTransform BogdyGpuThumbOffset => (TranslateTransform)BogdyGpuThumbOwner.RenderTransform!;
}
