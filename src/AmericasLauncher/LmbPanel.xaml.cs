// SPDX-License-Identifier: GPL-2.0-only
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>The Larp Based panel for Larp More Better (LMB): its actions, the Series switch.</summary>
public partial class LmbPanel : UserControl
{
    private readonly Func<string> _gameFolder;
    private readonly HttpClient _http;
    private readonly Func<List<LmbService.Release>, LmbService.Package?> _pickVersion;
    private readonly RunnerLog _log;
    private bool _busy;
    /// <summary>The selected console: "S", "X", "PS5P" or "HEPC" (the file lmb-series.txt).</summary>
    private string _selection = "S";

    /// <summary>Raised when the installed state or version changes, so the card can update.</summary>
    public event Action? StateChanged;

    public bool IsBusy => _busy;

#if AVALONIA
    private TranslateTransform ThumbOffset => (TranslateTransform)ThumbOffsetOwner.RenderTransform!;

    internal LmbPanel(Bitmap? cover, Func<string> gameFolder, HttpClient http,
        Func<List<LmbService.Release>, LmbService.Package?> pickVersion, RunnerLog log)
#else
    internal LmbPanel(ImageSource? cover, Func<string> gameFolder, HttpClient http,
        Func<List<LmbService.Release>, LmbService.Package?> pickVersion, RunnerLog log)
#endif
    {
        InitializeComponent();
        _log = log;
        _gameFolder = gameFolder;
        _http = http;
        _pickVersion = pickVersion;

        if (cover != null) MainWindow.AddKeyArt(Banner, BannerText, cover);

        _selection = LmbSelection();
        ThumbOffset.X = SlotOffset(_selection);

        ShowState();
        _ = RefreshLatestAsync();
        if (log.IsEmpty)
            Say(LmbService.IsInstalled
                ? "Ready. Launch Game starts the selected console."
                : "Not installed yet. Press Install to download Larp More Better.");
    }

    private static string SeriesFile => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AmericasLauncher", "lmb-series.txt");

    internal static string LmbSelection()
    {
        try
        {
            var v = File.Exists(SeriesFile) ? File.ReadAllText(SeriesFile).Trim() : "";
            return v is "X" or "PS5P" or "HEPC" ? v : "S";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return "S"; }
    }

    /// <summary>The thumb's position: five slots, 100 px each.</summary>
    private static double SlotOffset(string selection) => selection switch
    {
        "X" => 100,
        "PS5P" => 200,
        "LOW8" => 300,
        "HEPC" => 400,
        _ => 0
    };

    /// <summary>The preset name larp-launcher.exe takes after --profile.</summary>
    internal static string ProfileFor(string selection) => selection switch
    {
        "X" => "Series X",
        "PS5P" => "PS5 Pro",
        "LOW8" => "Low-Spec 8GB",
        "HEPC" => "High-End PC",
        _ => "Series S"
    };

    internal static string LabelFor(string selection) => ProfileFor(selection);

