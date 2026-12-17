using System.IO;
#if !AVALONIA
using System.Windows;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher;

// Settings > Steam. "Add your runner to steam" writes one non-Steam shortcut that starts this launcher. Whichever runner
// the launcher starts (vodka.exe, larp.exe, ...) is then a child of that shortcut, so the Steam overlay applies to it.
// The shortcut's name is the game name when "Show game name in Steam" is on; otherwise it is "Americas Launcher".
public partial class MainWindow
{
    private const string SteamLauncherName = "Americas Launcher";

    /// <summary>The name Steam shows for the shortcut.</summary>
    private string SteamShortcutName()
    {
        var game = (_config.SteamGameName ?? "").Trim();
        return _config.SteamShowGameName && game.Length > 0 ? game : SteamLauncherName;
    }

    // An AppImage runs from a temporary mount: the shortcut has to name the AppImage file itself.
    private static string SteamExe() => Environment.GetEnvironmentVariable("APPIMAGE") is { Length: > 0 } image
        ? image : Environment.ProcessPath ?? "";

    private void SteamAddRunner_Click(object sender, RoutedEventArgs e)
    {
        var steam = SteamShortcuts.SteamDir();
        if (steam == null)
        {
            MessageBox.Show("Steam was not found on this computer. A Flatpak Steam is not supported: it cannot start programs outside its sandbox.",
                "Add to Steam", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (SteamShortcuts.IsRunning())
        {
            MessageBox.Show("Close Steam first, then try again. Steam rewrites its shortcut file while it runs, so the change would be lost.",
                "Add to Steam", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var exe = SteamExe();
        if (string.IsNullOrWhiteSpace(exe))
        {
            LocBox.Show("Could not determine the launcher executable path.",
                "Add to Steam", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        var dir = Path.GetDirectoryName(exe) ?? "";
        var name = SteamShortcutName();
        // No launch options: the launcher opens as usual, and the runner is picked or started inside it.
        var result = SteamShortcuts.AddShortcut(steam, "\"" + exe + "\"", "\"" + dir + "\"", name, "");

        var lines = new List<string>();
        if (result.Added > 0) lines.Add($"Added \"{name}\" to {result.Added} Steam account(s).");
        if (result.Updated > 0) lines.Add($"Updated \"{name}\" in {result.Updated} Steam account(s).");
        if (result.Added == 0 && result.Updated == 0 && result.Errors.Count == 0) lines.Add("No Steam account folder was found.");
        lines.AddRange(result.Errors);
        if (result.Added > 0 || result.Updated > 0) lines.Add("Start Steam again to see it in your library.");
        MessageBox.Show(string.Join(Environment.NewLine, lines), "Add to Steam",
            MessageBoxButton.OK, result.Errors.Count > 0 ? MessageBoxImage.Warning : MessageBoxImage.Information);
    }

    /// <summary>The Show game name switch shows ON or OFF in its text (the XAML text is only the start value).</summary>
    private void SteamUpdateLabels()
    {
        if (SteamShowGameNameToggle == null) return;
        SteamShowGameNameToggle.Content = SteamShowGameNameToggle.IsChecked == true ? "Show game name in Steam: ON" : "Show game name in Steam: OFF";
    }

    private void SteamShowGameName_Changed(object sender, RoutedEventArgs e)
    {
        if (_config is null) return;
        var enabled = SteamShowGameNameToggle.IsChecked == true;
        SteamUpdateLabels();
        if (_config.SteamShowGameName == enabled) return;
        _config.SteamShowGameName = enabled;
        _configService.Save(_config);
    }

    private void SteamGameName_Changed(object sender, TextChangedEventArgs e)
    {
        if (_config is null || SteamGameNameBox is null) return;
        var text = (SteamGameNameBox.Text ?? "").Trim();
        if (_config.SteamGameName == text) return;
        _config.SteamGameName = text;
        _configService.Save(_config);
    }
}
