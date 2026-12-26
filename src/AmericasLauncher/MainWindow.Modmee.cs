// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Text.Json;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Auto Mod Installer (Mods page): Modmee Character Editor.
/// Requires VISE mod; installs modmee.asi and modmee_core into the runner's plugins folder.
/// </summary>
public partial class MainWindow
{
    private const string ModmeePage = "https://github.com/Modmee/modmee-character-editor";
    private const string ModmeeLatestApi = "https://api.github.com/repos/Modmee/modmee-character-editor/releases/latest";
    private const string ModmeeReleasesApi = "https://api.github.com/repos/Modmee/modmee-character-editor/releases?per_page=20";

    private bool _modmeeBusy;

    private static string ModmeePluginsDir(string exeDir) => Path.Combine(exeDir, "plugins");

    private static bool IsModmeeInstalledIn(string exeDir) =>
        File.Exists(Path.Combine(ModmeePluginsDir(exeDir), "modmee.asi"));

    private void RefreshModmeeState()
    {
        if (ModmeeRunnersText == null) return;
        var installed = MenyooWhere((_, dir) => IsModmeeInstalledIn(dir)).Select(x => x.Target.Runner.Title).ToList();
        ModmeeRunnersText.Text = installed.Count == 0
            ? "Not installed for any runner."
            : "Installed for: " + string.Join(", ", installed);
    }

    private void ModmeeGitHub_Click(object sender, RoutedEventArgs e) =>
        Process.Start(new ProcessStartInfo(ModmeePage) { UseShellExecute = true });

    private void ModmeeInstallMenu_Click(object sender, RoutedEventArgs e)
    {
        if (_modmeeBusy) return;
        ModmeeInstallMenu.IsOpen = !ModmeeInstallMenu.IsOpen;
    }

    private (MenyooTarget Target, string Dir)? ModmeeAskRunner(string title, Func<MenyooTarget, string, bool> usable, string noneText)
    {
        var rows = MenyooWhere(usable);
        if (rows.Count == 0)
        {
            LocBox.Show(noneText, title, MessageBoxButton.OK, MessageBoxImage.Information);
            return null;
        }

        var radios = rows.Select((row, i) => new RadioButton
        {
            Content = $"{row.Target.Runner.Title}   ({row.Dir})",
            GroupName = "ModmeeRunner",
            IsChecked = i == 0,
            Margin = new Thickness(0, 0, 0, 8),
            FontSize = 13,
            Foreground = ThemeBrushes.Get("Text.Primary")
        }).ToList();

        var ok = new Button { Content = "Continue", Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(18, 8, 18, 8), IsDefault = true };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        var win = NewDialog(title, 640, 220 + rows.Count * 40);
        (MenyooTarget, string)? chosen = null;
        ok.Click += (_, _) =>
        {
            var idx = radios.FindIndex(r => r.IsChecked == true);
            if (idx >= 0) chosen = rows[idx];
            win.Close();
        };

        var warn = new TextBlock
        {
            Text = "May not work for all runners. Known to work on Vodka, Larpcity, Larp More Better, and Original Larp.",
            Foreground = ThemeBrushes.Get("Status.Warning"),
            FontSize = 12.5,
            FontWeight = FontWeights.SemiBold,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 12)
        };

