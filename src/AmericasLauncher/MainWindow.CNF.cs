// SPDX-License-Identifier: GPL-2.0-only
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading;
#if AVALONIA
using Avalonia.Controls.Documents;
#else
using Microsoft.Win32;
using System.Windows.Documents;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// CNF (git.gtahub.st/recklessfish/CNF-Larp), a sub-page of Launch after ReVIctory. Install downloads larp.zip from a
/// release, extracts it into %LOCALAPPDATA%\CNF-Larp and then runs configure.cmd in the log.
/// Play Series S / Play Series X run series-s.cmd / series-x.cmd in that folder, and their output shows in the log.
/// </summary>
public partial class MainWindow
{
    private const string CnfUnreachableText = "Could not connect to git.gtahub.st. The site may be blocked on your network or temporarily unavailable. Check your internet connection (or try a different network), then try again.";

    /// <summary>The text for a failed CNF page request. A network failure (site blocked or down) gets a plain explanation; other errors keep their message.</summary>
    private static string CnfReadError(string what, Exception ex)
    {
        var network = ex is System.Net.Http.HttpRequestException or System.Threading.Tasks.TaskCanceledException or System.Net.Sockets.SocketException
            || ex.InnerException is System.Net.Sockets.SocketException;
        return network ? CnfUnreachableText : what + ": " + ex.Message;
    }

    private const string CnfSite = "https://git.gtahub.st";
    private const string CnfRepo = "recklessfish/CNF-Larp";
    private const string CnfPage = CnfSite + "/" + CnfRepo + "/";
    private const string CnfZipName = "larp.zip";

    private bool _cnfBusy;
    private bool _cnfRunning;
    private bool _cnfConfiguring;
    private string? _cnfNote;
    private string? _cnfLatestTag;
    private string? _cnfLatestUrl;
    private Action<string>? _cnfSend;
    private CancellationTokenSource? _cnfCts;
    private readonly ConcurrentQueue<string> _cnfLogQueue = new();

    /// <summary>The folder the user chose or moved CNF to. Empty means the default folder.</summary>
    // Linux: the default folders are in the prefix's %LOCALAPPDATA%, where CNF (run through Proton) keeps its saves and mods.
    internal static string CnfFolderOverride = "";

    private static string CnfDefaultFolder =>
        Path.Combine(Paths.GameLocalAppData, "CNF-Larp");

    private static string CnfFolderPath => CnfIsCommunity ? CnfRunnerFolder
        : string.IsNullOrWhiteSpace(CnfFolderOverride) ? CnfDefaultFolder : CnfFolderOverride;

    /// <summary>Which runner the CNF page shows: the original CNF, the Community CNF-Larp or the Larp-AMD.</summary>
    internal enum CnfRunner { Original, Community, Amd }

    /// <summary>True for the community runners (their own folder, releases and settings path).</summary>
    private static bool CnfIsCommunity => CnfActive != CnfRunner.Original;

    private static CnfRunner CnfActive = CnfRunner.Original;

    private static string CnfCommunityFolder =>
        Path.Combine(Paths.GameLocalAppData, "CNF-Larp-Community");

    private static string CnfAmdFolder =>
        Path.Combine(Paths.GameLocalAppData, "CNF-Larp-AMD");

    private static string CnfRunnerFolder => CnfActive == CnfRunner.Amd ? CnfAmdFolder : CnfCommunityFolder;

    /// <summary>The installed tag of the runner that is shown.</summary>
    private string CnfActiveTag
    {
        get => CnfActive switch
        {
            CnfRunner.Community => _config.CnfCommunityTag,
            CnfRunner.Amd => _config.CnfAmdTag,
            _ => _config.CnfTag,
        };
        set
        {
            if (CnfActive == CnfRunner.Community) _config.CnfCommunityTag = value;
            else if (CnfActive == CnfRunner.Amd) _config.CnfAmdTag = value;
            else _config.CnfTag = value;
        }
    }

    /// <summary>
    /// Linux: Community CNF-Larp's Linux build is installed, so Play runs its linux/run.sh. Without a tag from Install
    /// (a manual extract), its linux/run.sh tells.
    /// </summary>
    private bool CnfLinuxBuild => OperatingSystem.IsLinux() && CnfActive == CnfRunner.Community
        && (CnfActiveTag is "" or "manual" ? File.Exists(Path.Combine(CnfFolderPath, "linux", "run.sh")) : _config.CnfCommunityLinux);

    private bool _cnfExpanded;

    /// <summary>CNF files are present. The launcher's own Install also records a tag in the
    /// config, but a manual zip extract (see the manual-install hint) may not have one.</summary>
    private bool CnfFilesPresent => Directory.Exists(CnfFolderPath)
        && File.Exists(Path.Combine(CnfFolderPath, "series-s.cmd"))
        && File.Exists(Path.Combine(CnfFolderPath, "bin", "larp.exe"));

