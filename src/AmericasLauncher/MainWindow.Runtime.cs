using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
#endif
#if !AVALONIA
using Ellipse = System.Windows.Shapes.Ellipse;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// The Runtime page, one row per runner. Under each runner, its runtime components
/// (DLSS, Streamline, FSR, XeSS, ...) with a check mark when every file matches its SHA-256, and an Install button for
/// a missing one. The dot and the badge sum the components up: black = not installed, yellow = none complete,
/// half yellow / half green = some, green = all.
/// </summary>
public partial class MainWindow
{
    private sealed record RuntimeRunner(string Id, string Name, Func<string?> Folder, string InstalledFile, string RootInFolder);

    private List<RuntimeRunner> RuntimeRunners() =>
    [
        new("original", "Original CNF", () => CnfOriginalFolder, Path.Combine("bin", "larp.exe"), "bin"),
        new("larpcity", "Larpcity (Community)", () => CnfCommunityFolder, Path.Combine("bin", "larp.exe"), "bin"),
        new("amd", "Larp-AMD", () => CnfAmdFolder, Path.Combine("bin", "larp.exe"), "bin"),
        new("gimzzy", "Gimzzy", () => CnfGimzzyFolder, Path.Combine("bin", "launch.ps1"), "bin"),
        new("vodka", "Vodka", () => { var p = RuntimeVodkaProfile(); return p == null ? null : VodkaOutputDir(p); }, "vodka.exe", ""),
        new("minixs", "MiniXS", () => MiniXsService.Dir, "MiniXS.exe", ""),
    ];

