// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
#if !AVALONIA
using System.Windows;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;
#if !AVALONIA
using Microsoft.Win32;
#endif

namespace AmericasLauncher;

/// <summary>
/// Auto Mod Installer (Mods page): VI:MP, multiplayer for Larp and its forks (https://vimp.app). VI:MP is a program of
/// its own, vimp.exe, with the game's client beside it. Install puts vimp.exe in %LOCALAPPDATA%\AmericasLauncher\VI-MP
/// (or uses the copy VI:MP's own installer put on this PC) and then runs <c>vimp install</c>, which copies the client
/// into the runner's mods folder, where it stays. The game then starts offline and F2 picks a server in the game; the
/// Servers tab of Mods lists the public servers and Join runs <c>vimp play</c> on one. Updates and older versions go through
/// vimp.exe's own updater (<c>vimp update</c>), which checks every file it installs against its SHA-256.
/// </summary>
public partial class MainWindow
{
    private const string VimpRepoPage = "https://github.com/VI-MP/VI-MP";
    private const string VimpHostingGuide = "https://vimp.app/host";
    private const string VimpLatestApi = "https://api.github.com/repos/VI-MP/VI-MP/releases/latest";
    private const string VimpReleasesApi = "https://api.github.com/repos/VI-MP/VI-MP/releases?per_page=30";
    /// <summary>VI:MP's installer (its AppId never changes): where it put vimp.exe, when it did.</summary>
    private const string VimpUninstallKey = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\{0767E210-0E9A-4B74-94F6-4F7BA823E0AA}_is1";
    /// <summary>Releases older than this have no updater, so VI:MP could not come back from them (OLDEST_PICK in VI:MP).</summary>
    private static readonly Version VimpOldestPick = new(0, 2, 2);

    private bool _vimpBusy;

    /// <summary>The copy the launcher installs: %LOCALAPPDATA%\AmericasLauncher\VI-MP.</summary>
    internal static string VimpOwnDir => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AmericasLauncher", "VI-MP");

    /// <summary>vimp.exe: the launcher's own copy, else the one VI:MP's installer put on this PC, else null.</summary>
    internal static string? VimpExe()
    {
        var own = Path.Combine(VimpOwnDir, "vimp.exe");
        if (File.Exists(own)) return own;
        return VimpInstallerDir() is { } dir && File.Exists(Path.Combine(dir, "vimp.exe")) ? Path.Combine(dir, "vimp.exe") : null;
    }

    private static string? VimpInstallerDir()
    {
#if !AVALONIA
        foreach (var hive in new[] { RegistryHive.CurrentUser, RegistryHive.LocalMachine })
            foreach (var view in new[] { RegistryView.Registry64, RegistryView.Registry32 })
            {
                try
                {
                    using var root = RegistryKey.OpenBaseKey(hive, view);
                    using var key = root.OpenSubKey(VimpUninstallKey);
                    if (key?.GetValue("InstallLocation") is string dir && dir.Trim().Length > 0)
                        return dir.Trim().TrimEnd('\\');
                }
                catch (Exception) { }
            }
#endif
        return null;
    }

    private static bool IsVimpZip(string name) => name.StartsWith("VI-MP-v", StringComparison.OrdinalIgnoreCase)
        && name.EndsWith("-windows-x64.zip", StringComparison.OrdinalIgnoreCase);

    /// <summary>"v0.3.5" or "v0.3.6-beta.2" as the version vimp update takes ("0.3.5"), or null when it is not one.</summary>
    private static string? VimpVersionOf(string tag)
    {
        var v = tag.Trim().TrimStart('v', 'V');
        var core = v.Split('-')[0];
        return Version.TryParse(core, out var parsed) && parsed >= VimpOldestPick ? v : null;
    }

    /// <summary>The version of the vimp.exe on this PC ("0.3.6-beta.5"), or null when it does not say.</summary>
    private static string? VimpInstalledVersion()
    {
        if (VimpExe() is not { } exe) return null;
        try { return FileVersionInfo.GetVersionInfo(exe).ProductVersion is { } v ? VimpVersionOf(v) : null; }
        catch (Exception) { return null; }
    }

