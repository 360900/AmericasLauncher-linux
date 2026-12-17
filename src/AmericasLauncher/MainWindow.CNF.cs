// SPDX-License-Identifier: GPL-2.0-only
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
#if AVALONIA
using Avalonia.Controls.Documents;
#else
using Microsoft.Win32;
#if !AVALONIA
using System.Windows.Documents;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
#endif
#endif
using AmericasLauncher.Models;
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
    private static string CnfReadError(string what, Exception ex, string? site = null)
    {
        if (ex is GitHubRateLimitException) return ex.Message;   // not a network fault: the message says what it is
        if (!IsNetworkError(ex)) return what + ": " + ex.Message;
        if (string.IsNullOrEmpty(site) || string.Equals(site, CnfSite, StringComparison.OrdinalIgnoreCase))
            return CnfUnreachableText;
        var host = Uri.TryCreate(site, UriKind.Absolute, out var uri) ? uri.Host : site;
        return $"Could not connect to {host}. The site may be blocked on your network or temporarily unavailable. Check your internet connection (or try a different network), then try again.";
    }

    /// <summary>True for a connection-level failure (the site is blocked or down). An HTTP error answer
    /// (a 403 rate limit, a 404, ...) is not one: it keeps its message, so the real cause is shown.</summary>
    private static bool IsNetworkError(Exception ex)
    {
        if (ex is System.Net.Http.HttpRequestException http && http.StatusCode.HasValue) return false;
        return ex is System.Net.Http.HttpRequestException or System.Threading.Tasks.TaskCanceledException or System.Net.Sockets.SocketException
            || ex.InnerException is System.Net.Sockets.SocketException;
    }

    private const string CnfSite = "https://git.gtahub.st";
    private const string CnfRepo = "recklessfish/CNF-Larp";
    private const string CnfPage = CnfSite + "/" + CnfRepo + "/";
    private const string CnfZipName = "larp.zip";

    private bool _cnfBusy;
    private bool _cnfKeptFiles;   // the player declined to have their own folder overwritten
    private bool _cnfRunning;
    /// <summary>The version whose game is running; null while no game runs (also while configure runs).</summary>
    private CnfRunner? _cnfPlaying;

    /// <summary>Installing and configuring read the shown version, so it must stay shown. A running game does not: the
    /// other versions can be looked at, only Play is locked.</summary>
    private bool CnfHoldsPage => _cnfBusy || (_cnfRunning && _cnfPlaying == null);
    private bool _cnfConfiguring;
    private bool _cnfRecoveryRequired;
    private string? _cnfNote;
    /// <summary>True when the last CNF request failed at the connection level (its site is unreachable).</summary>
    private bool _cnfUnreachable;
    private string? _cnfLatestTag;
    private string? _cnfLatestUrl;
    /// <summary>The UPDATE zip of the newest Community CNF-Larp release, null when it has none.</summary>
    private string? _cnfLatestUpdateUrl;
    private Action<string>? _cnfSend;
    private CancellationTokenSource? _cnfCts;
    private readonly ConcurrentQueue<string> _cnfLogQueue = new();

    /// <summary>The folder the user chose or moved CNF to. Empty means the default folder.</summary>
    // Linux: the default folders are in the prefix's %LOCALAPPDATA%, where CNF (run through Proton) keeps its saves and mods.
    internal static string CnfFolderOverride = "";

    private static string CnfDefaultFolder =>
        Path.Combine(Paths.GameLocalAppData, "CNF-Larp");

    private static string CnfFolderPath => CnfFolderFor(CnfActive);

    /// <summary>The folder of the given CNF version (its override, else its default folder).</summary>
    private static string CnfFolderFor(CnfRunner runner) => runner switch
    {
        CnfRunner.Community => CnfCommunityFolder,
        CnfRunner.Amd => CnfAmdFolder,
        CnfRunner.Gimzzy => CnfGimzzyFolder,
        _ => string.IsNullOrWhiteSpace(CnfFolderOverride) ? CnfDefaultFolder : CnfFolderOverride,
    };

    /// <summary>Which runner the CNF page shows: the original CNF, the Community CNF-Larp or the Larp-AMD.</summary>
    internal enum CnfRunner { Original, Community, Amd, Gimzzy }

    /// <summary>Canonical display name for a CNF runner (used by Discord RPC, Quick Play and storage views).</summary>
    internal static string CnfDisplayName(CnfRunner runner) => runner switch
    {
        CnfRunner.Original => "Original CNF",
        CnfRunner.Community => "Larpcity (Community)",
        CnfRunner.Amd => "Larp-AMD",
        CnfRunner.Gimzzy => "Gimzzy",
        _ => runner.ToString()
    };

    /// <summary>True for the community runners (their own folder, releases and settings path).</summary>
    private static bool CnfIsCommunity => CnfActive != CnfRunner.Original;

    private static CnfRunner CnfActive = CnfRunner.Original;

    /// <summary>The Larpcity / Larp-AMD folder the user chose or moved it to. Empty means its default folder.</summary>
    internal static string CnfCommunityFolderOverride = "";
    internal static string CnfAmdFolderOverride = "";

    private static string CnfCommunityDefaultFolder =>
        Path.Combine(Paths.GameLocalAppData, "CNF-Larp-Community");

    private static string CnfAmdDefaultFolder =>
        Path.Combine(Paths.GameLocalAppData, "CNF-Larp-AMD");

    private static string CnfCommunityFolder =>
        string.IsNullOrWhiteSpace(CnfCommunityFolderOverride) ? CnfCommunityDefaultFolder : CnfCommunityFolderOverride;

    private static string CnfAmdFolder =>
        string.IsNullOrWhiteSpace(CnfAmdFolderOverride) ? CnfAmdDefaultFolder : CnfAmdFolderOverride;

    /// <summary>Gimzzy has one fixed folder, %LOCALAPPDATA%\gimzzylarp (no folder choice).</summary>
    internal static string CnfGimzzyFolder =>
        Path.Combine(Paths.GameLocalAppData, "gimzzylarp");

    private static string CnfDefaultFolderOf(CnfRunner runner) => runner switch
    {
        CnfRunner.Community => CnfCommunityDefaultFolder,
        CnfRunner.Amd => CnfAmdDefaultFolder,
        CnfRunner.Gimzzy => CnfGimzzyFolder,
        _ => CnfDefaultFolder,
    };

    private static string CnfActiveDefaultFolder => CnfDefaultFolderOf(CnfActive);

    /// <summary>The folder name of the runner that is shown: CNF-Larp, CNF-Larp-Community or CNF-Larp-AMD.</summary>
    private static string CnfActiveFolderName => Path.GetFileName(CnfActiveDefaultFolder);

    /// <summary>The installed tag of the runner that is shown.</summary>
    private string CnfActiveTag
    {
        get => CnfActive switch
        {
            CnfRunner.Community => _config.CnfCommunityTag,
            CnfRunner.Amd => _config.CnfAmdTag,
            CnfRunner.Gimzzy => _config.CnfGimzzyTag,
            _ => _config.CnfTag,
        };
        set
        {
            if (CnfActive == CnfRunner.Community) _config.CnfCommunityTag = value;
            else if (CnfActive == CnfRunner.Amd) _config.CnfAmdTag = value;
            else if (CnfActive == CnfRunner.Gimzzy) _config.CnfGimzzyTag = value;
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
    private bool CnfFilesPresent => CnfFilesPresentIn(CnfFolderPath);

    private static bool CnfFilesPresentIn(string folder) => Directory.Exists(folder)
        && ((File.Exists(Path.Combine(folder, "bin", "larp.exe"))
            && (File.Exists(Path.Combine(folder, "series-s.cmd")) || File.Exists(Path.Combine(folder, "series-x.cmd"))))
            // Gimzzy starts with play.cmd and has no series-*.cmd
            || (File.Exists(Path.Combine(folder, "bin", "launch.ps1")) && File.Exists(Path.Combine(folder, "play.cmd"))));

    // Installed means the game files are there. A saved tag or an existing (mods) folder alone does not count: both stay
    // behind after the files are deleted.
    private bool CnfInstalled => CnfFilesPresent;

    /// <summary>
    /// True when the release tag <paramref name="candidate"/> is newer than <paramref name="current"/>.
    /// A stable tag beats a prerelease with the same numbers (v1.2.4 is newer than v1.2.4-rc.1).
    /// </summary>
    private static bool CnfIsNewerTag(string candidate, string current)
    {
        static (int[] Parts, bool Pre)? Parse(string tag)
        {
            var m = System.Text.RegularExpressions.Regex.Match(tag, @"^[vV]?(\d+(?:\.\d+)*)(.*)$");
            if (!m.Success) return null;
            var parts = m.Groups[1].Value.Split('.').Select(x => int.TryParse(x, out var n) ? n : 0).ToArray();
            return (parts, m.Groups[2].Value.Length > 0);
        }
        var a = Parse(candidate);
        var b = Parse(current);
        if (a is null || b is null) return !string.Equals(candidate, current, StringComparison.OrdinalIgnoreCase);
        var len = Math.Max(a.Value.Parts.Length, b.Value.Parts.Length);
        for (var i = 0; i < len; i++)
        {
            var x = i < a.Value.Parts.Length ? a.Value.Parts[i] : 0;
            var y = i < b.Value.Parts.Length ? b.Value.Parts[i] : 0;
            if (x != y) return x > y;
        }
        return !a.Value.Pre && b.Value.Pre;
    }

    private void CnfLog(string msg) => _cnfLogQueue.Enqueue(msg);

    private void UpdateCnfState()
    {
        if (CnfStatusText == null) return;
        SyncCnfPlatformBox();   // the platform choice is only for Larpcity
        if (CnfConfigureHintText != null)
        {
            CnfConfigureHintText.Visibility = _cnfConfiguring ? Visibility.Visible : Visibility.Collapsed;
            if (_cnfConfiguring && CnfConfigureHintText.Text.Length == 0)
                CnfConfigureHintText.Text = Localizer.T("Please continue from the log below.");
        }
        if (CnfManualHintText != null)
        {
            var unreachable = _cnfUnreachable;
            CnfManualHintText.Visibility = unreachable ? Visibility.Visible : Visibility.Collapsed;
            if (unreachable && CnfManualHintText.Inlines.Count == 0)
            {
                CnfManualHintText.Inlines.Add(new Run(Localizer.T("To add a CNF folder you downloaded yourself, click Choose folder under the Play button, or drop the folder onto the launcher."))
                    { Foreground = Themed("Status.Attention") });
                CnfManualHintText.Inlines.Add(new Run(" " + Localizer.T("(please extract the file from the zip)"))
                    { Foreground = Themed("Text.Muted") });
            }
        }
        var installed = CnfInstalled;
        var hasUpdate = _cnfLatestTag != null && installed && !string.IsNullOrEmpty(CnfActiveTag) && CnfIsNewerTag(_cnfLatestTag, CnfActiveTag);

        var mismatch = !_cnfBusy && !_cnfRunning ? CommunityPlatformWarning() : null;
        var runsHere = _cnfRunning && (_cnfPlaying == null || _cnfPlaying == CnfActive);
        CnfPlatformBox.ToolTip = mismatch;
        if (_cnfNote != null) CnfStatusText.Text = _cnfNote;
        else if (mismatch != null) CnfStatusText.Text = mismatch;
        else if (_cnfBusy) CnfStatusText.Text = "Working...";
        else if (runsHere) CnfStatusText.Text = "Running...";
        else if (!installed) CnfStatusText.Text = "Not installed yet. Click Install.";
        else if (hasUpdate) CnfStatusText.Text = $"Installed: {CnfActiveTag}. Update available: {_cnfLatestTag}.";
        else if (string.IsNullOrEmpty(CnfActiveTag)) CnfStatusText.Text = "Installed (manual install).";
        else CnfStatusText.Text = $"Installed: {CnfActiveTag}" + (_cnfLatestTag == null ? "" : " (up to date).");

        // The pill above the name: a short state, its colour in the dot (as on Launch); the line above keeps the detail.
        var (pill, dot) = runsHere ? ("Running...", "Accent.Light")
            : _cnfBusy ? ("Working...", "Accent.Light")
            : !installed ? ("Not installed", "Text.StatusIdle")
            : mismatch != null ? ("Different build", "Status.Attention")
            : hasUpdate ? ("New Update Available", "Status.Attention")
            : ("Installed", "Status.SuccessVivid");
        CnfStatePill.Text = pill;
        CnfStatusDot.SetResourceReference(Avalonia.Controls.Shapes.Shape.FillProperty, dot);
        CnfStatusLineDot.SetResourceReference(Avalonia.Controls.Shapes.Shape.FillProperty, dot);

        CnfInstallButton.IsEnabled = !_cnfBusy && !_cnfRunning;
        if (CnfGitHubButton != null) CnfGitHubButton.ToolTip = CnfIsCommunity ? CommunityPageFor(CnfActive) : CnfPage;
        // Larpcity keeps the same two actions under the names Select Version (+ Pre-Release) and Stable Last.
        CnfInstallOldButton.Content = Localizer.T("Select Version (+ Pre-Release)");
        CnfInstallLastButton.Content = Localizer.T("Stable Last");
        CnfCheckButton.IsEnabled = !_cnfBusy && !_cnfRunning;
        CnfUninstallButton.Visibility = installed && !IsPlayerRunnerPath(CnfFolderPath)
            ? Visibility.Visible : Visibility.Collapsed;
        CnfUninstallButton.IsEnabled = !_cnfBusy && !_cnfRunning && !_cnfConfiguring;
        if (CnfOriginalWarningText != null) CnfOriginalWarningText.Visibility = CnfActive == CnfRunner.Original && !OperatingSystem.IsLinux() ? Visibility.Visible : Visibility.Collapsed;
        CnfPlayButton.IsEnabled = installed && !_cnfBusy && !_cnfRunning;
        ApplyCnfFirstLaunchName();
        CnfFirstLaunchCard.Visibility = FirstLaunchNoticeShown(PlayKey(CnfActive)) ? Visibility.Visible : Visibility.Collapsed;
        ApplyCnfConsoleThumb(animate: false);
        CnfStopButton.IsEnabled = runsHere;
        UpdateCnfCards(hasUpdate);
        RefreshCnfLocationBar();
        // The error guide is for LarpCity only (the Community runner).
        CnfPhotosButton.Visibility = CnfActive == CnfRunner.Community ? Visibility.Visible : Visibility.Collapsed;
        CnfErrorFixButton.Visibility = CnfActive == CnfRunner.Community ? Visibility.Visible : Visibility.Collapsed;
        CnfAchievementsButton.Visibility = CnfErrorFixButton.Visibility;
    }

    private async void CnfUninstall_Click(object sender, RoutedEventArgs e)
    {
        if (_cnfConfiguring) return;
        var runner = CnfActive;
        await DeleteCnfFolderAsync(CnfStorageItem(CnfDisplayName(runner), CnfFolderFor(runner)));
    }

    private static async Task<System.Text.Json.JsonElement> GetCnfApiAsync(string path)
    {
        using var resp = await ApiHttp.GetAsync($"{CnfSite}/api/v1/repos/{CnfRepo}/{path}");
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
            _cnfUnreachable = false;
            return true;
        }
        catch (Exception ex)
        {
            _cnfLatestTag = null;
            _cnfLatestUrl = null;
            _cnfUnreachable = IsNetworkError(ex);
            _cnfNote = CnfReadError("Could not read the CNF release page", ex);
            return false;
        }
    }

    private async void CnfCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_cnfBusy || _cnfRunning) return;
        _cnfBusy = _cnfChecking = true;
        _cnfNote = "Checking for updates...";
        UpdateCnfState();
        try
        {
            if (await (CnfIsCommunity ? CommunityFetchLatestAsync() : CnfFetchLatestAsync()))
                _cnfNote = CommunityPlatformWarning() != null ? null
                    : string.IsNullOrEmpty(CnfActiveTag) ? $"Latest release: {_cnfLatestTag}. Click Install to download it."
                    : string.Equals(_cnfLatestTag, CnfActiveTag, StringComparison.OrdinalIgnoreCase) ? $"Up to date ({_cnfLatestTag})."
                    : !CnfIsNewerTag(_cnfLatestTag!, CnfActiveTag) ? $"Up to date. Installed {CnfActiveTag} is newer than the stable release {_cnfLatestTag}."
                    : $"A new release is available ({CnfActiveTag} -> {_cnfLatestTag}). Click Install to update.";
        }
        finally
        {
            _cnfBusy = _cnfChecking = false;
            UpdateCnfState();
            var next = _cnfAfterCheck;
            _cnfAfterCheck = null;
            next?.Invoke();
        }
    }

    private const int DoubleClickMs = 500;
    private (CnfRunner Runner, long At) _cnfLastClick;
    private bool _cnfChecking;
    private Action? _cnfAfterCheck;

    private void CnfCardOriginal_Click(object sender, RoutedEventArgs e) => CnfSelectRunner(CnfRunner.Original);

    /// <summary>Vodka is listed on this page (not in Launch). Its panel is the Launch detail, moved here while shown.</summary>
    private bool _vodkaOnCnf;

    private void CnfCardVodka_Click(object sender, RoutedEventArgs e) => OpenVodkaFamily("vodka", sender, e);

    private void CnfCardVodkaRdna_Click(object sender, RoutedEventArgs e) => OpenVodkaFamily("vodka-rdna", sender, e);

    private void CnfCardBogdy_Click(object sender, RoutedEventArgs e) => OpenVodkaFamily("victory-bogdy", sender, e);

    /// <summary>Shows one Vodka family card (Vodka or Vodka-RDNA). Clicking the card that is already shown looks for updates.</summary>
    private void OpenVodkaFamily(string id, object sender, RoutedEventArgs e)
    {
        if (!HideLmbPanel()) return;
        _cnfAfterCheck = null;
        if (_cnfChecking) { _cnfAfterCheck = () => OpenVodkaFamily(id, sender, e); return; }
        if (_vodkaOnCnf && _vodkaFamilyId == id) { ClickCheckForUpdates(); return; }
        if (CnfHoldsPage)
        {
            LocBox.Show("Wait until CNF has finished.", "CNF", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        _vodkaFamilyId = id;
        if (_vodkaOnCnf)
        {
            // Already on the page: the other Vodka card takes over the panel.
            RebuildLaunchList(id);
            ApplyVodkaFamilyTexts();
            UpdateRunnerLegendAndButtons(Selected);
            UpdateCnfCards();
            _ = RefreshVersionAsync();
        }
        else SetVodkaOnCnf(true);
        VersionOpened();
    }

    /// <summary>
    /// Moves the Launch detail panel (banner, actions, log) into the Larp Based Runners page and back. Vodka is in the
    /// runner list only while it is shown here, so the Launch list stays without it.
    /// </summary>
    private void SetVodkaOnCnf(bool on)
    {
        if (CnfVodkaHost == null || CnfDetailScroll == null || LaunchView == null || LaunchDetailPanel == null) return;
        if (on == _vodkaOnCnf)
        {
            if (on) _ = RefreshVersionAsync();
            return;
        }
        _vodkaOnCnf = on;
        if (on)
        {
            UpdateVodkaNoticeVisibility();
            VodkaNoteBorder.Visibility = Visibility.Collapsed;
            ApplyVodkaFamilyTexts();
            LaunchView.Children.Remove(LaunchDetailPanel);
            CnfVodkaHost.Content = LaunchDetailPanel;
            CnfVodkaHost.Visibility = Visibility.Visible;
            CnfDetailScroll.Visibility = Visibility.Collapsed;
        }
        else
        {
            CnfVodkaHost.Content = null;
            CnfVodkaHost.Visibility = Visibility.Collapsed;
            CnfDetailScroll.Visibility = Visibility.Visible;
            LaunchView.Children.Add(LaunchDetailPanel);
            Grid.SetColumn(LaunchDetailPanel, 2);
        }
        LaunchSummary.ScrollToTop();
        // Vodka replaces the shown CNF version: none is selected then, so clicking one of them selects it again.
        if (on) _cnfExpanded = false;
        RebuildLaunchList(on ? _vodkaFamilyId : _config.SelectedRunnerId);   // back on Launch: the card that was selected there
        // The rebuild changes the selected runner without the selection handler: the panel still has the buttons of
        // the card that was selected before (ReVIctory's options and console, a page runner's Install ...).
        // While a game runs the primary button stays Stop Game (UpdatePageRunnerUi sees to that).
        UpdateRunnerLegendAndButtons(Selected);
        UpdateCnfCards();
        if (on || (_launchCts == null && !Progress.IsIndeterminate)) _ = RefreshVersionAsync();   // version line and pill of the card that is shown now
    }

    private void CnfCardCommunity_Click(object sender, RoutedEventArgs e)
    {
        CnfSelectRunner(CnfRunner.Community);
        SyncCnfPlatformBox();
    }

    private void SyncCnfPlatformBox()
    {
        if (CnfPlatformBox == null) return;
        CnfPlatformBox.Visibility = CnfActive == CnfRunner.Community ? Visibility.Visible : Visibility.Collapsed;
        CnfPlatformBox.IsEnabled = !_cnfBusy && !_cnfRunning;
        ApplyCnfConsoleThumb(animate: false);
        var target = SelectedCommunityPlatform;
        foreach (ComboBoxItem item in CnfPlatformBox.Items)
        {
            if (string.Equals(item.Content?.ToString(), target, StringComparison.OrdinalIgnoreCase))
            {
                CnfPlatformBox.SelectedItem = item;
                break;
            }
        }
    }

    private void CnfPlatform_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (CnfPlatformBox?.SelectedItem is not ComboBoxItem item) return;
        var val = item.Content?.ToString() ?? "Windows-Nvidia";
        if (string.Equals(SelectedCommunityPlatform, val, StringComparison.OrdinalIgnoreCase)) return;
        if (_cnfBusy || _cnfRunning) { SyncCnfPlatformBox(); return; }
        _config.CnfCommunityPlatform = val;
        _configService.Save(_config);
        // One release tag can have several incompatible FULL and UPDATE packages.
        // Neither the earlier check result nor its URLs apply to the new choice.
        _cnfLatestTag = _cnfLatestUrl = _cnfLatestUpdateUrl = _cnfNote = null;
        _cnfUnreachable = false;
        UpdateCnfState();
    }

    private void CnfCardAmd_Click(object sender, RoutedEventArgs e) => CnfSelectRunner(CnfRunner.Amd);

    private void CnfCardGimzzy_Click(object sender, RoutedEventArgs e) => CnfSelectRunner(CnfRunner.Gimzzy);

    /// <summary>A runner chip on the Home page: opens the Larp Based page with that runner's card open.</summary>
    private void HomeRunnerChip_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: string runner }) return;
        if (runner == "minixs")
        {
            // MiniXS lives on the Launch page, so open that and select its card
            LaunchNavButton.IsChecked = true;
            if (RunnerBox.Items.OfType<RunnerProfile>().FirstOrDefault(IsMiniXs) is { } mini)
                RunnerBox.SelectedItem = mini;
            return;
        }
        CnfNavButton.IsChecked = true;
        switch (runner)
        {
            case "vodka": CnfCardVodka_Click(sender, e); break;
            case "vodka-rdna": CnfCardVodkaRdna_Click(sender, e); break;
            case "community": CnfCardCommunity_Click(sender, e); break;
            case "original": CnfSelectRunner(CnfRunner.Original); break;
            case "amd": CnfSelectRunner(CnfRunner.Amd); break;
            case "gimzzy": CnfSelectRunner(CnfRunner.Gimzzy); break;
            case "victory-bogdy": CnfCardBogdy_Click(sender, e); break;
        }
    }

    /// <summary>
    /// The version list on the left, styled like the Launch runner list: the shown version is the selected row, and each
    /// row's status tile says whether that version is installed (a check), has a newer release (the shown one, after a check)
    /// or is not installed yet (a download arrow).
    /// </summary>
    private void UpdateCnfCards(bool activeHasUpdate = false)
    {
        ApplyCnfFavorites();
        RefreshLmbCard();
        if (CnfCardVodka != null)
        {
            CnfCardVodka.Tag = _vodkaOnCnf && _vodkaFamilyId == "vodka" ? "Selected" : null;
            if (CnfCardBogdy != null) CnfCardBogdy.Tag = _vodkaOnCnf && _vodkaFamilyId == "victory-bogdy" ? "Selected" : null;
            var vodkaProfile = _profiles.FirstOrDefault(IsVodkaOnly) ?? _launchProfiles.FirstOrDefault(IsVodkaOnly);
            var vodkaInstalled = vodkaProfile != null && _runners.IsInstalled(vodkaProfile);
            var vodkaUpdate = vodkaInstalled && vodkaProfile?.HealthState == RunnerHealthState.UpdateAvailable;
            if (CnfCardVodkaTint != null)
            {
                if (vodkaInstalled) CnfCardVodkaTint.SetResourceReference(Border.BackgroundProperty, vodkaUpdate ? "Status.Warning" : "Status.Success");
                else CnfCardVodkaTint.Background = Brushes.Transparent;
            }
            if (CnfCardVodkaTint != null) DimPortrait(CnfCardVodkaTint, vodkaInstalled);
            if (CnfCardVodkaIcon != null)
            {
                CnfCardVodkaIcon.Text = vodkaUpdate ? "\uE895" : vodkaInstalled ? "\uE73E" : "\uE896";
                CnfCardVodkaIcon.SetResourceReference(TextBlock.ForegroundProperty, vodkaInstalled ? "Text.Heading" : "Text.Muted");
            }
        }
        if (CnfCardVodkaRdna != null)
        {
            CnfCardVodkaRdna.Tag = _vodkaOnCnf && _vodkaFamilyId == "vodka-rdna" ? "Selected" : null;
            var rdna = RuntimeRdnaProfile();
            var rdnaInstalled = rdna != null && _runners.IsInstalled(rdna);
            var rdnaUpdate = rdnaInstalled && rdna?.HealthState == RunnerHealthState.UpdateAvailable;
            if (CnfCardVodkaRdnaTint != null)
            {
                if (rdnaInstalled) CnfCardVodkaRdnaTint.SetResourceReference(Border.BackgroundProperty, rdnaUpdate ? "Status.Warning" : "Status.Success");
                else CnfCardVodkaRdnaTint.Background = Brushes.Transparent;
                DimPortrait(CnfCardVodkaRdnaTint, rdnaInstalled);
            }
            if (CnfCardVodkaRdnaIcon != null)
            {
                CnfCardVodkaRdnaIcon.Text = rdnaUpdate ? "\uE895" : rdnaInstalled ? "\uE73E" : "\uE896";
                CnfCardVodkaRdnaIcon.SetResourceReference(TextBlock.ForegroundProperty, rdnaInstalled ? "Text.Heading" : "Text.Muted");
            }
        }
        if (CnfCardBogdy != null)
        {
            CnfCardBogdy.Tag = _vodkaOnCnf && _vodkaFamilyId == "victory-bogdy" ? "Selected" : null;
            var bogdy = RuntimeBogdyProfile();
            var bogdyInstalled = bogdy != null && _runners.IsInstalled(bogdy);
            var bogdyUpdate = bogdyInstalled && bogdy?.HealthState == RunnerHealthState.UpdateAvailable;
            if (CnfCardBogdyTint != null)
            {
                if (bogdyInstalled) CnfCardBogdyTint.SetResourceReference(Border.BackgroundProperty, bogdyUpdate ? "Status.Warning" : "Status.Success");
                else CnfCardBogdyTint.Background = Brushes.Transparent;
                DimPortrait(CnfCardBogdyTint, bogdyInstalled);
            }
            if (CnfCardBogdyIcon != null)
            {
                CnfCardBogdyIcon.Text = bogdyUpdate ? "\uE895" : bogdyInstalled ? "\uE73E" : "\uE896";
                CnfCardBogdyIcon.SetResourceReference(TextBlock.ForegroundProperty, bogdyInstalled ? "Text.Heading" : "Text.Muted");
            }
        }
        var rows = new (CnfRunner Runner, Button Card, Border Tint, TextBlock Icon)[]
        {
            (CnfRunner.Community, CnfCardCommunity, CnfCardCommunityTint, CnfCardCommunityIcon),
            (CnfRunner.Amd, CnfCardAmd, CnfCardAmdTint, CnfCardAmdIcon),
            (CnfRunner.Gimzzy, CnfCardGimzzy, CnfCardGimzzyTint, CnfCardGimzzyIcon),
            (CnfRunner.Original, CnfCardOriginal, CnfCardOriginalTint, CnfCardOriginalIcon),
        };
        foreach (var (runner, card, tint, icon) in rows)
        {
            card.Tag = _cnfExpanded && CnfActive == runner ? "Selected" : null;
            var installed = CnfFilesPresentIn(CnfFolderFor(runner));
            var update = installed && activeHasUpdate && CnfActive == runner;
            if (installed) tint.SetResourceReference(Border.BackgroundProperty, update ? "Status.Warning" : "Status.Success");
            else tint.Background = Brushes.Transparent;
            DimPortrait(tint, installed);
            icon.Text = update ? "\uE895" : installed ? "\uE73E" : "\uE896";
            icon.SetResourceReference(TextBlock.ForegroundProperty, installed ? "Text.Heading" : "Text.Muted");
        }
    }

    private void CnfGear_Click(object sender, RoutedEventArgs e) => CnfGearMenu.IsOpen = true;

    /// <summary>As on Launch: the notices scroll, so the input and at least two log lines stay visible.</summary>
    private void CnfDetail_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        CnfSummary.MaxHeight = Math.Max(0, e.NewSize.Height - 116);
