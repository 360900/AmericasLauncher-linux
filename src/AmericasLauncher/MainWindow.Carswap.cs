// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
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
/// Real Car Logos and Welcome to Miami. Each release is a zip with its own console installer that reads the game
/// folder and writes into a runner's mods folder. The installer gets both paths as --game and --mods (its .bat files
/// pass no arguments on, so the program is started directly) and asks its own questions in the console window.
/// </summary>
public partial class MainWindow
{
    private sealed class CarswapMod
    {
        public required string Caption { get; init; }
        public required string Page { get; init; }
        public required string Repo { get; init; }
        public required string AssetPrefix { get; init; }
        public required string Installer { get; init; }
        public required string DataFolder { get; init; }
        public required Func<Dictionary<string, string>> Record { get; init; }
        public string? LatestTag { get; set; }
        public bool Busy { get; set; }
        public string Progress { get; set; } = "";
    }

    private CarswapMod? _carLogos, _miami;

    private CarswapMod CarLogos => _carLogos ??= new()
    {
        Caption = "Real Car Logos",
        Page = "https://github.com/robin00795/gta6-real-car-logos",
        Repo = "robin00795/gta6-real-car-logos",
        AssetPrefix = "Vrais-Logos-Voitures-",
        Installer = "logos-installer.exe",
        DataFolder = "real-car-logos",
        Record = () => _config.CarLogosInstalled,
    };

    private CarswapMod Miami => _miami ??= new()
    {
        Caption = "Welcome to Miami",
        Page = "https://github.com/robin00795/gta6-welcome-to-miami",
        Repo = "robin00795/gta6-welcome-to-miami",
        AssetPrefix = "Welcome-to-Miami-",
        Installer = "city-installer.exe",
        DataFolder = "welcome-to-miami",
        Record = () => _config.WelcomeToMiamiInstalled,
    };

    private static string CarswapRoot(CarswapMod mod) => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AmericasLauncher", mod.DataFolder);

    private Task<(string Tag, string Url)> CarswapLatestAsync(CarswapMod mod) => ReadAssetReleaseAsync(
        $"https://api.github.com/repos/{mod.Repo}/releases/latest",
        n => n.StartsWith(mod.AssetPrefix, StringComparison.OrdinalIgnoreCase) && n.EndsWith(".zip", StringComparison.OrdinalIgnoreCase),
        mod.AssetPrefix + "*.zip");

    private void RefreshCarswapPanels()
    {
        if (MiamiInstallButton == null) return;
        RefreshCarswapPanel(CarLogos, LogosInstallButton, LogosCheckButton, LogosDeleteButton, LogosRunnersText, LogosStatusText);
        RefreshCarswapPanel(Miami, MiamiInstallButton, MiamiCheckButton, MiamiDeleteButton, MiamiRunnersText, MiamiStatusText);
    }

    private void RefreshCarswapPanel(CarswapMod mod, Button install, Button check, Button delete, TextBlock runners, TextBlock status)
    {
        RefreshFolderModPanel(mod.Record(), mod.Busy, mod.LatestTag, install, check, delete, runners, status);
        if (mod.Busy && mod.Progress.Length > 0) status.Text = mod.Progress;
    }

    private async Task RunCarswapAsync(CarswapMod mod, Func<Task> work)
    {
        mod.Busy = true;
        RefreshCarswapPanels();
        try { await work(); }
        catch (Exception ex) { LocBox.Show(ex.Message, mod.Caption, MessageBoxButton.OK, MessageBoxImage.Warning); }
        finally
        {
            mod.Busy = false;
            mod.Progress = "";
            RefreshCarswapPanels();
        }
    }

    private static string? CarswapInstallerIn(CarswapMod mod, string folder) => Directory.Exists(folder)
        ? Directory.EnumerateFiles(folder, mod.Installer, SearchOption.AllDirectories).FirstOrDefault()
        : null;