        var body = new List<UIElement> { Txt("Which runner is Modmee Character Editor for?", 14, "Text.Heading"), warn };
        body.AddRange(radios);
        win.Content = DialogLayout(body, ok, cancel);
        win.ShowDialog();
        return chosen;
    }

    private async void ModmeeCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_modmeeBusy) return;
        _modmeeBusy = true;
        ModmeeStatusText.Text = "Checking for updates...";
        try
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.UserAgent.ParseAdd("AmericasLauncher");
            var json = await client.GetStringAsync(ModmeeLatestApi);
            using var doc = JsonDocument.Parse(json);
            var tag = doc.RootElement.TryGetProperty("tag_name", out var t) ? t.GetString() ?? "" : "";
            ModmeeStatusText.Text = string.IsNullOrWhiteSpace(tag) ? "Could not read latest version." : $"Latest release: {tag}";
        }
        catch (Exception ex)
        {
            ModmeeStatusText.Text = "Check failed: " + ex.Message;
        }
        finally
        {
            _modmeeBusy = false;
        }
    }

    private async void ModmeeInstallLatest_Click(object sender, RoutedEventArgs e)
    {
        ModmeeInstallMenu.IsOpen = false;
        if (_modmeeBusy) return;
        var target = ModmeeAskRunner("Install Modmee Character Editor", (r, dir) => File.Exists(Path.Combine(dir, r.ExeName)),
            "No runner with its game exe was found. Install a runner first.");
        if (target is not { } picked) return;

        _modmeeBusy = true;
        ModmeeStatusText.Text = "Fetching latest release...";
        try
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.UserAgent.ParseAdd("AmericasLauncher");
            var json = await client.GetStringAsync(ModmeeLatestApi);
            using var doc = JsonDocument.Parse(json);
            var (tag, url) = FindModmeeZip(doc.RootElement);
            if (url == null) { ModmeeStatusText.Text = "No zip asset found in latest release."; return; }
            await InstallModmeeFromUrlAsync(client, url, tag, picked.Dir);
        }
        catch (Exception ex)
        {
            ModmeeStatusText.Text = "Install failed: " + ex.Message;
        }
        finally
        {
            _modmeeBusy = false;
            RefreshModmeeState();
        }
    }

    private async void ModmeeInstallOld_Click(object sender, RoutedEventArgs e)
    {
        ModmeeInstallMenu.IsOpen = false;
        if (_modmeeBusy) return;
        var target = ModmeeAskRunner("Install Modmee Character Editor (Old)", (r, dir) => File.Exists(Path.Combine(dir, r.ExeName)),
            "No runner with its game exe was found. Install a runner first.");
        if (target is not { } picked) return;

        _modmeeBusy = true;
        ModmeeStatusText.Text = "Fetching releases...";
        try
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.UserAgent.ParseAdd("AmericasLauncher");
            var json = await client.GetStringAsync(ModmeeReleasesApi);
            using var doc = JsonDocument.Parse(json);
            var releases = new List<(string Tag, string Url)>();
            foreach (var rel in doc.RootElement.EnumerateArray())
            {
                var (tag, url) = FindModmeeZip(rel);
                if (url != null) releases.Add((tag, url));
            }
            if (releases.Count == 0) { ModmeeStatusText.Text = "No releases found."; return; }

            var radios = releases.Select((r, i) => new RadioButton
            {
                Content = r.Tag,
                GroupName = "ModmeeVer",
                IsChecked = i == 0,
                Margin = new Thickness(0, 0, 0, 6),
                Foreground = ThemeBrushes.Get("Text.Primary")
            }).ToList();
            var ok = new Button { Content = "Install", Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(18, 8, 18, 8), IsDefault = true };
            var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
            var win = NewDialog("Select Modmee Version", 420, 420);
            (string Tag, string Url)? chosen = null;
            ok.Click += (_, _) =>
            {
                var idx = radios.FindIndex(r => r.IsChecked == true);
                if (idx >= 0) chosen = releases[idx];
                win.Close();
            };
            var scroll = new ScrollViewer { Content = new StackPanel(), MaxHeight = 280, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            foreach (var r in radios) ((StackPanel)scroll.Content).Children.Add(r);
            win.Content = DialogLayout(new UIElement[] { Txt("Choose a release:", 14, "Text.Heading"), scroll }, ok, cancel);
            win.ShowDialog();
            if (chosen is { } sel)
                await InstallModmeeFromUrlAsync(client, sel.Url, sel.Tag, picked.Dir);
        }
        catch (Exception ex)
        {
            ModmeeStatusText.Text = "Install failed: " + ex.Message;
        }
        finally
        {
            _modmeeBusy = false;
            RefreshModmeeState();
        }
    }

    private static (string Tag, string? Url) FindModmeeZip(JsonElement release)
    {
        var tag = release.TryGetProperty("tag_name", out var t) ? t.GetString() ?? "" : "";
        if (release.TryGetProperty("assets", out var assets))
        {
            foreach (var a in assets.EnumerateArray())
            {
                var name = a.TryGetProperty("name", out var n) ? n.GetString() ?? "" : "";
                if (name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase) &&
                    a.TryGetProperty("browser_download_url", out var u))
                    return (tag, u.GetString());
            }
        }
        return (tag, null);
    }

    private async Task InstallModmeeFromUrlAsync(HttpClient client, string url, string tag, string exeDir)
    {
        var tempZip = Path.Combine(Path.GetTempPath(), "modmee-editor.zip");
        var tempDir = Path.Combine(Path.GetTempPath(), "modmee-editor-extract");
        try
        {
            if (File.Exists(tempZip)) File.Delete(tempZip);
            if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true);

            ModmeeStatusText.Text = $"Downloading {tag}...";
            var bytes = await client.GetByteArrayAsync(url);
            await File.WriteAllBytesAsync(tempZip, bytes);

            ModmeeStatusText.Text = "Installing...";
            ZipFile.ExtractToDirectory(tempZip, tempDir, overwriteFiles: true);

            var pluginsDir = ModmeePluginsDir(exeDir);
            Directory.CreateDirectory(pluginsDir);

            // Copy modmee.asi and modmee_core folder into plugins/
            foreach (var asi in Directory.GetFiles(tempDir, "modmee.asi", SearchOption.AllDirectories))
            {
                var srcRoot = Path.GetDirectoryName(asi)!;
                File.Copy(asi, Path.Combine(pluginsDir, "modmee.asi"), overwrite: true);
                var coreSrc = Path.Combine(srcRoot, "modmee_core");
                if (Directory.Exists(coreSrc))
                {
                    var coreDst = Path.Combine(pluginsDir, "modmee_core");
                    Directory.CreateDirectory(coreDst);
                    foreach (var f in Directory.GetFiles(coreSrc, "*", SearchOption.AllDirectories))
                    {
                        var rel = Path.GetRelativePath(coreSrc, f);
                        var dst = Path.Combine(coreDst, rel);
                        Directory.CreateDirectory(Path.GetDirectoryName(dst)!);
                        File.Copy(f, dst, overwrite: true);
                    }
                }
                break;
            }

            ModmeeStatusText.Text = $"Installed {tag} to {pluginsDir}.";
        }
        finally
        {
            try { if (File.Exists(tempZip)) File.Delete(tempZip); } catch { }
            try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true); } catch { }
        }
    }

    private void ModmeeDelete_Click(object sender, RoutedEventArgs e)
    {
        if (_modmeeBusy) return;
        var target = ModmeeAskRunner("Delete Modmee Character Editor", (_, dir) => IsModmeeInstalledIn(dir),
            "Modmee Character Editor is not installed for any runner.");
        if (target is not { } picked) return;

        var plugins = ModmeePluginsDir(picked.Dir);
        try
        {
            var asi = Path.Combine(plugins, "modmee.asi");
            if (File.Exists(asi)) File.Delete(asi);
            var core = Path.Combine(plugins, "modmee_core");
            if (Directory.Exists(core)) Directory.Delete(core, recursive: true);
            ModmeeStatusText.Text = $"Removed from {picked.Target.Runner.Title}.";
        }
        catch (Exception ex)
        {
            ModmeeStatusText.Text = "Delete failed: " + ex.Message;
        }
        RefreshModmeeState();
    }
}
