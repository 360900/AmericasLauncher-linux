// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// The Mods page's installers on Linux. The Windows launcher runs each release's own batch or PowerShell installer;
/// Proton has no PowerShell, so these put the same files in place (Services/ModInstallers.cs). Downloading and checking
/// the releases, and the buttons, are the shared code.
/// </summary>
public partial class MainWindow
{
    private void KeroseneRun(string folder, string script, string[] scriptArgs, string title, string status) =>
        _ = RunModAsync("Kerosene", title, status, KeroseneStatusText, v => _keroseneBusy = v, RefreshKerosenePanel,
            script == "update.bat" ? () => UpdateKeroseneAsync(folder) : () => InstallKeroseneAsync(folder, scriptArgs[0]));

    private void MenyooRun(string folder, string script, string[] scriptArgs, string title, string status) =>
        _ = RunModAsync("Menyoo DX12", title, status, MenyooStatusText, v => _menyooBusy = v, RefreshMenyooPanel,
            () => RunMenyooAsync(folder, script, scriptArgs));

    private void RadioRun(string folder, List<string[]> commands, string title, string status) =>
        _ = RunModAsync("GTA6 Custom Radio", title, status, RadioStatusText, v => _radioBusy = v,
            () => { RefreshRadioPanel(); RefreshModsPage(); }, () => RunRadioAsync(folder, commands));

    private void RadioRunCalls(List<(string Script, string[] Args)> commands, string folder, string title, string status) =>
        _ = RunModAsync("Vise Mod + Custom Radio", title, status, RadioStatusText, v => _radioBusy = v,
            () => { RefreshRadioPanel(); RefreshModsPage(); }, () => RunRadioCallsAsync(commands));

    private async Task<string> RunRadioCallsAsync(List<(string Script, string[] Args)> commands)
    {
        foreach (var (script, args) in commands)
        {
            if (args.Length < 2) continue;
            if (args[0] != "/uninstall") continue;
            var folder = args[1];
            var exeDir = File.Exists(Path.Combine(folder, "bin", "larp.exe")) ? Path.Combine(folder, "bin") : folder;
            RequireClosed(Path.Combine(exeDir, File.Exists(Path.Combine(exeDir, "larp.exe")) ? "larp.exe" : "vodka.exe"));
            if (Path.GetFileName(script).Equals(ViseInstaller, StringComparison.OrdinalIgnoreCase))
                await Task.Run(() => ModInstallers.RemoveVise(exeDir));
            else
                await Task.Run(() => ModInstallers.RemoveRadio(exeDir));
        }
        return "Vise Mod + Custom Radio was removed. Your music and settings are kept.";
    }

    /// <summary>One install, update or removal: the busy state, the log lines and the result. The action returns what to tell.</summary>
    private async Task RunModAsync(string mod, string title, string status, TextBlock statusText, Action<bool> busy,
        Action refresh, Func<Task<string>> action)
    {
        busy(true);
        refresh();
        statusText.Text = status;
        Log($"[{mod}] {title}");
        string result;
        var failed = false;
        try { result = await action(); }
        catch (Exception ex) { result = ex.Message; failed = true; }
        busy(false);
        refresh();
        statusText.Text = failed ? "Failed." : "Finished.";
        Log($"[{mod}] {result}");
        LocBox.Show(result, mod, MessageBoxButton.OK, failed ? MessageBoxImage.Warning : MessageBoxImage.Information);
    }

    private static void RequireClosed(string exe)
    {
        var running = Proton.FindExeProcesses(exe);
        foreach (var process in running) process.Dispose();
        if (running.Count > 0) throw new IOException("Close the game first, then try again.");
    }

    // ---- Kerosene -------------------------------------------------------------------------------------------------

    /// <summary>A line of installs.txt, in the shape Delete reads: name | zip | folder | mods folder.</summary>
    private static void RecordKerosene(string name, string kind, string folder, string modsDir)
    {
        var lines = KeroseneService.InstalledEntries()
            .Where(l => l.Split('|') is not { Length: 4 } p || p[3].Trim() != modsDir).ToList();
        lines.Add($"{name}|{kind}|{folder}|{modsDir}");
        Directory.CreateDirectory(Path.GetDirectoryName(KeroseneService.InstallsFile)!);
        File.WriteAllLines(KeroseneService.InstallsFile, lines);
    }