    /// <summary>The installer of release <paramref name="tag"/>, downloading and unpacking the release when needed.
    /// Older releases are removed afterwards: they are hundreds of megabytes each.</summary>
    private async Task<string> CarswapPackageAsync(CarswapMod mod, string tag, string url)
    {
        var root = CarswapRoot(mod);
        var folder = Path.Combine(root, string.Concat(tag.Split(Path.GetInvalidFileNameChars())));
        if (CarswapInstallerIn(mod, folder) is { } ready) return ready;
        Directory.CreateDirectory(root);
        var zip = Path.Combine(root, "download.zip");
        var stage = Path.Combine(root, "unpack");
        try
        {
            await using (var output = File.Create(zip))
            {
                using var response = await DownloadHttp.GetAsync(url, System.Net.Http.HttpCompletionOption.ResponseHeadersRead);
                response.EnsureSuccessStatusCode();
                var total = response.Content.Headers.ContentLength;
                await using var input = await response.Content.ReadAsStreamAsync();
                var buffer = new byte[1 << 20];
                long done = 0;
                var shown = -1;
                int read;
                while ((read = await input.ReadAsync(buffer)) > 0)
                {
                    await output.WriteAsync(buffer.AsMemory(0, read));
                    done += read;
                    if (total is > 0 && (int)(done * 100 / total.Value) is var percent && percent != shown)
                    {
                        shown = percent;
                        mod.Progress = $"Downloading... {percent}%";
                        RefreshCarswapPanels();
                    }
                }
            }
            mod.Progress = "Unpacking...";
            RefreshCarswapPanels();
            await DownloadCheck.EnsureFileAsync(DownloadHttp, url, zip);
            if (Directory.Exists(stage)) Directory.Delete(stage, recursive: true);
            await Task.Run(() => ZipFile.ExtractToDirectory(zip, stage));
            if (CarswapInstallerIn(mod, stage) == null)
                throw new InvalidDataException($"The release zip has no {mod.Installer}.");
            if (Directory.Exists(folder)) Directory.Delete(folder, recursive: true);
            Directory.Move(stage, folder);
            foreach (var old in Directory.GetDirectories(root))
                if (!string.Equals(old, folder, StringComparison.OrdinalIgnoreCase))
                    try { Directory.Delete(old, recursive: true); }
                    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            mod.Progress = "";
            RefreshCarswapPanels();
            return CarswapInstallerIn(mod, folder)!;
        }
        finally
        {
            if (File.Exists(zip)) File.Delete(zip);
            if (Directory.Exists(stage)) Directory.Delete(stage, recursive: true);
        }
    }

