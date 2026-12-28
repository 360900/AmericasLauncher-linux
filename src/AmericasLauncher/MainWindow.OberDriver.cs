// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Linq;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Ober Driver card (Mods page, Phone Apps group). Ober Driver is a VISE script (armaku-mods/OberDriver): Install copies
/// its scripts folder into the scripts folder of each runner the user picks. The picker lists the same runners as the
/// VISE card, and only runners with VISE 0.9.0 or newer can be picked. A marker file records the installed release tag,
/// which Check for updates compares with the newest release. Delete removes only the files the mod ships.
/// </summary>
public partial class MainWindow
{
    private const string OberRepo = "armaku-mods/OberDriver";
    private const string OberApi = "https://api.github.com/repos/armaku-mods/OberDriver/releases/latest";
    private const string OberMarker = "ober_driver.version";
    private static readonly Version OberMinVise = new(0, 9, 0);
    private bool _oberBusy;
    private string? _oberLatestTag;   // null until "Check for updates" (or Install) has read the newest release

    /// <summary>VISE in this runner is at least OberMinVise. A runner whose VISE version cannot be read is not accepted.</summary>
    private static bool OberViseOk(string dir)
    {
        var v = ViseInstalledVersion(dir);
        return v != null && Version.TryParse(ViseNorm(v), out var parsed) && parsed >= OberMinVise;
    }

    /// <summary>Ober Driver's marker in a runner, or null when Ober Driver is not installed by the launcher there.</summary>
    private static string? OberInstalledTag(string runnerDir)
    {
        var marker = Path.Combine(runnerDir, "scripts", OberMarker);
        return File.Exists(marker) ? File.ReadAllText(marker).Trim() : null;
    }

    private List<(ViseTarget T, string Dir, string Tag)> OberInstalledRows()
    {
        var rows = new List<(ViseTarget T, string Dir, string Tag)>();
        foreach (var t in ViseTargets())
        {
            var dir = ViseRunnerDir(t);
            var tag = dir == null ? null : OberInstalledTag(dir);
            if (dir != null && tag != null) rows.Add((t, dir, tag));
        }
        return rows;
    }

    private void RefreshOberDriverPanel()
    {
        if (OberDriverInstallButton == null) return;
        var rows = OberInstalledRows();
        var installed = rows.Select(r => r.T.Runner.Title).ToList();
        var tags = rows.Select(r => r.Tag).Distinct().ToList();
        var hasUpdate = _oberLatestTag != null && rows.Any(r => !string.Equals(r.Tag, _oberLatestTag, StringComparison.OrdinalIgnoreCase));

        OberDriverRunnersText.Text = installed.Count == 0 ? "Not installed" : string.Join(", ", installed);
        OberDriverInstallButton.IsEnabled = !_oberBusy;
        OberDriverCheckButton.IsEnabled = !_oberBusy;
        OberDriverDeleteButton.IsEnabled = !_oberBusy && installed.Count > 0;

        string status;
        if (_oberBusy) status = "Working...";
        else if (installed.Count == 0) status = _oberLatestTag == null ? "Not installed." : $"Not installed. Latest version: {_oberLatestTag}.";
        else
        {
            var v = tags.Count == 1 ? tags[0] : "different versions";
            status = $"Installed in {string.Join(", ", installed)}: {v}.";
            if (_oberLatestTag != null)
                status += hasUpdate ? $" Update available: {_oberLatestTag}." : " Up to date.";
        }
        OberDriverStatusText.Text = status;
    }

    private static async Task<string?> OberLatestTagAsync()
    {
        using var resp = await ApiHttp.GetAsync(OberApi);
        resp.EnsureSuccessStatusCode();
        using var doc = System.Text.Json.JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
        return doc.RootElement.TryGetProperty("tag_name", out var t) ? t.GetString() : null;
    }