    /// <summary>Orders two VI:MP versions: by number, a release above its betas, the betas by number (beta.10 after beta.2).</summary>
    internal static int CompareVimpVersions(string a, string b)
    {
        static (Version Core, string[] Pre) Split(string v)
        {
            var parts = v.Trim().TrimStart('v', 'V').Split('+')[0].Split('-', 2);
            return (Version.TryParse(parts[0], out var core) ? core : new Version(0, 0, 0), parts.Length > 1 ? parts[1].Split('.') : []);
        }
        var (x, y) = (Split(a), Split(b));
        if (x.Core.CompareTo(y.Core) is not 0 and var core) return core;
        if (x.Pre.Length == 0 || y.Pre.Length == 0) return y.Pre.Length.CompareTo(x.Pre.Length);
        foreach (var (p, q) in x.Pre.Zip(y.Pre))
        {
            var order = int.TryParse(p, out var m) && int.TryParse(q, out var n) ? m.CompareTo(n) : string.CompareOrdinal(p, q);
            if (order != 0) return order;
        }
        return x.Pre.Length.CompareTo(y.Pre.Length);
    }

    /// <summary>VI:MP's releases that can be installed, betas too, the newest version first.</summary>
    private static async Task<List<JsonElement>> VimpReleasesAsync()
    {
        using var client = ModHttpClient();
        using var doc = JsonDocument.Parse(await client.GetStringAsync(VimpReleasesApi));
        var releases = doc.RootElement.EnumerateArray()
            .Where(r => !(r.TryGetProperty("draft", out var d) && d.GetBoolean()))
            .Where(r => FindAssetUrl(r, IsVimpZip) != null && VimpVersionOf(TagOfRelease(r)) != null)
            .Select(r => r.Clone()).ToList();
        releases.Sort((a, b) => CompareVimpVersions(TagOfRelease(b), TagOfRelease(a)));
        return releases;
    }

    /// <summary>The newest release of a channel in a list from VimpReleasesAsync: staging is the newest of all, as in VI:MP.</summary>
    private static JsonElement? NewestVimp(List<JsonElement> releases, string channel)
    {
        foreach (var r in releases)
            if (channel == "staging" || !(r.TryGetProperty("prerelease", out var p) && p.ValueKind == JsonValueKind.True)) return r;
        return null;
    }

    /// <summary>How to pick a server's version: by its channel when it is the newest there, so VI:MP keeps updating, else
    /// that version alone (VI:MP then stays on it).</summary>
    private static async Task<string> VimpPickForAsync(string version)
    {
        try
        {
            var releases = await VimpReleasesAsync();
            foreach (var channel in new[] { "stable", "staging" })
                if (NewestVimp(releases, channel) is { } r && CompareVimpVersions(TagOfRelease(r), version) == 0) return channel;
        }
        catch (Exception) { }   // GitHub did not answer: vimp.exe asks it itself, and says so when it cannot
        return version;
    }

    /// <summary>Where VI:MP may have put its client for a runner: the runner's mods folder, or one beside its exe.</summary>
    private IEnumerable<string> VimpModsCandidates(MenyooTarget target, string exeDir)
    {
        if (ModsDirFor(target.Runner.Id) is { } mods) yield return mods;
        yield return Path.Combine(exeDir, "mods");
        if (Path.GetDirectoryName(exeDir) is { } parent) yield return Path.Combine(parent, "mods");
    }

    /// <summary>The runners VI:MP can be installed for: the mod runners with their game exe. Project-Kovak's kovak.exe is
    /// not one VI:MP knows yet.</summary>
    private List<(MenyooTarget Target, string Dir)> VimpRunners() =>
        MenyooWhere((r, dir) => r.Runner.Id != RunnerIds.Kovak && ModsDirFor(r.Runner.Id) != null && File.Exists(Path.Combine(dir, r.ExeName)));

    /// <summary>The runners whose mods folder holds VI:MP's client (vimp.asi).</summary>
    private List<(MenyooTarget Target, string Dir)> VimpInstalledRunners() =>
        VimpRunners().Where(row => VimpModsCandidates(row.Target, row.Dir).Any(m => File.Exists(Path.Combine(m, "vimp.asi")))).ToList();

    private static string VimpProgram(MenyooTarget target, string exeDir) => Path.Combine(exeDir, target.ExeName);