    private static void LmbSaveSelection(string selection)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SeriesFile)!);
            File.WriteAllText(SeriesFile, selection);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
    }

    private void Say(string line) => _log.Write(line);

    private void ShowState()
    {
        var installed = LmbService.InstalledVersion();
        var latest = LmbService.LatestVersion;
        string text, key;
        if (installed == null) { text = "Not installed"; key = "Text.Heading"; }
        else if (latest == null) { text = $"Installed: v{installed}"; key = "Text.Heading"; }
        else if (latest == installed) { text = $"Up to date (v{installed})"; key = "Status.Success"; }
        else { text = $"Update available: v{latest}"; key = "Status.Warning"; }
        StatusText.Text = text;
        StatusText.SetResourceReference(TextBlock.ForegroundProperty, key);
        StatusDot.Visibility = installed == null ? Visibility.Collapsed : Visibility.Visible;
        StatusDot.SetResourceReference(Shape.FillProperty, key);

        VersionText.Text = installed == null ? "Version: -" : $"Version: v{installed}";
        PathText.Text = LmbService.Root;
        PathText.ToolTip = LmbService.Root;
        ManageButton.Visibility = installed == null ? Visibility.Collapsed : Visibility.Visible;
        StateChanged?.Invoke();
    }

    /// <summary>Looks up the newest release once so the status line and the card can show an update.</summary>
    public async Task RefreshLatestAsync()
    {
        try { await LmbService.ListAsync(_http); }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or InvalidOperationException or System.Text.Json.JsonException)
        {
            return;
        }
        ShowState();
    }

    private void SetBusy(bool busy)
    {
        _busy = busy;
        LaunchButton.IsEnabled = RuntimeButton.IsEnabled = CheckButton.IsEnabled = InstallButton.IsEnabled = !busy;
        InstallLastButton.IsEnabled = InstallPickButton.IsEnabled = !busy;
    }

    private async Task Run(Func<Task> work)
    {
        if (_busy) return;
        SetBusy(true);
        try { await work(); }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            Say("Failed: " + ex.Message);
            LocBox.Show(ex.Message, BuiltInRunners.Lmb.Title, MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            SetBusy(false);
            ShowState();
        }
    }

    /// <summary>Installs one release, then writes the game folder into lmb.toml for Launch Game.</summary>
    private async Task Install(LmbService.Package release)
    {
        var firstInstall = !LmbService.IsInstalled;
        Say(release.From == null ? $"Installing v{release.Version}..." : $"Updating to v{release.Version} with the drop-in from v{release.From}...");
        await LmbService.InstallAsync(_http, release, Say);
        SyncGameDir();
        Say($"Installed v{release.Version}. Pick a preset, then Launch Game.");

        // The Runtime window opens after a first install, and once for 0.8.0 (new or updated), never on later updates.
        var oneTime = Path.Combine(LmbService.Root, "runtime-opened-0.8.0.txt");
        var openOnce = release.Version == "0.8.0" && !File.Exists(oneTime);
        if (firstInstall || openOnce)
        {
            if (openOnce) File.WriteAllText(oneTime, release.Version);
            RuntimeRequested?.Invoke();
        }
    }

    /// <summary>
    /// Writes the launcher's game_dir into lmb.toml from Americas Launcher's Game Folder, so Launch Game finds the game
    /// after a fresh install and after every update. Nothing is written when the Game Folder is not set yet.
    /// </summary>
    private void SyncGameDir()
    {
        var folder = (_gameFolder() ?? "").Trim();
        if (folder.Length == 0 || !Directory.Exists(folder))
        {
            Say("Set the game folder in Settings, then install again so Launch Game can find the game.");
            return;
        }
        LmbToml.WriteGameDir(folder);
    }

    /// <summary>Set by the window: moves the whole LMB folder.</summary>
    internal Action? MoveFolderRequested { get; set; }

    /// <summary>Shows the folder and install state again.</summary>
    internal void Refresh() => ShowState();

    private void Manage_Click(object sender, RoutedEventArgs e)
    {
        ManageMenu.PlacementTarget = ManageButton;
        ManageMenu.IsOpen = true;
    }

    private void MoveFolder_Click(object sender, RoutedEventArgs e)
    {
        ManageMenu.IsOpen = false;
        if (!_busy) MoveFolderRequested?.Invoke();
    }

    private void SeriesS_Click(object sender, RoutedEventArgs e) => SetSelection("S");

    private void SeriesX_Click(object sender, RoutedEventArgs e) => SetSelection("X");

    private void Ps5Pro_Click(object sender, RoutedEventArgs e) => SetSelection("PS5P");

    private void LowSpec_Click(object sender, RoutedEventArgs e) => SetSelection("LOW8");

    private void HighEndPc_Click(object sender, RoutedEventArgs e) => SetSelection("HEPC");

    private void SetSelection(string selection)
    {
        _selection = selection;
        ThumbOffset.X = SlotOffset(selection);
        LmbSaveSelection(selection);
    }

    private void Launch_Click(object sender, RoutedEventArgs e) => _ = Run(async () =>
    {
        if (!LmbService.IsInstalled)
        {
            LocBox.Show("Install Larp More Better first.", BuiltInRunners.Lmb.Title, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        Say("Launching " + LabelFor(_selection) + "...");
        var code = await LmbService.PlayAsync(ProfileFor(_selection), Say, "The game has closed.");
        Say(code == 0 ? "Launch finished." : $"Launch ended with exit code {code}.");
    });

    /// <summary>Raised when Shortcut is pressed, with the console the panel shows; the window creates the shortcut.</summary>
    public event Action<string>? ShortcutRequested;

    private void Shortcut_Click(object sender, RoutedEventArgs e) => ShortcutRequested?.Invoke(_selection);

    /// <summary>Raised when Runtime is pressed; the window shows the runtime files dialog.</summary>
    public event Action? RuntimeRequested;

    private void Runtime_Click(object sender, RoutedEventArgs e) => RuntimeRequested?.Invoke();

    /// <summary>The newest release: the drop-in over the installed version when there is one, else the full zip.</summary>
    private Task InstallLatest(LmbService.Release release)
    {
        var drop = LmbService.DropinFor(release, LmbService.InstalledVersion());
        return Install(drop != null ? LmbService.Package.Of(drop) : LmbService.Package.Full(release));
    }

    private void Install_Click(object sender, RoutedEventArgs e)
    {
        InstallMenu.PlacementTarget = InstallButton;
        InstallMenu.IsOpen = true;
    }

    private void InstallLast_Click(object sender, RoutedEventArgs e)
    {
        InstallMenu.IsOpen = false;
        _ = Run(async () =>
        {
            var releases = await LmbService.ListAsync(_http);
            if (releases.Count == 0) throw new InvalidOperationException("No release was found.");
            await InstallLatest(releases[0]);
        });
    }

    private void InstallPick_Click(object sender, RoutedEventArgs e)
    {
        InstallMenu.IsOpen = false;
        _ = Run(async () =>
        {
            var releases = await LmbService.ListAsync(_http);
            if (releases.Count == 0) throw new InvalidOperationException("No release was found.");
            var picked = _pickVersion(releases);
            if (picked != null) await Install(picked);
        });
    }

    private void Check_Click(object sender, RoutedEventArgs e) => _ = Run(async () =>
    {
        var releases = await LmbService.ListAsync(_http);
        if (releases.Count == 0) throw new InvalidOperationException("No release was found.");
        var latest = releases[0];
        var installed = LmbService.InstalledVersion();
        if (installed == latest.Version)
        {
            Say($"Up to date (v{installed}).");
            return;
        }
        var question = installed == null
            ? $"Larp More Better is not installed. Install v{latest.Version} now?"
            : $"A newer version is available: v{latest.Version} (installed: v{installed}). Install it now?";
        if (LocBox.Show(question, BuiltInRunners.Lmb.Title, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            await InstallLatest(latest);
        else Say($"Latest is v{latest.Version}.");
    });

    private void OpenFolder_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            Directory.CreateDirectory(LmbService.Root);
#if AVALONIA
            var psi = new ProcessStartInfo("xdg-open") { UseShellExecute = false };
            psi.ArgumentList.Add(LmbService.Root);
            Process.Start(psi);
#else
            Process.Start(new ProcessStartInfo("explorer.exe", $"\"{LmbService.Root}\"") { UseShellExecute = true });
#endif
        }
        catch (Exception ex) when (ex is IOException or System.ComponentModel.Win32Exception)
        {
            Say("Could not open the folder: " + ex.Message);
        }
    }

    private void Github_Click(object sender, RoutedEventArgs e) => ExternalLink.Open(LmbService.PageUrl);

    /// <summary>Raised when Game Settings is pressed; the window owns the settings dialog.</summary>

}