    private bool CnfInstalled => CnfFilesPresent
        || (!string.IsNullOrEmpty(CnfActiveTag) && Directory.Exists(CnfFolderPath));

    private void CnfLog(string msg) => _cnfLogQueue.Enqueue(msg);

    private void UpdateCnfState()
    {
        if (CnfStatusText == null) return;
        if (CnfConfigureHintText != null)
        {
            CnfConfigureHintText.Visibility = _cnfConfiguring ? Visibility.Visible : Visibility.Collapsed;
            if (_cnfConfiguring && CnfConfigureHintText.Text.Length == 0)
                CnfConfigureHintText.Text = Localizer.T("Please continue from the log below.");
        }
        if (CnfManualHintText != null)
        {
            var unreachable = _cnfNote == CnfUnreachableText;
            CnfManualHintText.Visibility = unreachable ? Visibility.Visible : Visibility.Collapsed;
            if (unreachable && CnfManualHintText.Inlines.Count == 0)
            {
                CnfManualHintText.Inlines.Add(new Run(Localizer.T("Download it manually and set it up by choosing the CNF folder with the gear icon at the top right."))
                    { Foreground = Hex("#FACC15") });
                CnfManualHintText.Inlines.Add(new Run(" " + Localizer.T("(please extract the file from the zip)"))
                    { Foreground = Hex("#94A3B8") });
            }
        }
        var installed = CnfInstalled;
        var hasUpdate = _cnfLatestTag != null && installed && !string.IsNullOrEmpty(CnfActiveTag) && !string.Equals(CnfActiveTag, _cnfLatestTag, StringComparison.OrdinalIgnoreCase);

        if (_cnfNote != null) CnfStatusText.Text = _cnfNote;
        else if (_cnfBusy) CnfStatusText.Text = "Working...";
        else if (_cnfRunning) CnfStatusText.Text = "Running...";
        else if (!installed) CnfStatusText.Text = "Not installed yet. Click Install.";
        else if (hasUpdate) CnfStatusText.Text = $"Installed: {CnfActiveTag}. Update available: {_cnfLatestTag}.";
        else if (string.IsNullOrEmpty(CnfActiveTag)) CnfStatusText.Text = "Installed (manual install).";
        else CnfStatusText.Text = $"Installed: {CnfActiveTag}" + (_cnfLatestTag == null ? "" : " (up to date).");

        CnfInstallButton.IsEnabled = !_cnfBusy && !_cnfRunning;
        CnfCheckButton.IsEnabled = !_cnfBusy && !_cnfRunning;
        if (CnfSetDefaultFolderButton != null)
            CnfSetDefaultFolderButton.Visibility = string.IsNullOrWhiteSpace(CnfFolderOverride) ? Visibility.Collapsed : Visibility.Visible;
        if (CnfGearButton != null) CnfGearButton.Visibility = CnfActive == CnfRunner.Original ? Visibility.Visible : Visibility.Collapsed;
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
            _cnfNote = CnfReadError("Could not read the CNF release page", ex);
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
            if (await (CnfIsCommunity ? CommunityFetchLatestAsync() : CnfFetchLatestAsync()))
                _cnfNote = string.IsNullOrEmpty(CnfActiveTag) ? $"Latest release: {_cnfLatestTag}. Click Install to download it."
                    : string.Equals(_cnfLatestTag, CnfActiveTag, StringComparison.OrdinalIgnoreCase) ? $"Up to date ({_cnfLatestTag})."
                    : $"A new release is available ({CnfActiveTag} -> {_cnfLatestTag}). Click Install to update.";
        }
        finally
        {
            _cnfBusy = false;
            UpdateCnfState();
        }
    }

    private void CnfGear_Click(object sender, RoutedEventArgs e) => CnfGearMenu.IsOpen = true;

    private void CnfCardOriginal_Click(object sender, MouseButtonEventArgs e) => CnfSelectRunner(CnfRunner.Original);

    private void CnfCardCommunity_Click(object sender, MouseButtonEventArgs e) => CnfSelectRunner(CnfRunner.Community);

    private void CnfCardAmd_Click(object sender, MouseButtonEventArgs e) => CnfSelectRunner(CnfRunner.Amd);

    /// <summary>
    /// Shows the runner's sections and log under the cards. Clicking the shown runner again hides them.
    /// The sections, the log and the settings then work on this runner's folder.
    /// </summary>
    /// <summary>The card of the open runner is blue; the others, and every card when all are closed, keep the normal color.</summary>
    private void UpdateCnfCards()
    {
        var normal = Hex("#E0212838");
        var selected = Hex("#2563EB");
        CnfCardOriginal.Background = _cnfExpanded && CnfActive == CnfRunner.Original ? selected : normal;
        CnfCardCommunity.Background = _cnfExpanded && CnfActive == CnfRunner.Community ? selected : normal;
        CnfCardAmd.Background = _cnfExpanded && CnfActive == CnfRunner.Amd ? selected : normal;
    }

    private void CnfSelectRunner(CnfRunner runner)
    {
        if (_cnfBusy || _cnfRunning)
        {
            LocBox.Show("Wait until CNF has finished.", "CNF", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        _cnfExpanded = !(_cnfExpanded && CnfActive == runner);
        CnfActive = runner;
        _cnfNote = null;
        _cnfLatestTag = null;
        _cnfLatestUrl = null;
        CnfDetailPanel.Visibility = _cnfExpanded ? Visibility.Visible : Visibility.Collapsed;
        UpdateCnfCards();
        var description = runner switch
        {
            CnfRunner.Community => "Install downloads the nvidia-FULL or amd-FULL release from github.com/gamingwithhomie/larp, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd.",
            CnfRunner.Amd => "Install downloads the zip release from github.com/iceboerg00/larp-amd, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd.",
            _ => "Install downloads larp.zip, extracts it and then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd.",
        };
        // Linux: no PowerShell under Proton (CnfConfigureAsync, CnfRunLinuxAsync).
        if (OperatingSystem.IsLinux())
            description = description.Replace("then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd.",
                "then writes your Game Folder into options.ini. Play starts bin\\larp.exe through Proton.")
                + (runner == CnfRunner.Community ? " Install old also lists the Linux builds: Play starts their linux/run.sh." : "");
        CnfHeaderDescription.Text = Localizer.T(description);
        RefreshCnfPaths();
        LoadCnfSettings();
        UpdateCnfState();
    }

    /// <summary>Remembers the CNF folder (the default one is stored as empty) and refreshes everything that uses it.</summary>
    private void CnfSetFolder(string folder)
    {
        CnfFolderOverride = string.Equals(folder.TrimEnd('\\'), CnfDefaultFolder, StringComparison.OrdinalIgnoreCase) ? "" : folder;
        _config.CnfFolder = CnfFolderOverride;
        _configService.Save(_config);
        RefreshCnfPaths();
        UpdateCnfState();
        LoadCnfSettings();
        _ = RefreshStorageAsync();
    }

    private async void CnfCheckFolder_Click(object sender, RoutedEventArgs e)
    {
        CnfGearMenu.IsOpen = false;
        if (_cnfBusy || _cnfRunning)
        {
            LocBox.Show("Wait until CNF has finished.", "CNF", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var dlg = new OpenFolderDialog
        {
            Title = "Choose the CNF-Larp folder",
            InitialDirectory = Directory.Exists(CnfFolderPath) ? CnfFolderPath : ""
        };
        if (dlg.ShowDialog(this) != true || string.IsNullOrWhiteSpace(dlg.FolderName)) return;

        var folder = dlg.FolderName;
        var looksLikeCnf = File.Exists(Path.Combine(folder, "bin", "larp.exe"))
            || File.Exists(Path.Combine(folder, "series-s.cmd"))
            || File.Exists(Path.Combine(folder, "series-x.cmd"));
        if (!looksLikeCnf)
        {
            LocBox.Show("This folder does not look like CNF-Larp. Pick the folder that contains bin\\larp.exe, series-s.cmd or series-x.cmd.",
                "CNF", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        // The chosen folder is always used as CNF-Larp: rename it when it has another name.
        if (!string.Equals(Path.GetFileName(folder.TrimEnd('\\')), "CNF-Larp", StringComparison.OrdinalIgnoreCase))
        {
            var parent = Path.GetDirectoryName(folder.TrimEnd('\\'))!;
            var renamed = Path.Combine(parent, "CNF-Larp");
            if (Directory.Exists(renamed) || File.Exists(renamed))
            {
                LocBox.Show($"A folder named CNF-Larp already exists in {parent}. Rename or move it first.", "CNF", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try { Directory.Move(folder, renamed); }
            catch (Exception ex)
            {
                LocBox.Show("Could not rename the folder to CNF-Larp: " + ex.Message, "CNF", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            folder = renamed;
        }
        CnfSetFolder(folder);
        // A folder added by hand counts as a first install: Play needs a tag, and configure.cmd runs in the log.
        if (string.IsNullOrEmpty(CnfActiveTag))
        {
            CnfActiveTag = "manual";
            _configService.Save(_config);
            UpdateCnfState();
        }
        await CnfConfigureAsync();
    }

    private async void CnfMoveFolder_Click(object sender, RoutedEventArgs e)
    {
        CnfGearMenu.IsOpen = false;
        if (_cnfBusy || _cnfRunning)
        {
            LocBox.Show("Wait until CNF has finished.", "CNF", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var source = CnfFolderPath.TrimEnd('\\');
        if (!Directory.Exists(source))
        {
            LocBox.Show("CNF is not installed here, so there is nothing to move.", "CNF", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (LocBox.Show("The CNF-Larp folder will be moved to a new place. Moving it can break system settings that point to the old folder, for example shortcuts or links. Continue carefully?",
                "CNF", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;

        var dlg = new OpenFolderDialog { Title = "Choose where to move CNF-Larp" };
        if (dlg.ShowDialog(this) != true || string.IsNullOrWhiteSpace(dlg.FolderName)) return;

        var parent = dlg.FolderName.TrimEnd('\\');
        if (string.Equals(parent, source, StringComparison.OrdinalIgnoreCase)
            || parent.StartsWith(source + "\\", StringComparison.OrdinalIgnoreCase))
        {
            LocBox.Show("Pick a place outside the CNF-Larp folder.", "CNF", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        var target = Path.Combine(parent, "CNF-Larp");
        if (Directory.Exists(target) || File.Exists(target))
        {
            LocBox.Show($"A folder named CNF-Larp already exists in {parent}. Pick another place.", "CNF", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        // Progress window: a percentage line and a bar that fills while the folder moves.
        var label = Txt(Localizer.T("Preparing the move..."), 13, "#F8FAFC");
        var bar = new ProgressBar { Minimum = 0, Maximum = 100, Height = 18, Margin = new Thickness(0, 4, 0, 0) };
        var win = NewDialog(Localizer.T("Move CNF folder"), 460, 150);
        win.ResizeMode = ResizeMode.NoResize;
        win.Content = DialogLayout(new UIElement[] { label, bar });
        var template = Localizer.T("Moving CNF-Larp: {0}% ({1} of {2})");
        var progress = new Progress<(long Done, long Total)>(p =>
        {
            var pct = p.Total <= 0 ? 100 : (int)Math.Min(100, p.Done * 100 / p.Total);
            bar.Value = pct;
            label.Text = string.Format(template, pct, RunnerService.FormatBytes(p.Done), RunnerService.FormatBytes(p.Total));
        });

        _cnfBusy = true;
        string? error = null;
        string? leftover = null;
        try
        {
            win.Show();
            var total = await System.Threading.Tasks.Task.Run(() => CnfFolderBytes(source));
            await System.Threading.Tasks.Task.Run(() => CnfMoveTree(source, target, progress, total));
        }
        catch (CnfLeftoverException ex)
        {
            leftover = ex.Message;
        }
        catch (Exception ex)
        {
            error = ex.Message;
        }
        finally
        {
            _cnfBusy = false;
            win.Close();
        }

        if (error != null)
        {
            LocBox.Show("Could not move CNF-Larp: " + error, "CNF", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        // The copy in the new place is complete, so the new place is the active CNF folder either way.
        CnfSetFolder(target);
        if (leftover != null)
        {
            LocBox.Show("CNF-Larp was copied to " + target + ", and CNF now uses that folder. " + leftover, "CNF", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        LocBox.Show($"CNF-Larp was moved to: {target}", "CNF", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private static long CnfFolderBytes(string folder) =>
        Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories).Sum(f =>
        {
            try { return new FileInfo(f).Length; }
            catch { return 0L; }
        });

    private static void CnfMoveTree(string source, string target, IProgress<(long Done, long Total)> progress, long total)
    {
        try
        {
            Directory.Move(source, target);
            progress.Report((total, total));
            return;
        }
        catch (IOException)
        {
            // The new place is on another drive: copy everything, then remove the old folder.
        }
        var done = new long[1];
        try { CnfCopyDirectory(source, target, progress, total, done); }
        catch
        {
            if (Directory.Exists(target)) Directory.Delete(target, true);
            throw;
        }
        CnfDeleteOldFolder(source);
    }

    /// <summary>Thrown when the new copy is complete but the old folder could not be fully removed.</summary>
    private sealed class CnfLeftoverException : IOException
    {
        public CnfLeftoverException(string message) : base(message) { }
    }

    private static void CnfDeleteOldFolder(string folder)
    {
        var problems = new List<string>();
        foreach (var file in Directory.GetFiles(folder, "*", SearchOption.AllDirectories))
        {
            try
            {
                File.SetAttributes(file, FileAttributes.Normal);
                File.Delete(file);
            }
            catch (Exception ex)
            {
                problems.Add(file + " (" + ex.Message + ")");
            }
        }
        if (problems.Count == 0)
        {
            try { Directory.Delete(folder, true); }
            catch (Exception ex) { problems.Add(folder + " (" + ex.Message + ")"); }
        }
        if (problems.Count > 0)
            throw new CnfLeftoverException($"The old folder still has {problems.Count} item(s), for example: {problems[0]}. Delete it by hand.");
    }

    private static void CnfCopyDirectory(string from, string to, IProgress<(long Done, long Total)> progress, long total, long[] done)
    {
        Directory.CreateDirectory(to);
        var buffer = new byte[1 << 20];
        foreach (var file in Directory.GetFiles(from))
        {
            using var input = File.OpenRead(file);
            using var output = File.Create(Path.Combine(to, Path.GetFileName(file)));
            int read;
            while ((read = input.Read(buffer, 0, buffer.Length)) > 0)
            {
                output.Write(buffer, 0, read);
                done[0] += read;
                progress.Report((done[0], total));
            }
        }
        foreach (var dir in Directory.GetDirectories(from))
            CnfCopyDirectory(dir, Path.Combine(to, Path.GetFileName(dir)), progress, total, done);
    }

    private void CnfSetDefaultFolder_Click(object sender, RoutedEventArgs e)
    {
        CnfGearMenu.IsOpen = false;
        if (_cnfBusy || _cnfRunning)
        {
            LocBox.Show("Wait until CNF has finished.", "CNF", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        CnfSetFolder(CnfDefaultFolder);
    }

    private void CnfGitHub_Click(object sender, RoutedEventArgs e) =>
        Process.Start(new ProcessStartInfo(CnfIsCommunity ? CommunityPageFor(CnfActive) : CnfPage) { UseShellExecute = true });

    private void CnfInstall_Click(object sender, RoutedEventArgs e) => CnfInstallMenu.IsOpen = true;

    private async void CnfInstallLast_Click(object sender, RoutedEventArgs e)
    {
        CnfInstallMenu.IsOpen = false;
        if (_cnfLatestTag == null || _cnfLatestUrl == null)
        {
            var found = CnfIsCommunity ? await CommunityFetchLatestAsync() : await CnfFetchLatestAsync();
            if (!found) { UpdateCnfState(); return; }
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
        var list = new List<(string Tag, string Url, bool Pre, string Label)>();
        try
        {
            var releases = CnfIsCommunity
                ? await GetCommunityApiAsync(CnfActive, "releases?per_page=30")
                : await GetCnfApiAsync("releases?limit=30");
            if (releases.ValueKind == System.Text.Json.JsonValueKind.Array)
                foreach (var release in releases.EnumerateArray())
                {
                    var tag = JsonText(release, "tag_name");
                    if (tag.Length == 0) continue;
                    var pre = release.TryGetProperty("prerelease", out var p) && p.ValueKind == System.Text.Json.JsonValueKind.True;
                    if (CnfActive == CnfRunner.Community)
                    {
                        foreach (var (build, buildUrl) in CommunityBuilds(release))
                            list.Add((tag, buildUrl, pre, tag + " " + build));
                        continue;
                    }
                    var url = CnfIsCommunity ? CommunityDownloadUrl(CnfActive, release) : CnfAssetUrl(release);
                    if (url.Length == 0) continue;
                    list.Add((tag, url, pre, tag));
                }
        }
        catch (Exception ex)
        {
            _cnfNote = CnfReadError("Could not load the CNF releases", ex);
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
        foreach (var (tag, url, pre, baseLabel) in list)
        {
            // The installed mark goes on the installed build of the installed tag only.
            var isInstalled = string.Equals(tag, CnfActiveTag, StringComparison.OrdinalIgnoreCase)
                              && (baseLabel == tag || baseLabel.EndsWith(CnfLinuxBuild ? " Linux" : " Windows", StringComparison.Ordinal));
            var label = baseLabel + (pre ? "  (experimental)" : "") + (isInstalled ? "  (installed)" : "");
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

    /// <summary>Downloads larp.zip, extracts it into the CNF folder, then runs configure.cmd.</summary>
    /// <summary>A large, bold warning window, so the user cannot miss it.</summary>
    private void CnfShowBigWarning(string text)
    {
        var win = NewDialog("CNF", 560, 260);
        var message = new TextBlock
        {
            Text = Localizer.T(text),
            FontSize = 22,
            FontWeight = FontWeights.Bold,
            Foreground = Hex("#FCA5A5"),
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 10)
        };
        var ok = new Button
        {
            Content = Localizer.T("OK"),
            Style = (Style)FindResource("PatriotBlueButton"),
            Padding = new Thickness(22, 8, 22, 8),
            IsDefault = true,
            IsCancel = true
        };
        ok.Click += (_, _) => win.Close();
        win.Content = DialogLayout(new UIElement[] { message }, ok);
        win.ShowDialog();
    }

    private async Task CnfInstallAsync(string tag, string url)
    {
        if (_cnfBusy || _cnfRunning)
        {
            _cnfNote = $"Install skipped: CNF is busy (busy={_cnfBusy}, running={_cnfRunning}).";
            UpdateCnfState();
            return;
        }
        var zipPath = Path.Combine(Path.GetTempPath(),
            CnfIsCommunity ? CommunityFileName(url) : "AmericasLauncher-larp.zip");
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
            if (CnfIsCommunity) CnfExtractUpdate(zipPath, dir);
            else using (var zip = ZipFile.OpenRead(zipPath))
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
                    if (CnfIsKeptFile(entry.FullName) && File.Exists(target)) continue;
                    Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                    entry.ExtractToFile(target, overwrite: true);
                }
            }
            CnfActiveTag = tag;
            if (CnfActive == CnfRunner.Community)
                _config.CnfCommunityLinux = CommunityFileName(url).Contains("linux", StringComparison.OrdinalIgnoreCase);
            _configService.Save(_config);
            _cnfLatestTag = tag;
            _cnfNote = null;
            CnfLog($"Installed CNF {tag} into {dir}.");
            await CnfConfigureAsync();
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

    /// <summary>
    /// Saves and settings (data) and the user's mods are kept: an install or update never overwrites a file
    /// that already exists there, and never deletes anything. Only new files from the zip are added.
    /// </summary>
    private static bool CnfIsKeptFile(string relative)
    {
        var r = relative.Replace('\\', '/').TrimStart('/');
        return r.StartsWith("data/", StringComparison.OrdinalIgnoreCase)
            || r.StartsWith("mods/", StringComparison.OrdinalIgnoreCase);
    }

    private void CnfPlayS_Click(object sender, RoutedEventArgs e) => _ = CnfRunAsync("series-s.cmd");

    private void CnfPlayX_Click(object sender, RoutedEventArgs e) => _ = CnfRunAsync("series-x.cmd");

    /// <summary>
    /// Runs the CNF setup (bin\configure.ps1, the script configure.cmd starts) in the log below, with the Game Folder
    /// passed as -GameDir, so its first question is never asked. Its other questions are answered in the box under the log.
    /// configure.cmd itself is not used: its final pause waits for a key that nobody can press here.
    /// </summary>
    private async Task CnfConfigureAsync()
    {
        // Linux: Proton has no PowerShell. Only the game folder is written; resolution and licenses stay in options.ini.
        if (OperatingSystem.IsLinux())
        {
            if (string.IsNullOrWhiteSpace(_config.GameFolder) || !Directory.Exists(_config.GameFolder))
            {
                CnfShowBigWarning("Set the Game Folder in Settings first.");
                return;
            }
            CnfWriteGameDir(CnfFolderPath, _config.GameFolder);
            CnfLog($"Game folder: {Proton.WinPath(_config.GameFolder)}");
            LoadCnfSettings();
            return;
        }
        var ps1 = Path.Combine(CnfFolderPath, "bin", "configure.ps1");
        if (!File.Exists(ps1))
        {
            CnfLog("bin\\configure.ps1 is not in the CNF folder, so nothing was configured.");
            return;
        }
        if (string.IsNullOrWhiteSpace(_config.GameFolder) || !Directory.Exists(_config.GameFolder))
        {
            CnfShowBigWarning("Set the Game Folder in Settings first. configure.cmd asks for it as its first question.");
            return;
        }

        var gameDir = _config.GameFolder.TrimEnd('\\');
        // Read-Host writes its question straight to the console, not to the redirected output, so the question would
        // never reach the log. This wrapper replaces Read-Host with one that writes the question to the output and reads
        // the answer from the input the log box sends to. The CNF scripts themselves are not changed.
        var wrapper = Path.Combine(Path.GetTempPath(), "AmericasLauncher-configure.ps1");
        var quotedPs1 = ps1.Replace("'", "''");
        File.WriteAllText(wrapper,
            "param([string]$GameDir)\r\n" +
            "function Read-Host {\r\n" +
            "    param([Parameter(Position = 0)][string]$Prompt, [switch]$AsSecureString)\r\n" +
            "    Write-Host -NoNewline \"$Prompt \"\r\n" +
            "    return [Console]::In.ReadLine()\r\n" +
            "}\r\n" +
            $"& '{quotedPs1}' -GameDir $GameDir\r\n");
        var args = $"-NoProfile -ExecutionPolicy Bypass -File \"{wrapper}\" -GameDir \"{gameDir}\"";
        var cts = new CancellationTokenSource();
        _cnfCts = cts;
        _cnfRunning = true;
        _cnfConfiguring = true;
        _cnfNote = null;
        UpdateCnfState();
        CnfLog("> configure.cmd");
        string? lastShown = null;
        try
        {
            // A finished line goes to the log once. The unfinished line (a question waiting for an answer) is shown in
            // the yellow line above the input box, so it is never logged twice.
            void Line(string line)
            {
                CnfLog(line);
                SetCnfPrompt("");
            }
            void Partial(string text)
            {
                var plain = TerminalText.StripControlSequences(text).Trim();
                if (plain == lastShown) return;
                lastShown = plain;
                SetCnfPrompt(plain);
            }
            var code = await ProcessRunner.RunInteractiveAsync("powershell.exe", args, CnfFolderPath, Line,
                send => { _cnfSend = send; }, cts.Token, partial: Partial);
            CnfLog($"configure finished with code {code}.");
        }
        catch (OperationCanceledException)
        {
            CnfLog("configure stopped.");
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
            _cnfConfiguring = false;
            SetCnfPrompt("");
            UpdateCnfState();
            LoadCnfSettings();
        }
    }

    /// <summary>Shows the question the script is waiting on (empty hides it). Called from the reading thread.</summary>
    private void SetCnfPrompt(string text) => Dispatcher.BeginInvoke(() =>
    {
        if (CnfPromptText == null) return;
        CnfPromptText.Text = text;
        CnfPromptText.Visibility = text.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
    });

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
        var watch = new CancellationTokenSource();
        _cnfCts = cts;
        _cnfRunning = true;
        var autoStopped = false;
        _cnfNote = null;
        UpdateCnfState();
        CnfLog($"> {script}");
        // Linux: the run below ends with larp.exe, and its finally rereads settings.ini.
        if (CnfIsCommunity && !OperatingSystem.IsLinux()) WatchCnfGameExit(CnfFolderPath, watch.Token);
        try
        {
            // The script prints "exit N" when the game has closed and then waits at a pause. The pause prompt has no line
            // break, so ProcessRunner does not emit it as a line: the "exit N" line is what stops the cmd window.
            void Line(string line)
            {
                CnfLog(line);
                var plain = TerminalText.StripControlSequences(line).Trim();
                var exited = System.Text.RegularExpressions.Regex.IsMatch(plain, @"^exit\s+-?\d+$", System.Text.RegularExpressions.RegexOptions.IgnoreCase)
                             || plain.Contains("Press any key", StringComparison.OrdinalIgnoreCase);
                if (!autoStopped && exited)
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
            watch.Cancel();
            cts.Dispose();
            _cnfRunning = false;
            UpdateCnfState();
            LoadCnfSettings();   // the game may have changed settings.ini: show what it holds now
        }
    }

    private void CnfStop_Click(object sender, RoutedEventArgs e) => _cnfCts?.Cancel();

    /// <summary>
    /// Linux build of Community CNF-Larp: its linux/setup.sh (its own Proton prefix, Microsoft's d3dcompiler_47 through
    /// winetricks), then linux/run.sh, which picks the Proton and the GPU's switches and shows play.log.
    /// </summary>
    private async Task<int> CnfRunScriptAsync(string here, string title, List<string> larpArgs, Dictionary<string, string?> env,
        Action<string> line, CancellationToken ct)
    {
        // umu-run, and a GE-Proton for a computer without Steam's.
        await Proton.EnsureAsync(line, ct);
        if (Tools.Find("umu-run") == null) env["PATH"] = Path.GetDirectoryName(Proton.UmuRun) + ":" + Environment.GetEnvironmentVariable("PATH");
        var linux = Path.Combine(here, "linux");
        List<string> setup = [Path.Combine(linux, "setup.sh")];
        if (Tools.Find("winetricks") == null && !await Tools.EnsureAsync(new Models.Dependency { Name = "winetricks", Check = "command:winetricks" }, line, ct))
        {
            line("Without winetricks, Microsoft's d3dcompiler_47 is left out: host ray tracing stays off.");
            setup.Add("--skip-d3dcompiler");
        }
        var code = await ProcessRunner.RunInteractiveAsync("bash", "", here, line, _ => { }, ct, env, closeInput: true, argumentList: setup);
        if (code != 0) line($"linux/setup.sh ended with code {code}.");
        // The second "--" reaches larp.exe: what follows it goes to the game.
        return await ProcessRunner.RunInteractiveAsync("bash", "", here, line, send => { _cnfSend = send; }, ct, env,
            argumentList: [Path.Combine(linux, "run.sh"), title, .. larpArgs, "--", "--", "-skipToIIS"], limitMemory: true);
    }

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
        // Original CNF's scheme (bin\options.ps1) also has the output size, add-ons and bindings.ini; Larpcity's and Larp-AMD's have not.
        var original = File.Exists(Path.Combine(bin, "options.ps1"));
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
        if (original && opt["resolution"] != "default") env["LARP_RESOLUTION"] = opt["resolution"];
        env["LARP_DLSS_PATH"] = Proton.WinPath(Path.Combine(bin, "dlss"));
        env["LARP_FSR_PATH"] = Proton.WinPath(Path.Combine(bin, "fsr"));
        if (original && owned.Count > 0) env["LARP_OWNED"] = string.Join(',', owned.Select(n => CnfAddons[n]));
        // Mouse and keyboard as a pad while bindings.ini sits beside options.ini.
        var bindings = Path.Combine(here, "bindings.ini");
        if (original && File.Exists(bindings)) env["LARP_MNK_BINDINGS"] = Proton.WinPath(bindings);
        // The fixed switches of the package's launch.ps1 ($env:LARP_TRAINER = '1' and the like).
        var ps1 = Path.Combine(bin, "launch.ps1");
        if (File.Exists(ps1))
            foreach (var m in File.ReadLines(ps1).Select(l => System.Text.RegularExpressions.Regex.Match(l, @"^\s*\$env:(LARP_\w+)\s*=\s*'([^']*)'\s*$")))
                if (m.Success && env.GetValueOrDefault(m.Groups[1].Value) == null) env[m.Groups[1].Value] = m.Groups[2].Value;

        var logs = Path.Combine(here, "logs");
        foreach (var d in new[] { Path.Combine(here, "cache"), Path.Combine(here, "data"), logs }) Directory.CreateDirectory(d);
        var log = Path.Combine(logs, "play.log");

        var args = $"run \"{Proton.WinPath(title)}\" --execute";
        if (seriesS) args += " --console series-s";
        if (opt["stream_budget"] != "default") args += $" --stream-budget {opt["stream_budget"]}";
        args += " -- -skipToIIS";
        line($"game: {Proton.WinPath(title)}, as an Xbox Series {(seriesS ? "S" : "X")}");
        line(original ? $"options.ini: {opt["frame_rate"]} frames a second, output size {opt["resolution"]}, stream budget {opt["stream_budget"]}, add-ons owned: {(owned.Count > 0 ? string.Join(", ", owned) : "none")}"
            : $"options.ini: {opt["frame_rate"]} frames a second, stream budget {opt["stream_budget"]}");
        var absent = CnfLibraries.Missing(bin);
        if (absent.Count > 0) line($"not in bin\\: {string.Join(", ", absent)} (the game runs without)");
        line($"log:  {log}");
        if (CnfLinuxBuild)
        {
            List<string> larpArgs = seriesS ? ["--console", "series-s"] : [];
            if (opt["stream_budget"] != "default") larpArgs.AddRange(["--stream-budget", opt["stream_budget"]]);
            env["LARP_LINUX_LOG"] = log;
            return await CnfRunScriptAsync(here, title, larpArgs, env, line, ct);
        }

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

    private static string CnfModsPath => Path.Combine(CnfOriginalFolder, "mods");

    /// <summary>Shows the CNF saves and mods folders on the Save and Mods pages. The mods folder is created when missing.</summary>
    private void RefreshCnfPaths()
    {
        if (CnfSavePathBox == null) return;
        RefreshCnfSavePaths();
        RefreshCnfModsBoxes();
    }

    /// <summary>The Original CNF folder: the custom folder when one is set, else the default CNF-Larp folder.</summary>
    private static string CnfOriginalFolder =>
        string.IsNullOrWhiteSpace(CnfFolderOverride) ? CnfDefaultFolder : CnfFolderOverride;

    /// <summary>Shows the saves folder of each CNF runner on the Save page. Each box shows its own runner's folder.</summary>
    private void RefreshCnfSavePaths()
    {
        SetCnfSaveBox(CnfSavePathBox, CnfSaveOpenButton, CnfOriginalFolder);
        SetCnfSaveBox(CnfCommunitySavePathBox, CnfCommunitySaveOpenButton, CnfCommunityFolder);
        SetCnfSaveBox(CnfAmdSavePathBox, CnfAmdSaveOpenButton, CnfAmdFolder);
    }

    private static void SetCnfSaveBox(TextBox? box, Button? open, string folder)
    {
        if (box == null || open == null) return;
        var saves = FindSavesFolderIn(Path.Combine(folder, "data"));
        box.Text = saves ?? Localizer.T("Not found yet. Start CNF once so its data\\TITLE_ID\\saves folder is created, then press Refresh.");
        box.FlowDirection = saves == null && Localizer.RightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        open.IsEnabled = saves != null;
    }

    private static void OpenCnfSaves(string folder)
    {
        if (FindSavesFolderIn(Path.Combine(folder, "data")) is string saves) OpenFolder(saves);
    }

    private void CnfSaveOpen_Click(object sender, RoutedEventArgs e) => OpenCnfSaves(CnfOriginalFolder);

    private void CnfCommunitySaveOpen_Click(object sender, RoutedEventArgs e) => OpenCnfSaves(CnfCommunityFolder);

    private void CnfAmdSaveOpen_Click(object sender, RoutedEventArgs e) => OpenCnfSaves(CnfAmdFolder);

    private void CnfSaveRefresh_Click(object sender, RoutedEventArgs e) => RefreshCnfSavePaths();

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
