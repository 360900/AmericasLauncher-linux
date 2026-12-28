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
    private sealed record RuntimeTarget(BuiltInRunner Runner, Func<string?> Folder, string InstalledFile, string RootInFolder);

    private List<RuntimeTarget> RuntimeTargets() =>
    Offered<RuntimeTarget>(
    [
        new(BuiltInRunners.CnfOriginal, () => CnfOriginalFolder, Path.Combine("bin", "larp.exe"), "bin"),
        new(BuiltInRunners.CnfCommunity, () => CnfCommunityFolder, Path.Combine("bin", "larp.exe"), "bin"),
        new(BuiltInRunners.CnfAmd, () => CnfAmdFolder, Path.Combine("bin", "larp.exe"), "bin"),
        new(BuiltInRunners.CnfGimzzy, () => CnfGimzzyFolder, Path.Combine("bin", "launch.ps1"), "bin"),
        new(BuiltInRunners.Vodka, () => RuntimeVodkaProfile() is { } profile ? VodkaOutputDir(profile) : null, "vodka.exe", ""),
        new(BuiltInRunners.VodkaRdna, () => RuntimeVodkaRdnaProfile() is { } profile ? VodkaOutputDir(profile) : null, "vodka.exe", ""),
        new(BuiltInRunners.VodkaContinued, () => RuntimeVodkaContinuedProfile() is { } profile ? VodkaOutputDir(profile) : null, "vodka-continued.exe", ""),
        // These runtime rows belong to the AMD package, whichever card is chosen on the runner.
        new(BuiltInRunners.Bogdy, () => File.Exists(BogdyPackage.ExePath) ? BogdyPackage.Root
            : !RunnerService.BogdyNvidia && RuntimeBogdyProfile() is { } profile ? VodkaOutputDir(profile) : null, "victory-amd.exe", ""),
        new(BuiltInRunners.MiniXs, () => MiniXsService.Dir, "MiniXS.exe", ""),
        // LMB: its bin folder is the runtime folder. From v0.9.0 larp.exe is not in bin, so the launcher marks the install.
        new(BuiltInRunners.Lmb, () => LmbService.BinDir, LmbService.UsesNativeSetup ? @"..\larp-launcher.exe" : "larp.exe", ""),
    ], target => target.Runner);

    private async Task RefreshRuntimePageAsync()
    {
        if (RuntimePanel == null) return;
        var manifest = RuntimeCheck.Manifest();
        RuntimePanel.Children.Clear();
        if (_runtimeNotice != null)
            RuntimePanel.Children.Add(ThemeBrushes.Bind(new TextBlock { Text = _runtimeNotice, FontSize = 12, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(18, 14, 18, 0) }, TextBlock.ForegroundProperty, "Text.Secondary"));

        var targets = RuntimeTargets();
        for (int i = 0; i < targets.Count; i++)
        {
            var target = targets[i];
            var runner = target.Runner;
            var folder = target.Folder();
            bool installed = folder != null && File.Exists(Path.Combine(folder, target.InstalledFile));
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
                var root = string.IsNullOrEmpty(target.RootInFolder) ? folder! : Path.Combine(folder!, target.RootInFolder);
                // Vodka: every file is checked against its SHA-256. The other runners: only that the file is there.
                result = UsesDirectRuntime(runner.Id) ? await RuntimeCheck.VerifyAsync(set, root) : PresenceResult(set, root);
                var complete = result.Components.Count(c => c.Ok == c.Total);
                (state, badge) = complete == result.Components.Count && complete > 0 ? ("green", $"All {complete} components")
                    : complete == 0 ? ("yellow", "No runtime")
                    : ("half", $"{complete} of {result.Components.Count} components");
            }

            RuntimePanel.Children.Add(RuntimeRow(target, folder, exists, state, badge, result));
            if (i < targets.Count - 1)
                RuntimePanel.Children.Add(ThemeBrushes.Bind(new Border { Height = 1, Margin = new Thickness(18, 0, 18, 0) }, Border.BackgroundProperty, "Surface.Elevated"));
        }
    }

    private UIElement RuntimeRow(RuntimeTarget target, string? folder, bool exists, string state, string badge, RuntimeCheck.RuntimeResult? result)
    {
        var runner = target.Runner;
        var column = new StackPanel();

        var grid = new Grid { Margin = new Thickness(18, 14, 18, 10), Background = Brushes.Transparent, Cursor = Cursors.Hand };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        var dotHost = new Grid { Width = 10, Height = 10, Margin = new Thickness(0, 6, 14, 0), VerticalAlignment = VerticalAlignment.Top };
        SetRuntimeDot(dotHost, state);
        grid.Children.Add(dotHost);

        var text = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        text.Children.Add(ThemeBrushes.Bind(new TextBlock { Text = runner.Title, FontSize = 14, FontWeight = FontWeights.SemiBold }, TextBlock.ForegroundProperty, "Text.Heading"));
        if (!exists || folder == null)
            text.Children.Add(ThemeBrushes.Bind(new TextBlock { Text = "Folder not found", FontSize = 12, Margin = new Thickness(0, 4, 0, 0) }, TextBlock.ForegroundProperty, "Status.Attention"));
        else
            text.Children.Add(ThemeBrushes.Bind(new TextBlock { Text = folder, FontSize = 12, FontFamily = new FontFamily("Consolas"), Margin = new Thickness(0, 4, 0, 0), TextTrimming = TextTrimming.CharacterEllipsis }, TextBlock.ForegroundProperty, "Text.Muted"));
        Grid.SetColumn(text, 1);
        grid.Children.Add(text);

        var pill = ThemeBrushes.Bind(new Border
        {
            CornerRadius = new CornerRadius(6),
            Padding = new Thickness(8, 2, 8, 3),
            Margin = new Thickness(14, 0, 0, 0),
            VerticalAlignment = VerticalAlignment.Center,
            Child = ThemeBrushes.Bind(new TextBlock { Text = badge, FontSize = 11, FontWeight = FontWeights.SemiBold }, TextBlock.ForegroundProperty, "Text.Secondary"),
        }, Border.BackgroundProperty, "Surface.Elevated");
        Grid.SetColumn(pill, 2);
        grid.Children.Add(pill);

        var chevron = ThemeBrushes.Bind(new TextBlock { Text = "\u25B8", FontSize = 13, Margin = new Thickness(12, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center }, TextBlock.ForegroundProperty, "Text.Muted");
        Grid.SetColumn(chevron, 3);
        grid.Children.Add(chevron);
        column.Children.Add(grid);

        var list = new StackPanel { Margin = new Thickness(42, 0, 18, 14), Visibility = Visibility.Collapsed };
        var status = ThemeBrushes.Bind(new TextBlock { FontSize = 12, Margin = new Thickness(0, 6, 0, 0), TextWrapping = TextWrapping.Wrap, Visibility = Visibility.Collapsed }, TextBlock.ForegroundProperty, "Text.Muted");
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
                var mark = ThemeBrushes.Bind(new TextBlock { Text = done ? "✓" : "✗", FontSize = 13, FontWeight = FontWeights.Bold }, TextBlock.ForegroundProperty, done ? "Status.Success" : "Status.Attention");
                line.Children.Add(mark);
                var label = UsesDirectRuntime(runner.Id) || !RuntimeLabels.TryGetValue(c.Name, out var displayName) ? c.Name : displayName;
                var name = ThemeBrushes.Bind(new TextBlock { Text = $"{label}  ({c.Ok}/{c.Total} files)", FontSize = 13, VerticalAlignment = VerticalAlignment.Center }, TextBlock.ForegroundProperty, "Text.Body");
                Grid.SetColumn(name, 1);
                line.Children.Add(name);
                if (!done)
                {
                    var install = new Button { Content = "Install", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(12, 3, 12, 4), FontSize = 12 };
                    // The runtime row already knows the exact target, including installations
                    // the player moved. A direct download can belong to several runners.
                    install.ToolTip = $"{runner.Title} / {c.Name}\n{Path.Combine(folder!, target.RootInFolder)}";
                    var component = c.Name;
                    install.Click += async (_, _) =>
                    {
                        install.IsEnabled = false;
                        try
                        {
                            var ok = await InstallRuntimeComponentAsync(target, component, msg => Dispatcher.BeginInvoke(() => { status.Text = msg; status.Visibility = Visibility.Visible; }));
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
    /// Install one missing runtime component. DirectRuntime profiles use their own output
    /// folder. LMB runs its bundled script, and MiniXS supplies a destination to Vodka's script.
    /// CNF needs a different folder layout, so download to a temporary directory first and
    /// copy the verified files to the paths listed in the CNF manifest.
    /// </summary>
    private async Task<bool> InstallRuntimeComponentAsync(RuntimeTarget target, string component, Action<string> show)
    {
        var runner = target.Runner;
        var profile = UsesDirectRuntime(runner.Id) ? _runnerRegistry.FindProfile(runner.Id) : RuntimeVodkaProfile();
        if (profile == null) { show("Vodka profile not found; its source supplies the runtime script."); return false; }
        if (runner.Id == RunnerIds.Lmb)
        {
            // LMB's own get-runtimes.ps1 downloads straight into its bin folder, as its runtime dialog does.
            if (!Directory.Exists(LmbService.BinDir)) { show("Install Larp More Better first."); return false; }
            if (component == DlssNeuralRendering.Key)
            {
                // Not in LMB's script ("Unknown component 'DLSSNR'"): its pinned archive, as LMB's Runtime dialog does.
                var nrLog = _runnerLogs.Get(runner.Id);
                var nrOk = await DlssNeuralRendering.InstallForLmbAsync(LmbService.BinDir, line =>
                {
                    nrLog.Write(line);
                    show(line);
                }, System.Threading.CancellationToken.None);
                _runtimeNotice = nrOk ? $"{component}: installed into {LmbService.BinDir}." : $"{component}: did not finish. Check the log.";
                show(_runtimeNotice);
                return nrOk;
            }
            var lmbScript = Path.Combine(AppContext.BaseDirectory, "assets", "lmb", "get-runtimes.ps1");
#if AVALONIA
            int lmbCode = 0;
            try
            {
                await VodkaRuntimeDownload.DownloadAsync(lmbScript, new[] { component }, LmbService.BinDir, line =>
                {
                    _runnerLogs.Get(runner.Id).Write(line);
                    show(line);
                });
            }
            catch (Exception ex)
            {
                lmbCode = 1;
                _runnerLogs.Get(runner.Id).Write($"[!!] {ex.Message}");
                show(ex.Message);
            }
#else
            string Q(string v) => "'" + v.Replace("'", "''") + "'";
            var lmbCommand = $"& {Q(lmbScript)} -Destination {Q(LmbService.BinDir)} -Components {Q(component)}";
            var lmbCode = await ProcessRunner.RunAsync("powershell.exe",
                $"-NoProfile -ExecutionPolicy Bypass -Command \"{lmbCommand}\"",
                LmbService.Root, line =>
                {
                    _runnerLogs.Get(runner.Id).Write(line);
                    show(line);
                });
#endif
            _runtimeNotice = lmbCode == 0 ? $"{component}: installed into {LmbService.BinDir}." : $"{component}: did not finish (exit code {lmbCode}). Check the log.";
            show(_runtimeNotice);
            return lmbCode == 0;
        }
        if (runner.Id == RunnerIds.MiniXs)
        {
            // Downloads straight into the MiniXS folder, at the paths MiniXS reads (as its Runtime dialog does).
            Directory.CreateDirectory(MiniXsService.Dir);
            return await DownloadVodkaRuntimesAsync(profile, new[] { component }, show, MiniXsService.Dir, runner.Id);
        }
        var folder = target.Folder();
        if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder)) { show("The runner folder was not found."); return false; }

        if (UsesDirectRuntime(runner.Id))
            return await DownloadVodkaRuntimesAsync(profile, new[] { component }, show);

        if (!TryRuntimeSet(runner.Id, RuntimeCheck.Manifest(), out var set)) { show("No runtime list for this runner."); return false; }
        var root = Path.Combine(folder, target.RootInFolder);

        var stage = Path.Combine(Path.GetTempPath(), "AmericasLauncher-runtime-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(stage);
        try
        {
            show($"Downloading {component}...");
            if (!await DownloadVodkaRuntimesAsync(profile, new[] { component }, show, stage, runner.Id)) return false;

            // The script verified every file it downloaded against its pinned SHA-256; they are matched here by name.
            var staged = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var file in Directory.EnumerateFiles(stage, "*", SearchOption.AllDirectories))
                staged.TryAdd(Path.GetFileName(file), file);

            int copied = 0;
            var noSource = new List<string>();
            foreach (var f in set.Files.Where(f => f.Component == component))
            {
                if (!staged.TryGetValue(FileName(f.Path), out var src)) { noSource.Add(f.Path); continue; }
                var destination = Path.Combine(root, f.Path);
                Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
                File.Copy(src, destination, true);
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
        // Project-Kovak and VIctory-Bogdy need the same runtime files as Vodka.
        if (runnerId is RunnerIds.Vodka or RunnerIds.VodkaRdna or RunnerIds.VodkaContinued or RunnerIds.Kovak or RunnerIds.Bogdy)
            return manifest.TryGetValue(runnerId is RunnerIds.Kovak or RunnerIds.Bogdy or RunnerIds.VodkaContinued ? RunnerIds.Vodka : runnerId, out set!);
        if (runnerId == RunnerIds.Lmb)
        {
            // LMB uses the same component files as Vodka, downloaded by its own get-runtimes.ps1. DLSS 5 Neural
            // Rendering is the exception: its own installer puts it under dlssnr\ in LMB's bin folder.
            set = null!;
            if (!manifest.TryGetValue(RunnerIds.Vodka, out var lmbVodka)) return false;
            set = new RuntimeCheck.RuntimeSet(runnerId, lmbVodka.Files
                .Select(f => f.Component == DlssNeuralRendering.Key ? f with { Path = DlssNeuralRendering.LmbPathOf(f.Path) } : f)
                .ToList());
            return true;
        }
        if (runnerId == RunnerIds.MiniXs)
        {
            // MiniXS: the components of its own list (the same files as the MiniXS runtime dialog).
            set = null!;
            if (!manifest.TryGetValue(RunnerIds.Vodka, out var vodkaSet)) return false;
            var keys = MiniXsService.Runtimes.Select(r => r.Key).ToHashSet(StringComparer.OrdinalIgnoreCase);
            set = new RuntimeCheck.RuntimeSet(runnerId, vodkaSet.Files.Where(f => keys.Contains(f.Component)).ToList());
            return true;
        }
        set = null!;
        if (!manifest.TryGetValue("larpcity", out var layout) || !manifest.TryGetValue(RunnerIds.Vodka, out var vodka)) return false;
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
    private static readonly string[] RuntimeOrder = { "D3D12", "DLSS", "DLSSRR", "DLSSINT8", "Streamline", "MFG", "FSR", "XeSS", "DLSSLATEWARP", "DLSSNR" };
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
        ["DLSSLATEWARP"] = "NVIDIA Reflex 2 Frame Warp",
        ["DLSSNR"] = "NVIDIA DLSS 5 Neural Rendering",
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

    private RunnerProfile? RuntimeVodkaProfile() =>
        _runnerRegistry.FindProfile(RunnerIds.Vodka);

    /// <summary>Vodka-RDNA: its own source supplies its runtime script and build output.</summary>
    private RunnerProfile? RuntimeVodkaRdnaProfile() =>
        _runnerRegistry.FindProfile(RunnerIds.VodkaRdna);

    /// <summary>Vodka Continued: its build output and runtime files beside its exe.</summary>
    private RunnerProfile? RuntimeVodkaContinuedProfile() =>
        _runnerRegistry.FindProfile(RunnerIds.VodkaContinued);

    /// <summary>Use the runner's own profile to resolve and verify runtimes beside its executable.</summary>
    private static bool UsesDirectRuntime(string id) => RunnerRegistry.FindBuiltInDefinition(id)?.Supports(RunnerCapability.DirectRuntime) == true;

    private RunnerProfile? RuntimeBogdyProfile() =>
        _runnerRegistry.FindProfile(RunnerIds.Bogdy);

    /// <summary>Project-Kovak: its own source supplies its runtime script and build output.</summary>
    private RunnerProfile? RuntimeKovakProfile() =>
        _runnerRegistry.FindProfile(RunnerIds.Kovak);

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
        var dot = new Ellipse { Width = 10, Height = 10, StrokeThickness = 1 };
        dot.SetResourceReference(Shape.FillProperty, state switch
        {
            "black" => "Surface.Inset",
            "yellow" => "Status.Attention",
            "green" => "Status.Success",
            _ => "Text.Muted",
        });
        if (state == "black") dot.SetResourceReference(Shape.StrokeProperty, "Text.Muted");
        else dot.Stroke = Brushes.Transparent;
        host.Children.Add(dot);
    }
}