    private async void OberDriverCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_oberBusy) return;
        _oberBusy = true;
        RefreshOberDriverPanel();
        try { _oberLatestTag = await OberLatestTagAsync(); }
        catch (Exception ex)
        {
            _oberLatestTag = null;
            LocBox.Show("Could not read the Ober Driver release page: " + ex.Message, "Ober Driver", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        finally { _oberBusy = false; }
        RefreshOberDriverPanel();
    }

    private void OberDriverGitHub_Click(object sender, RoutedEventArgs e) =>
        AmericasLauncher.Services.ExternalLink.Open("https://github.com/armaku-mods/OberDriver");

    /// <summary>Asks which runners to install Ober Driver in. Runners without VISE 0.9.0 or newer are shown but cannot be picked.</summary>
    private List<(ViseTarget T, string Dir)>? OberDriverAskRunners()
    {
        var rows = new List<(ViseTarget T, string? Dir, CheckBox Box)>();
        foreach (var t in ViseTargets())
        {
            var dir = ViseRunnerDir(t);
            var ok = dir != null && OberViseOk(dir);
            var label = dir == null ? $"{t.Runner.Title}   (VISE not installed)"
                : ok ? $"{t.Runner.Title}   ({dir})"
                : $"{t.Runner.Title}   (needs VISE 0.9.0 or newer)";
            var box = new CheckBox
            {
                Content = label,
                IsEnabled = ok,
                IsChecked = ok,
                Margin = new Thickness(0, 0, 0, 8),
                FontSize = 13,
                Foreground = ThemeBrushes.Get("Text.Primary")
            };
            rows.Add((t, dir, box));
        }
        if (!rows.Any(r => r.Box.IsEnabled))
        {
            LocBox.Show("No runner has VISE 0.9.0 or newer installed. Install VISE first (Vise Mod card).",
                "Ober Driver", MessageBoxButton.OK, MessageBoxImage.Information);
            return null;
        }

        var ok2 = new Button { Content = "Install", Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(18, 8, 18, 8), IsDefault = true };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        var win = NewDialog("Ober Driver", 520, 240 + rows.Count * 36);
        var picked = false;
        ok2.Click += (_, _) =>
        {
            if (rows.All(r => r.Box.IsChecked != true))
            {
                LocBox.Show(win, "Choose at least one installed runner.", "Ober Driver", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            picked = true;
            win.Close();
        };
        var body = new List<UIElement> { Txt("Install the Ober Driver script into the runners you pick. Runners without VISE 0.9.0 or newer cannot be picked.", 14, "Text.Heading") };
        body.AddRange(rows.Select(r => (UIElement)r.Box));
        win.Content = DialogLayout(body, ok2, cancel);
        win.ShowDialog();
        if (!picked) return null;
        return rows.Where(r => r.Box.IsChecked == true && r.Dir != null).Select(r => (r.T, r.Dir!)).ToList();
    }

    /// <summary>Downloads the release archive of one tag into a new folder and returns its scripts folder. Nothing in it is run.</summary>
    private static async Task<string> OberDownloadScriptsAsync(string tag)
    {
        var work = Path.Combine(Path.GetTempPath(), "AmericasLauncher", "ober-driver", tag + "-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(work);
        var zip = Path.Combine(work, "ober-driver.zip");
        using (var resp = await ApiHttp.GetAsync($"https://codeload.github.com/{OberRepo}/zip/refs/tags/{tag}"))
        {
            resp.EnsureSuccessStatusCode();
            await using var net = await resp.Content.ReadAsStreamAsync();
            await using var fs = File.Create(zip);
            await net.CopyToAsync(fs);
        }
        var extract = Path.Combine(work, "src");
        ZipFile.ExtractToDirectory(zip, extract);
        var top = Directory.GetDirectories(extract).FirstOrDefault()
                  ?? throw new InvalidOperationException("the release archive is empty.");
        var scripts = Path.Combine(top, "scripts");
        if (!File.Exists(Path.Combine(scripts, "ober_driver.luau")))
            throw new InvalidOperationException("the release has no scripts/ober_driver.luau.");
        return scripts;
    }

    private static void OberCopyTree(string src, string dst)
    {
        foreach (var f in Directory.GetFiles(src, "*", SearchOption.AllDirectories))
        {
            var to = Path.Combine(dst, Path.GetRelativePath(src, f));
            Directory.CreateDirectory(Path.GetDirectoryName(to)!);
            File.Copy(f, to, true);
        }
    }

    private async void OberDriverInstall_Click(object sender, RoutedEventArgs e)
    {
        if (_oberBusy) return;
        var chosen = OberDriverAskRunners();
        if (chosen == null || chosen.Count == 0) return;

        _oberBusy = true;
        RefreshOberDriverPanel();
        var results = new List<string>();
        try
        {
            var tag = await OberLatestTagAsync() ?? throw new InvalidOperationException("no release was found.");
            _oberLatestTag = tag;
            var scripts = await OberDownloadScriptsAsync(tag);
            foreach (var (t, dir) in chosen)
            {
                var target = Path.Combine(dir, "scripts");
                OberCopyTree(scripts, target);
                File.WriteAllText(Path.Combine(target, OberMarker), tag + Environment.NewLine);
                _runnerLogs.Get(t.Runner.Id).Write($"[Ober Driver] installed {tag} into {target}");
                results.Add($"{t.Runner.Title}: installed {tag}.");
            }
        }
        catch (Exception ex)
        {
            results.Add("Could not install Ober Driver: " + ex.Message);
        }
        finally
        {
            _oberBusy = false;
            RefreshOberDriverPanel();
        }
        LocBox.Show(string.Join(Environment.NewLine, results), "Ober Driver", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    /// <summary>Removes only the files Ober Driver ships (and its marker) from a runner's VISE scripts folder.</summary>
    private static void OberRemoveFiles(string runnerDir)
    {
        var scripts = Path.Combine(runnerDir, "scripts");
        (string Sub, string Pattern)[] targets =
        [
            ("", "ober_driver.luau"),
            ("lib", "ober_*.luau"),
            ("media", "ober_*.png"),
            ("media", "Inter-LICENSE.txt"),
            ("media", "NotoSansCJK-LICENSE.txt"),
            (".data", "ober_driver.json"),
            ("", OberMarker),
        ];
        foreach (var (sub, pattern) in targets)
        {
            var d = Path.Combine(scripts, sub);
            if (!Directory.Exists(d)) continue;
            foreach (var f in Directory.GetFiles(d, pattern)) File.Delete(f);
        }
    }

    private void OberDriverDelete_Click(object sender, RoutedEventArgs e)
    {
        if (_oberBusy) return;
        var rows = OberInstalledRows();
        if (rows.Count == 0) return;
        var text = "Remove Ober Driver from: " + string.Join(", ", rows.Select(r => r.T.Runner.Title)) + "." + Environment.NewLine +
                   "Other scripts, Vise Mod and your saves are kept.";
        if (LocBox.Show(text, "Ober Driver", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;

        var results = new List<string>();
        foreach (var r in rows)
        {
            try
            {
                OberRemoveFiles(r.Dir);
                _runnerLogs.Get(r.T.Runner.Id).Write($"[Ober Driver] removed from {r.Dir}");
                results.Add($"{r.T.Runner.Title}: removed.");
            }
            catch (Exception ex)
            {
                results.Add($"{r.T.Runner.Title}: could not remove ({ex.Message}).");
            }
        }
        RefreshOberDriverPanel();
        LocBox.Show(string.Join(Environment.NewLine, results), "Ober Driver", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