    private async Task RefreshRuntimePageAsync()
    {
        if (RuntimePanel == null) return;
        var manifest = RuntimeCheck.Manifest();
        RuntimePanel.Children.Clear();
        if (_runtimeNotice != null)
            RuntimePanel.Children.Add(new TextBlock { Text = _runtimeNotice, FontSize = 12, Foreground = ThemeBrushes.Get("Text.Secondary"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(18, 14, 18, 0) });

        var runners = RuntimeRunners();
        for (int i = 0; i < runners.Count; i++)
        {
            var runner = runners[i];
            var folder = runner.Folder();
            bool installed = folder != null && File.Exists(Path.Combine(folder, runner.InstalledFile));
            bool exists = !string.IsNullOrWhiteSpace(folder) && Directory.Exists(folder);

            string state, badge;
            RuntimeCheck.RuntimeResult? result = null;
            if (!installed)
            {
                state = "black"; badge = "Not installed";
            }
            else if (!TryRuntimeSet(runner.Id, manifest, out var set))
            {
                state = "gray"; badge = "No list yet";
            }
            else
            {
                var root = string.IsNullOrEmpty(runner.RootInFolder) ? folder! : Path.Combine(folder!, runner.RootInFolder);
                // Vodka: every file is checked against its SHA-256. The other runners: only that the file is there.
                result = runner.Id == "vodka" ? await RuntimeCheck.VerifyAsync(set, root) : PresenceResult(set, root);
                var complete = result.Components.Count(c => c.Ok == c.Total);
                (state, badge) = complete == result.Components.Count && complete > 0 ? ("green", $"All {complete} components")
                    : complete == 0 ? ("yellow", "No runtime")
                    : ("half", $"{complete} of {result.Components.Count} components");
            }

            RuntimePanel.Children.Add(RuntimeRow(runner, folder, exists, state, badge, result));
            if (i < runners.Count - 1)
                RuntimePanel.Children.Add(new Border { Height = 1, Background = ThemeBrushes.Get("Surface.Elevated"), Margin = new Thickness(18, 0, 18, 0) });
        }
    }

    private UIElement RuntimeRow(RuntimeRunner runner, string? folder, bool exists, string state, string badge, RuntimeCheck.RuntimeResult? result)
    {
        var column = new StackPanel();

        var grid = new Grid { Margin = new Thickness(18, 14, 18, 10), Background = Brushes.Transparent, 
#if AVALONIA
            Cursor = new Cursor(StandardCursorType.Hand) };
#else
            Cursor = System.Windows.Input.Cursors.Hand };
#endif
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        var dotHost = new Grid { Width = 10, Height = 10, Margin = new Thickness(0, 6, 14, 0), VerticalAlignment = VerticalAlignment.Top };
        SetRuntimeDot(dotHost, state);
        grid.Children.Add(dotHost);

        var text = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        text.Children.Add(new TextBlock { Text = runner.Name, FontSize = 14, FontWeight = FontWeights.SemiBold, Foreground = ThemeBrushes.Get("Text.Heading") });
        if (!exists || folder == null)
            text.Children.Add(new TextBlock { Text = "Folder not found", FontSize = 12, Foreground = ThemeBrushes.Get("Status.Attention"), Margin = new Thickness(0, 4, 0, 0) });
        else
            text.Children.Add(new TextBlock { Text = folder, FontSize = 12, FontFamily = new FontFamily("Consolas"), Foreground = ThemeBrushes.Get("Text.Muted"), Margin = new Thickness(0, 4, 0, 0), TextTrimming = TextTrimming.CharacterEllipsis });
        Grid.SetColumn(text, 1);
        grid.Children.Add(text);

        var pill = new Border
        {
            Background = ThemeBrushes.Get("Surface.Elevated"),
            CornerRadius = new CornerRadius(6),
            Padding = new Thickness(8, 2, 8, 3),
            Margin = new Thickness(14, 0, 0, 0),
            VerticalAlignment = VerticalAlignment.Center,
            Child = new TextBlock { Text = badge, FontSize = 11, FontWeight = FontWeights.SemiBold, Foreground = ThemeBrushes.Get("Text.Secondary") },
        };
        Grid.SetColumn(pill, 2);
        grid.Children.Add(pill);

        var chevron = new TextBlock { Text = "\u25B8", FontSize = 13, Foreground = ThemeBrushes.Get("Text.Muted"), Margin = new Thickness(12, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
        Grid.SetColumn(chevron, 3);
        grid.Children.Add(chevron);
        column.Children.Add(grid);

        var list = new StackPanel { Margin = new Thickness(42, 0, 18, 14), Visibility = Visibility.Collapsed };
        var status = new TextBlock { FontSize = 12, Foreground = ThemeBrushes.Get("Text.Muted"), Margin = new Thickness(0, 6, 0, 0), TextWrapping = TextWrapping.Wrap, Visibility = Visibility.Collapsed };
#if AVALONIA
        grid.PointerReleased += (_, _) =>
#else
        grid.MouseLeftButtonUp += (_, _) =>
#endif
        {
            bool open = list.Visibility != Visibility.Visible;
            list.Visibility = open ? Visibility.Visible : Visibility.Collapsed;
            chevron.Text = open ? "\u25BE" : "\u25B8";
        };

        if (result != null)
        {
            foreach (var c in result.Components)
            {
                var line = new Grid { Margin = new Thickness(0, 3, 0, 3) };
                line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(22) });
                line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                bool done = c.Ok == c.Total;
                var mark = new TextBlock { Text = done ? "✓" : "✗", FontSize = 13, FontWeight = FontWeights.Bold, Foreground = ThemeBrushes.Get(done ? "Status.Success" : "Status.Attention") };
                line.Children.Add(mark);
                var label = runner.Id == "vodka" || !RuntimeLabels.TryGetValue(c.Name, out var l) ? c.Name : l;
                var name = new TextBlock { Text = $"{label}  ({c.Ok}/{c.Total} files)", FontSize = 13, Foreground = ThemeBrushes.Get("Text.Body"), VerticalAlignment = VerticalAlignment.Center };
                Grid.SetColumn(name, 1);
                line.Children.Add(name);
                if (!done)
                {
                    var install = new Button { Content = "Install", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(12, 3, 12, 4), FontSize = 12 };
                    install.ToolTip = "Download " + c.Name + " with the Vodka runtime script and put it in " + (runner.Id == "vodka" ? "the Vodka folder" : "the bin folder");
                    var component = c.Name;
                    install.Click += async (_, _) =>
                    {
                        install.IsEnabled = false;
                        try
                        {
                            var ok = await InstallRuntimeComponentAsync(runner, component, msg => Dispatcher.BeginInvoke(() => { status.Text = msg; status.Visibility = Visibility.Visible; }));
                            if (ok) await RefreshRuntimePageAsync();
                            else install.IsEnabled = true;
                        }
                        catch (Exception ex)
                        {
                            // Logged and shown here, so a failed install never takes the launcher down silently.
                            LogRuntimeError(runner.Id, component, ex);
                            status.Text = "Install failed: " + ex.Message + "  (details in runtime.log)";
                            status.Visibility = Visibility.Visible;
                            install.IsEnabled = true;
                        }
                    };
                    Grid.SetColumn(install, 2);
                    line.Children.Add(install);
                }
                list.Children.Add(line);
            }
            list.Children.Add(status);
            column.Children.Add(list);
        }
        else
        {
            column.Children.Add(list);
        }
        return column;
    }

