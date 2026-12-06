// SPDX-License-Identifier: GPL-2.0-only
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// CNF (git.gtahub.st/recklessfish/CNF-Larp), a sub-page of Launch after ReVIctory. Install downloads larp.zip from a
/// release, extracts it into %LOCALAPPDATA%\CNF-Larp and writes game-dir.txt there with the Game Folder path only.
/// Play Series S / Play Series X run series-s.cmd / series-x.cmd in that folder, and their output shows in the log.
/// </summary>
public partial class MainWindow
{
    private const string CnfSite = "https://git.gtahub.st";
    private const string CnfRepo = "recklessfish/CNF-Larp";
    private const string CnfPage = CnfSite + "/" + CnfRepo + "/";
    private const string CnfZipName = "larp.zip";

    private bool _cnfBusy;
    private bool _cnfRunning;
    private string? _cnfNote;
    private string? _cnfLatestTag;
    private string? _cnfLatestUrl;
    private Action<string>? _cnfSend;
    private CancellationTokenSource? _cnfCts;
    private readonly ConcurrentQueue<string> _cnfLogQueue = new();

    // Linux: the prefix's %LOCALAPPDATA%, where CNF (run through Proton) keeps its saves and mods.
    private static string CnfFolderPath => Path.Combine(Paths.GameLocalAppData, "CNF-Larp");

    private bool CnfInstalled => !string.IsNullOrEmpty(_config.CnfTag) && Directory.Exists(CnfFolderPath);

    private void CnfLog(string msg) => _cnfLogQueue.Enqueue(msg);

    private void UpdateCnfState()
    {
        if (CnfStatusText == null) return;
        var installed = CnfInstalled;
        var hasUpdate = _cnfLatestTag != null && installed && !string.Equals(_config.CnfTag, _cnfLatestTag, StringComparison.OrdinalIgnoreCase);

        if (_cnfNote != null) CnfStatusText.Text = _cnfNote;
        else if (_cnfBusy) CnfStatusText.Text = "Working...";
        else if (_cnfRunning) CnfStatusText.Text = "Running...";
        else if (!installed) CnfStatusText.Text = "Not installed yet. Click Install.";
        else if (hasUpdate) CnfStatusText.Text = $"Installed: {_config.CnfTag}. Update available: {_cnfLatestTag}.";
        else CnfStatusText.Text = $"Installed: {_config.CnfTag}" + (_cnfLatestTag == null ? "" : " (up to date).");

        CnfInstallButton.IsEnabled = !_cnfBusy && !_cnfRunning;
        CnfCheckButton.IsEnabled = !_cnfBusy && !_cnfRunning;
        CnfPlaySButton.IsEnabled = installed && !_cnfBusy && !_cnfRunning;
        CnfPlayXButton.IsEnabled = installed && !_cnfBusy && !_cnfRunning;
        CnfStopButton.IsEnabled = _cnfRunning;
    }

    private static async Task<System.Text.Json.JsonElement> GetCnfApiAsync(string path)
    {
        using var resp = await NvidiaHttp.GetAsync($"{CnfSite}/api/v1/repos/{CnfRepo}/{path}");
        resp.EnsureSuccessStatusCode();
        using var doc = System.Text.Json.JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
        return doc.RootElement.Clone();
    }