    private async Task<string> InstallKeroseneAsync(string package, string folderArgument)
    {
        var target = KeroseneTargets().FirstOrDefault(t => folderArgument == "minixs" ? t.ByName
                         : string.Equals(t.Folder(), folderArgument, StringComparison.Ordinal))
                     ?? throw new IOException("The runner folder was not found.");
        var folder = target.Folder()!;
        var exe = Path.Combine(folder, target.Exe);
        RequireClosed(exe);
        string modsDir;
        string? loaderDir = null;
        if (target.ByName)
            modsDir = Path.Combine(Paths.GameLocalAppData, "larp", "mods");   // MiniXS loads this folder by itself
        else if (target.Kind == KeroseneService.Kind.Victory)
        {
            var darner = target.Exe == "darner.exe";
            var data = darner ? DarnerDataHome() ?? Path.Combine(Paths.GameLocalAppData, "darner") : VictoryBasedHome();
            modsDir = Path.Combine(data, "mods");
            if (darner) ModInstallers.EnableDarnerMods(data);
        }
        else
        {
            modsDir = Path.Combine(folder, "mods");
            loaderDir = Path.GetDirectoryName(exe);
            var loader = ModInstallers.Under(loaderDir!, "xinput1_4.dll");
            var release = ModInstallers.Under(package, "bin/xinput1_4.dll");
            if (File.Exists(loader) && !File.Exists(Path.Combine(modsDir, "Kerosene.asi")) && File.Exists(release) &&
                !File.ReadAllBytes(loader).AsSpan().SequenceEqual(File.ReadAllBytes(release)) &&
                LocBox.Show($"{loaderDir} already has another mod's xinput1_4.dll (for example VISE's). Replace it with Kerosene's loader? A copy is kept in Kerosene-backup.",
                    "Kerosene", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return "Nothing was changed.";
        }
        await Task.Run(() => ModInstallers.Kerosene(package, new(modsDir, loaderDir)));
        RecordKerosene(target.Name, target.Kind == KeroseneService.Kind.Victory ? "victory" : "larp", folderArgument, modsDir);
        return $"Kerosene is installed for {target.Name}. Start the game as usual.";
    }

    /// <summary>Puts the newest release into every folder Kerosene was installed in.</summary>
    private async Task<string> UpdateKeroseneAsync(string larpPackage)
    {
        var entries = KeroseneService.InstalledEntries().Select(l => l.Split('|')).Where(p => p.Length == 4).ToList();
        string? victoryPackage = null;
        foreach (var entry in entries)
        {
            var victory = entry[1] == "victory";
            if (victory && victoryPackage == null)
                victoryPackage = await KeroseneService.PrepareAsync(await KeroseneService.FetchLatestAsync(), KeroseneService.Kind.Victory);
            var target = KeroseneTargets().FirstOrDefault(t => t.Name == entry[0]);
            if (target?.Folder() is { Length: > 0 } folder) RequireClosed(Path.Combine(folder, target.Exe));
            var loaderDir = !victory && target is { ByName: false } && target.Folder() is { Length: > 0 } f
                ? Path.GetDirectoryName(Path.Combine(f, target.Exe)) : null;
            await Task.Run(() => ModInstallers.Kerosene(victory ? victoryPackage! : larpPackage, new(entry[3], loaderDir)));
        }
        return $"Kerosene was updated in {entries.Count} folder(s).";
    }

    // ---- Menyoo DX12 ----------------------------------------------------------------------------------------------

    private async Task<string> RunMenyooAsync(string folder, string script, string[] args)
    {
        if (args.Contains("-AllowCoopFirewall"))
            return "The launcher does not change the Linux firewall. For Menyoo's co-op, allow UDP ports 7788 and 27016-27020 in your firewall if one is on.";

        var install = script == "Install-Menyoo.cmd";
        var dir = install ? args[1] : folder;   // Update and Delete are run from the runner's own folder
        var runner = MenyooRunners().FirstOrDefault(r => r.ExeDir() == dir);
        if (runner != null) RequireClosed(Path.Combine(dir, runner.ExeName));
        var markers = new[] { Path.Combine(dir, "Update-Menyoo.cmd"), Path.Combine(dir, "Uninstall-Menyoo.cmd") };

        if (script == "Uninstall-Menyoo.cmd")
        {
            if (!ModInstallers.RemoveMenyoo(dir)) throw new IOException("This copy of Menyoo was not installed by the launcher.");
            foreach (var marker in markers) File.Delete(marker);
            return "Menyoo DX12 was removed. Its menyooStuff folder (settings, saves, outfits) is kept.";
        }

        var package = folder;
        var mode = install ? args[3] : "both";
        if (!install)
        {
            var saved = ModInstallers.Under(dir, "menyooStuff/install_mode.txt");
            if (File.Exists(saved)) mode = File.ReadAllText(saved).Trim();
            package = await MenyooService.PrepareAsync(await MenyooService.FetchLatestAsync());
        }
        var version = Path.GetRelativePath(MenyooService.Root, package).Split(Path.DirectorySeparatorChar)[0];
        var proxy = await Task.Run(() => ModInstallers.Menyoo(package, dir, mode, version));
        foreach (var marker in markers)
            File.WriteAllText(marker, "@echo off\r\nrem Menyoo was installed here by Americas Launcher. Use its Update and Delete buttons.\r\n");
        return $"Menyoo DX12 {version} is installed as {proxy}. Start the game as usual.";
    }

    // ---- GTA6 Custom Radio (with VISE) ------------------------------------------------------------------------------

    private async Task<string> RunRadioAsync(string package, List<string[]> commands)
    {
        var done = new List<string>();
        string? vise = null;
        foreach (var command in commands)   // /install or /uninstall, the runner folder, /skipvise
        {
            var folder = command[1];
            var exeDir = File.Exists(Path.Combine(folder, "bin", "larp.exe")) ? Path.Combine(folder, "bin") : folder;
            RequireClosed(Path.Combine(exeDir, File.Exists(Path.Combine(exeDir, "larp.exe")) ? "larp.exe" : "vodka.exe"));
            if (command[0] == "/uninstall")
            {
                ModInstallers.RemoveRadio(exeDir);
                done.Add(folder);
                continue;
            }
            if (!command.Contains("/skipvise"))
            {
                vise ??= await DownloadViseAsync();
                ModInstallers.Vise(vise, exeDir);
            }
            var version = Path.GetRelativePath(
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AmericasLauncher", "radio"),
                package).Split(Path.DirectorySeparatorChar)[0];
            await Task.Run(() => ModInstallers.Radio(package, exeDir, version));
            var ini = ModInstallers.Under(exeDir, "vise.ini");
            if (!File.Exists(ini) || !System.Text.RegularExpressions.Regex.IsMatch(File.ReadAllText(ini), @"(?im)^\s*enable_overlay\s*=\s*(true|1|yes|on)\s*$"))
            {
                if (LocBox.Show("VISE's overlay is off. Turn it on, so the song bar shows in the game?", "GTA6 Custom Radio",
                        MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                    ModInstallers.EnableViseOverlay(exeDir);
            }
            done.Add(folder);
        }
        return commands.Count > 0 && commands[0][0] == "/uninstall"
            ? "GTA6 Custom Radio was removed. Your music, settings and VISE are kept."
            : $"GTA6 Custom Radio is installed for {done.Count} runner(s). Start the game as usual.";
    }

    /// <summary>The newest VISE Windows runner bundle, checked against the release's SHA256SUMS.txt and unpacked.</summary>
    private async Task<string> DownloadViseAsync()
    {
        using var doc = JsonDocument.Parse(await ApiHttp.GetStringAsync("https://api.github.com/repos/letilav0/VISE/releases/latest"));
        var tag = JsonText(doc.RootElement, "tag_name");
        var assets = doc.RootElement.GetProperty("assets").EnumerateArray()
            .Select(a => (Name: JsonText(a, "name"), Url: JsonText(a, "browser_download_url")))
            .Where(a => a.Url.StartsWith("https://github.com/letilav0/VISE/releases/download/", StringComparison.OrdinalIgnoreCase)).ToList();
        var bundle = assets.FirstOrDefault(a => a.Name.StartsWith("VISE-Runner-Bundle-", StringComparison.Ordinal) &&
                                               a.Name.EndsWith("-windows-x64.zip", StringComparison.Ordinal));
        var sums = assets.FirstOrDefault(a => a.Name == "SHA256SUMS.txt");
        if (bundle.Url == null || sums.Url == null) throw new IOException($"VISE {tag} has no Windows runner bundle with a SHA256SUMS.txt.");

        var root = Path.Combine(Paths.Root, "vise", System.Text.RegularExpressions.Regex.Replace(tag, @"[^\w.\-]", "_"));
        var unpacked = Path.Combine(root, "package");
        if (Directory.Exists(root)) Directory.Delete(root, true);
        Directory.CreateDirectory(root);
        var zip = Path.Combine(root, "vise.zip");
        var expected = (await NvidiaHttp.GetStringAsync(sums.Url)).Split('\n')
            .Select(l => l.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .FirstOrDefault(p => p.Length >= 2 && p[^1].TrimStart('*') == bundle.Name)?[0]
            ?? throw new IOException($"{bundle.Name} is not in VISE's SHA256SUMS.txt.");
        using (var response = await NvidiaHttp.GetAsync(bundle.Url, HttpCompletionOption.ResponseHeadersRead))
        {
            response.EnsureSuccessStatusCode();
            await using var file = File.Create(zip);
            await response.Content.CopyToAsync(file);
        }
        using (var file = File.OpenRead(zip))
            if (!Convert.ToHexString(SHA256.HashData(file)).Equals(expected, StringComparison.OrdinalIgnoreCase))
                throw new IOException($"{bundle.Name} does not match its SHA-256. It was not used.");
        ZipFile.ExtractToDirectory(zip, unpacked);
        File.Delete(zip);
        // The bundle may sit in one folder inside the zip.
        var core = Directory.EnumerateFiles(unpacked, "vise_core.dll", SearchOption.AllDirectories).OrderBy(f => f.Length).FirstOrDefault()
            ?? throw new IOException("The VISE download has no vise_core.dll.");
        return Path.GetDirectoryName(core)!;
    }
}