#if AVALONIA
        // Launch's banner takes three fifths of the page (its 3* and 2* rows); the same here.
        CnfBanner.MinHeight = Math.Max(380, Math.Round((e.NewSize.Height - 12) * 0.6));
#endif
    }

    /// <summary>The version the CNF page showed last; Community when none was chosen yet.</summary>
    private CnfRunner SavedCnfRunner =>
        Enum.TryParse<CnfRunner>(_config.CnfSelected, out var saved) && Enum.IsDefined(saved) ? saved : CnfRunner.Community;

    /// <summary>
    /// Shows the given version on the right: its state, actions, notices, settings and log all work on its folder from now on.
    /// The choice is remembered, so the page opens on it next time.
    /// </summary>
    private void ShowCnfRunner(CnfRunner runner, bool clearUpdateUrl = true)
    {
        if (!_cnfExpanded || CnfActive != runner) RevealBannerText(CnfBannerText);
        SetVodkaOnCnf(false);   // a CNF version replaces Vodka's panel
        CnfActive = runner;
        _cnfExpanded = true;
        _cnfNote = null;
        VersionOpened();
        _cnfUnreachable = false;
        _cnfLatestTag = null;
        _cnfLatestUrl = null;
        if (clearUpdateUrl) _cnfLatestUpdateUrl = null;
        CnfDetailPanel.Visibility = Visibility.Visible;
        CnfBannerName.Text = Localizer.T(CnfDisplayName(runner));
        var description = runner switch
        {
            CnfRunner.Community => "Install downloads the nvidia-FULL or amd-FULL release from git.larpcity.xyz/larpcity/larp/releases, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd.",
            CnfRunner.Amd => "Install downloads the zip release from git.gtahub.st/github/iceboerg00--larp-amd, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd.",
            CnfRunner.Gimzzy => "Gimzzy - Based from Larp",
            _ => "Install downloads larp.zip, extracts it and then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd.",
        };
        // Linux: no PowerShell under Proton (CnfConfigureAsync, CnfRunLinuxAsync).
        if (OperatingSystem.IsLinux() && runner == CnfRunner.Community)
            description = "Install downloads the build for the platform chosen below from github.com/larpcity/larp/releases. Play starts it.";
        else if (OperatingSystem.IsLinux())
            description = description.Replace("then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd.",
                "then writes your Game Folder into options.ini. Play starts bin\\larp.exe through Proton.");
        CnfHeaderDescription.Text = Localizer.T(description);
        if (_config.CnfSelected != runner.ToString())
        {
            _config.CnfSelected = runner.ToString();
            _configService.Save(_config);
        }
        RefreshCnfPaths();
        LoadCnfSettings();
        UpdateCnfState();
    }

    /// <summary>Opening the CNF page always shows one version: the one shown last, else Community (while CNF works, the
    /// version it works on). False when that version is already shown.</summary>
    private bool EnsureCnfShown()
    {
        // A CNF version that is still working stays on the page. Otherwise the page opens on its top card, Vodka.
        if (CnfHoldsPage)
        {
            if (_cnfExpanded) return false;
            ShowCnfRunner(CnfActive);
            return true;
        }
        if (_vodkaOnCnf) return false;
        _vodkaFamilyId = "vodka";
        SetVodkaOnCnf(true);
        return true;
    }

    /// <summary>
    /// True when the CNF page may work on the given version now. While CNF is installing, configuring or running, the
    /// work in progress reads the shown version for its folder and its tag, so another version must not be shown
    /// under it: that is refused with a message.
    /// </summary>
    private bool CnfCanWorkOn(CnfRunner runner)
    {
        if (!CnfHoldsPage) return true;
        if (_cnfExpanded && CnfActive == runner) return true;
        LocBox.Show("Wait until CNF has finished.", "CNF", MessageBoxButton.OK, MessageBoxImage.Information);
        return false;
    }

    /// <summary>Opens the given CNF section on the CNF page (as clicking its card does), so Quick Play works in that section.</summary>
    /// <remarks>False, with the CNF page shown, when CNF is busy with another version. The version CNF is busy with is
    /// shown as it is: its note and its release are not reset under the work in progress.</remarks>
    private bool OpenCnfSection(CnfRunner runner)
    {
        var working = CnfHoldsPage;
        if (working) CnfNavButton.IsChecked = true;   // the page keeps the version CNF is busy with
        if (!CnfCanWorkOn(runner)) return false;
        if (!working) ShowCnfRunner(runner, clearUpdateUrl: false);
        CnfNavButton.IsChecked = true;
        return true;
    }

    /// <summary>A click on a version selects it. Clicking the shown one again keeps it: one version is always selected.</summary>
    private void CnfSelectRunner(CnfRunner runner)
    {
        if (!HideLmbPanel()) return;
        // Every click on a card checks that runner for updates, also when it is the one already shown.
        // The second click of a double-click is not another request.
        var now = Environment.TickCount64;
        var repeated = _cnfLastClick.Runner == runner && now - _cnfLastClick.At < DoubleClickMs;
        _cnfLastClick = (runner, now);
        _cnfAfterCheck = null;
        if (_cnfExpanded && CnfActive == runner)
        {
            if (!repeated) CnfCheck_Click(this, new RoutedEventArgs());
            return;
        }
        // A check takes a moment: the click is carried out when it ends.
        if (_cnfChecking) { _cnfAfterCheck = () => CnfSelectRunner(runner); return; }
        if (CnfHoldsPage)
        {
            LocBox.Show("Wait until CNF has finished.", "CNF", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        ShowCnfRunner(runner);
        CnfCheck_Click(this, new RoutedEventArgs());
    }

    /// <summary>
    /// Game Settings: the shown version's settings in a pop-up. As in ShowRunnerSettingsPopup, the controls are moved into
    /// the pop-up and put back when it closes; each one still saves as it changes.
    /// </summary>
    private void CnfGameSettings_Click(object sender, RoutedEventArgs e)
    {
        CnfGearMenu.IsOpen = false;
        LoadCnfSettings();
        if (CnfSettingsExpander.Content is not UIElement content) return;
        CnfSettingsExpander.Content = null;

        var scroller = new ScrollViewer
        {
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            Padding = new Thickness(0, 0, 8, 0), Content = CnfActive == CnfRunner.Gimzzy ? WithGimzzyResolution(content) : content
        };
        var heading = new TextBlock
        {
            Text = "Game Settings", FontFamily = (FontFamily)FindResource("Font.Display"),
            FontSize = (double)FindResource("Type.Subtitle"), FontWeight = FontWeights.SemiBold, Foreground = Themed("Text.Heading")
        };
        var subtitle = new TextBlock
        {
            Text = CnfDisplayName(CnfActive), FontSize = (double)FindResource("Type.Small"), Foreground = Themed("Text.Muted"),
            Margin = new Thickness(0, 2, 0, 16)
        };
        var close = new Button { Content = "Close", Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(22, 8, 22, 8), IsCancel = true };

        var win = NewDialog($"{Localizer.T(CnfDisplayName(CnfActive))}: {Localizer.T("Game Settings")}", 980, 800);
        win.MinWidth = 700;
        win.MinHeight = 460;
        var grid = new Grid { Margin = new Thickness(24, 20, 20, 20) };
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.Children.Add(heading);
        Grid.SetRow(subtitle, 1);
        grid.Children.Add(subtitle);
        Grid.SetRow(scroller, 2);
        grid.Children.Add(scroller);
        var bar = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 14, 0, 0) };
        bar.Children.Add(close);
        Grid.SetRow(bar, 3);
        grid.Children.Add(bar);
        win.Content = grid;

        close.Click += (_, _) => win.Close();
        win.Closed += (_, _) =>
        {
            scroller.Content = null;   // the controls go back where they were
            // Gimzzy's pop-up puts them in a panel of its own (under its resolution box). They have to leave it,
            // or they cannot go back and Game Settings never opens again, for any version.
            if (content is FrameworkElement { Parent: Panel wrap }) wrap.Children.Remove(content);
            CnfSettingsExpander.Content = content;
        };
        win.ShowDialog();
    }

    /// <summary>Remembers the folder of the runner that is shown (its default folder is stored as empty) and refreshes everything that uses it.</summary>
    private void CnfSetFolder(string folder)
    {
        var value = string.Equals(folder.TrimEnd('\\'), CnfActiveDefaultFolder.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase) ? "" : folder;
        switch (CnfActive)
        {
            case CnfRunner.Community:
                CnfCommunityFolderOverride = value;
                _config.CnfCommunityFolder = value;
                break;
            case CnfRunner.Amd:
                CnfAmdFolderOverride = value;
                _config.CnfAmdFolder = value;
                break;
            case CnfRunner.Gimzzy:
                break;   // Gimzzy has one fixed folder
            default:
                CnfFolderOverride = value;
                _config.CnfFolder = value;
                break;
        }
        _configService.Save(_config);
        RefreshCnfPaths();
        UpdateCnfState();
        LoadCnfSettings();
        _ = RefreshStorageAsync();
        RefreshLocationBars();
    }

    private async void CnfCheckFolder_Click(object sender, RoutedEventArgs e)
    {
        CnfGearMenu.IsOpen = false;
        if (CnfActive == CnfRunner.Gimzzy || !CanChangeCnfFolder()) return;
        var dlg = new OpenFolderDialog
        {
            Title = "Choose the CNF-Larp folder",
            InitialDirectory = Directory.Exists(CnfFolderPath) ? CnfFolderPath : ""
        };
        if (dlg.ShowDialog(this) != true || string.IsNullOrWhiteSpace(dlg.FolderName)) return;

        await AdoptCnfFolder(dlg.FolderName);
    }

    /// <summary>Uses a CNF-Larp folder for the version that is shown. False when it is not one, or the player declines.</summary>
    private async Task<bool> AdoptCnfFolder(string folder)
    {
        if (!CanChangeCnfFolder()) return false;
        var looksLikeCnf = File.Exists(Path.Combine(folder, "bin", "larp.exe"))
            || File.Exists(Path.Combine(folder, "series-s.cmd"))
            || File.Exists(Path.Combine(folder, "series-x.cmd"));
        // Picking bin itself (where larp.exe is) means its parent folder.
        if (!looksLikeCnf && string.Equals(Path.GetFileName(folder.TrimEnd('\\')), "bin", StringComparison.OrdinalIgnoreCase)
            && File.Exists(Path.Combine(folder, "larp.exe")))
        {
            folder = Path.GetDirectoryName(folder.TrimEnd('\\'))!;
            looksLikeCnf = true;
        }
        if (!looksLikeCnf)
        {
            LocBox.Show("This folder does not look like CNF-Larp. Pick the folder that contains bin\\larp.exe, series-s.cmd or series-x.cmd.",
                "CNF", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }
        // The original CNF folder is always used as CNF-Larp: rename it when it has another name.
        // Larpcity and Larp-AMD keep the chosen folder as it is.
        if (CnfActive == CnfRunner.Original && !string.Equals(Path.GetFileName(folder.TrimEnd('\\')), "CNF-Larp", StringComparison.OrdinalIgnoreCase))
        {
            var parent = Path.GetDirectoryName(folder.TrimEnd('\\'))!;
            var renamed = Path.Combine(parent, "CNF-Larp");
            if (Directory.Exists(renamed) || File.Exists(renamed))
            {
                LocBox.Show($"A folder named CNF-Larp already exists in {parent}. Rename or move it first.", "CNF", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (LocBox.Show($"Rename this folder and everything in it?\n\n{folder}\n\nNew name:\n{renamed}",
                    "CNF", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes || !CanChangeCnfFolder()) return false;
            try
            {
                if (_sharedSaves.Protects(folder, SaveRunners)) throw new IOException("Cannot rename a folder that contains shared saves.");
                Directory.Move(folder, renamed);
            }
            catch (Exception ex)
            {
                LocBox.Show("Could not rename the folder to CNF-Larp: " + ex.Message, "CNF", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            folder = renamed;
        }
        if (!folder.Equals(CnfFolderPath, StringComparison.OrdinalIgnoreCase)) CnfActiveTag = "";
        RememberPlayerRunnerFolder(folder);
        CnfSetFolder(folder);
        // A folder added by hand counts as a first install: Play needs a tag, and configure.cmd runs in the log.
        if (string.IsNullOrEmpty(CnfActiveTag))
        {
            // Larpcity folders have a BUILD.txt whose first line names the version, e.g. "LarpCity v1.2.4 - Windows NVIDIA (UPDATE)".
            // That release counts as the installed build, so it shows as installed in Select Build(All).
            // The tag lookup can wait for GitHub. Pin the selected runner until it completes.
            string buildTag;
            _cnfBusy = true;
            UpdateCnfState();
            try { buildTag = CnfActive == CnfRunner.Community ? await CnfCommunityTagFromBuildFileAsync(folder) : ""; }
            finally { _cnfBusy = false; }
            CnfActiveTag = buildTag.Length > 0 ? buildTag : "manual";
            _configService.Save(_config);
            UpdateCnfState();
        }
        await CnfConfigureAsync();
        return true;
    }

    /// <summary>Release tag matching the version on the first line of a folder's BUILD.txt, or "" when there is none.</summary>
    private static async Task<string> CnfCommunityTagFromBuildFileAsync(string folder)
    {
        string first;
        try { first = File.ReadLines(Path.Combine(folder, "BUILD.txt")).FirstOrDefault() ?? ""; }
        catch { return ""; }
        var m = System.Text.RegularExpressions.Regex.Match(first, @"v?\d+(?:\.\d+)+");
        if (!m.Success) return "";
        var version = m.Value.TrimStart('v', 'V');
        try
        {
            var releases = await GetCommunityApiAsync(CnfRunner.Community, "releases?per_page=30");
            if (releases.ValueKind == System.Text.Json.JsonValueKind.Array)
                foreach (var release in releases.EnumerateArray())
                {
                    var tag = JsonText(release, "tag_name");
                    if (string.Equals(tag.TrimStart('v', 'V'), version, StringComparison.OrdinalIgnoreCase)) return tag;
                }
        }
        catch { }
        return m.Value;
    }

    private async void CnfMoveFolder_Click(object sender, RoutedEventArgs e)
    {
        if (CnfActive == CnfRunner.Gimzzy || !CanChangeCnfFolder()) return;
        var source = Path.TrimEndingDirectorySeparator(CnfFolderPath);
        if (!Directory.Exists(source))
        {
            LocBox.Show("CNF is not installed here, so there is nothing to move.", "CNF", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (LocBox.Show("The CNF-Larp folder will be moved to a new place. Moving it can break system settings that point to the old folder, for example shortcuts or links. Continue carefully?",
                "CNF", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;

        var dlg = new OpenFolderDialog { Title = "Choose where to move CNF-Larp" };
        if (dlg.ShowDialog(this) != true || string.IsNullOrWhiteSpace(dlg.FolderName) || !CanChangeCnfFolder()) return;

        var parent = Path.TrimEndingDirectorySeparator(dlg.FolderName);
        if (string.Equals(parent, source, StringComparison.OrdinalIgnoreCase)
            || parent.StartsWith(source + "\\", StringComparison.OrdinalIgnoreCase))
        {
            LocBox.Show("Pick a place outside the CNF-Larp folder.", "CNF", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        var target = Path.Combine(parent, CnfActiveFolderName);
        if (Directory.Exists(target) || File.Exists(target))
        {
            LocBox.Show($"A folder named {CnfActiveFolderName} already exists in {parent}. Pick another place.", "CNF", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        // Progress window: a percentage line and a bar that fills while the folder moves.
        var label = Txt(Localizer.T("Preparing the move..."), 13, "Text.Heading");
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
            var total = await System.Threading.Tasks.Task.Run(() => FolderTransfer.Measure(source));
            await System.Threading.Tasks.Task.Run(() => FolderTransfer.Move(source, target, progress, total));
        }
        catch (FolderTransfer.LeftoverException ex)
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

    private bool CanChangeCnfFolder()
    {
        if (!_cnfBusy && !_cnfRunning && !_autoSaveBusy && !_saveBackupBusy && !_wsBusy) return true;
        LocBox.Show("Wait until CNF has finished.", "CNF", MessageBoxButton.OK, MessageBoxImage.Information);
        return false;
    }

    private void ResetCnfFolder(CnfRunner runner)
    {
        if (runner == CnfRunner.Gimzzy || !CanChangeCnfFolder()) return;
        var target = CnfDefaultFolderOf(runner);
        if (LocBox.Show($"Use the default folder for {CnfDisplayName(runner)}?\n\n{target}\n\n" +
                $"All files, including saves and mods, will stay in the old folder.\n\n{CnfFolderFor(runner)}",
                "Folders", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes || !CanChangeCnfFolder()) return;
        ShowCnfRunner(runner);
        CnfActiveTag = "";
        CnfSetFolder(target);
    }

    private void CnfGitHub_Click(object sender, RoutedEventArgs e) =>
        AmericasLauncher.Services.ExternalLink.Open(CnfIsCommunity ? CommunityPageFor(CnfActive) : CnfPage);

    private void CnfInstall_Click(object sender, RoutedEventArgs e)
    {
        if (!RequireGamePaths()) return;
        CnfInstallMenu.IsOpen = true;
    }

    private async void CnfInstallLast_Click(object sender, RoutedEventArgs e)
    {
        CnfInstallMenu.IsOpen = false;
        if (_cnfBusy || _cnfRunning) return;
        if (_cnfLatestTag == null || _cnfLatestUrl == null)
        {
            // Busy while the release is looked up: no other version can be shown until the answer is back, so the
            // release that is found is installed into the version it was asked for.
            _cnfBusy = true;
            _cnfNote = "Checking for updates...";
            UpdateCnfState();
            bool found;
            try { found = CnfIsCommunity ? await CommunityFetchLatestAsync() : await CnfFetchLatestAsync(); }
            finally { _cnfBusy = false; }
            if (!found)
            {
                _quickSetupCnf = null;   // nothing was installed, so no setup waits on a later install
                UpdateCnfState();
                return;
            }
            _cnfNote = null;
        }
        // Only an existing installation for this platform can take its smaller UPDATE package.
        var tag = _cnfLatestTag!;
        var fullUrl = _cnfLatestUrl!;
        if (CnfActive == CnfRunner.Community && _cnfLatestUpdateUrl != null && CommunityCanUpdate(CnfFolderPath, SelectedCommunityPlatform))
        {
            CnfLog($"Updating to {tag} with the UPDATE zip. The files it does not carry are kept.");
            var setup = _quickSetupCnf;
            if (await CnfInstallAsync(tag, _cnfLatestUpdateUrl)) return;
            if (_cnfBusy || _cnfRunning || _cnfRecoveryRequired || _cnfKeptFiles) return;
            _quickSetupCnf = setup;
            CnfLog($"The UPDATE zip could not be installed ({_cnfNote}). Installing the FULL zip instead.");
        }
        await CnfInstallAsync(tag, fullUrl);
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
                        foreach (var (build, buildUrl) in CommunityBuilds(release, SelectedCommunityPlatform))
                            list.Add((tag, buildUrl, pre, tag + " " + build));
                        continue;
                    }
                    var url = CnfIsCommunity ? CommunityDownloadUrl(CnfActive, release, SelectedCommunityPlatform) : CnfAssetUrl(release);
                    if (url.Length == 0) continue;
                    list.Add((tag, url, pre, tag));
                }
        }
        catch (Exception ex)
        {
            _cnfNote = CnfReadError("Could not load the CNF releases", ex,
                CnfActive == CnfRunner.Amd ? AmdApi : CnfActive == CnfRunner.Gimzzy ? GimzzyApi : CnfActive == CnfRunner.Community ? CommunityApi : CnfSite);
            _cnfUnreachable = IsNetworkError(ex);
        }
        finally
        {
            _cnfBusy = false;
            if (list.Count > 0) { _cnfNote = null; _cnfUnreachable = false; }
            UpdateCnfState();
        }
        if (list.Count == 0)
        {
            if (_cnfNote == null) LocBox.Show("No releases with a larp.zip were found.", "CNF", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var win = NewDialog("Install an older version", 520, 560);
        var matchingBuild = CnfActive != CnfRunner.Community || CommunityCanUpdate(CnfFolderPath, SelectedCommunityPlatform);
        var stack = new StackPanel();
        stack.Children.Add(Txt("Only Install \"Update\" if you have a full build!", 13, "Status.Attention"));
        foreach (var (tag, url, pre, baseLabel) in list)
        {
            var updateOnly = CnfActive == CnfRunner.Community && baseLabel.EndsWith(" UPDATE", StringComparison.OrdinalIgnoreCase);
            var isInstalled = matchingBuild && !updateOnly && string.Equals(tag, CnfActiveTag, StringComparison.OrdinalIgnoreCase);
            var label = baseLabel + (pre ? "  (experimental)" : "") + (isInstalled ? "  (installed)" : "");
            var button = new Button
            {
                Content = label,
                IsEnabled = !updateOnly || matchingBuild,
                Style = (Style)FindResource("SecondaryButton"),
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Padding = new Thickness(14, 8, 14, 8),
                Margin = new Thickness(0, 0, 0, 6)
            };
            button.Click += async (_, _) =>
            {
                win.Close();
                // Choosing an older build must never pair its tag with a previously checked stable URL.
                _cnfLatestTag = _cnfLatestUrl = _cnfLatestUpdateUrl = null;
                await CnfInstallAsync(tag, url);
            };
            stack.Children.Add(button);
        }
        var close = new Button { Content = "Close", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        win.Content = DialogLayout(new UIElement[] { Txt("Choose a CNF release to download:", 14, "Text.Heading"), new ScrollViewer { Content = stack, Height = 410, VerticalScrollBarVisibility = ScrollBarVisibility.Auto } }, close);
        win.ShowDialog();
    }

    /// <summary>A large, bold warning window, so the user cannot miss it.</summary>
    private void CnfShowBigWarning(string text)
    {
        var win = NewDialog("CNF", 560, 260);
        var message = new TextBlock
        {
            Text = Localizer.T(text),
            FontSize = 24,
            FontWeight = FontWeights.Bold,
            Foreground = Themed("Status.DangerText"),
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

    /// <summary>
    /// Downloads the zip, extracts it into the CNF folder, then runs configure.cmd.
    /// Returns true once the files and the tag are in place, also when configure.cmd fails after that.
    /// </summary>
    private async Task<bool> CnfInstallAsync(string tag, string url)
    {
        if (_cnfBusy || _cnfRunning || _switchingSaves)
        {
            _cnfNote = $"Install skipped: CNF is busy (busy={_cnfBusy}, running={_cnfRunning}).";
            UpdateCnfState();
            return false;
        }
        var installed = false;
        _cnfKeptFiles = false;
        // A folder the player chose may hold their own build: never replace it without asking.
        if (CnfActive != CnfRunner.Gimzzy && CnfFilesPresent
            && !CnfFolderPath.Equals(CnfDefaultFolderOf(CnfActive), StringComparison.OrdinalIgnoreCase)
            && LocBox.Show(Localizer.T("This replaces the runner files in a folder you chose yourself:") + "\n\n" + CnfFolderPath
                    + "\n" + InstallFinder.Describe(CnfFolderPath) + "\n\n" + Localizer.T("Continue?"),
                "CNF", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
        {
            _cnfKeptFiles = true;
            _quickSetupCnf = null;
            UpdateCnfState();
            return false;
        }
        _cnfRecoveryRequired = false;
        var zipPath = Path.Combine(Path.GetTempPath(), "cnf-" + Guid.NewGuid().ToString("N") + ".zip");
        var gimzzy = CnfActive == CnfRunner.Gimzzy;
        var dir = CnfFolderPath;
        _cnfBusy = true;
        _cnfNote = "Downloading larp.zip...";
        UpdateCnfState();
        try
        {
            // Progress<T> brings the text back to the window's thread; the download itself runs outside it.
            IProgress<string> shown = new Progress<string>(ShowCnfDownload);
            var progress = new DownloadProgress(shown.Report);
            await Task.Run(() => ReleaseDownload.DownloadAsync(NvidiaHttp, url, zipPath, progress.Report));
            ShowCnfNote(Localizer.T("Checking the download..."));
            await DownloadCheck.EnsureFileAsync(NvidiaHttp, url, zipPath);
            // A linked runner folder is updated where it leads.
            var realDir = RunnerPackage.ResolveLinks(dir);
            ShowCnfNote(Localizer.T("Unpacking..."));
            await Task.Run(() => RunnerPackage.Install(zipPath, realDir, "bin/larp.exe", CnfIsKeptFile,
                gimzzy ? GimzzyRedirectDataFolder : null));
            CnfActiveTag = tag;
            if (CnfActive == CnfRunner.Community)
                _config.CnfCommunityLinux = CommunityFileName(url).Contains("linux", StringComparison.OrdinalIgnoreCase);
            _configService.Save(_config);
            _cnfNote = null;
            installed = true;
            CnfLog($"Installed CNF {tag} into {dir}.");
            QuickSetupCnfConfiguring();
            EndQuickSetupCnf(await CnfConfigureAsync());
        }
        catch (Exception ex)
        {
            _cnfRecoveryRequired = ex is RunnerPackage.RecoveryException;
            _quickSetupCnf = null;
            _cnfNote = "Install failed: " + ex.Message;
        }
        finally
        {
            _cnfBusy = false;
            try { File.Delete(zipPath); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            UpdateCnfState();
        }
        return installed;
    }

    /// <summary>The status line during an install. Only the text changes, so the rest of the page is not worked out again.</summary>
    private void ShowCnfNote(string note)
    {
        _cnfNote = note;
        CnfStatusText.Text = note;
    }

    /// <summary>The download's percentage, size and speed, after the (already translated) line that names the file.</summary>
    private void ShowCnfDownload(string progress)
    {
        if (Localizer.RightToLeft) progress = DownloadProgress.KeepLeftToRight(progress);
        ShowCnfNote(Localizer.T("Downloading larp.zip...") + " " + progress);
    }

    /// <summary>
    /// Saves and settings (data) and the user's mods are kept: an install or update never overwrites a file
    /// that already exists there, and never deletes anything. Only new files from the zip are added.
    /// </summary>
    private static bool CnfIsKeptFile(string relative)
    {
        var r = relative.Replace('\\', '/').TrimStart('/');
        // options.ini holds the frame rate and stream budget the user set: an update zip does not carry it either.
        return r.StartsWith("data/", StringComparison.OrdinalIgnoreCase)
            || r.StartsWith("mods/", StringComparison.OrdinalIgnoreCase)
            || r.StartsWith("saves/", StringComparison.OrdinalIgnoreCase)
            || r.StartsWith("saves.", StringComparison.OrdinalIgnoreCase)
            || r.Equals("last-choice.txt", StringComparison.OrdinalIgnoreCase)
            || r.Equals("game-dir.txt", StringComparison.OrdinalIgnoreCase)
            || r.Equals("options.ini", StringComparison.OrdinalIgnoreCase);
    }

    private void CnfErrorFix_Click(object sender, RoutedEventArgs e)
    {
        CnfGearMenu.IsOpen = false;
        AmericasLauncher.Services.ExternalLink.Open("https://larpcity.xyz/wiki/errors.html");
    }

    private void CnfPlayS_Click(object sender, RoutedEventArgs e) => _ = CnfRunAsync("series-s.cmd");

    /// <summary>Play starts the console the switch shows: Series X when the switch is on X, otherwise Series S.</summary>
    private void CnfPlay_Click(object sender, RoutedEventArgs e) =>
        _ = CnfRunAsync(CnfActive == CnfRunner.Gimzzy ? "play.cmd" : CnfSelectedIsX() ? "series-x.cmd" : "series-s.cmd");

    private bool CnfSelectedIsX() => CnfActive == CnfRunner.Gimzzy ? ReadGimzzyChoice().Console == 0 : _config.OneClickCnfConsole == "x";

    private void CnfConsoleS_Click(object sender, RoutedEventArgs e) => SetCnfConsole(isX: false);

    private void CnfConsoleX_Click(object sender, RoutedEventArgs e) => SetCnfConsole(isX: true);

    /// <summary>Saves the chosen console (shared with Quick Play) and slides the thumb to it.</summary>
    private void SetCnfConsole(bool isX)
    {
        if (CnfActive == CnfRunner.Gimzzy)
        {
            WriteGimzzyChoice(console: isX ? 0 : 1, size: null);   // Gimzzy reads its start settings from last-choice.txt
        }
        else
        {
            _config.OneClickCnfConsole = isX ? "x" : "s";
            try { _configService.Save(_config); } catch { }
            // Game Settings shows menu_style.ini's console: keep it in step with the switch now, not only at the next Play.
            if (CnfActive == CnfRunner.Community && CnfTitleFolder() is { } title)
                try { LarpCitySettings.SelectLaunchConsole(Path.Combine(title, "menu_style.ini"), seriesS: !isX); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
        ApplyCnfConsoleThumb(animate: true);
    }

    /// <summary>Moves the thumb under the selected label. The track is 200 px; the thumb is 96 px with 3 px margin on the left.</summary>
    private void ApplyCnfConsoleThumb(bool animate)
    {
        if (CnfConsoleThumbOffset is null) return;
        var isX = CnfSelectedIsX();
        CnfConsoleSButton.SetResourceReference(Control.ForegroundProperty, isX ? "Text.Secondary" : "Text.OnAccent");
        CnfConsoleXButton.SetResourceReference(Control.ForegroundProperty, isX ? "Text.OnAccent" : "Text.Secondary");
        double target = isX ? 101 : 0;
#if AVALONIA
        Anim.Run(CnfConsoleThumbOffset, TranslateTransform.XProperty, animate ? null : target, target, animate ? 180 : 1,
                 new Avalonia.Animation.Easings.QuadraticEaseOut());
#else
        if (!animate)
        {
            // A held animation would override a direct value, so clear it first.
            CnfConsoleThumbOffset.BeginAnimation(TranslateTransform.XProperty, null);
            CnfConsoleThumbOffset.X = target;
            return;
        }
        var anim = new Animation.DoubleAnimation(target, TimeSpan.FromMilliseconds(180))
        {
            EasingFunction = new Animation.QuadraticEase { EasingMode = Animation.EasingMode.EaseOut }
        };
        CnfConsoleThumbOffset.BeginAnimation(TranslateTransform.XProperty, anim);
#endif
    }

    private void CnfPlayX_Click(object sender, RoutedEventArgs e) => _ = CnfRunAsync("series-x.cmd");

    /// <summary>
    /// Runs the CNF setup (bin\configure.ps1, the script configure.cmd starts) in the log below, with the Game Folder
    /// passed as -GameDir, so its first question is never asked. Its other questions are answered in the box under the log.
    /// configure.cmd itself is not used: its final pause waits for a key that nobody can press here.
    /// </summary>
    /// <returns>
    /// True when configure ran to its end without an error, and when the release has no configure script to run.
    /// False when it was stopped, failed or could not start.
    /// </returns>
    private async Task<bool> CnfConfigureAsync()
    {
        // Remembered across restarts: files in the folder do not tell whether configure ever finished.
        var runner = CnfActive;
        SetCnfConfigurePending(runner, true);
        var configured = await CnfRunConfigureAsync();
        SetCnfConfigurePending(runner, !configured);
        return configured;
    }

    private bool CnfConfigureIsPending(CnfRunner runner) =>
        _config.CnfConfigurePending.Contains(runner.ToString(), StringComparer.OrdinalIgnoreCase);

    private void SetCnfConfigurePending(CnfRunner runner, bool pending)
    {
        if (CnfConfigureIsPending(runner) == pending) return;
        _config.CnfConfigurePending.RemoveAll(name => string.Equals(name, runner.ToString(), StringComparison.OrdinalIgnoreCase));
        if (pending) _config.CnfConfigurePending.Add(runner.ToString());
        _configService.Save(_config);
    }

    private async Task<bool> CnfRunConfigureAsync()
    {
        // Linux: Proton has no PowerShell. Only the game folder is written; resolution and licenses stay in options.ini.
        if (OperatingSystem.IsLinux())
        {
            if (string.IsNullOrWhiteSpace(_config.GameFolder) || !Directory.Exists(_config.GameFolder))
            {
                CnfShowBigWarning("Set the Game Folder in Settings first.");
                return false;
            }
            CnfWriteGameDir(CnfFolderPath, _config.GameFolder);
            CnfLog($"Game folder: {Proton.WinPath(_config.GameFolder)}");
            LoadCnfSettings();
            return true;
        }
        var ps1 = Path.Combine(CnfFolderPath, "bin", "configure.ps1");
        if (!File.Exists(ps1))
        {
            CnfLog("bin\\configure.ps1 is not in the CNF folder, so nothing was configured.");
            return true;
        }
        if (string.IsNullOrWhiteSpace(_config.GameFolder) || !Directory.Exists(_config.GameFolder))
        {
            CnfShowBigWarning("Set the Game Folder in Settings first. configure.cmd asks for it as its first question.");
            return false;
        }

        var gameDir = _config.GameFolder.TrimEnd('\\');
        // Read-Host writes its question straight to the console, not to the redirected output, so the question would
        // never reach the log. This wrapper replaces Read-Host with one that writes the question to the output and reads
        // the answer from the input the log box sends to. The CNF scripts themselves are not changed.
        var wrapper = Path.Combine(Path.GetTempPath(), "AmericasLauncher-configure.ps1");
        // Keep the script ASCII for Windows PowerShell 5.1. Pass the Unicode path as a command-line argument.
        File.WriteAllText(wrapper,
            "param([string]$ConfigurePath, [string]$GameDir)\r\n" +
            "$ErrorActionPreference = 'Stop'\r\n" +
            "function Read-Host {\r\n" +
            "    param([Parameter(Position = 0)][string]$Prompt, [switch]$AsSecureString)\r\n" +
            "    Write-Host -NoNewline \"$Prompt \"\r\n" +
            "    return [Console]::In.ReadLine()\r\n" +
            "}\r\n" +
            "& $ConfigurePath -GameDir $GameDir\r\n" +
            "if (-not $?) { exit 1 }\r\n");
        var args = $"-NoProfile -ExecutionPolicy Bypass -File \"{wrapper}\" -ConfigurePath \"{ps1}\" -GameDir \"{gameDir}\"";
        var cts = new CancellationTokenSource();
        _cnfCts = cts;
        _cnfRunning = true;
        _cnfConfiguring = true;
        _cnfNote = null;
        UpdateCnfState();
        CnfLog("> configure.cmd");
        string? lastShown = null;
        var configured = false;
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
            if (code == 0 && CnfActive == CnfRunner.Gimzzy) await GimzzyChooseCacheAsync();
            configured = code == 0;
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
        return configured;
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
        if (!CnfInstalled || _cnfRunning || _cnfBusy || BlockedByRunningGame()) return;
        var path = Path.Combine(CnfFolderPath, script);
        if (!File.Exists(path))
        {
            LocBox.Show($"{script} is not in the CNF folder. Install CNF again.", "CNF", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        // A package unpacked before this launcher wrote game_dir (or by hand) has none: it is the Game Folder.
        // No game_dir line at all counts too (CnfIniGameDir is null then), so game-dir.txt is written as well.
        if (string.IsNullOrEmpty(CnfIniGameDir(CnfFolderPath)) && !string.IsNullOrWhiteSpace(_config.GameFolder) && Directory.Exists(_config.GameFolder))
        {
            CnfWriteGameDir(CnfFolderPath, _config.GameFolder);
            CnfLog($"options.ini had no game folder: set to {Proton.WinPath(_config.GameFolder)}");
        }
        if (!BeginSharedPlay(PlayKey(CnfActive), CnfDisplayName(CnfActive))) return;
        var cts = new CancellationTokenSource();
        var watch = new CancellationTokenSource();
        _cnfCts = cts;
        _cnfRunning = true;
        _cnfPlaying = CnfActive;
        var autoStopped = false;
        _cnfNote = null;
        UpdateCnfState();
        DiscordRpcService.SetBuild(DiscordBuildName(CnfActive));
        var playKey = PlayKey(CnfActive);
        PlayTimeStart(playKey, CnfDisplayName(CnfActive));
        CnfLog($"> {script}");
        HideRunProblem();
        // The launcher does not know which exe configure.cmd was given; the Game Exe of Settings is the same dump.
        var diagnosis = new RunDiagnosis(_config.GameExe);
        int? gameCode = null;
        try
        {
            if (CnfActive == CnfRunner.Community && CnfTitleFolder() is { } title)
                LarpCitySettings.SelectLaunchConsole(Path.Combine(title, "menu_style.ini"), script == "series-s.cmd");
            // The script prints "exit N" when the game has closed and then waits at a pause. The pause prompt has no line
            // break, so ProcessRunner does not emit it as a line: the "exit N" line is what stops the cmd window.
            void Line(string line)
            {
                CnfLog(line);
                var plain = TerminalText.StripControlSequences(line).Trim();
                diagnosis.Watch(plain);
                var exit = System.Text.RegularExpressions.Regex.Match(plain, @"^exit\s+(-?\d+)$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                if (exit.Success && int.TryParse(exit.Groups[1].Value, out var reported)) gameCode = reported;
                var exited = exit.Success || plain.Contains("Press any key", StringComparison.OrdinalIgnoreCase);
                if (!autoStopped && exited)
                {
                    autoStopped = true;
                    cts.Cancel();
                }
            }
            int code;
            if (OperatingSystem.IsLinux())
            {
                // The Linux run ends with larp.exe, and its finally rereads settings.ini; no exit watcher is needed.
                code = await CnfRunLinuxAsync(script == "series-s.cmd", Line, cts.Token);
            }
            else
            {
                var hdr = CnfActive == CnfRunner.Community ? _config.CommunityHdr : null;
                var displays = hdr == null ? [] : LarpCityDisplay.Connected();
                var selection = LarpCityDisplay.Select(displays, hdr);
                var display = selection.Effective;
                if (selection.FallbackNotice is { } fallback) CnfLog(fallback);
                if (hdr?.Enable == true && selection.HdrNotice is { } notice) CnfLog(notice);
                if (CnfIsCommunity)
                    WatchCnfGameExit(CnfFolderPath, watch.Token, selection.Target);
                code = await ProcessRunner.RunInteractiveAsync("cmd.exe", $@"/d /c .\{script}", CnfFolderPath, Line,
                    send => { _cnfSend = send; }, cts.Token,
                    environment: hdr?.Environment(display?.Active, display?.WhiteNits, display?.PeakNits));
            }
            CnfLog(autoStopped ? $"{script} closed: the game has exited, so the window was stopped." : $"{script} finished with code {code}.");
            gameCode ??= code;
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
            _cnfPlaying = null;
            UpdateCnfState();
            DiscordRpcService.ClearBuild();
            if (PlayTimeStop(playKey) is { } played) CnfLog(played);
            // No exit code: the player pressed Stop.
            if (gameCode is { } ended) ShowRunProblem(diagnosis.Finish(ended), CnfLog);
            LoadCnfSettings();   // the game may have changed settings.ini: show what it holds now
            CommandLineGameEnded();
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

    /// <summary>
    /// The keys of the runner's options.ini and their defaults, as its bin\launch.ps1 reads them. A key that
    /// file leaves out keeps its default; a key this launcher does not know is passed over, not an error,
    /// so a newer runner's options.ini still starts.
    /// </summary>
    private static Dictionary<string, string> CnfOptions() => new()
    {
        ["game_dir"] = "", ["resolution"] = "default", ["licenses"] = "all",
        ["frame_rate"] = "default", ["stream_budget"] = "default", ["wave_lanes"] = "default",
        ["darner_mouse"] = "default", ["fsr_fg_version"] = "default", ["gpu_debug"] = "on",
        ["mesh_counts"] = "default", ["heap_first_lane"] = "default", ["audio_gain"] = "default",
        ["audio_reverb"] = "on", ["byte_views"] = "default", ["shader_replace"] = "on",
        ["pipeline_wait"] = "full", ["cpu_cores"] = "fast", ["compile_threads"] = "default",
        ["leave_out"] = "none", ["fg_hudless"] = "off", ["heap_nonuniform"] = "default",
        ["no_live_quads"] = "default", ["amd_leave_out"] = "default", ["defer_discards"] = "off",
        ["pipeline_hold"] = "all", ["fg_proxy"] = "off", ["antilag2"] = "menu", ["xess_fg"] = "2",
        ["game_taa"] = "auto"
    };

    /// <summary>launch.ps1's checks for its options: the pattern a value must match and what is allowed, for the message.</summary>
    private static readonly (string Key, string Pattern, string Allowed)[] CnfOptionChecks =
    [
        ("wave_lanes", "^(default|32|64)$", "default, 32 or 64"),
        ("darner_mouse", "^(default|off|on)$", "default, off or on"),
        ("fsr_fg_version", @"^(default|3\.1|4\.0)$", "default, 3.1 or 4.0"),
        ("gpu_debug", "^(off|on)$", "off or on"),
        ("pipeline_wait", "^(full|[1-9][0-9]?)$", "full or a number of milliseconds (as 8)"),
        ("cpu_cores", "^(fast|free|title)$", "fast, free or title"),
        ("compile_threads", "^(default|low|medium|high|max|[1-9]|[12][0-9]|3[0-2])$", "default, max or a number from 1 to 32"),
        ("leave_out", "^(none|[0-9a-f]{16}(,[0-9a-f]{16})*)$", "none or shader hashes of 16 hex digits separated by commas"),
        ("fg_hudless", "^(off|on)$", "off or on"),
        ("heap_nonuniform", "^(default|off|on|(default,)?[0-9a-f]{16}(,[0-9a-f]{16})*)$", "default, on, off or shader hashes of 16 hex digits"),
        ("no_live_quads", "^(default|off|all|[0-9a-f]{16}(,[0-9a-f]{16})*)$", "default, off, all or shader hashes of 16 hex digits"),
        ("amd_leave_out", "^(default|off|on|((default|on),)?[0-9a-f]{16}(,[0-9a-f]{16})*)$", "default, off, on or shader hashes of 16 hex digits"),
        ("pipeline_hold", "^(all|drawn)$", "all or drawn"),
        ("fg_proxy", "^(off|on)$", "off or on"),
        ("game_taa", "^(auto|keep)$", "auto or keep"),
        ("xess_fg", "^(off|2|3|4)$", "off, 2, 3 or 4"),
        ("antilag2", "^(menu|off|on)$", "menu, off or on"),
        ("defer_discards", "^(off|on)$", "off or on"),
        ("mesh_counts", "^(default|exact)$", "default or exact"),
        ("heap_first_lane", "^(default|on|off)$", "default, on or off"),
        ("audio_gain", @"^(default|[0-4](\.[0-9]+)?)$", "default or a number from 0 to 4 (as 0.5)"),
        ("audio_reverb", "^(on|off)$", "on or off"),
        ("byte_views", "^(default|off)$", "default or off"),
        ("shader_replace", "^(on|off)$", "on or off")
    ];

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

        // options.ini: `key = value` lines, `;` or `#` starts a comment. A key left out has its default.
        // Original CNF's scheme (bin\options.ps1) also has the output size, add-ons and bindings.ini; Larpcity's and Larp-AMD's have not.
        var original = File.Exists(Path.Combine(bin, "options.ps1"));
        var opt = CnfOptions();
        var unknown = new List<string>();
        if (File.Exists(ini))
            foreach (var raw in File.ReadLines(ini))
            {
                var t = raw.Trim();
                if (t.Length == 0 || t[0] is ';' or '#') continue;
                var kv = t.Split('=', 2);
                var k = kv[0].Trim().ToLowerInvariant();
                if (kv.Length < 2) throw new InvalidOperationException($"{ini}: not an option: {raw}");
                // A newer runner may add keys this launcher does not set: the runner reads its own options.ini.
                if (!opt.ContainsKey(k)) { unknown.Add(raw.Trim()); continue; }
                // The folder is the rest of its line as written (it may hold a ; or #); any other value ends at a comment.
                opt[k] = k == "game_dir"
                    ? kv[1].Trim().Trim('"')
                    : System.Text.RegularExpressions.Regex.Replace(kv[1], "[;#].*$", "").Trim().ToLowerInvariant();
            }
        if (unknown.Count > 0)
            line($"options.ini: passed over {unknown.Count} option(s) this launcher does not set: {string.Join(", ", unknown)}");
        foreach (var (key, pattern, allowed) in CnfOptionChecks)
            if (!System.Text.RegularExpressions.Regex.IsMatch(opt[key], pattern))
                throw new InvalidOperationException($"{ini}: {key} is {allowed}, not {opt[key]}");
        if (opt["frame_rate"] is not ("default" or "30" or "40" or "60"))
            throw new InvalidOperationException($"{ini}: frame_rate is default, 30, 40 or 60, not {opt["frame_rate"]}");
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
        if (opt["frame_rate"] != "default") env["LARP_FRAME_RATE"] = opt["frame_rate"];
        if (original && opt["resolution"] != "default") env["LARP_RESOLUTION"] = opt["resolution"];
        env["LARP_DLSS_PATH"] = Proton.WinPath(Path.Combine(bin, "dlss"));
        env["LARP_FSR_PATH"] = Proton.WinPath(Path.Combine(bin, "fsr"));
        if (original && owned.Count > 0) env["LARP_OWNED"] = string.Join(',', owned.Select(n => CnfAddons[n]));
        // Mouse and keyboard as a pad while bindings.ini sits beside options.ini.
        var bindings = Path.Combine(here, "bindings.ini");
        if (original && File.Exists(bindings)) env["LARP_MNK_BINDINGS"] = Proton.WinPath(bindings);
        // The rest of launch.ps1's option table (xess_fg needs Intel's SDK download, so it is not applied yet).
        if (opt["wave_lanes"] != "default") env["LARP_HOST_MAX_WAVE"] = opt["wave_lanes"];
        if (opt["darner_mouse"] == "on") env["LARP_MNK"] = "1";
        if (opt["fsr_fg_version"] != "default") env["LARP_FSR_FG_VERSION"] = opt["fsr_fg_version"];
        if (opt["gpu_debug"] == "on") env["LARP_D3D12_DRED"] = "1";
        if (opt["pipeline_wait"] != "full") env["LARP_PIPELINE_WAIT_MS"] = opt["pipeline_wait"];
        if (opt["cpu_cores"] != "fast") env["LARP_CORES"] = opt["cpu_cores"];
        if (opt["compile_threads"] != "default") env["LARP_PRELOAD_THREADS"] = opt["compile_threads"];
        if (opt["leave_out"] != "none") env["LARP_LEAVE_OUT"] = opt["leave_out"];
        if (opt["fg_hudless"] == "off") env["LARP_FG_HUDLESS"] = "0";
        if (opt["heap_nonuniform"] != "default") env["LARP_HEAP_NONUNIFORM"] = opt["heap_nonuniform"];
        if (opt["mesh_counts"] == "exact") env["LARP_MESH_COUNTS"] = "exact";
        if (opt["no_live_quads"] == "off") env["LARP_NO_LIVE_QUADS"] = "0";
        else if (opt["no_live_quads"] != "default") env["LARP_NO_LIVE_QUADS"] = opt["no_live_quads"];
        if (opt["amd_leave_out"] != "default") env["LARP_AMD_LEAVE_OUT"] = opt["amd_leave_out"];
        if (opt["defer_discards"] == "on") env["LARP_DEFER_DISCARDS"] = "1";
        if (opt["pipeline_hold"] == "drawn") env["LARP_PIPELINE_HOLD"] = "drawn";
        if (opt["fg_proxy"] == "on") env["LARP_FSR_FG_PROXY"] = "1";
        if (opt["game_taa"] == "keep") env["LARP_KEEP_GAME_TAA"] = "1";
        if (opt["antilag2"] == "on") env["LARP_ANTILAG2"] = "1";
        if (opt["antilag2"] == "off") env["LARP_ANTILAG2"] = "0";
        if (opt["heap_first_lane"] == "on") env["LARP_HEAP_FIRST_LANE"] = "1";
        if (opt["heap_first_lane"] == "off") env["LARP_HEAP_FIRST_LANE"] = "0";
        if (opt["audio_gain"] != "default") env["LARP_DSP_GAIN"] = opt["audio_gain"];
        if (opt["audio_reverb"] == "off") env["LARP_DSP_CONVOLVE"] = "0";
        if (opt["byte_views"] == "off") env["LARP_BYTE_VIEWS"] = "0";
        if (opt["shader_replace"] == "off") env["LARP_SHADER_REPLACE"] = "0";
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
        line(original ? $"options.ini: frame rate {opt["frame_rate"]}, output size {opt["resolution"]}, stream budget {opt["stream_budget"]}, add-ons owned: {(owned.Count > 0 ? string.Join(", ", owned) : "none")}"
            : $"options.ini: frame rate {opt["frame_rate"]}, stream budget {opt["stream_budget"]}");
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
        SetCnfSaveBox(CnfSavePathBox, CnfSaveOpenButton, CnfSaveNesting, CnfOriginalFolder);
        SetCnfSaveBox(CnfCommunitySavePathBox, CnfCommunitySaveOpenButton, CnfCommunitySaveNesting, CnfCommunityFolder);
        SetCnfSaveBox(CnfAmdSavePathBox, CnfAmdSaveOpenButton, CnfAmdSaveNesting, CnfAmdFolder);
        SetCnfSaveBox(CnfGimzzySavePathBox, CnfGimzzySaveOpenButton, CnfGimzzySaveNesting, GimzzyDataRoot,
            "Not found yet. Start Gimzzy once so its data\\TITLE_ID\\saves folder is created, then press Refresh.");
    }

    private static void SetCnfSaveBox(Controls.PathChip? box, Button? open, TextBlock? warning, string folder, string? missing = null)
    {
        if (box == null || open == null) return;
        var saves = FindSavesFolderIn(Path.Combine(folder, "data"));
        box.Text = saves ?? Localizer.T(missing ?? "Not found yet. Start CNF once so its data\\TITLE_ID\\saves folder is created, then press Refresh.");
        box.FlowDirection = saves == null && Localizer.RightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        open.IsEnabled = saves != null;
        // A ZIP extracted into the existing saves folder can leave files one level too deep.
        // Keep Open pointed at the original directory so both copies can be inspected.
        if (warning != null)
            warning.Visibility = saves != null && Directory.Exists(Path.Combine(saves, "saves"))
                ? Visibility.Visible : Visibility.Collapsed;
    }

    private static void OpenCnfSaves(string folder)
    {
        if (FindSavesFolderIn(Path.Combine(folder, "data")) is string saves) OpenFolder(saves);
    }

    private void CnfSaveOpen_Click(object sender, RoutedEventArgs e) => OpenCnfSaves(CnfOriginalFolder);

    private void CnfCommunitySaveOpen_Click(object sender, RoutedEventArgs e) => OpenCnfSaves(CnfCommunityFolder);

    private void CnfAmdSaveOpen_Click(object sender, RoutedEventArgs e) => OpenCnfSaves(CnfAmdFolder);

    private void CnfGimzzySaveOpen_Click(object sender, RoutedEventArgs e) => OpenCnfSaves(GimzzyDataRoot);

    private void CnfSaveRefresh_Click(object sender, RoutedEventArgs e) => RefreshCnfSavePaths();

    private void CnfModsOpen_Click(object sender, RoutedEventArgs e)
    {
        if (Directory.Exists(CnfModsPath)) OpenFolder(CnfModsPath);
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