    private void RefreshVimpState()
    {
        if (VimpRunnersText == null) return;
        var installed = VimpInstalledRunners();
        VimpRunnersText.Text = installed.Count == 0
            ? "Not installed for any runner."
            : "Installed for: " + string.Join(", ", installed.Select(row => row.Target.Runner.Title));
        if (VimpInstalledVersion() is { } version) VimpRunnersText.Text += $" Version {version}.";

        // "Servers for VI:MP" is always shown, so players see what the mod brings, but it opens (and the mod's Servers
        // button shows) only once VI:MP is installed for a runner: without it, Join has nothing to start. When the last
        // one is deleted while the tab is open, the Mods tab takes its place.
        var ready = installed.Count > 0 && VimpExe() != null;
        ModsServersTab.IsEnabled = ready;
        ModsServersTab.ToolTip = ready ? null : "Install VI:MP from the Mods tab to see its servers and join them.";
        VimpServersButton.Visibility = ready ? Visibility.Visible : Visibility.Collapsed;
        if (!ready && ModsServersTab.IsChecked == true) ModsInstallerTab.IsChecked = true;
        VimpHowText.Text = ready
            ? "Pick a server in the Servers for VI:MP tab and press Join, or start the game and press F2 to choose one in the game."
            : "Install it for a runner, then pick a server in the Servers for VI:MP tab and press Join, or start the game and press F2.";
        RefreshVimpServersRunners();
    }


    private void VimpGitHub_Click(object sender, RoutedEventArgs e) =>
        Process.Start(new ProcessStartInfo(VimpRepoPage) { UseShellExecute = true });

    private void VimpHost_Click(object sender, RoutedEventArgs e) =>
        Process.Start(new ProcessStartInfo(VimpHostingGuide) { UseShellExecute = true });

    private void VimpServers_Click(object sender, RoutedEventArgs e) => ModsServersTab.IsChecked = true;

    private void VimpInstallMenu_Click(object sender, RoutedEventArgs e)
    {
        if (_vimpBusy) return;
        VimpInstallMenu.IsOpen = !VimpInstallMenu.IsOpen;
    }

    /// <summary>Opens the Mods page on VI:MP (from the Servers tab, when it is not installed for any runner).</summary>
    private void ShowVimpMod()
    {
        ModsNavButton.IsChecked = true;
        ModsInstallerTab.IsChecked = true;
        ModGroupAllTab.IsChecked = true;   // VI:MP may be hidden by another group
        ModPickVimp.IsChecked = true;
        ModPickVimp.BringIntoView();
    }