    /// <summary>Runs the installer in a console window that stays open until a key is pressed. 0 means it succeeded.</summary>
    private async Task<int> CarswapRunAsync(string installer, string modsFolder, bool undo)
    {
        var args = $"--game \"{_config.GameFolder.TrimEnd('\\')}\" --mods \"{modsFolder.TrimEnd('\\')}\"" + (undo ? " --undo" : "");
        var psi = new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "cmd.exe"))
        {
            Arguments = $"/d /s /c \"\"{installer}\" {args} && pause || (pause & exit /b 1)\"",
            UseShellExecute = false,
            WorkingDirectory = Path.GetDirectoryName(installer)!,
        };
        using var process = Process.Start(psi) ?? throw new InvalidOperationException("The mod's installer did not start.");
        await process.WaitForExitAsync();
        return process.ExitCode;
    }

    private bool CarswapGameFolderReady(CarswapMod mod)
    {
        if (!string.IsNullOrWhiteSpace(_config.GameFolder) &&
            File.Exists(Path.Combine(_config.GameFolder, "game_scarlett_master.exe"))) return true;
        LocBox.Show("Set the game folder (the one with game_scarlett_master.exe) in the launcher's settings first.",
            mod.Caption, MessageBoxButton.OK, MessageBoxImage.Warning);
        return false;
    }

    private async Task CarswapInstallIntoAsync(CarswapMod mod, string tag, string url, List<string> keys)
    {
        if (!File.Exists(Path.Combine(_config.GameFolder ?? "", "game_scarlett_master.exe")))
            throw new InvalidOperationException("The game folder is not set in the launcher's settings.");
        var installer = await CarswapPackageAsync(mod, tag, url);
        var failed = new List<string>();
        foreach (var key in keys)
        {
            var folder = WorldSmithModsFolder(key);
            Directory.CreateDirectory(folder);
            var code = await CarswapRunAsync(installer, folder, undo: false);
            _runnerLogs.Get(key).Write($"[{mod.Caption}] install into {folder}: exit {code}");
            if (code != 0) { failed.Add(WorldSmithRunnerName(key)); continue; }
            mod.Record()[key] = tag;
            _configService.Save(_config);
        }
        if (failed.Count > 0)
            throw new InvalidOperationException("The mod was not installed for: " + string.Join(", ", failed));
    }

    private async Task CarswapInstallAsync(CarswapMod mod)
    {
        if (mod.Busy || GameRunningFor(mod.Caption) || !CarswapGameFolderReady(mod)) return;
        if (AskInstalledRunners(mod.Caption, $"Install {mod.Caption} into:", InstalledKeys(mod.Record())) is not { } chosen) return;
        AskDarnerMods(chosen, mod.Caption);
        await RunCarswapAsync(mod, async () =>
        {
            var latest = await CarswapLatestAsync(mod);
            mod.LatestTag = latest.Tag;
            await CarswapInstallIntoAsync(mod, latest.Tag, latest.Url, chosen);
        });
    }

    private async Task CarswapDeleteAsync(CarswapMod mod)
    {
        if (mod.Busy || GameRunningFor(mod.Caption)) return;
        var keys = InstalledKeys(mod.Record());
        if (keys.Count == 0 || !CarswapGameFolderReady(mod)) return;
        if (LocBox.Show($"Delete {mod.Caption} from: " + string.Join(", ", keys.Select(WorldSmithRunnerName)),
                mod.Caption, MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        await RunCarswapAsync(mod, async () =>
        {
            var root = CarswapRoot(mod);
            var installer = CarswapInstallerIn(mod, root);
            if (installer == null)
            {
                var latest = await CarswapLatestAsync(mod);
                installer = await CarswapPackageAsync(mod, latest.Tag, latest.Url);
            }
            var failed = new List<string>();
            foreach (var key in keys)
            {
                var folder = WorldSmithModsFolder(key);
                // A mods folder that is gone has nothing left to remove.
                var code = Directory.Exists(folder) ? await CarswapRunAsync(installer, folder, undo: true) : 0;
                _runnerLogs.Get(key).Write($"[{mod.Caption}] remove from {folder}: exit {code}");
                if (code != 0) { failed.Add(WorldSmithRunnerName(key)); continue; }
                mod.Record().Remove(key);
                _configService.Save(_config);
            }
            if (failed.Count > 0)
                throw new InvalidOperationException("The mod is still installed for: " + string.Join(", ", failed));
            if (mod.Record().Count == 0 && Directory.Exists(root)) Directory.Delete(root, recursive: true);
        });
    }

    private async Task CarswapCheckAsync(CarswapMod mod)
    {
        if (mod.Busy) return;
        await RunCarswapAsync(mod, async () => mod.LatestTag = (await CarswapLatestAsync(mod)).Tag);
    }

    private Task<ModUpdate?> CheckCarswapUpdate(CarswapMod mod) => CheckFolderModUpdate(mod.Caption, mod.Record(),
        () => CarswapLatestAsync(mod), (tag, url, keys) => CarswapInstallIntoAsync(mod, tag, url, keys));

    private Task<ModUpdate?> CheckCarLogosUpdate() => CheckCarswapUpdate(CarLogos);
    private Task<ModUpdate?> CheckMiamiUpdate() => CheckCarswapUpdate(Miami);

    private async void LogosInstall_Click(object sender, RoutedEventArgs e) => await CarswapInstallAsync(CarLogos);
    private async void LogosCheck_Click(object sender, RoutedEventArgs e) => await CarswapCheckAsync(CarLogos);
    private async void LogosDelete_Click(object sender, RoutedEventArgs e) => await CarswapDeleteAsync(CarLogos);
    private void LogosGitHub_Click(object sender, RoutedEventArgs e) => ExternalLink.Open(CarLogos.Page);

    private async void MiamiInstall_Click(object sender, RoutedEventArgs e) => await CarswapInstallAsync(Miami);
    private async void MiamiCheck_Click(object sender, RoutedEventArgs e) => await CarswapCheckAsync(Miami);
    private async void MiamiDelete_Click(object sender, RoutedEventArgs e) => await CarswapDeleteAsync(Miami);
    private void MiamiGitHub_Click(object sender, RoutedEventArgs e) => ExternalLink.Open(Miami.Page);
}