    /// <summary>
    /// Installs one missing component. Vodka's files go straight into its folder. For the other runners the same
    /// script (same URLs, same pinned SHA-256) downloads into a temporary folder, and every file whose hash matches
    /// a manifest file of that component is copied into the runner's bin folder at the manifest path.
    /// </summary>
    private async Task<bool> InstallRuntimeComponentAsync(RuntimeRunner runner, string component, Action<string> show)
    {
        var profile = RuntimeVodkaProfile();
        if (profile == null) { show("Vodka profile not found; its source supplies the runtime script."); return false; }
        if (runner.Id == "minixs")
        {
            // Downloads straight into the MiniXS folder, at the paths MiniXS reads (as its Runtime dialog does).
            Directory.CreateDirectory(MiniXsService.Dir);
            return await DownloadVodkaRuntimesAsync(profile, new[] { component }, show, MiniXsService.Dir);
        }
        var folder = runner.Folder();
        if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder)) { show("The runner folder was not found."); return false; }

        if (runner.Id == "vodka")
            return await DownloadVodkaRuntimesAsync(profile, new[] { component }, show);

        if (!TryRuntimeSet(runner.Id, RuntimeCheck.Manifest(), out var set)) { show("No runtime list for this runner."); return false; }
        var root = Path.Combine(folder, runner.RootInFolder);

        var stage = Path.Combine(Path.GetTempPath(), "AmericasLauncher-runtime-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(stage);
        try
        {
            show($"Downloading {component}...");
            if (!await DownloadVodkaRuntimesAsync(profile, new[] { component }, show, stage)) return false;

            // The script verified every file it downloaded against its pinned SHA-256; they are matched here by name.
            var staged = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var file in Directory.EnumerateFiles(stage, "*", SearchOption.AllDirectories))
                staged.TryAdd(Path.GetFileName(file), file);

            int copied = 0;
            var noSource = new List<string>();
            foreach (var f in set.Files.Where(f => f.Component == component))
            {
                if (!staged.TryGetValue(FileName(f.Path), out var src)) { noSource.Add(f.Path); continue; }
                var target = Path.Combine(root, f.Path);
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                File.Copy(src, target, true);
                copied++;
            }

            _runtimeNotice = noSource.Count == 0
                ? $"{component}: {copied} file(s) installed into {root}."
                : $"{component}: {copied} file(s) installed. No download source for {noSource.Count} file(s): {string.Join(", ", noSource)}";
            show(_runtimeNotice);
            return true;
        }
        finally
        {
            try { Directory.Delete(stage, true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
        }
    }

    private string? _runtimeNotice;

    private static string FileName(string path) => path.Replace('/', '\\').Split('\\')[^1];

    /// <summary>
    /// The runtime list of a runner. Vodka: its own manifest. The other runners share the bin layout of the Larpcity
    /// list, and only the files Vodka's runtime script downloads (matched by file name) are required.
    /// </summary>
    private static bool TryRuntimeSet(string runnerId, Dictionary<string, RuntimeCheck.RuntimeSet> manifest, out RuntimeCheck.RuntimeSet set)
    {
        if (runnerId == "vodka") return manifest.TryGetValue("vodka", out set!);
        if (runnerId == "minixs")
        {
            // MiniXS: the components of its own list (the same files as the MiniXS runtime dialog).
            set = null!;
            if (!manifest.TryGetValue("vodka", out var vodkaSet)) return false;
            var keys = MiniXsService.Runtimes.Select(r => r.Key).ToHashSet(StringComparer.OrdinalIgnoreCase);
            set = new RuntimeCheck.RuntimeSet(runnerId, vodkaSet.Files.Where(f => keys.Contains(f.Component)).ToList());
            return true;
        }
        set = null!;
        if (!manifest.TryGetValue("larpcity", out var layout) || !manifest.TryGetValue("vodka", out var vodka)) return false;
        var scriptNames = new HashSet<string>(vodka.Files.Select(f => FileName(f.Path)), StringComparer.OrdinalIgnoreCase);
        var files = layout.Files
            .Where(f => !f.Path.Contains("development", StringComparison.OrdinalIgnoreCase) && scriptNames.Contains(FileName(f.Path)))
            .ToList();
        // MFG Unlocker and DLSS INT8 are not in the runner's own hash list, so they are added from Vodka's list at Vodka's paths.
        var layoutNames = new HashSet<string>(layout.Files.Select(f => FileName(f.Path)), StringComparer.OrdinalIgnoreCase);
        files.AddRange(vodka.Files.Where(f => f.Component == "DLSSINT8" || (f.Component == "MFG" && !layoutNames.Contains(FileName(f.Path)))));
        set = new RuntimeCheck.RuntimeSet(runnerId, files);
        return true;
    }

    // The components of the other runners, in the order and with the names of the user's list.
    private static readonly string[] RuntimeOrder = { "D3D12", "DLSS", "DLSSRR", "DLSSINT8", "Streamline", "MFG", "FSR", "XeSS" };
    private static readonly Dictionary<string, string> RuntimeLabels = new()
    {
        ["D3D12"] = "Direct3D 12 Agility SDK",
        ["DLSS"] = "NVIDIA DLSS",
        ["DLSSRR"] = "NVIDIA DLSS Ray Reconstruction (optional)",
        ["DLSSINT8"] = "DLSS INT8 Accelerator",
        ["Streamline"] = "NVIDIA Streamline",
        ["MFG"] = "Universal MFG Unlocker",
        ["FSR"] = "AMD Fidelity SDK",
        ["XeSS"] = "Intel XeSS SDK",
    };

    private static RuntimeCheck.RuntimeResult PresenceResult(RuntimeCheck.RuntimeSet set, string root)
    {
        var groups = set.Files.GroupBy(f => f.Component).ToDictionary(g => g.Key, g => g.ToList());
        return new(RuntimeOrder.Where(groups.ContainsKey)
            .Select(k => new RuntimeCheck.ComponentResult(k, groups[k].Count(f => Present(root, f)), groups[k].Count))
            .ToList());
    }

    /// <summary>A file counts as there at its expected path, or anywhere under the bin folder with the same name.</summary>
    private static bool Present(string root, RuntimeCheck.RuntimeFile f)
    {
        if (File.Exists(Path.Combine(root, f.Path))) return true;
        try
        {
            return Directory.Exists(root) && Directory.EnumerateFiles(root, FileName(f.Path), SearchOption.AllDirectories).Any();
        }
        catch (IOException) { return false; }
        catch (UnauthorizedAccessException) { return false; }
    }

    private static void LogRuntimeError(string runnerId, string component, Exception ex)
    {
        try
        {
            var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AmericasLauncher");
            Directory.CreateDirectory(dir);
            File.AppendAllText(Path.Combine(dir, "runtime.log"),
                $"{DateTime.Now} install {runnerId}/{component}{Environment.NewLine}{ex}{Environment.NewLine}{Environment.NewLine}");
        }
        catch { /* logging must never crash the app */ }
    }

    // Vodka sits in _launchProfiles when it is not in the runner list (same fallback as MainWindow.CNF.cs).
    private RunnerProfile? RuntimeVodkaProfile() =>
        _profiles.FirstOrDefault(IsVodka) ?? _launchProfiles.FirstOrDefault(IsVodka);

    private static string RuntimeSummary(int ok, int total) => $"{ok} of {total}";

    private void SetRuntimeDot(Grid host, string state)
    {
        host.Children.Clear();
        if (state == "half")
        {
            host.Children.Add(new Ellipse { Width = 10, Height = 10, Fill = ThemeBrushes.Get("Status.Attention"), Clip = new RectangleGeometry(new Rect(0, 0, 5, 10)) });
            host.Children.Add(new Ellipse { Width = 10, Height = 10, Fill = ThemeBrushes.Get("Status.Success"), Clip = new RectangleGeometry(new Rect(5, 0, 5, 10)) });
            return;
        }
        host.Children.Add(new Ellipse
        {
            Width = 10, Height = 10,
            Fill = state switch
            {
                "black" => Brushes.Black,
                "yellow" => ThemeBrushes.Get("Status.Attention"),
                "green" => ThemeBrushes.Get("Status.Success"),
                _ => ThemeBrushes.Get("Text.Muted"),
            },
            Stroke = state == "black" ? ThemeBrushes.Get("Text.Muted") : Brushes.Transparent,
            StrokeThickness = 1,
        });
    }
}