    /// <summary>The larp.zip of a release (else the first zip); "" when there is none.</summary>
    private static string CnfAssetUrl(System.Text.Json.JsonElement release)
    {
        if (!release.TryGetProperty("assets", out var assets) || assets.ValueKind != System.Text.Json.JsonValueKind.Array) return "";
        var fallback = "";
        foreach (var asset in assets.EnumerateArray())
        {
            var name = JsonText(asset, "name");
            var url = JsonText(asset, "browser_download_url");
            if (!name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)) continue;
            if (string.Equals(name, CnfZipName, StringComparison.OrdinalIgnoreCase)) return url;
            if (fallback.Length == 0) fallback = url;
        }
        return fallback;
    }

    private async Task<bool> CnfFetchLatestAsync()
    {
        try
        {
            var release = await GetCnfApiAsync("releases/latest");
            var tag = JsonText(release, "tag_name");
            var url = CnfAssetUrl(release);
            if (tag.Length == 0 || url.Length == 0) throw new InvalidOperationException($"the newest release has no {CnfZipName}.");
            _cnfLatestTag = tag;
            _cnfLatestUrl = url;
            return true;
        }
        catch (Exception ex)
        {
            _cnfLatestTag = null;
            _cnfLatestUrl = null;
            _cnfNote = "Could not read the CNF release page: " + ex.Message;
            return false;
        }
    }

    private async void CnfCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_cnfBusy || _cnfRunning) return;
        _cnfBusy = true;
        _cnfNote = "Checking for updates...";
        UpdateCnfState();
        try
        {
            if (await CnfFetchLatestAsync())
                _cnfNote = string.IsNullOrEmpty(_config.CnfTag) ? $"Latest release: {_cnfLatestTag}. Click Install to download it."
                    : string.Equals(_cnfLatestTag, _config.CnfTag, StringComparison.OrdinalIgnoreCase) ? $"Up to date ({_cnfLatestTag})."
                    : $"A new release is available ({_config.CnfTag} -> {_cnfLatestTag}). Click Install to update.";
        }
        finally
        {
            _cnfBusy = false;
            UpdateCnfState();
        }
    }

    private void CnfGitHub_Click(object sender, RoutedEventArgs e) =>
        Process.Start(new ProcessStartInfo(CnfPage) { UseShellExecute = true });

    private void CnfInstall_Click(object sender, RoutedEventArgs e) => CnfInstallMenu.IsOpen = true;

    private async void CnfInstallLast_Click(object sender, RoutedEventArgs e)
    {
        CnfInstallMenu.IsOpen = false;
        if (_cnfLatestTag == null || _cnfLatestUrl == null)
        {
            if (!await CnfFetchLatestAsync()) { UpdateCnfState(); return; }
        }
        await CnfInstallAsync(_cnfLatestTag!, _cnfLatestUrl!);
    }

    /// <summary>Install old: lists the releases with a larp.zip and installs the one picked.</summary>
    private async void CnfInstallOld_Click(object sender, RoutedEventArgs e)
    {
        CnfInstallMenu.IsOpen = false;
        if (_cnfBusy || _cnfRunning) return;
        _cnfBusy = true;
        _cnfNote = "Loading releases...";
        UpdateCnfState();
        var list = new List<(string Tag, string Url, bool Pre)>();
        try
        {
            var releases = await GetCnfApiAsync("releases?limit=30");
            if (releases.ValueKind == System.Text.Json.JsonValueKind.Array)
                foreach (var release in releases.EnumerateArray())
                {
                    var tag = JsonText(release, "tag_name");
                    var url = CnfAssetUrl(release);
                    if (tag.Length == 0 || url.Length == 0) continue;
                    var pre = release.TryGetProperty("prerelease", out var p) && p.ValueKind == System.Text.Json.JsonValueKind.True;
                    list.Add((tag, url, pre));
                }
        }
        catch (Exception ex)
        {
            _cnfNote = "Could not load the CNF releases: " + ex.Message;
        }
        finally
        {
            _cnfBusy = false;
            if (list.Count > 0) _cnfNote = null;
            UpdateCnfState();
        }
        if (list.Count == 0)
        {
            if (_cnfNote == null) LocBox.Show("No releases with a larp.zip were found.", "CNF", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var win = NewDialog("Install an older version", 520, 560);
        var stack = new StackPanel();
        foreach (var (tag, url, pre) in list)
        {
            var label = tag + (pre ? "  (experimental)" : "") + (string.Equals(tag, _config.CnfTag, StringComparison.OrdinalIgnoreCase) ? "  (installed)" : "");
            var button = new Button
            {
                Content = label,
                Style = (Style)FindResource("SecondaryButton"),
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Padding = new Thickness(14, 8, 14, 8),
                Margin = new Thickness(0, 0, 0, 6)
            };
            button.Click += async (_, _) =>
            {
                win.Close();
                await CnfInstallAsync(tag, url);
            };
            stack.Children.Add(button);
        }
        var close = new Button { Content = "Close", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        win.Content = DialogLayout(new UIElement[] { Txt("Choose a CNF release to download:", 14, "#F8FAFC"), new ScrollViewer { Content = stack, Height = 410, VerticalScrollBarVisibility = ScrollBarVisibility.Auto } }, close);
        win.ShowDialog();
    }

    /// <summary>Downloads larp.zip, extracts it into the CNF folder, and writes game-dir.txt with the Game Folder path.</summary>
    private async Task CnfInstallAsync(string tag, string url)
    {
        if (_cnfBusy || _cnfRunning) return;
        if (string.IsNullOrWhiteSpace(_config.GameFolder) || !Directory.Exists(_config.GameFolder))
        {
            LocBox.Show("Set the Game Folder in Settings first. game-dir.txt is written with it.", "CNF", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var zipPath = Path.Combine(Path.GetTempPath(), "AmericasLauncher-larp.zip");
        var dir = CnfFolderPath;
        _cnfBusy = true;
        _cnfNote = "Downloading larp.zip...";
        UpdateCnfState();
        try
        {
            using (var resp = await NvidiaHttp.GetAsync(url, System.Net.Http.HttpCompletionOption.ResponseHeadersRead))
            {
                resp.EnsureSuccessStatusCode();
                await using var fs = File.Create(zipPath);
                await resp.Content.CopyToAsync(fs);
            }
            Directory.CreateDirectory(dir);
            var root = Path.GetFullPath(dir) + Path.DirectorySeparatorChar;
            using (var zip = ZipFile.OpenRead(zipPath))
            {
                foreach (var entry in zip.Entries)
                {
                    var target = Path.GetFullPath(Path.Combine(dir, entry.FullName.Replace('\\', '/')));
                    if (!target.StartsWith(root, StringComparison.OrdinalIgnoreCase))
                        throw new InvalidDataException("unsafe path in the zip: " + entry.FullName);
                    if (entry.FullName.EndsWith('/') || entry.FullName.EndsWith('\\'))
                    {
                        Directory.CreateDirectory(target);
                        continue;
                    }
                    Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                    entry.ExtractToFile(target, overwrite: true);
                }
            }
            CnfWriteGameDir(dir, _config.GameFolder);

            _config.CnfTag = tag;
            _configService.Save(_config);
            _cnfLatestTag = tag;
            _cnfNote = null;
            CnfLog($"Installed CNF {tag} into {dir}. Game folder: {Proton.WinPath(_config.GameFolder)}");
        }
        catch (Exception ex)
        {
            _cnfNote = "Install failed: " + ex.Message;
        }
        finally
        {
            _cnfBusy = false;
            try { if (File.Exists(zipPath)) File.Delete(zipPath); } catch (IOException) { }
            UpdateCnfState();
        }
    }

    private void CnfPlayS_Click(object sender, RoutedEventArgs e) => _ = CnfRunAsync("series-s.cmd");

    private void CnfPlayX_Click(object sender, RoutedEventArgs e) => _ = CnfRunAsync("series-x.cmd");

    /// <summary>Runs one of the .cmd files in the CNF folder; its output goes to the log below.</summary>
    private async Task CnfRunAsync(string script)
    {
        if (!CnfInstalled || _cnfRunning || _cnfBusy) return;
        var path = Path.Combine(CnfFolderPath, script);
        if (!File.Exists(path))
        {
            LocBox.Show($"{script} is not in the CNF folder. Install CNF again.", "CNF", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        // A package unpacked before this launcher wrote game_dir (or by hand) has none: it is the Game Folder.
        if (CnfIniGameDir(CnfFolderPath) == "" && !string.IsNullOrWhiteSpace(_config.GameFolder) && Directory.Exists(_config.GameFolder))
        {
            CnfWriteGameDir(CnfFolderPath, _config.GameFolder);
            CnfLog($"options.ini had no game folder: set to {Proton.WinPath(_config.GameFolder)}");
        }
        var cts = new CancellationTokenSource();
        _cnfCts = cts;
        _cnfRunning = true;
        var autoStopped = false;
        _cnfNote = null;
        UpdateCnfState();
        CnfLog($"> {script}");
        try
        {
            // The script ends with a pause ("Press any key to continue"): the game has closed, so the cmd window is stopped.
            void Line(string line)
            {
                CnfLog(line);
                if (!autoStopped && line.Contains("Press any key to continue", StringComparison.OrdinalIgnoreCase))
                {
                    autoStopped = true;
                    cts.Cancel();
                }
            }
            var code = OperatingSystem.IsLinux()
                ? await CnfRunLinuxAsync(script == "series-s.cmd", Line, cts.Token)
                : await ProcessRunner.RunInteractiveAsync("cmd.exe", $"/c {script}", CnfFolderPath, Line,
                    send => { _cnfSend = send; }, cts.Token);
            CnfLog(autoStopped ? $"{script} closed: the game has exited, so the window was stopped." : $"{script} finished with code {code}.");
        }
        catch (OperationCanceledException)
        {
            CnfLog(autoStopped ? $"{script} closed: the game has exited, so the window was stopped." : $"{script} stopped.");
        }
        catch (Exception ex)
        {
            CnfLog("ERROR: " + ex.Message);
        }
        finally
        {
            _cnfSend = null;
            _cnfCts = null;
            cts.Dispose();
            _cnfRunning = false;
            UpdateCnfState();
        }
    }

    private void CnfStop_Click(object sender, RoutedEventArgs e) => _cnfCts?.Cancel();

    /// <summary>
    /// Writes the game's folder where CNF reads it: options.ini's game_dir line (packages from 2026-12-05 on) and
    /// game-dir.txt (older ones). Linux: as CNF sees it under Proton (Z:\...). An options.ini without a game_dir
    /// line is an older package's, which would refuse the key, so it is left alone.
    /// </summary>
    private static void CnfWriteGameDir(string dir, string gameFolder)
    {
        var path = Proton.WinPath(gameFolder);
        File.WriteAllText(Path.Combine(dir, "game-dir.txt"), path);
        var ini = Path.Combine(dir, "options.ini");
        if (!File.Exists(ini)) return;
        var lines = File.ReadAllLines(ini).ToList();
        var at = lines.FindLastIndex(l => System.Text.RegularExpressions.Regex.IsMatch(l, @"^\s*game_dir\s*="));
        if (at < 0) return;
        lines[at] = "game_dir = " + path;
        File.WriteAllLines(ini, lines, new System.Text.UTF8Encoding(true));   // as Windows PowerShell's Set-Content -Encoding UTF8
    }

    /// <summary>options.ini's game_dir value ("" when the line is there but empty), or null when it has no such line.</summary>
    private static string? CnfIniGameDir(string dir)
    {
        var ini = Path.Combine(dir, "options.ini");
        if (!File.Exists(ini)) return null;
        foreach (var l in File.ReadLines(ini))
        {
            var m = System.Text.RegularExpressions.Regex.Match(l, @"^\s*game_dir\s*=(.*)$");
            if (m.Success) return m.Groups[1].Value.Trim().Trim('"');
        }
        return null;
    }

    /// <summary>The add-ons CNF knows by name, with the store id the game asks about (bin\options.ps1).</summary>
    private static readonly Dictionary<string, string> CnfAddons = new() { ["ultimate"] = "9PN4LLBR8RCH", ["vcp"] = "9PLVSSH8849X" };

    private static readonly string[] CnfResolutions = ["3840x2160", "2560x1440", "1920x1080", "1664x936", "1280x720"];

    /// <summary>A path as written in CNF's files (Z:\..., another drive of the prefix, or a Linux path) as a Linux path.</summary>
    private static string CnfUnixPath(string p)
    {
        if (p.StartsWith('/')) return p;
        if (p.Length >= 2 && p[1] == ':' && char.IsLetter(p[0]))
        {
            var rest = p[2..].Replace('\\', '/').TrimStart('/');
            var drive = Path.Combine(Paths.Prefix, "dosdevices", char.ToLowerInvariant(p[0]) + ":");
            var root = char.ToUpperInvariant(p[0]) == 'Z' ? "/" : (new DirectoryInfo(drive).ResolveLinkTarget(true)?.FullName ?? drive);
            return Path.Combine(root, rest);
        }
        return p;
    }

    /// <summary>
    /// Linux: what bin\launch.ps1 (started by series-s.cmd / series-x.cmd) does, since Proton has no PowerShell.
    /// Reads options.ini (bin\options.ps1's rules), sets the LARP_* switches and starts bin\larp.exe through Proton.
    /// The DLSS, Streamline and FSR files configure.cmd would fetch are fetched first when missing.
    /// Its output goes to the log and to logs\play.log, as the script writes it.
    /// </summary>
    private async Task<int> CnfRunLinuxAsync(bool seriesS, Action<string> line, CancellationToken ct)
    {
        var here = CnfFolderPath;
        var bin = Path.Combine(here, "bin");
        var ini = Path.Combine(here, "options.ini");

        // options.ini: `key = value` lines, `;` or `#` starts a comment. A key left out has the value below.
        var opt = new Dictionary<string, string>
        {
            ["game_dir"] = "", ["frame_rate"] = "60", ["resolution"] = "default", ["stream_budget"] = "default", ["licenses"] = "all"
        };
        if (File.Exists(ini))
            foreach (var raw in File.ReadLines(ini))
            {
                var t = raw.Trim();
                if (t.Length == 0 || t[0] is ';' or '#') continue;
                var kv = t.Split('=', 2);
                var k = kv[0].Trim().ToLowerInvariant();
                if (kv.Length < 2 || !opt.ContainsKey(k)) throw new InvalidOperationException($"{ini}: not an option: {raw}");
                // The folder is the rest of its line as written (it may hold a ; or #); any other value ends at a comment.
                opt[k] = k == "game_dir"
                    ? kv[1].Trim().Trim('"')
                    : System.Text.RegularExpressions.Regex.Replace(kv[1], "[;#].*$", "").Trim().ToLowerInvariant();
            }
        if (opt["frame_rate"] is not ("30" or "40" or "60"))
            throw new InvalidOperationException($"{ini}: frame_rate is 30, 40 or 60, not {opt["frame_rate"]}");
        if (opt["resolution"] != "default" && !CnfResolutions.Contains(opt["resolution"]))
            throw new InvalidOperationException($"{ini}: resolution is default or one of {string.Join(", ", CnfResolutions)}, not {opt["resolution"]}");
        if (!System.Text.RegularExpressions.Regex.IsMatch(opt["stream_budget"], "^(default|[1-9][0-9]{0,6})$"))
            throw new InvalidOperationException($"{ini}: stream_budget is default or a number of MB (as 2000), not {opt["stream_budget"]}");
        var owned = opt["licenses"] switch
        {
            "none" => new List<string>(),
            "all" => CnfAddons.Keys.ToList(),
            var v => v.Split(',').Select(x => x.Trim()).Distinct().ToList()
        };
        if (owned.FirstOrDefault(n => !CnfAddons.ContainsKey(n)) is { } bad)
            throw new InvalidOperationException($"{ini}: licenses is none, all, or names of {string.Join(", ", CnfAddons.Keys)} separated by commas, not {opt["licenses"]}");

        // The game's folder: options.ini's game_dir, or game-dir.txt for a package from before it.
        var gameDir = opt["game_dir"];
        var gameFile = Path.Combine(here, "game-dir.txt");
        if (gameDir == "" && File.Exists(gameFile)) gameDir = (File.ReadLines(gameFile).FirstOrDefault() ?? "").Trim();
        if (gameDir == "") throw new InvalidOperationException($"no game folder in {ini}: set the Game Folder in Settings");
        var title = Path.Combine(CnfUnixPath(gameDir), "game_scarlett_master.exe");
        if (!File.Exists(title)) throw new InvalidOperationException($"no game at {title}: set the Game Folder in Settings and install CNF again");

        await CnfLibraries.FetchMissingAsync(bin, line, ct);

        // Only these switches: none taken over from the environment the launcher was started in.
        var env = new Dictionary<string, string?>();
        foreach (System.Collections.DictionaryEntry e in Environment.GetEnvironmentVariables())
            if (e.Key is string name && name.StartsWith("LARP_", StringComparison.Ordinal)) env[name] = null;
        env["LARP_CACHE_DIR"] = Proton.WinPath(Path.Combine(here, "cache"));
        env["LARP_DATA_DIR"] = Proton.WinPath(Path.Combine(here, "data"));
        env["LARP_FRAME_RATE"] = opt["frame_rate"];
        if (opt["resolution"] != "default") env["LARP_RESOLUTION"] = opt["resolution"];
        env["LARP_DLSS_PATH"] = Proton.WinPath(Path.Combine(bin, "dlss"));
        env["LARP_FSR_PATH"] = Proton.WinPath(Path.Combine(bin, "fsr"));
        if (owned.Count > 0) env["LARP_OWNED"] = string.Join(',', owned.Select(n => CnfAddons[n]));
        // Mouse and keyboard as a pad while bindings.ini sits beside options.ini.
        var bindings = Path.Combine(here, "bindings.ini");
        if (File.Exists(bindings)) env["LARP_MNK_BINDINGS"] = Proton.WinPath(bindings);

        var logs = Path.Combine(here, "logs");
        foreach (var d in new[] { Path.Combine(here, "cache"), Path.Combine(here, "data"), logs }) Directory.CreateDirectory(d);
        var log = Path.Combine(logs, "play.log");

        var args = $"run \"{Proton.WinPath(title)}\" --execute";
        if (seriesS) args += " --console series-s";
        if (opt["stream_budget"] != "default") args += $" --stream-budget {opt["stream_budget"]}";
        args += " -- -skipToIIS";
        line($"game: {Proton.WinPath(title)}, as an Xbox Series {(seriesS ? "S" : "X")}");
        line($"options.ini: {opt["frame_rate"]} frames a second, output size {opt["resolution"]}, stream budget {opt["stream_budget"]}, add-ons owned: {(owned.Count > 0 ? string.Join(", ", owned) : "none")}");
        var absent = CnfLibraries.Missing(bin);
        if (absent.Count > 0) line($"not in bin\\: {string.Join(", ", absent)} (the game runs without)");
        line($"log:  {log}");

        await using var playLog = new StreamWriter(log, append: false) { AutoFlush = true };
        var gate = new object();
        void Both(string text)
        {
            lock (gate) playLog.WriteLine(text);
            line(text);
        }
        var code = await ProcessRunner.RunInteractiveAsync(Path.Combine(bin, "larp.exe"), args, here, Both,
            send => { _cnfSend = send; }, ct, env);
        line($"exit {code}");
        return code;
    }

    /// <summary>The CNF saves folder: %LOCALAPPDATA%\CNF-Larp\data\TITLE_ID\saves, or null until the game has made it.</summary>
    private static string? CnfSavesPath => FindSavesFolderIn(Path.Combine(CnfFolderPath, "data"));

    private static string CnfModsPath => Path.Combine(CnfFolderPath, "mods");

    /// <summary>Shows the CNF saves and mods folders on the Save and Mods pages. The mods folder is created when missing.</summary>
    private void RefreshCnfPaths()
    {
        if (CnfSavePathBox == null || CnfModsPathBox == null) return;
        var saves = CnfSavesPath;
        CnfSavePathBox.Text = saves ?? "Not found yet. Start CNF once so its data\\TITLE_ID\\saves folder is created, then press Refresh.";
        CnfSaveOpenButton.IsEnabled = saves != null;
        CnfModsPathBox.Text = CnfModsPath;
        try
        {
            Directory.CreateDirectory(CnfModsPath);
            CnfModsOpenButton.IsEnabled = true;
        }
        catch (Exception ex)
        {
            CnfModsOpenButton.IsEnabled = false;
            CnfLog("The CNF folders could not be created: " + ex.Message);
        }
    }

    private void CnfSaveOpen_Click(object sender, RoutedEventArgs e)
    {
        if (CnfSavesPath is string saves) OpenFolder(saves);
    }

    private void CnfSaveRefresh_Click(object sender, RoutedEventArgs e) => RefreshCnfPaths();

    private void CnfModsOpen_Click(object sender, RoutedEventArgs e)
    {
        Directory.CreateDirectory(CnfModsPath);
        OpenFolder(CnfModsPath);
    }

    private void CnfInputBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        SendCnfInput();
    }

    private void CnfSend_Click(object sender, RoutedEventArgs e) => SendCnfInput();

    /// <summary>The input line works at any time; it reaches the script only while one is running.</summary>
    private void SendCnfInput()
    {
        var text = CnfInputBox.Text;
        CnfInputBox.Clear();
        CnfLog($"> {text}");
        if (_cnfSend != null) _cnfSend(text);
        else CnfLog("(No script is running, so nothing received this.)");
    }
}
