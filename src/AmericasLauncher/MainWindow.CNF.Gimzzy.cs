// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Linq;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

// Gimzzy: its Xbox (the Series S / Series X switch at the top of the page) and its resolution (Game Settings) are
// kept in %APPDATA%\GimzzyLarp\last-choice.txt, the file its play.cmd reads. After configure.ps1, its own shader cache
// question (bin\launch.ps1 -ChooseCache) is answered with 1, so the cache goes into the Gimzzy folder's cache\ folder.
public partial class MainWindow
{
    // The sizes the package's menu offers (bin\menu.ps1).
    private static readonly string[] GimzzySizes =
    {
        "3840x2160", "7680x2160", "5120x2160", "5120x1440", "3440x1440", "2560x1080", "3840x2400",
        "2880x1800", "2560x1600", "2560x1440", "1920x1200", "1920x1080", "1664x936", "1280x720",
    };

    private static string GimzzyChoicePath =>
        Path.Combine(GimzzyDataRoot, "last-choice.txt");

    /// <summary>Gimzzy's saves, settings, logs and its last-choice.txt live in %LOCALAPPDATA%\gimzzylarp, not Roaming.</summary>
    internal static string GimzzyDataRoot =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "gimzzylarp");

    /// <summary>
    /// The Gimzzy scripts write their data to %APPDATA%\GimzzyLarp. After the package is extracted, point those
    /// references at %LOCALAPPDATA%\gimzzylarp instead. Only text in the launcher scripts is changed, the same
    /// replacement is done on every script that uses it, and bytes outside the match are kept as they are.
    /// </summary>
    private static void GimzzyRedirectDataFolder(string folder)
    {
        // The package has bin\ and the .cmd files at its top level; a zip with an extra folder level is covered too.
        var files = Directory.EnumerateFiles(folder, "*.*", SearchOption.AllDirectories)
            .Where(f => f.EndsWith(".ps1", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".cmd", StringComparison.OrdinalIgnoreCase));
        foreach (var file in files)
        {
            var text = System.Text.Encoding.Latin1.GetString(File.ReadAllBytes(file));
            var changed = text
                .Replace("$env:APPDATA 'GimzzyLarp", "$env:LOCALAPPDATA 'gimzzylarp")
                .Replace("%APPDATA%\\GimzzyLarp", "%LOCALAPPDATA%\\gimzzylarp");
            if (changed != text) File.WriteAllBytes(file, System.Text.Encoding.Latin1.GetBytes(changed));
        }
    }

    /// <summary>Reads last-choice.txt: console (0 = Series X, 1 = Series S), resolution, ultrawide (0 = on, 1 = off). Defaults when missing.</summary>
    private static (int Console, string Size, int Ultrawide) ReadGimzzyChoice()
    {
        try
        {
            var parts = (File.ReadLines(GimzzyChoicePath).FirstOrDefault() ?? "").Split(';');
            if (parts.Length == 3 && int.TryParse(parts[0], out var console) && int.TryParse(parts[2], out var uw)
                && parts[1].Length > 0)
                return (console, parts[1], uw);
        }
        catch { /* no file yet */ }
        return (0, "1920x1080", 1);
    }

    /// <summary>Writes the Xbox and/or the resolution to last-choice.txt; the other values are kept as they are.</summary>
    private void WriteGimzzyChoice(int? console, string? size)
    {
        var (c, s, uw) = ReadGimzzyChoice();
        var value = $"{console ?? c};{size ?? s};{uw}";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(GimzzyChoicePath)!);
            File.WriteAllText(GimzzyChoicePath, value + "\r\n", System.Text.Encoding.ASCII);
        }
        catch (Exception ex)
        {
            _runnerLogs.Get(RunnerRegistry.CnfId(CnfRunner.Gimzzy)).Write("Could not save the start settings: " + ex.Message);
        }
    }

    /// <summary>Game Settings for Gimzzy: its resolution at the top, above the settings.</summary>
    private UIElement WithGimzzyResolution(UIElement content)
    {
        var box = new ComboBox { Style = (Style)FindResource("ModernComboBox"), Width = 240, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 0, 0, 16) };
        foreach (var size in GimzzySizes) box.Items.Add(size);
        var saved = ReadGimzzyChoice().Size;
        box.SelectedItem = GimzzySizes.Contains(saved) ? saved : "1920x1080";
        box.SelectionChanged += (_, _) =>
        {
            if (box.SelectedItem is string size) WriteGimzzyChoice(console: null, size: size);
        };
        var label = new TextBlock
        {
            Text = "Resolution the game starts with", FontSize = (double)FindResource("Type.Small"),
            Foreground = Themed("Text.Muted"), Margin = new Thickness(0, 0, 0, 4)
        };
        var panel = new StackPanel();
        panel.Children.Add(label);
        panel.Children.Add(box);
        panel.Children.Add(content);
        return panel;
    }

    /// <summary>The short name of the shown version in the first-launch note: "CNF" for the original, else the runner's name.</summary>
    private void ApplyCnfFirstLaunchName()
    {
        if (CnfFirstLaunchText == null) return;
        CnfFirstLaunchText.Tag ??= CnfFirstLaunchText.Text;
        var name = CnfActive switch
        {
            CnfRunner.Community => "Larpcity",
            CnfRunner.Original => "CNF",
            _ => CnfDisplayName(CnfActive),
        };
        CnfFirstLaunchText.Text = ((string)CnfFirstLaunchText.Tag).Replace("CNF compiles", name + " compiles");
    }

    private async Task GimzzyChooseCacheAsync()
    {
        var folder = CnfFolderPath;
        var launch = Path.Combine(folder, "bin", "launch.ps1");
        var log = _runnerLogs.WriterFor(RunnerRegistry.CnfId(CnfRunner.Gimzzy));
        if (!File.Exists(launch))
        {
            log("bin\\launch.ps1 is not in the install folder, so the shader cache was not set.");
            return;
        }

        var wrapper = Path.Combine(Path.GetTempPath(), "AmericasLauncher-gimzzy-cache.ps1");
        // ASCII only, for Windows PowerShell 5.1. The path is passed as an argument.
        File.WriteAllText(wrapper,
            "param([string]$LaunchPath)\r\n" +
            "$ErrorActionPreference = 'Stop'\r\n" +
            "function Read-Host {\r\n" +
            "    param([Parameter(Position = 0)][string]$Prompt, [switch]$AsSecureString)\r\n" +
            "    Write-Host \"$Prompt 1\"\r\n" +
            "    return '1'\r\n" +
            "}\r\n" +
            "& $LaunchPath -ChooseCache\r\n" +
            "if (-not $?) { exit 1 }\r\n");
        var args = $"-NoProfile -ExecutionPolicy Bypass -File \"{wrapper}\" -LaunchPath \"{launch}\"";
        log("> shader cache: answer 1 (the cache folder inside the install folder)");
        try
        {
            var code = await ProcessRunner.RunInteractiveAsync("powershell.exe", args, folder, log,
                _ => { }, CancellationToken.None, closeInput: true);
            log($"shader cache step finished with code {code}.");
        }
        catch (Exception ex)
        {
            log("ERROR: " + ex.Message);
        }
    }
}
