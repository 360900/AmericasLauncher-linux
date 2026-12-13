// SPDX-License-Identifier: GPL-3.0-only
// Settings > Launcher > MangoHud overlay (issue #45). Games inherit the launcher's environment, so the variable is
// set on the launcher itself; a MANGOHUD the player had already set is put back when the switch is off.
using System.IO;

namespace AmericasLauncher;

public partial class MainWindow
{
    private static readonly string? OwnMangoHud = Environment.GetEnvironmentVariable("MANGOHUD");

    private static readonly string? OwnMangoHudConfig = Environment.GetEnvironmentVariable("MANGOHUD_CONFIG");
    private static string MangoHudLogs => Path.Combine(Services.Paths.Root, "logs", "mangohud");

    private void ApplyMangoHud()
    {
        Environment.SetEnvironmentVariable("MANGOHUD", _config.MangoHud ? "1" : OwnMangoHud);
        // Logs (Left Shift + F2) go where Measure performance looks for them. read_cfg keeps the player's own
        // MangoHud.conf; a MANGOHUD_CONFIG the player set is left alone.
        if (OwnMangoHudConfig != null) return;
        if (_config.MangoHud) Directory.CreateDirectory(MangoHudLogs);
        Environment.SetEnvironmentVariable("MANGOHUD_CONFIG", _config.MangoHud ? "read_cfg,output_folder=" + MangoHudLogs : null);
    }

    private void InitMangoHud()
    {
        var installed = Services.Tools.Find("mangohud") != null;
        MangoHudToggle.IsEnabled = installed || _config.MangoHud;
        MangoHudToggle.IsChecked = _config.MangoHud;
        MangoHudText.Text = installed ? "Show MangoHud in games" : "Show MangoHud in games (MangoHud is not installed)";
        ApplyMangoHud();
    }

    private void MangoHud_Changed(object? sender, RoutedEventArgs e)
    {
        var enabled = MangoHudToggle.IsChecked == true;
        if (_config == null || _config.MangoHud == enabled) return;
        _config.MangoHud = enabled;
        _configService.Save(_config);
        ApplyMangoHud();
    }
}
