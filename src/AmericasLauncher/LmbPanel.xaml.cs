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
using AmericasLauncher.Controls;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>The Larp Based panel for Larp More Better (LMB): its actions, the Series switch and the log.</summary>
public partial class LmbPanel : UserControl
{
    private readonly Func<string> _gameFolder;
    private readonly HttpClient _http;
    private readonly Func<List<LmbService.Release>, LmbService.Release?> _pickVersion;
    private bool _busy;
    private bool _xSeries;

    /// <summary>Raised when the installed state or version changes, so the card can update.</summary>
    public event Action? StateChanged;

    public bool IsBusy => _busy;

#if AVALONIA
    public LmbPanel(Bitmap? cover, Func<string> gameFolder, HttpClient http,
#else
    public LmbPanel(ImageSource? cover, Func<string> gameFolder, HttpClient http,
#endif
        Func<List<LmbService.Release>, LmbService.Release?> pickVersion)
    {
        InitializeComponent();
        _gameFolder = gameFolder;
        _http = http;
        _pickVersion = pickVersion;

        if (cover != null) MainWindow.AddKeyArt(Banner, BannerText, cover);

        _xSeries = LmbSeriesX();
        ThumbOffset.X = _xSeries ? 100 : 0;

        ShowState();
        _ = RefreshLatestAsync();
        Say(LmbService.IsInstalled
            ? "Ready. Launch Game starts the selected console."
            : "Not installed yet. Press Install to download Larp More Better.");
    }

    private static string SeriesFile => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AmericasLauncher", "lmb-series.txt");

    private static bool LmbSeriesX()
    {
        try { return File.Exists(SeriesFile) && File.ReadAllText(SeriesFile).Trim() == "X"; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return false; }
    }

    private static void LmbSaveSeries(bool x)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SeriesFile)!);
            File.WriteAllText(SeriesFile, x ? "X" : "S");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
    }

    private void Say(string line) => Dispatcher.BeginInvoke(new Action(() => LogBox.AppendLines(new[] { line })));

    /// <summary>Raised when the Export (copy or save the log) button is pressed; the window owns that dialog.</summary>
    public event Action? ExportRequested;

    /// <summary>The log box, for the export dialog.</summary>
    public AnsiLogBox Output => LogBox;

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
        StatusDot.SetResourceReference(Avalonia.Controls.Shapes.Shape.FillProperty, key);

        VersionText.Text = installed == null ? "Version: -" : $"Version: v{installed}";
        PathText.Text = LmbService.Root;
        PathText.ToolTip = LmbService.Root;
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
            LocBox.Show(ex.Message, "Larp More Better", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            SetBusy(false);
            ShowState();
        }
    }

    /// <summary>Installs one release, then opens the LMB configure script with the Game Folder.</summary>
    private async Task Install(LmbService.Release release)
    {
        Say($"Installing v{release.Version}...");
        await LmbService.InstallAsync(_http, release, Say);
        Say($"Installed v{release.Version}. Configure opens now.");
        var game = _gameFolder();
        if (string.IsNullOrWhiteSpace(game) || !Directory.Exists(game))
        {
            LocBox.Show("Set your Game Folder in the launcher settings first.", "Larp More Better", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        Say("Configuring with the Game Folder...");
        var code = await LmbProcess.RunAsync(LmbService.ConfigureScript, $"-GameDir \"{game}\"", LmbService.Root, Say,
            "Configure is done. You can start the game now with Launch Game.");
        Say(code == 0 ? "Configure finished." : $"Configure ended with exit code {code}.");
    }

    private void SeriesS_Click(object sender, RoutedEventArgs e) => SetSeries(false);

    private void SeriesX_Click(object sender, RoutedEventArgs e) => SetSeries(true);

    private void SetSeries(bool x)
    {
        _xSeries = x;
        ThumbOffset.X = x ? 100 : 0;
        LmbSaveSeries(x);
    }

    private void Launch_Click(object sender, RoutedEventArgs e) => _ = Run(async () =>
    {
        var script = _xSeries ? LmbService.SeriesXScript : LmbService.SeriesSScript;
        if (!File.Exists(script))
        {
            LocBox.Show("Install Larp More Better first.", "Larp More Better", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        Say("Launching " + (_xSeries ? "Series X" : "Series S") + "...");
        var code = await LmbProcess.RunAsync(script, "", LmbService.Root, Say, "The game has closed.");
        Say(code == 0 ? "Launch finished." : $"Launch ended with exit code {code}.");
    });

    /// <summary>Raised when Runtime is pressed; the window shows the runtime files dialog.</summary>
    public event Action? RuntimeRequested;

    private void Runtime_Click(object sender, RoutedEventArgs e) => RuntimeRequested?.Invoke();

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
            await Install(releases[0]);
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
        if (LocBox.Show(question, "Larp More Better", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            await Install(latest);
        else Say($"Latest is v{latest.Version}.");
    });

    private void OpenFolder_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            Directory.CreateDirectory(LmbService.Root);
            Process.Start(new ProcessStartInfo("explorer.exe", $"\"{LmbService.Root}\"") { UseShellExecute = true });
        }
        catch (Exception ex) when (ex is IOException or System.ComponentModel.Win32Exception)
        {
            Say("Could not open the folder: " + ex.Message);
        }
    }

    private void Github_Click(object sender, RoutedEventArgs e) => ExternalLink.Open(LmbService.PageUrl);

    private void LogInputBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        SendLogInput();
    }

    private void LogInputSend_Click(object sender, RoutedEventArgs e) => SendLogInput();

    private void SendLogInput()
    {
        var text = LogInputBox.Text;
        LogInputBox.Clear();
        if (string.IsNullOrWhiteSpace(text)) return;
        Say("> " + text);
        if (!LmbProcess.SendLine(text)) Say("(Nothing is running that can receive this.)");
    }

    private void LogExport_Click(object sender, RoutedEventArgs e) => ExportRequested?.Invoke();

    /// <summary>Raised when Game Settings is pressed; the window owns the settings dialog.</summary>
    public event Action? GameSettingsRequested;

    private void GameSettings_Click(object sender, RoutedEventArgs e) => GameSettingsRequested?.Invoke();
}