    private async void VimpCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_vimpBusy) return;
        _vimpBusy = true;
        VimpStatusText.Text = "Checking for updates...";
        try
        {
            if (VimpExe() is { } exe)
            {
                // vimp.exe's own check knows the version it is and the channel the player follows.
                var (_, output) = await RunVimpAsync(exe, TimeSpan.FromSeconds(60), "update", "--check");
                VimpStatusText.Text = LastLines(output, 2) is { Length: > 0 } said ? said : "Could not read the latest version.";
            }
            else
            {
                using var client = ModHttpClient();
                using var doc = JsonDocument.Parse(await client.GetStringAsync(VimpLatestApi));
                var tag = TagOfRelease(doc.RootElement);
                VimpStatusText.Text = string.IsNullOrWhiteSpace(tag) ? "Could not read the latest version." : $"Latest release: {tag}";
            }
        }
        catch (Exception ex)
        {
            VimpStatusText.Text = "Check failed: " + ex.Message;
        }
        finally
        {
            _vimpBusy = false;
        }
    }

    private async void VimpInstallStable_Click(object sender, RoutedEventArgs e) => await InstallVimpChannelAsync("stable");

    private async void VimpInstallStaging_Click(object sender, RoutedEventArgs e) => await InstallVimpChannelAsync("staging");

    /// <summary>Puts the newest release of a channel ("stable" or "staging", VI:MP's betas) on this PC, older than the
    /// one there or not, and its client in a runner. VI:MP then keeps following that channel.</summary>
    private async Task InstallVimpChannelAsync(string channel)
    {
        VimpInstallMenu.IsOpen = false;
        if (_vimpBusy || ModBusy()) return;
        var target = AskRunnerFromRows("Install VI:MP", "Which runner is VI:MP for?", VimpRunners(),
            "No runner with its game exe was found. Install a runner first.");
        if (target is not { } picked) return;

        _vimpBusy = true;
        try
        {
            if (VimpExe() == null)
            {
                VimpStatusText.Text = "Fetching releases...";
                var releases = await VimpReleasesAsync();
                if (NewestVimp(releases, channel) is not { } newest) { VimpStatusText.Text = $"No {channel} release found."; return; }
                if (!await DownloadVimpAsync(newest)) return;
            }
            // Its own updater installs the release over the one there, and sets the channel VI:MP follows.
            if (VimpExe() is not { } exe) { VimpStatusText.Text = "vimp.exe is missing."; return; }
            VimpStatusText.Text = $"Switching VI:MP to {channel}...";
            var (code, output) = await RunVimpAsync(exe, TimeSpan.FromMinutes(10), "update", "--to", channel);
            if (code != 0) { VimpStatusText.Text = "Install failed: " + LastLines(output, 2); return; }
            await InstallVimpClientAsync(picked.Target, picked.Dir);
        }
        catch (Exception ex)
        {
            VimpStatusText.Text = "Install failed: " + ex.Message;
        }
        finally
        {
            _vimpBusy = false;
            RefreshVimpState();
        }
    }

    private async void VimpInstallOld_Click(object sender, RoutedEventArgs e)
    {
        VimpInstallMenu.IsOpen = false;
        if (_vimpBusy || ModBusy()) return;
        var target = AskRunnerFromRows("Install VI:MP (Old)", "Which runner is VI:MP for?", VimpRunners(),
            "No runner with its game exe was found. Install a runner first.");
        if (target is not { } picked) return;

        _vimpBusy = true;
        VimpStatusText.Text = "Fetching releases...";
        try
        {
            var releases = await VimpReleasesAsync();
            if (releases.Count == 0) { VimpStatusText.Text = "No releases found."; return; }
            if (PickRelease("Select VI:MP Version", releases, "VimpVer") is not { } sel) { VimpStatusText.Text = ""; return; }

            if (VimpExe() is { } exe)
            {
                // `vimp update --to` installs that version over this one and keeps it (no automatic updates away from it).
                VimpStatusText.Text = $"Installing {sel.Tag}...";
                var (code, output) = await RunVimpAsync(exe, TimeSpan.FromMinutes(10), "update", "--to", VimpVersionOf(sel.Tag)!);
                if (code != 0) { VimpStatusText.Text = "Install failed: " + LastLines(output, 2); return; }
            }
            else if (!await DownloadVimpAsync(sel.Release)) return;
            await InstallVimpClientAsync(picked.Target, picked.Dir);
        }
        catch (Exception ex)
        {
            VimpStatusText.Text = "Install failed: " + ex.Message;
        }
        finally
        {
            _vimpBusy = false;
            RefreshVimpState();
        }
    }

    /// <summary>
    /// Downloads the release's windows-x64 zip, checks it against the SHA-256 GitHub lists for it and unpacks it into
    /// the launcher's VI-MP folder (the zip's own top folder is skipped). False when it could not.
    /// </summary>
    private async Task<bool> DownloadVimpAsync(JsonElement release)
    {
        var tag = TagOfRelease(release);
        var zipUrl = FindAssetUrl(release, IsVimpZip);
        if (zipUrl == null) { VimpStatusText.Text = $"No VI:MP zip in {tag}."; return false; }

        var tempZip = Path.Combine(Path.GetTempPath(), "vimp-" + Guid.NewGuid().ToString("N") + ".zip");
        try
        {
            using var client = ModHttpClient();
            await ReleaseDownload.DownloadAsync(client, zipUrl, tempZip, (read, total) => Dispatcher.BeginInvoke(() =>
                VimpStatusText.Text = total is > 0
                    ? $"Downloading {tag}... {read * 100 / total.Value}%"
                    : $"Downloading {tag}... {read / (1024 * 1024)} MB"));
            VimpStatusText.Text = "Checking the download...";
            await DownloadCheck.EnsureFileAsync(client, zipUrl, tempZip);

            VimpStatusText.Text = "Unpacking...";
            var dir = VimpOwnDir;
            Directory.CreateDirectory(Path.GetDirectoryName(dir)!);
            await Task.Run(() => ReleaseDownload.UnpackInto(tempZip, dir,
                folder => File.Exists(Path.Combine(folder, "vimp.exe")), $"{tag} has no vimp.exe."));
            return true;
        }
        finally
        {
            try { if (File.Exists(tempZip)) File.Delete(tempZip); } catch (IOException) { }
        }
    }

    /// <summary><c>vimp install</c> for the runner: the client goes into its mods folder and stays there.</summary>
    private async Task InstallVimpClientAsync(MenyooTarget target, string exeDir)
    {
        if (VimpExe() is not { } exe) { VimpStatusText.Text = "vimp.exe is missing."; return; }
        VimpStatusText.Text = $"Installing the client for {target.Runner.Title}...";
        var (code, output) = await RunVimpAsync(exe, TimeSpan.FromMinutes(2), "install", "--larp", VimpProgram(target, exeDir));
        VimpStatusText.Text = code == 0
            ? $"Installed for {target.Runner.Title}. Join a server from the Servers for VI:MP tab, or start the game and press F2."
            : "Install failed: " + LastLines(output, 2);
    }

    private async void VimpDelete_Click(object sender, RoutedEventArgs e)
    {
        if (_vimpBusy) return;
        var target = AskRunnerFromRows("Delete VI:MP", "Choose a runner", VimpInstalledRunners(),
            "VI:MP is not installed for any runner.");
        if (target is not { } picked) return;

        if (LocBox.Show($"Delete VI:MP from {picked.Target.Runner.Title}?", "Delete VI:MP",
                MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;
        if (VimpExe() is not { } exe) { VimpStatusText.Text = "vimp.exe is missing, so the client cannot be removed."; return; }

        _vimpBusy = true;
        try
        {
            // `vimp remove` also puts back the files of other mods that `vimp play` set aside.
            var (code, output) = await RunVimpAsync(exe, TimeSpan.FromMinutes(2), "remove", "--larp", VimpProgram(picked.Target, picked.Dir));
            if (code != 0) { VimpStatusText.Text = "Delete failed: " + LastLines(output, 2); return; }
            VimpStatusText.Text = $"Removed from {picked.Target.Runner.Title}.";

            // The last runner gone: the launcher's own copy of VI:MP can go too (never the one VI:MP's installer put here).
            var own = Path.Combine(VimpOwnDir, "vimp.exe");
            if (VimpInstalledRunners().Count == 0 && string.Equals(exe, own, StringComparison.OrdinalIgnoreCase)
                && LocBox.Show($"Also delete VI:MP's program files ({VimpOwnDir})?", "Delete VI:MP",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                Directory.Delete(VimpOwnDir, recursive: true);
                VimpStatusText.Text = "VI:MP was deleted.";
            }
        }
        catch (Exception ex)
        {
            VimpStatusText.Text = "Delete failed: " + ex.Message;
        }
        finally
        {
            _vimpBusy = false;
            RefreshVimpState();
        }
    }

    /// <summary>
    /// Runs vimp.exe with its window hidden and returns its exit code and what it printed. It gives up waiting after
    /// <paramref name="limit"/> (the code is then 0 and the output what it printed so far): <c>vimp play</c> starts the
    /// game, which may keep the output open while it runs, so the output is read line by line and not to its end.
    /// </summary>
    private static async Task<(int Code, string Output)> RunVimpAsync(string exe, TimeSpan limit, params string[] args)
    {
        var psi = new ProcessStartInfo(exe)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
            WorkingDirectory = Path.GetDirectoryName(exe)!,
        };
        foreach (var a in args) psi.ArgumentList.Add(a);

        var output = new StringBuilder();
        void Add(object _, DataReceivedEventArgs line)
        {
            if (line.Data == null) return;
            lock (output) output.AppendLine(line.Data);
        }

        using var p = new Process { StartInfo = psi };
        p.OutputDataReceived += Add;
        p.ErrorDataReceived += Add;
        p.Start();
        p.BeginOutputReadLine();
        p.BeginErrorReadLine();
        var exited = p.WaitForExitAsync();
        var finished = await Task.WhenAny(exited, Task.Delay(limit)) == exited;
        if (finished) await Task.Delay(150);   // the last lines arrive just after the exit
        lock (output) return (finished ? p.ExitCode : 0, output.ToString().Trim());
    }

    /// <summary>The last non-empty lines of a program's output, joined, without the "vimp:" prefix of its errors.</summary>
    private static string LastLines(string output, int count) => string.Join(" ",
        output.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0).TakeLast(count)
            .Select(l => l.StartsWith("vimp: ", StringComparison.Ordinal) ? l[6..] : l));
}
