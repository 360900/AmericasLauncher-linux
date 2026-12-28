// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

public enum UpdateStatus { NotInstalled, UpToDate, UpdateAvailable, Unknown, NotChecked }

/// <summary>Installs requirements, downloads the runner's source with git and builds it.</summary>
public sealed class RunnerService
{
    private readonly DependencyService _dependencies = new();

    public static string CustomRunnersRoot { get; set; } = "";
    public static string CustomCacheRoot { get; set; } = "";

    /// <summary>Vodka's folder: the chosen one, or %LOCALAPPDATA%\vodka. Its cache is root\cache, its data root\data.</summary>
    public static string VodkaRoot { get; set; } = "";
    public static string DefaultVodkaRoot => VodkaReleaseDir;

    /// <summary>The first Vodka release install can import cache and data from this older folder.</summary>
    public static string LegacyVodkaRoot => Path.Combine(Paths.DataHome, "larp");
    public static string VodkaRootDirectory => string.IsNullOrWhiteSpace(VodkaRoot) ? DefaultVodkaRoot : VodkaRoot;

    /// <summary>The Mods page and LARP_MODS_DIR both point to the mods folder beside the Vodka release.</summary>
    public static string VodkaModsDirectory => Path.Combine(VodkaReleaseDir, "mods");

    /// <summary>Vodka-RDNA keeps its saves, cache and mods in its own folder, as its launcher does (the fork's README).</summary>
    public static string VodkaRdnaRoot => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "app.vglalala.vodka-rdna");

    // A profile with a separate data folder can expose it in the installation menu.
    // Unknown profiles must never inherit actions that move Vodka's files.
    internal static string? SeparateDataRoot(RunnerProfile profile)
    {
        var id = profile.Definition.Id;
        if (id == RunnerIds.Vodka) return VodkaRootDirectory;
        if (id == RunnerIds.VodkaRdna) return VodkaRdnaRoot;
        if (id == RunnerIds.Kovak) return KovakRoot;
        if (id == RunnerIds.VodkaContinued) return VodkaContinuedRoot;
        return null;
    }

    // Vodka-specific dialogs can open before the user selects a card.
    public static string VodkaRootFor(RunnerProfile? profile) =>
        profile == null ? VodkaRootDirectory : SeparateDataRoot(profile) ?? VodkaRootDirectory;

    /// <summary>Project-Kovak keeps its data, cache and mods in its own folder (KOVAK_DATA_DIR, KOVAK_CACHE_DIR, KOVAK_MODS_DIR).</summary>
    public static string KovakRoot => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "app.kovak");

    /// <summary>Use legacy saves until the first Vodka release has moved them to the new data folder.</summary>
    internal static string VodkaDataRootFor(RunnerProfile? profile)
    {
        var normal = Path.Combine(VodkaRootFor(profile), "data");
        var legacy = Path.Combine(LegacyVodkaRoot, "data");
        return (profile == null || profile.Definition.Id == RunnerIds.Vodka) && string.IsNullOrWhiteSpace(VodkaRoot)
            ? VodkaFolderMigration.EffectiveDataRoot(legacy, normal)
            : normal;
    }

    /// <summary>Vodka keeps mods beside the release even when the player moves its cache and data elsewhere.</summary>
    internal static string? SeparateModsFolder(RunnerProfile profile)
    {
        if (profile.Definition.Id == RunnerIds.Vodka) return VodkaModsDirectory;
        return SeparateDataRoot(profile) is { } root ? Path.Combine(root, "mods") : null;
    }

    public static string VodkaModsFor(RunnerProfile? profile) =>
        (profile == null ? null : SeparateModsFolder(profile)) ?? Path.Combine(VodkaRootDirectory, "mods");

    public static string EffectiveRunnersRoot =>
        !string.IsNullOrWhiteSpace(CustomRunnersRoot) ? CustomRunnersRoot : Paths.Root;

    /// <summary>Where Vodka Continued's folder was moved to (Manage > Move Runner folder). Empty: the default folder.</summary>
    public static string VodkaContinuedDir { get; set; } = "";

    public static string DefaultVodkaContinuedRoot => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "vodka-continued");

    public static string VodkaContinuedRoot => string.IsNullOrWhiteSpace(VodkaContinuedDir) ? DefaultVodkaContinuedRoot : VodkaContinuedDir;

    /// <summary>Vodka Continued lives in one folder (<see cref="VodkaContinuedRoot"/>): its build, data, cache and runtime files.</summary>
    public static string SourceDir(RunnerProfile p) => p.Id == RunnerIds.VodkaContinued
        ? VodkaContinuedRoot
        : Path.Combine(EffectiveRunnersRoot, "sources", p.Id);

    /// <summary>
    /// Copies the player already had: runner id to its exe. They are only run. Building, updating and deleting stay
    /// with the launcher's own SourceDir, so nothing in the player's folder is ever touched by those.
    /// </summary>
    public static Dictionary<string, string> Linked { get; } = new(StringComparer.OrdinalIgnoreCase);

    // Older launchers saved links even for package-only runners such as Bogdy.
    // Keep those folders protected from cleanup, but ignore the links for Play and updates.
    public static string? LinkedExe(RunnerProfile profile) =>
        Linked.TryGetValue(profile.Id, out var exe) && profile.Definition.ExistingInstallation.Kind == ExistingInstallationKind.Executable
            ? exe : null;

    /// <summary>The graphics card chosen on the VIctory - Bogdy card; each choice has its own install.</summary>
    public static bool BogdyNvidia { get; set; }

    /// <summary>
    /// The folder the runner runs from ({sourceDir} in launch options): the player's copy, else the installed release
    /// (<see cref="UsesRelease"/>), else the launcher's source folder.
    /// </summary>
    public static string RunDir(RunnerProfile profile)
    {
        if (profile.Definition.DefaultInstallationMethod == InstallationKind.BogdyPackage) return BogdyPackage.RootFor(BogdyNvidia);
        if (LinkedExe(profile) is { } exe) return InstallFinder.RootOf(exe);
        return UsesRelease(profile) ? ReleaseDir(profile) : SourceDir(profile);
    }

    private static bool RefuseLinked(RunnerProfile p, Action<string> log)
    {
        if (LinkedExe(p) is not { } exe) return false;
        log($"[!!] Using your own copy ({exe}), which the launcher does not build or update. " +
            "Choose Manage, then Stop using this copy, to install it here.");
        return true;
    }

    /// <summary>The runner's exe: the player's copy, else the installed release's when that is in use
    /// (<see cref="UsesRelease"/>), else the built one (<see cref="SourceExePath"/> returns the player's copy first).</summary>
    public static string ExePath(RunnerProfile profile)
    {
        if (profile.Definition.DefaultInstallationMethod == InstallationKind.BogdyPackage) return BogdyPackage.ExePathFor(BogdyNvidia);
        return GetActiveRelease(profile) is { } release
            ? Path.Combine(ReleaseDir(profile), release.Exe)
            : VodkaFolderExe(profile) ?? SourceExePath(profile);
    }

    /// <summary>
    /// Vodka's release folder holds a vodka.exe with no release record (unpacked by hand, or the record is gone): that
    /// exe is Vodka, unless a build from source exists. Null when there is no such exe.
    /// </summary>
    private static string? VodkaFolderExe(RunnerProfile profile)
    {
        if (profile.Definition.Id != RunnerIds.Vodka || LinkedExe(profile) != null) return null;
        var exe = Path.Combine(VodkaReleaseDir, Path.GetFileName(profile.Exe));
        return File.Exists(exe) && !File.Exists(SourceExePath(profile)) ? exe : null;
    }

    /// <summary>
    /// The exe built from source. A build that produced a different file name (larp.exe, a custom name) is remembered in a
    /// small marker file in the source folder, so the name is found again on the next start.
    /// </summary>
    public static string SourceExePath(RunnerProfile p)
    {
        if (LinkedExe(p) is { } linked) return linked;
        var rel = p.Exe;
        try
        {
            var marker = ExeMarkerPath(p);
            if (File.Exists(marker))
            {
                var text = File.ReadAllText(marker).Trim();
                if (text.Length > 0) rel = text;
            }
        }
        catch { /* unreadable marker: use the exe from the runner profile */ }
        var path = Path.Combine(SourceDir(p), OperatingSystem.IsLinux() ? Tools.ExePath(rel) : rel);
        return OperatingSystem.IsLinux() && p.IsCustom && !File.Exists(path) ? Tools.SoleExe(path) ?? path : path;
    }

    private static string ExeMarkerPath(RunnerProfile p) => Path.Combine(SourceDir(p), ".al-exe.txt");

    /// <summary>
    /// The newest .exe that a build wrote into the folder of the profile's exe (for example target\release).
    /// Returns its path relative to the source folder, or null when the build wrote none.
    /// </summary>
    private static string? DetectBuiltExe(RunnerProfile p, DateTime since, Action<string> log)
    {
        var rel = Path.GetDirectoryName(p.Exe) ?? "";
        var dir = Path.Combine(SourceDir(p), rel);
        if (!Directory.Exists(dir)) return null;
        var candidates = Directory.GetFiles(dir, "*.exe", SearchOption.TopDirectoryOnly)
            .Where(f => File.GetLastWriteTimeUtc(f) >= since.AddSeconds(-2))
            .OrderByDescending(f => new FileInfo(f).Length)
            .ToList();
        if (candidates.Count == 0) return null;
        if (candidates.Count > 1)
            log("[..] The build wrote more than one exe: " + string.Join(", ", candidates.Select(Path.GetFileName)) +
                ". Using the largest one.");
        return Path.Combine(rel, Path.GetFileName(candidates[0]));
    }
    public static string PipelineCacheDir =>
        !string.IsNullOrWhiteSpace(CustomCacheRoot)
            ? CustomCacheRoot
            : Path.Combine(Paths.GameLocalAppData, "victory", "cache");

    public static long GetDirectorySize(string path)
    {
        if (!Directory.Exists(path)) return 0;
        long total = 0;
        try
        {
            foreach (var file in Directory.EnumerateFiles(path, "*", new EnumerationOptions { RecurseSubdirectories = true,
                         AttributesToSkip = FileAttributes.ReparsePoint }))
            {
                try { total += new FileInfo(file).Length; } catch { /* ignore locked/inaccessible files */ }
            }
        }
        catch { /* ignore */ }
        return total;
    }

    public static string FormatBytes(long bytes)
    {
        string[] units = ["B", "KB", "MB", "GB", "TB"];
        double size = bytes;
        var idx = 0;
        while (size >= 1024 && idx < units.Length - 1)
        {
            size /= 1024;
            idx++;
        }
        return $"{size:0.##} {units[idx]}";
    }

    public static void DeleteDirectorySafe(string path)
    {
        if (!Directory.Exists(path)) return;
        if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
            throw new IOException("Refusing to remove a linked folder: " + path);
        // Directory.Delete removes links without traversing them. The read-only attribute pass
        // must follow the same rule, or it can change files in a different installation.
        foreach (var file in Directory.EnumerateFiles(path, "*", new EnumerationOptions { RecurseSubdirectories = true,
                     AttributesToSkip = FileAttributes.ReparsePoint, IgnoreInaccessible = false }))
        {
            File.SetAttributes(file, FileAttributes.Normal);
        }
        Directory.Delete(path, recursive: true);
    }

    public bool IsInstalled(RunnerProfile p) => File.Exists(ExePath(p));

    // ---- Installed from a GitHub release (Vodka and Custom Runners) ----------------------------------------------------------

    /// <summary>Vodka has its own data folder. Each custom slot has a separate directory under releases.</summary>
    public static string ReleaseDir(RunnerProfile profile) => profile.Definition.Id switch
    {
        RunnerIds.Vodka => VodkaReleaseDir,
        RunnerIds.VodkaContinued => VodkaContinuedRoot,
        _ => Path.Combine(EffectiveRunnersRoot, "releases", profile.Id),
    };

    /// <summary>Where Vodka's runner folder was moved to (Move runner folder). Empty: the default folder below.</summary>
    public static string VodkaInstallDir { get; set; } = "";

    /// <summary>Vodka's release folder: the release zip is unpacked here, and vodka.exe is started from here.</summary>
    public static string VodkaReleaseDir => string.IsNullOrWhiteSpace(VodkaInstallDir)
        ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "vodka")
        : VodkaInstallDir;

    private const string ReleaseStateFile = ".al-release.txt";

    /// <summary>
    /// The installed release: its tag, the exe (relative to <see cref="ReleaseDir"/>), the file it came from, whether it
    /// was a pre-release, whether it is the copy Launch Game starts, and the repository it came from. A later Build from
    /// source makes the build the active one; installing a release makes the release active again.
    /// </summary>
    public sealed record ReleaseState(string Tag, string Exe, string Asset, bool Prerelease, bool Active, string Url);

    /// <summary>The installed release, or null when there is none or it came from another repository than the runner's URL now.</summary>
    public static ReleaseState? ReadRelease(RunnerProfile p)
    {
        try
        {
            var file = Path.Combine(ReleaseDir(p), ReleaseStateFile);
            if (!File.Exists(file)) return null;
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var line in File.ReadAllLines(file))
            {
                var i = line.IndexOf('=');
                if (i > 0) values[line[..i].Trim()] = line[(i + 1)..].Trim();
            }
            string Get(string key) => values.TryGetValue(key, out var v) ? v : "";
            if (Get("exe").Length == 0) return null;
            var url = Get("url");
            // A Custom Runner slot that was pointed at another repository: the old repository's release is not this runner.
            if (url.Length > 0 && !SameReleaseSource(p, url))
                return null;
            return new ReleaseState(Get("tag"), Get("exe"), Get("asset"), Get("prerelease") == "1", Get("active") != "0", url);
        }
        catch { return null; }   // unreadable: as if no release were installed
    }

    /// <summary>
    /// True when a release recorded with <paramref name="url"/> belongs to this runner. Vodka's release from its old
    /// GitHub address still counts after the address moved to the runner's current GitUrl.
    /// </summary>
    private static bool SameReleaseSource(RunnerProfile profile, string url)
    {
        if (profile.Definition.Id == RunnerIds.Vodka && VodkaSource.IsVodkaRepository(url)) return true;
        return string.Equals(VodkaSource.RepoPath(url) ?? url, VodkaSource.RepoPath(profile.GitUrl) ?? profile.GitUrl,
            StringComparison.OrdinalIgnoreCase);
    }

    private static void WriteRelease(RunnerProfile p, ReleaseState s) =>
        WriteRelease(ReleaseDir(p), s);

    private static void WriteRelease(string root, ReleaseState s) =>
        File.WriteAllLines(Path.Combine(root, ReleaseStateFile), new[]
        {
            $"tag={s.Tag}", $"exe={s.Exe}", $"asset={s.Asset}",
            $"prerelease={(s.Prerelease ? 1 : 0)}", $"active={(s.Active ? 1 : 0)}", $"url={s.Url}",
        });

    /// <summary>True when Launch Game starts the installed release (not a build from source).</summary>
    public static bool UsesRelease(RunnerProfile profile) => GetActiveRelease(profile) != null;

    internal static ReleaseState? GetActiveRelease(RunnerProfile profile)
    {
        if (!profile.Definition.Offers(InstallationKind.GitHubRelease) || LinkedExe(profile) != null) return null;
        if (ReadRelease(profile) is not { Active: true } release) return null;
        return File.Exists(Path.Combine(ReleaseDir(profile), release.Exe)) ? release : null;
    }

    /// <summary>
    /// Downloads a release file and installs it into <see cref="ReleaseDir"/>: a zip is unpacked (one wrapping folder
    /// is skipped), an exe is saved as it is. Files the runner wrote into the old copy that the new one does not have
    /// (its cache, data, logs ...) are kept. Afterwards Launch Game starts this release. Nothing is built.
    /// Returns true when the runner is ready to launch.
    /// </summary>
    /// <summary>True when the last release install failed because the SSL/TLS connection could not be established.</summary>
    internal bool LastInstallSslFailed { get; private set; }

    private static bool IsSslFailure(Exception ex)
    {
        for (Exception? e = ex; e != null; e = e.InnerException)
            if (e is System.Security.Authentication.AuthenticationException) return true;
        return ex.Message.Contains("SSL", StringComparison.OrdinalIgnoreCase);
    }

    internal async Task<bool> InstallReleaseAsync(RunnerProfile profile, GitHubReleases.Release release,
        System.Net.Http.HttpClient http, Action<string> log, CancellationToken ct = default,
        SharedSaves.PrivateMutation? vodkaLease = null)
    {
        LastInstallSslFailed = false;
        if (RefuseLinked(profile, log)) return false;
        var repository = profile.GitUrl;
        if (release.Usable is not { } asset)
        {
            log($"[!!] Release {release.Tag} has no Windows zip or exe to install.");
            return false;
        }

        var isZip = asset.Name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase);
        // Only custom slots accept standalone executables. Vodka swaps a complete release ZIP.
        if (!isZip && !profile.IsCustom)
        {
            log("[!!] Expected a Windows zip for this runner.");
            return false;
        }
        var releaseDir = ReleaseDir(profile);
        var isVodka = profile.Definition.Id == RunnerIds.Vodka;
        if (isVodka)
            VodkaReleaseSwap.Recover(releaseDir, vodkaLease ?? throw new IOException("Vodka installation requires the save lease."));

        // The entire release directory can be swapped. Download beside it on the same drive.
        var parent = Path.GetDirectoryName(releaseDir)!;
        Directory.CreateDirectory(parent);
        var downloadPath = isVodka
            ? releaseDir + ".download." + Guid.NewGuid().ToString("N")
            : Path.Combine(parent, $"{profile.Id}-download{(isZip ? ".zip" : ".exe")}");
        var sizeLabel = asset.Size > 0 ? " (" + FormatBytes(asset.Size) + ")" : "";
        var previousRelease = ReadRelease(profile);
        log($"=== Downloading release {release.Tag}: {asset.Name}{sizeLabel} ===");
        try
        {
            var lastStep = -1;
            await ReleaseDownload.DownloadAsync(http, asset.Url, downloadPath, (read, total) =>
            {
                if (total is not > 0) return;
                var step = (int)(read * 10 / total.Value);   // a line every 10 %
                if (step == lastStep || step == 0) return;
                lastStep = step;
                log($"    {step * 10} %  ({FormatBytes(read)} of {FormatBytes(total.Value)})");
            }, ct);
            await DownloadCheck.EnsureFileAsync(http, asset.Url, downloadPath, ct);
            if (profile.GitUrl != repository || RefuseLinked(profile, log)) return false;

            var exeName = asset.Name;
            if (isVodka)
            {
                // Commit the marker with the staged files so recovery sees a complete release.
                await Task.Run(() => VodkaReleaseSwap.Install(downloadPath, isZip, asset.Name, releaseDir, vodkaLease!, stage =>
                {
                    exeName = FindReleaseExe(profile, stage)
                        ?? throw new InvalidOperationException("The release ZIP has no Vodka executable.");
                    WriteRelease(stage, new ReleaseState(release.Tag, exeName, asset.Name, release.Prerelease, Active: true, repository));
                    return ReleaseStateFile;
                }), ct);
            }
            else if (isZip)
            {
                log("Unpacking...");
                // Carry files over only when the custom slot still points to the same repository.
                static bool KeepFile(string name) =>
                    !string.Equals(name, ReleaseStateFile, StringComparison.OrdinalIgnoreCase)
                    && !name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase);

                // Skip a single wrapper folder such as Larp\ at the top of the archive.
                await Task.Run(() => ReleaseDownload.UnpackInto(downloadPath, releaseDir,
                    dir => !(Directory.GetFileSystemEntries(dir) is [var only] && Directory.Exists(only)),
                    "The zip is empty.",
                    // Vodka Continued keeps its data, cache and mods even on a first install into a folder that already has them.
                    keepFromOld: previousRelease == null && profile.Definition.Id != RunnerIds.VodkaContinued ? null : KeepFile), ct);
                exeName = FindReleaseExe(profile, releaseDir)
                      ?? throw new InvalidOperationException("the release zip has no .exe in it.");
            }
            else
            {
                if (previousRelease == null && Directory.Exists(releaseDir)) DeleteDirectorySafe(releaseDir);   // another repository's files
                Directory.CreateDirectory(releaseDir);
                var targetPath = Path.Combine(releaseDir, asset.Name);
                if (File.Exists(targetPath)) File.Delete(targetPath);
                File.Move(downloadPath, targetPath);
                // An exe from an older release under another name would be started by nothing: remove it.
                if (previousRelease != null && !string.Equals(previousRelease.Exe, asset.Name, StringComparison.OrdinalIgnoreCase)
                    && File.Exists(Path.Combine(releaseDir, previousRelease.Exe)))
                    File.Delete(Path.Combine(releaseDir, previousRelease.Exe));
            }

            if (!isVodka)
                WriteRelease(profile, new ReleaseState(release.Tag, exeName, asset.Name, release.Prerelease, Active: true, repository));
            if (AgilityService.Needed)
            {
                if (AgilityService.HasExports(ExePath(profile))) await AgilityService.EnsureRuntimeAsync(ExePath(profile), log, ct);
                else log("[!!] Windows 10: this release's exe has no D3D12 Agility SDK exports; it may fail with " +
                         "\"the device supports SM 0x65 only\".");
            }
            log($"[ok] Installed release {release.Tag} in {releaseDir}.");
            log($"     Launch Game starts {exeName}. Nothing was built.");
            return true;
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex)
        {
            log("[!!] Release install failed: " + ex.Message);
            LastInstallSslFailed = IsSslFailure(ex);
            return false;
        }
        finally
        {
            try { if (File.Exists(downloadPath)) File.Delete(downloadPath); } catch (IOException) { }
        }
    }

    /// <summary>
    /// The program in an unpacked release: an exe named like the runner's own (victory.exe) or its repository (larp.exe),
    /// else the largest exe that is not an installer or helper. Relative to <paramref name="root"/>.
    /// </summary>
    private static string? FindReleaseExe(RunnerProfile p, string root)
    {
        var exes = Directory.GetFiles(root, "*.exe", SearchOption.AllDirectories)
            .Select(f => new FileInfo(f))
            .Where(f => !InstallFinder.IsHelperExe(f.Name))
            .OrderBy(f => Path.GetRelativePath(root, f.FullName).Count(c => c == Path.DirectorySeparatorChar))   // shallowest first
            .ToList();
        if (exes.Count == 0) return null;
        var wanted = new[] { Path.GetFileName(p.Exe), (VodkaSource.RepoPath(p.GitUrl)?.Split('/')[1] ?? "") + ".exe" };
        var pick = exes.FirstOrDefault(f => wanted.Any(w => w.Length > 4 && string.Equals(f.Name, w, StringComparison.OrdinalIgnoreCase)))
                   ?? exes.OrderByDescending(f => f.Length).First();
        return Path.GetRelativePath(root, pick.FullName);
    }

    internal static GitHubReleases.Release? FindLatestStableVodkaRelease(IEnumerable<GitHubReleases.Release> releases) =>
        releases.FirstOrDefault(release => !release.Prerelease &&
            release.Usable?.Name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase) == true);

    /// <summary>
    /// Vodka follows stable Windows ZIPs. A custom runner follows its repository's releases,
    /// including pre-releases when the user has selected one.
    /// </summary>
    private async Task<UpdateStatus> CheckReleaseAsync(RunnerProfile profile, CancellationToken ct)
    {
        // A manually unpacked Vodka or an older source build can still run without
        // a release record. Quick Play needs a tag to compare versions.
        if (GetActiveRelease(profile) is not { } installed)
            return IsInstalled(profile) ? UpdateStatus.NotChecked : UpdateStatus.NotInstalled;
        if (profile.Definition.Id == RunnerIds.Vodka && installed.Prerelease) return UpdateStatus.NotChecked;
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(TimeSpan.FromSeconds(20));
        var releases = await GitHubReleases.ListAsync(profile, cts.Token);
        var latest = profile.Definition.Id == RunnerIds.Vodka
            ? FindLatestStableVodkaRelease(releases)
            : GitHubReleases.Latest(releases, installed.Prerelease);
        if (latest == null) return UpdateStatus.Unknown;
        return string.Equals(latest.Tag, installed.Tag, StringComparison.OrdinalIgnoreCase)
            ? UpdateStatus.UpToDate
            : UpdateStatus.UpdateAvailable;
    }

    /// <summary>
    /// Stops every running process that was started from this runner's own built exe
    /// (e.g. a leftover victory.exe in the background). Processes with the same name that live
    /// somewhere else, such as another runner's victory.exe, are not touched.
    /// Returns how many processes were stopped.
    /// </summary>
    public static int KillRunnerProcesses(RunnerProfile p)
    {
        var killed = 0;
        foreach (var proc in FindRunnerProcesses(p))
        {
            try
            {
                proc.Kill(entireProcessTree: true);
                killed++;
            }
            catch { /* the process already exited */ }
            finally { proc.Dispose(); }
        }
        if (OperatingSystem.IsLinux() && p.StopCommand.Length > 0)
        {
            try
            {
                var psi = new ProcessStartInfo("bash") { WorkingDirectory = SourceDir(p), UseShellExecute = false };
                psi.ArgumentList.Add("-c");
                psi.ArgumentList.Add(p.StopCommand);
                using var stop = Process.Start(psi);
                stop?.WaitForExit(15000);
            }
            catch { /* the runner keeps its own way to stop */ }
        }

        return killed;
    }

    /// <summary>
    /// Total CPU time used so far by the running processes of this runner's own exe,
    /// and how many such processes there are. Used to show how busy the runner is.
    /// </summary>
    public static (TimeSpan Cpu, int Count) GetRunnerCpuTime(RunnerProfile p)
    {
        var total = TimeSpan.Zero;
        var count = 0;
        foreach (var proc in FindRunnerProcesses(p))
        {
            try
            {
                total += proc.TotalProcessorTime;
                count++;
            }
            catch { /* the process exited while we were reading it */ }
            finally { proc.Dispose(); }
        }

        return (total, count);
    }

    /// <summary>Running processes that were started from this runner's own built exe. The caller disposes them.</summary>
    private static List<Process> FindRunnerProcesses(RunnerProfile p)
    {
        var exePath = Path.GetFullPath(ExePath(p));
        if (OperatingSystem.IsLinux()) return Proton.FindExeProcesses(exePath);
        var found = new List<Process>();

        foreach (var proc in Process.GetProcessesByName(Path.GetFileNameWithoutExtension(exePath)))
        {
            try
            {
                var path = proc.MainModule?.FileName;
                if (path != null && string.Equals(Path.GetFullPath(path), exePath, StringComparison.OrdinalIgnoreCase))
                {
                    found.Add(proc);
                    continue;
                }
            }
            catch { /* access denied, or the process already exited */ }

            proc.Dispose();
        }

        return found;
    }

    /// <summary>Short git revision of the installed source, or "" if unknown.</summary>
    public Task<string> GetInstalledVersionAsync(RunnerProfile profile, CancellationToken ct = default) =>
        InstallationMethodForUpdate(profile)?.RequiresBuild() == true
            ? GetSourceVersionAsync(profile, ct)
            : Task.FromResult("");

    /// <summary>
    /// Update follows the copy used by Play. A linked executable has no managed update
    /// method, even if a checkout or release still exists in the launcher's folders.
    /// A custom slot switches back to source only after a successful build.
    /// </summary>
    internal static InstallationKind? InstallationMethodForUpdate(RunnerProfile profile)
    {
        if (LinkedExe(profile) != null) return null;
        return UsesRelease(profile) ? InstallationKind.GitHubRelease : profile.Definition.DefaultInstallationMethod;
    }

    public async Task<UpdateStatus> CheckForUpdateAsync(RunnerProfile profile, CancellationToken ct = default, bool sourceOnly = false)
    {
        var method = InstallationMethodForUpdate(profile);
        if (method == null) return IsInstalled(profile) ? UpdateStatus.NotChecked : UpdateStatus.NotInstalled;
        if (sourceOnly) method = profile.Definition.DefaultInstallationMethod;
        try
        {
            switch (method)
            {
                case InstallationKind.ChannelSource:
                    return await CheckSourceChannelAsync(profile, ct);
                case InstallationKind.GitHubRelease:
                    return await CheckReleaseAsync(profile, ct);
                case InstallationKind.BogdyPackage:
                    return (await CheckBogdyPackageAsync(ct)).Status;
                case InstallationKind.GitSource:
                    return await CheckGitSourceAsync(profile, sourceOnly, ct);
                default:
                    return UpdateStatus.NotChecked;
            }
        }
        // An HTTP timeout leaves the version unknown. Only caller cancellation should stop a health refresh.
        catch (Exception) when (!ct.IsCancellationRequested) { return UpdateStatus.Unknown; }
    }

    internal sealed record BogdyUpdate(bool Installed, string? InstalledTag, string? LatestTag)
    {
        public UpdateStatus Status
        {
            get
            {
                if (!Installed) return UpdateStatus.NotInstalled;
                if (string.IsNullOrWhiteSpace(LatestTag)) return UpdateStatus.Unknown;
                return RunnerUpdateCheck.CompareTags(InstalledTag, LatestTag);
            }
        }

        // Uninstalling or moving the executable can leave installed-version.txt behind.
        public static BogdyUpdate Read(string? latestTag, bool nvidia) =>
            new(File.Exists(BogdyPackage.ExePathFor(nvidia)), BogdyPackage.InstalledTagFor(nvidia), latestTag);
    }

    internal static async Task<BogdyUpdate> CheckBogdyPackageAsync(CancellationToken ct = default)
    {
        var nvidia = BogdyNvidia;
        if (!File.Exists(BogdyPackage.ExePathFor(nvidia))) return new BogdyUpdate(false, null, null);
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(TimeSpan.FromSeconds(20));
        var latest = (await BogdyPackage.ListAsync(nvidia, cts.Token)).FirstOrDefault();
        return BogdyUpdate.Read(latest?.Tag, nvidia);
    }

    private async Task<UpdateStatus> CheckGitSourceAsync(RunnerProfile profile, bool sourceOnly, CancellationToken ct)
    {
        // A source-only check can run before the first successful build.
        if (sourceOnly ? !HasSource(profile) : !IsInstalled(profile)) return UpdateStatus.NotInstalled;
        if (await CustomSourceProblemAsync(profile, ct) != null) return UpdateStatus.NotInstalled;
        try
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cts.CancelAfter(TimeSpan.FromSeconds(20));

            var local = await GetHeadAsync(SourceDir(profile), cts.Token, full: true);
            if (local == "") return UpdateStatus.Unknown;

            var lines = new List<string>();
            var code = await ProcessRunner.RunAsync(
                "git", $"ls-remote \"{profile.GitUrl}\" HEAD", null,
                s => { lock (lines) lines.Add(s); }, cts.Token);
            if (code != 0) return UpdateStatus.Unknown;

            string remote;
            lock (lines)
            {
                remote = lines.Select(l => l.Trim())
                    .FirstOrDefault(l => l.Length >= 40 && l[..40].All(Uri.IsHexDigit))?[..40] ?? "";
            }
            if (remote == "") return UpdateStatus.Unknown;

            return string.Equals(local, remote, StringComparison.OrdinalIgnoreCase)
                ? UpdateStatus.UpToDate
                : UpdateStatus.UpdateAvailable;
        }
        catch
        {
            return UpdateStatus.Unknown;   // offline, git missing, timeout ...
        }
    }

    /// <summary>Refreshes a card between health checks. Files alone cannot confirm or rule out an available update.</summary>
    internal static void RefreshLocalHealth(RunnerProfile profile, bool filesPresent)
    {
        if (profile.HealthState == RunnerHealthState.Broken) return;
        if (!filesPresent)
        {
            profile.HealthState = RunnerHealthState.NotInstalled;
            return;
        }
        if (profile.HealthState != RunnerHealthState.NotInstalled) return;

        // A reused custom slot can still contain the previous repository's build.
        // Only a check that verifies the Git origin can accept that executable.
        if (profile.IsCustom && InstallationMethodForUpdate(profile) == InstallationKind.GitSource) return;
        profile.HealthState = RunnerHealthState.Installed;
    }

    public async Task<RunnerHealthState> CheckHealthAsync(RunnerProfile profile, CancellationToken ct = default)
    {
        var method = InstallationMethodForUpdate(profile);
        if (method == null) return IsInstalled(profile) ? RunnerHealthState.Installed : RunnerHealthState.NotInstalled;
        if (!method.Value.RequiresBuild())
        {
            if (!IsInstalled(profile)) return RunnerHealthState.NotInstalled;
            return await CheckForUpdateAsync(profile, ct) switch
            {
                UpdateStatus.UpdateAvailable => RunnerHealthState.UpdateAvailable,
                UpdateStatus.UpToDate => RunnerHealthState.UpToDate,
                _ => RunnerHealthState.Installed
            };
        }
        if (await CustomSourceProblemAsync(profile, ct) != null) return RunnerHealthState.NotInstalled;
        try
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cts.CancelAfter(TimeSpan.FromSeconds(15));

            var lines = new List<string>();
            var code = await ProcessRunner.RunAsync(
                "git", $"ls-remote \"{profile.GitUrl}\" HEAD", null,
                s => { lock (lines) lines.Add(s); }, cts.Token);

            if (code != 0)
            {
                // Only an answer that says the repository is gone makes it Broken. No internet, a blocked site or a
                // server that is down says nothing about the repository: the runner keeps the state its files give.
                bool gone;
                lock (lines) gone = lines.Any(IsRepositoryGoneLine);
                if (gone) return RunnerHealthState.Broken;
                return IsInstalled(profile) ? RunnerHealthState.Installed : RunnerHealthState.NotInstalled;
            }

            if (!IsInstalled(profile))
                return RunnerHealthState.NotInstalled;

            if (profile.UsesSourceChannels)
            {
                return await CheckSourceChannelAsync(profile, cts.Token) switch
                {
                    UpdateStatus.UpdateAvailable => RunnerHealthState.UpdateAvailable,
                    UpdateStatus.UpToDate => RunnerHealthState.UpToDate,
                    _ => RunnerHealthState.Installed
                };
            }

            var local = await GetHeadAsync(SourceDir(profile), cts.Token, full: true);
            string remote;
            lock (lines)
            {
                remote = lines.Select(l => l.Trim())
                    .FirstOrDefault(l => l.Length >= 40 && l[..40].All(Uri.IsHexDigit))?[..40] ?? "";
            }

            if (local == "" || remote == "") return RunnerHealthState.Installed;
            return string.Equals(local, remote, StringComparison.OrdinalIgnoreCase)
                ? RunnerHealthState.UpToDate : RunnerHealthState.UpdateAvailable;
        }
        catch
        {
            return IsInstalled(profile) ? RunnerHealthState.Installed : RunnerHealthState.NotInstalled;
        }
    }

    /// <summary>Only the Stable channel follows GitHub's latest release.</summary>
    private async Task<UpdateStatus> CheckSourceChannelAsync(RunnerProfile profile, CancellationToken ct)
    {
        if (!HasSource(profile)) return IsInstalled(profile) ? UpdateStatus.Unknown : UpdateStatus.NotInstalled;
        var state = VodkaSource.ReadState(SourceDir(profile));
        if (state.Channel != VodkaSource.Stable) return UpdateStatus.NotChecked;
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(TimeSpan.FromSeconds(20));
        var latest = await VodkaSource.LatestReleaseTagAsync(profile.GitUrl, cts.Token);
        if (string.IsNullOrWhiteSpace(latest) || string.IsNullOrWhiteSpace(state.Tag)) return UpdateStatus.Unknown;
        return string.Equals(state.Tag, latest, StringComparison.OrdinalIgnoreCase)
            ? UpdateStatus.UpToDate
            : UpdateStatus.UpdateAvailable;
    }

    /// <summary>
    /// Prepare a Vodka-RDNA or Project-Kovak checkout for a separate build. Stable follows
    /// the latest release tag, Experimental follows the branch, and Select Version pins a tag.
    /// Return true once the requested source is on disk.
    /// </summary>
    public async Task<bool> UpdateVodkaSourceAsync(
        RunnerProfile p, string channel, Action<string> log, CancellationToken ct = default, string? version = null)
    {
        if (RefuseLinked(p, log)) return false;
        log("=== Checking Git ===");
        foreach (var dependency in p.Dependencies.Where(d =>
                     string.Equals(d.Check, "command:git", StringComparison.OrdinalIgnoreCase)))
        {
            if (!await _dependencies.EnsureAsync(dependency, log, ct)) return false;
        }

        var dir = SourceDir(p);
        if (!CanUpdateSource(p, dir, log)) return false;
        var previous = VodkaSource.ReadState(dir);

        string? latest;
        try
        {
            // Select Version: the newest release of any kind, so a pre-release counts as "newer" too.
            latest = channel == VodkaSource.Version
                ? (await VodkaSource.ReleaseTagsAsync(p.GitUrl, ct)).FirstOrDefault()?.Tag
                : await VodkaSource.LatestReleaseTagAsync(p.GitUrl, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            log("[!!] Could not read the latest release from GitHub: " + ex.Message);
            return false;
        }

        string? tag = null;
        if (channel == VodkaSource.Stable)
        {
            if (string.IsNullOrEmpty(latest))
            {
                log("[!!] No release has been published yet. Use Experimental instead.");
                return false;
            }
            tag = latest;
            log($"=== Downloading release {tag} (Stable) ===");
        }
        else if (channel == VodkaSource.Version)
        {
            if (string.IsNullOrWhiteSpace(version))
            {
                log("[!!] No version was selected.");
                return false;
            }
            tag = version;
            log($"=== Downloading {tag} (selected version) ===");
        }
        else
        {
            log("=== Downloading main (Experimental) ===");
        }

        var before = HasSource(p) ? await GetHeadAsync(dir, ct, full: true) : "";
        if (HasSource(p))
        {
            if (!await SyncOriginAsync(p, dir, log, ct)) return false;
            if (await ProcessRunner.RunAsync("git", "fetch --tags --force --prune origin", dir, log, ct) != 0)
            {
                log("[!!] git fetch failed.");
                return false;
            }
            var target = channel is VodkaSource.Stable or VodkaSource.Version ? $"refs/tags/{tag}"
                : string.IsNullOrWhiteSpace(p.Branch) ? "origin/HEAD" : $"origin/{p.Branch}";
            if (!await SwitchSourceRevisionAsync(p, dir, target, log, ct)) return false;
        }
        else
        {
            var branch = channel is VodkaSource.Stable or VodkaSource.Version ? tag : p.Branch;
            if (!await CloneSourceAsync(p, dir, branch, log, ct)) return false;
        }

        var after = await GetHeadAsync(dir, ct, full: true);
        VodkaSource.WriteState(dir, new VodkaSource.State(
            Channel: channel,
            Tag: tag ?? "",
            StableSeen: latest ?? "",
            Head: after,
            Built: previous.Built));

        var shortAfter = after.Length > 7 ? after[..7] : after;
        log(string.Equals(before, after, StringComparison.OrdinalIgnoreCase)
            ? $"[ok] Source is already at {shortAfter}. Nothing new was downloaded."
            : $"[ok] Source is at {shortAfter} ({(channel is VodkaSource.Stable or VodkaSource.Version ? "release " + tag : "Experimental")}). Nothing was built. Click Build.");
        return true;
    }

    /// <summary>
    /// True for the lines git prints when the server answered that the repository does not exist (or, for a deleted or
    /// private one, asked for a sign-in that the launcher never gives).
    /// </summary>
    private static bool IsRepositoryGoneLine(string line) =>
        line.Contains("not found", StringComparison.OrdinalIgnoreCase)
        || line.Contains("Authentication failed", StringComparison.OrdinalIgnoreCase)
        || line.Contains("could not read Username", StringComparison.OrdinalIgnoreCase)
        || line.Contains("does not appear to be a git repository", StringComparison.OrdinalIgnoreCase);

    public static bool HasSource(RunnerProfile profile) =>
        profile.Definition.DefaultInstallationMethod != InstallationKind.BogdyPackage
        && Directory.Exists(Path.Combine(SourceDir(profile), ".git"));

    /// <summary>
    /// A built-in runner's checkout may still point at an old origin (for example GitHub, after the
    /// runner moved). Point origin at the runner's current GitUrl before fetching from it.
    /// </summary>
    private static async Task<bool> SyncOriginAsync(RunnerProfile p, string dir, Action<string> log, CancellationToken ct)
    {
        var url = (p.GitUrl ?? "").Trim();
        if (url.Length == 0) return true;
        var origin = (await ProcessRunner.RunAndCaptureAsync("git", "remote get-url --all origin", dir, ct)).Trim();
        if (string.Equals(origin, url, StringComparison.OrdinalIgnoreCase)) return true;
        log("=== Pointing the source at the current download address ===");
        if (await ProcessRunner.RunAsync("git", $"remote set-url origin \"{url}\"", dir, log, ct) == 0) return true;
        log("[!!] Could not change the source address.");
        return false;
    }

    // Removing a custom slot deliberately keeps its checkout. Never assume it belongs to the
    // next repository assigned to that slot. Ask Git locally and keep remote URLs out of logs.
    internal static async Task<string?> CustomSourceProblemAsync(RunnerProfile p, CancellationToken ct = default)
    {
        if (!p.IsCustom || LinkedExe(p) != null) return null;
        var url = p.GitUrl;
        if (string.IsNullOrWhiteSpace(url)) return "Set this Custom Runner's GitHub URL in Settings first.";
        var dir = SourceDir(p);
        if (!HasSource(p))
        {
            try
            {
                if (!File.Exists(dir) && (!Directory.Exists(dir) || !Directory.EnumerateFileSystemEntries(dir).Any()))
                    return null;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            return "This Custom Runner folder is occupied and has no usable Git checkout. " +
                "Keep your files by renaming the folder before using Update Source: " + dir;
        }

        var origin = (await ProcessRunner.RunAndCaptureAsync("git", "remote get-url --all origin", dir, ct)).Trim();
        ct.ThrowIfCancellationRequested();
        if (url != p.GitUrl || dir != SourceDir(p)) return "The Custom Runner changed. Try again.";
        if (origin.Length == 0 || origin.Contains('\n'))
            return "Could not verify a single Git origin for this Custom Runner. Check Git and the checkout in " + dir;
        if (SameRepository(url, origin)) return null;
        return "This Custom Runner's Git origin differs from the URL in Settings. Restore the previous URL or " +
            "rename the folder to keep it, then use Update Source to download a fresh copy: " + dir;
    }

    private static bool SameRepository(string configured, string origin)
    {
        // Settings removes the trailing slash and .git. GitHub owner and repository names ignore
        // case. On other hosts (and for local paths), distinct names can be separate repositories.
        static string Normalize(string value)
        {
            value = value.Trim().TrimEnd('/');
            if (!value.StartsWith("https://github.com/", StringComparison.OrdinalIgnoreCase)) return value;
            if (value.EndsWith(".git", StringComparison.OrdinalIgnoreCase)) value = value[..^4];
            return value.ToUpperInvariant();
        }
        return Normalize(configured) == Normalize(origin);
    }

    private static bool CanUpdateSource(RunnerProfile p, string dir, Action<string> log)
    {
        if (string.IsNullOrWhiteSpace(p.Id) || p.Id.EndsWith('.') || p.Id.EndsWith(' ')
            || p.Id.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || !Path.IsPathFullyQualified(dir))
        {
            log("[!!] Invalid runner source folder. Check the runner ID and the runners folder in Settings.");
            return false;
        }
        try { dir = RunnerPackage.ResolveLinks(dir); }
        catch (IOException ex) { log("[!!] " + ex.Message); return false; }
        var gitDir = new DirectoryInfo(Path.Combine(dir, ".git"));
        if (gitDir.LinkTarget != null || (gitDir.Exists && (gitDir.Attributes & FileAttributes.ReparsePoint) != 0))
        {
            log("[!!] Cannot update a linked source folder: " + gitDir.FullName);
            return false;
        }
        if (!File.Exists(dir) && (!Directory.Exists(dir) || Directory.Exists(Path.Combine(dir, ".git"))
            || !Directory.EnumerateFileSystemEntries(dir).Any()))
            return true;
        if (RunnerCleanup.IsKeptLeftover(dir))
        {
            // Left by an uninstall that kept saves, data or mods. The checkout is put beside them; they are not touched.
            log("[ok] Keeping the saves, data and mods in " + dir + ". The source is put beside them.");
            return true;
        }
        log("[!!] The source location is already in use and has no Git checkout. Your files are unchanged. " +
            "Move or rename it before trying again: " + dir);
        return false;
    }

    /// <summary>
    /// Asked when files changed on this PC block an update: the runner's name and those files. True replaces them
    /// (a copy is saved first). Without it the update stops and leaves them alone.
    /// </summary>
    public Func<string, IReadOnlyList<string>, bool>? ConfirmReplaceLocalChanges { get; set; }

    private async Task<bool> SwitchSourceRevisionAsync(RunnerProfile profile, string dir, string target, Action<string> log, CancellationToken ct)
    {
        // A reset also clears the index. Never unstage the user's work, even on unrelated files.
        if (await ProcessRunner.RunAsync("git", "diff --cached --quiet HEAD --", dir, log, ct) != 0)
        {
            log("[!!] Could not update the source. Check the Git output and any staged changes in " + dir);
            return false;
        }
        if (profile.Supports(RunnerCapability.VodkaBuildTools))
        {
            try { await VodkaShaderFix.UndoForUpdateAsync(dir, target, log, ct); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                log("[!!] Could not check the shader edits from the last build: " + ex.Message);
                return false;
            }
        }
        async Task<bool> Switch() =>
            // A file edited and then restored by hand has a new timestamp. Refresh the index's file
            // information so --keep can distinguish that case from a conflicting local change.
            await ProcessRunner.RunAsync("git", "update-index -q --refresh", dir, log, ct) == 0
            && await ProcessRunner.RunAsync("git", $"reset --keep {target}", dir, log, ct) == 0;

        if (await Switch()) return true;
        try
        {
            if (ConfirmReplaceLocalChanges is { } confirm
                && await SourceConflicts.FindAsync(dir, target, ct) is { Count: > 0 } blocking
                && confirm(profile.DisplayName, blocking.Select(c => c.Path).ToList())
                && await SourceConflicts.SetAsideAsync(profile.Id, dir, blocking, log, ct)
                && await Switch()) return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log("[!!] Could not save a copy of your changed files: " + ex.Message);
        }
        log("[!!] Could not update the source. Check the Git output above for conflicting local changes.");
        return false;
    }

    private static async Task<bool> CloneSourceAsync(RunnerProfile p, string dir, string? branch, Action<string> log, CancellationToken ct)
    {
        // A missing .git is not proof that a folder was left behind by an earlier download.
        // Stage beside the destination so a failed or cancelled clone never needs to clean it.
        var wasEmpty = Directory.Exists(dir);
        var staging = dir + "." + Guid.NewGuid().ToString("N") + ".partial";
        Directory.CreateDirectory(Path.GetDirectoryName(dir)!);
        try
        {
            var branchArg = string.IsNullOrWhiteSpace(branch) ? "" : $"--branch \"{branch}\" ";
            if (await ProcessRunner.RunAsync("git", $"clone --depth 1 {branchArg}-- \"{p.GitUrl}\" \"{staging}\"", null, log, ct) != 0)
            {
                log("[!!] git clone failed. Check the repository URL and branch. The launcher never asks for a GitHub login.");
                return false;
            }
            ct.ThrowIfCancellationRequested();
            if (!CanUpdateSource(p, dir, log)) return false;
            if (Directory.Exists(dir) && Directory.EnumerateFileSystemEntries(dir).Any())
                return MergeCheckout(staging, dir, log);   // kept leftovers: never deleted
            if (wasEmpty && Directory.Exists(dir)) Directory.Delete(dir);  // never recursive
            Directory.Move(staging, dir);
            return true;
        }
        finally
        {
            try { if (Directory.Exists(staging)) DeleteDirectorySafe(staging); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            { log("[!] Could not remove the partial download: " + staging); }
        }
    }

    /// <summary>
    /// Moves a fresh checkout into a folder that holds only kept player files. Nothing already there is replaced: a name
    /// that clashes (other than an empty folder) stops the move and leaves everything as it was.
    /// </summary>
    private static bool MergeCheckout(string staging, string dir, Action<string> log)
    {
        var names = Directory.EnumerateFileSystemEntries(staging).Select(e => Path.GetFileName(e)).ToList();
        var clash = names.Where(n =>
        {
            var target = Path.Combine(dir, n);
            if (File.Exists(target)) return true;
            return Directory.Exists(target) && Directory.EnumerateFileSystemEntries(target).Any();
        }).ToList();
        if (clash.Count > 0)
        {
            log("[!!] The source folder has files with the same names as the download: " + string.Join(", ", clash) +
                ". Your files are unchanged. Move them before trying again.");
            return false;
        }
        foreach (var name in names)
        {
            var from = Path.Combine(staging, name);
            var to = Path.Combine(dir, name);
            if (Directory.Exists(to)) Directory.Delete(to);   // an empty folder only, checked above
            if (Directory.Exists(from)) Directory.Move(from, to);
            else File.Move(from, to);
        }
        return true;
    }

    /// <summary>Short git revision of the downloaded source, or "" if there is none.</summary>
    public async Task<string> GetSourceVersionAsync(RunnerProfile p, CancellationToken ct = default)
    {
        if (!HasSource(p) || await CustomSourceProblemAsync(p, ct) != null) return "";
        try { return await GetHeadAsync(SourceDir(p), ct); }
        catch { return ""; }
    }

    /// <summary>
    /// Downloads or updates the runner's source with git only. Nothing from the runner is built or run,
    /// so the new code can be reviewed before <see cref="BuildAsync"/> is clicked.
    /// Returns true when the source is there and current.
    /// </summary>
    public async Task<bool> UpdateSourceAsync(
        RunnerProfile p, Action<string> log, bool reviewStep = true, CancellationToken ct = default)
    {
        if (RefuseLinked(p, log)) return false;
        // With Review Before Build off this is only the first half of Install / Update: say nothing about reviewing.
        var notBuilt = reviewStep ? " Nothing was built." : "";
        // Only git is needed here; the build tools are installed by BuildAsync.
        log("=== Checking Git ===");
        foreach (var dependency in p.Dependencies.Where(d =>
                     string.Equals(d.Check, "command:git", StringComparison.OrdinalIgnoreCase)))
        {
            if (!await _dependencies.EnsureAsync(dependency, log, ct)) return false;
        }

        var dir = SourceDir(p);
        if (!CanUpdateSource(p, dir, log)) return false;
        if (await CustomSourceProblemAsync(p, ct) is { } problem)
        {
            log("[!!] " + problem);
            return false;
        }
        var before = "";
        if (HasSource(p))
        {
            before = await GetHeadAsync(dir, ct, full: true);
            log(reviewStep ? "=== Updating source (download only, nothing is built) ===" : "=== Updating source ===");
            if (!await SyncOriginAsync(p, dir, log, ct)) return false;
            // Do not overwrite local work when the new revision changes the same files.
            if (await ProcessRunner.RunAsync("git", "fetch --prune origin", dir, log, ct) != 0)
            {
                log("[!!] git fetch failed.");
                return false;
            }
            // Determine the upstream tracking branch (e.g. origin/main or origin/master)
            var trackResult = await ProcessRunner.RunAndCaptureAsync("git", "rev-parse --abbrev-ref --symbolic-full-name @{u}", dir, ct);
            var upstream = string.IsNullOrWhiteSpace(trackResult) ? "origin/HEAD" : trackResult.Trim();
            if (!await SwitchSourceRevisionAsync(p, dir, upstream, log, ct)) return false;
        }
        else
        {
            log(reviewStep ? "=== Downloading source (nothing is built) ===" : "=== Downloading source ===");
            if (!await CloneSourceAsync(p, dir, p.Branch, log, ct)) return false;
        }

        var after = await GetHeadAsync(dir, ct, full: true);
        var shortAfter = after.Length > 7 ? after[..7] : after;
        if (before == "")
        {
            log($"[ok] Source downloaded ({shortAfter}).{notBuilt}");
        }
        else if (string.Equals(before, after, StringComparison.OrdinalIgnoreCase))
        {
            log($"[ok] Source is already up to date ({shortAfter}). Nothing new was downloaded.");
            return true;
        }
        else
        {
            var shortBefore = before.Length > 7 ? before[..7] : before;
            log($"[ok] Source updated {shortBefore} -> {shortAfter}.{notBuilt} New commits:");
            var commits = await ProcessRunner.RunAndCaptureAsync(
                "git", $"log --oneline --no-decorate -n 30 {before}..{after}", dir, ct);
            foreach (var line in commits.Split('\n', StringSplitOptions.RemoveEmptyEntries))
                log("    " + line.TrimEnd());
            var stat = await ProcessRunner.RunAndCaptureAsync("git", $"diff --shortstat {before} {after}", dir, ct);
            if (!string.IsNullOrWhiteSpace(stat)) log("   " + stat.Trim());
        }

        if (reviewStep) log($"Review the source in {dir}, then click 'Build'.");
        return true;
    }

    // For ordinary Git profiles, both New Setup and Review Before Build prepare a checkout
    // first. Fetching again could change the code the player just reviewed. Channel profiles
    // always build the commit selected by the channel menu, setup wizard or shortcut.
    internal async Task<bool> BuildSourceAsync(RunnerProfile profile, AppConfig config, Action<string> log, bool useExistingSource)
    {
        switch (profile.Definition.DefaultInstallationMethod)
        {
            case InstallationKind.GitSource:
                return useExistingSource
                    ? await BuildAsync(profile, config, log)
                    : await InstallOrUpdateAsync(profile, config, log);
            case InstallationKind.ChannelSource:
                if (!await BuildAsync(profile, config, log)) return false;
                VodkaSource.MarkBuilt(SourceDir(profile));
                return true;
            default:
                return false;
        }
    }

    /// <summary>
    /// "Install / Update" (Review Before Build off): downloads or updates the source, then builds it.
    /// Returns true when the runner is built and ready to launch.
    /// </summary>
    public async Task<bool> InstallOrUpdateAsync(
        RunnerProfile p, AppConfig config, Action<string> log, CancellationToken ct = default) =>
        await UpdateSourceAsync(p, log, reviewStep: false, ct) && await BuildAsync(p, config, log, ct);

    /// <summary>
    /// Builds the source that is already on disk. The runner's source is not updated here
    /// (use <see cref="UpdateSourceAsync"/>), so only code that could be reviewed beforehand is built.
    /// Returns true when the runner is built and ready to launch.
    /// </summary>
    public async Task<bool> BuildAsync(
        RunnerProfile profile, AppConfig config, Action<string> log, CancellationToken ct = default)
    {
        if (RefuseLinked(profile, log)) return false;
        if (!HasSource(profile))
        {
            log("[!!] No source downloaded yet. Click 'Update Source' first.");
            return false;
        }

        if (await CustomSourceProblemAsync(profile, ct) is { } problem)
        {
            log("[!!] " + problem);
            return false;
        }

        // 1) Requirements (git, build tools, rust ...)
        log("=== Checking requirements ===");
        VodkaToolset? vodkaTools = null;
        foreach (var dependency in profile.Dependencies)
        {
            if (profile.Supports(RunnerCapability.VodkaBuildTools) && dependency.Check == "vsbuildtools")
            {
                // An old C++ workload is installed, but it cannot compile libdeflate. Do not silently modify it.
                if (!await _dependencies.IsInstalledAsync(dependency, ct)
                    && !await _dependencies.EnsureAsync(dependency, log, ct)) return false;
                // Only Windows builds with Visual Studio; on Linux the cross-compile tools above do the build.
                if (OperatingSystem.IsWindows())
                {
                    vodkaTools = await DependencyService.FindVodkaToolsetAsync(ct);
                    if (vodkaTools == null)
                    {
                        log("[!!] This build requires Visual Studio 2019 16.8 or newer (MSVC 14.28+). Install or update the x64 C++ build tools in Visual Studio Installer, then click Build again.");
                        return false;
                    }
                    log($"[ok] Using MSVC {vodkaTools.Version}.");
                }
                continue;
            }
            if (!await _dependencies.EnsureAsync(dependency, log, ct)) return false;
        }
        // Rust needs the MSVC linker AND the Windows SDK libraries; Build Tools installed by hand often lack the SDK.
        if (OperatingSystem.IsWindows() && profile.Dependencies.Any(d => d.Check == "vsbuildtools") && !await DependencyService.EnsureWindowsSdkAsync(log, ct))
            return false;

        var dir = SourceDir(profile);
        var after = await GetHeadAsync(dir, ct);
        // Windows 10: a runner built before the launcher added the Agility SDK exports is built
        // again, though its source did not change (AgilityService).
        // A release installed for this runner does not count here: only the exe built from source does.
        bool Built() => File.Exists(SourceExePath(profile));
        var missingWindows10Support = AgilityService.Needed && Built() && !AgilityService.HasExports(SourceExePath(profile));
        if (Built() && !missingWindows10Support &&
            config.InstalledVersions.TryGetValue(profile.Id, out var built) &&
            string.Equals(built, after, StringComparison.OrdinalIgnoreCase))
        {
            log($"Already built from this source ({after}).");
            // (A failed download is said in the log; the launch tries again.)
            await AgilityService.EnsureRuntimeAsync(SourceExePath(profile), log, ct);
            // Check the shader pack even when Cargo can be skipped. This repairs a missing pack
            // or completes a build that stopped before the shaders were installed.
            if (!await InstallBuildShadersAsync(profile, alreadyBuilt: true, log, ct)) return false;
            UseSourceBuild(profile, log);
            return true;
        }
        if (missingWindows10Support)
            log("Windows 10: this runner was built without the D3D12 Agility SDK; building it again.");

        // 2) Build
        log($"=== Building {after} from the local source (this can take several minutes) ===");
        if (OperatingSystem.IsLinux())
        {
            if (!await (profile.IsNativeLinux ? BuildNativeAsync(profile, dir, log, ct) : BuildLinuxAsync(profile, dir, log, ct))) return false;
            if (!await InstallBuildShadersAsync(profile, alreadyBuilt: false, log, ct)) return false;
            config.InstalledVersions[profile.Id] = after;
            UseSourceBuild(profile, log);
            log($"[ok] {profile.DisplayName} is ready ({after}).");
            return true;
        }
        var buildStart = DateTime.UtcNow;
        var buildEnv = await AgilityService.BuildEnvironmentAsync(log, dir, ct);
        var vcvars = vodkaTools != null ? vodkaTools.Vcvars : await DependencyService.FindVcvars64Async(ct) ?? FindVcvars64();
        var manualEnv = DependencyService.FindMsvcEnvironment(vcvars, vodkaTools?.DirectoryPath);
        var needsMsvc = profile.Dependencies.Any(d => d.Check == "vsbuildtools");
        if (vodkaTools != null && vcvars == null && manualEnv == null)
        {
            log("[!!] Could not set up the selected MSVC toolset. Check the C++ tools and Windows SDK in Visual Studio Installer.");
            return false;
        }
        if (ProcessRunner.QuotedPathEntries() is var quoted and > 0)
            log($"[..] {quoted} entries of your PATH have stray quote marks (an installer wrote them wrong). They break vcvars64.bat, so they are left out for this build. Windows' own PATH is not changed.");
        var buildScript = Path.Combine(Path.GetTempPath(), "AmericasLauncher-build.cmd");
        // Vodka and VIctory-Bogdy both compile the same replacement HLSL shaders, which name a variable 'matrix'
        // (a reserved word in HLSL) and need a dxc that accepts -HV 2021.
        var useVodkaTools = profile.Supports(RunnerCapability.VodkaBuildTools);
        // Vodka's build reads the shaders once, so the rename is undone when the build ends, however it ends.
        // VIctory-Bogdy's own scripts may read them again later: there it stays until the next Update Source.
        using var shaderEdits = profile.Definition.Id == RunnerIds.Vodka ? VodkaShaderFix.ApplyForBuild(dir, log) : null;
        var isBogdyBuild = profile.Definition.Id == RunnerIds.Bogdy;
        if (isBogdyBuild) VodkaShaderFix.Apply(dir, log);
        // Vodka's shader build needs a dxc that accepts -HV 2021. Name one for the build (unless DXC is already set).
        string? dxcLine = null;
        if (useVodkaTools && string.IsNullOrEmpty(Environment.GetEnvironmentVariable("DXC")))
        {
            var dxc = await DxcService.FindCompatibleAsync(log, ct);
            // Always named, also when it is "dxc" from PATH: build.rs would otherwise pick the newest Windows Kits dxc,
            // which may not accept -HV 2021.
            if (dxc != null) dxcLine = $"set \"DXC={dxc}\"";
        }
        string? bogdyOutput = null;
        foreach (var (command, useV3) in VodkaBuild.Steps(profile))
        {
            log($"> {command}");
            // Run through a script file instead of one long "cmd /c" line: no quoting surprises with "(x86)" paths,
            // vcvars' own noise ("The system cannot find the file specified.") is hidden, and a missing LIB is reported.
            var lines = new List<string> { "@echo off", "chcp 65001 >NUL" };
            if (dxcLine != null) lines.Add(dxcLine);
            MsvcEnvironment.AppendSetup(lines, vcvars, manualEnv, needsMsvc);
            // The build commands use "rustup" and "cargo +toolchain", which only rustup's proxies understand. Put
            // rustup's bin folder first so another cargo on PATH (Chocolatey, MSYS2, a standalone Rust) is not used.
            lines.Add("set \"AL_CARGO_BIN=%USERPROFILE%\\.cargo\\bin\"");
            lines.Add("if defined CARGO_HOME set \"AL_CARGO_BIN=%CARGO_HOME%\\bin\"");
            lines.Add("if exist \"%AL_CARGO_BIN%\\rustup.exe\" set \"PATH=%AL_CARGO_BIN%;%PATH%\"");
            // libmimalloc-sys writes a UTF-8 #include with an absolute Cargo registry path and no BOM.
            if (useVodkaTools) lines.Add("set \"CL=%CL% /source-charset:utf-8\"");
            // vcvars64.bat can leave a non-zero ERRORLEVEL behind. A command such as "set" does not reset it, so the
            // script would report that old error as a failed build. "ver" sets ERRORLEVEL back to 0 first.
            lines.Add("ver >NUL");
            lines.Add(command);
            lines.Add("exit /b %ERRORLEVEL%");
            await File.WriteAllLinesAsync(buildScript, lines, new System.Text.UTF8Encoding(false), ct);

            var duplicateSymbols = false;
            var blockedByPolicy = false;
            void BuildLog(string line)
            {
                // Windows Smart App Control / Device Guard blocks the unsigned build-script exes (os error 4551).
                if (line.Contains("4551", StringComparison.Ordinal) || line.Contains("Application Control policy", StringComparison.OrdinalIgnoreCase)
                    || line.Contains("Uygulama Denetimi", StringComparison.Ordinal))
                    blockedByPolicy = true;
                if (isBogdyBuild && BogdyBuild.OutputDirectory(line) is { } output)
                    bogdyOutput = output;
                if (line.Contains("LNK2005", StringComparison.Ordinal) || line.Contains("LNK1169", StringComparison.Ordinal))
                    duplicateSymbols = true;
                log(line);
            }

            var code = await ProcessRunner.RunAsync("cmd.exe", $"/d /c \"\"{buildScript}\"\"", dir, BuildLog, ct,
                VodkaBuild.CommandEnvironment(useV3, buildEnv));
            if (code != 0 && duplicateSymbols && buildEnv != null)
            {
                // The runner already defines the Agility SDK symbols (its source was not recognised): link without
                // the launcher's exports object and use the runner's own runtime version.
                log("[!!] Duplicate D3D12SDKVersion / D3D12SDKPath symbols: the runner exports them itself. Building again without the launcher's exports.");
                buildEnv = null;
                code = await ProcessRunner.RunAsync("cmd.exe", $"/d /c \"\"{buildScript}\"\"", dir, log, ct,
                    VodkaBuild.CommandEnvironment(useV3, buildEnv));
            }
            if (code != 0)
            {
                log($"[!!] Command failed with exit code {code}.");
                if (blockedByPolicy)
                    log("[!!] Windows blocked the files this build creates (error 4551, Smart App Control or Device Guard). " +
                        "The launcher cannot sign them. Options: turn Smart App Control off in Windows Security > App & browser control " +
                        "(Windows only lets you turn it off, not back on without reinstalling), or wait for a signed release. " +
                        "Then run Install / Update again.");
                if (code == 1181 || !DependencyService.HasWindowsSdk())
                    log("[!!] LNK1181 means the linker cannot find a system library. Install \"Windows 11 SDK\" (or Windows 10 SDK) " +
                        "with the Visual Studio Installer (Modify on Build Tools), then run Install / Update (or Build) again.");
                return false;
            }
        }

        if (isBogdyBuild)
        {
            if (BogdyBuild.RelativeExe(dir, bogdyOutput) is not { } relative)
            {
                log(@"[!!] BUILD_AMD.ps1 did not report a usable victory-amd.exe under build\artifacts. Check the build log.");
                return false;
            }
            File.WriteAllText(ExeMarkerPath(profile), relative);
            log($"[ok] Found the built exe: {relative}.");
        }
        else if (!Built())
        {
            // The build may have made the exe under another name (larp.exe, a custom name): use the new one.
            if (DetectBuiltExe(profile, buildStart, log) is { } detected)
            {
                File.WriteAllText(ExeMarkerPath(profile), detected);
                log($"[ok] Found the built exe: {detected}. It is used from now on.");
            }
        }
        if (!Built())
        {
            log($"[!!] Build finished, but '{profile.Exe}' was not found.");
            return false;
        }

        // The build commands in Data/runners.json leave shader installation to the launcher.
        // Use the detected exe directory for RDNA so get-runtimes.ps1 writes beside the new build.
        if (!await InstallBuildShadersAsync(profile, alreadyBuilt: false, log, ct)) return false;

        if (AgilityService.Needed)
        {
            if (AgilityService.HasExports(SourceExePath(profile)))
                await AgilityService.EnsureRuntimeAsync(SourceExePath(profile), log, ct);
            else
                log("[!!] Windows 10: the built runner has no D3D12 Agility SDK exports; it may fail with " +
                    "\"the device supports SM 0x65 only\" (not a Rust/cargo runner?).");
        }

        config.InstalledVersions[profile.Id] = after;
        UseSourceBuild(profile, log);
        log(profile.IsCustom
            ? $"[ok] Build complete ({after}). Check the project's instructions for additional files such as replacement shaders and runtime libraries."
            : $"[ok] Ready ({after}).");
        return true;
    }

    internal static async Task<bool> InstallBuildShadersAsync(
        RunnerProfile profile, bool alreadyBuilt, Action<string> log, CancellationToken ct)
    {
        var source = SourceDir(profile);
        if (profile.Definition.Id == RunnerIds.VodkaRdna)
        {
            var output = Path.GetDirectoryName(SourceExePath(profile))!;
            return await VodkaShaderPack.InstallRdnaAsync(source, output, log, ct);
        }
        if (profile.Definition.Id == RunnerIds.Vodka)
        {
            var pack = Path.Combine(source, "target", "shader-replace");
            if (alreadyBuilt && !Directory.Exists(pack)) return true;
            return VodkaShaderPack.Install(pack, Path.Combine(source, "target", "release"), source, log);
        }

        // A custom runner pointed at a larp-family repository (Tequila and its forks) builds the same
        // target\shader-replace pack as Vodka's build, but nothing put it beside the built exe (#1131).
        if (profile.IsCustom)
        {
            var output = Path.GetDirectoryName(SourceExePath(profile))!;
            var pack = Path.Combine(source, "target", "shader-replace");
            if (Directory.Exists(pack)) return VodkaShaderPack.Install(pack, output, source, log);
            // The slot may have changed repositories. ReadRelease checks that the
            // fallback pack came from the repository the player is building now.
            var releasePack = Path.Combine(ReleaseDir(profile), "shader-replace");
            if (ReadRelease(profile) != null && Directory.Exists(releasePack))
                return VodkaShaderPack.Install(releasePack, output, source, log);
        }
        return true;
    }

    /// <summary>After a build from source, Launch Game starts the build instead of an installed release (which stays).</summary>
    private static void UseSourceBuild(RunnerProfile p, Action<string> log)
    {
        if (ReadRelease(p) is not { Active: true } r) return;
        try
        {
            WriteRelease(p, r with { Active = false });
            log($"Launch Game now starts the build from source. Release {r.Tag} stays in {ReleaseDir(p)}; Install Release uses it again.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log("[!!] Could not switch from the installed release to the build: " + ex.Message);
        }
    }

    /// <summary>Native Linux runners: the build commands as written, in bash, with the launcher's environment.</summary>
    private static async Task<bool> BuildNativeAsync(RunnerProfile p, string dir, Action<string> log, CancellationToken ct)
    {
        foreach (var command in p.BuildCommands)
        {
            log($"> {command}");
            var code = await ProcessRunner.RunAsync("bash", $"-c \"{command.Replace("\"", "\\\"")}\"", dir, log, ct, null);
            if (code != 0)
            {
                log($"[!!] Command failed with exit code {code}.");
                return false;
            }
        }
        if (File.Exists(SourceExePath(p))) return true;
        log($"[!!] Build finished, but '{p.Exe}' was not found.");
        return false;
    }

    /// <summary>Linux: the build commands, as cargo-xwin commands, in bash.</summary>
    private static async Task<bool> BuildLinuxAsync(RunnerProfile p, string dir, Action<string> log, CancellationToken ct)
    {
        await Tools.EnsureDxcAsync(log, ct);
        var env = Tools.BuildEnv();
        foreach (var written in p.BuildCommands)
        {
            // "set NAME=value" lasts for the rest of the build in cmd; each command here has its own shell.
            if (Tools.SetVariable(written) is var (name, value))
            {
                env[name] = value;
                continue;
            }
            var command = Tools.BuildCommand(written);
            log($"> {command}");
            var code = await ProcessRunner.RunAsync("bash", $"-c \"{command.Replace("\"", "\\\"")}\"", dir, log, ct, env);
            if (code != 0)
            {
                log($"[!!] Command failed with exit code {code}.");
                return false;
            }
        }
        if (File.Exists(SourceExePath(p))) return true;
        log($"[!!] Build finished, but '{Tools.ExePath(p.Exe)}' was not found.");
        if (p.IsCustom && Path.GetDirectoryName(Path.Combine(dir, Tools.ExePath(p.Exe))) is { } built && Directory.Exists(built) &&
            Directory.GetFiles(built, "*.exe") is { Length: > 1 } programs)
            log($"The build made several programs ({string.Join(", ", programs.Select(Path.GetFileName))}). " +
                $"Make a link named {Path.GetFileName(p.Exe.Replace('\\', '/'))} to the one to start, in {built}.");
        return false;
    }

    private static async Task<string> GetHeadAsync(string dir, CancellationToken ct, bool full = false)
    {
        var lines = new List<string>();
        var code = await ProcessRunner.RunAsync(
            "git", full ? "rev-parse HEAD" : "rev-parse --short HEAD", dir, s => { lock (lines) lines.Add(s); }, ct);

        lock (lines) return code == 0 ? (lines.FirstOrDefault()?.Trim() ?? "") : "";
    }

    private static string? FindVcvars64()
    {
        var pf86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
        var pf = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
        string[] roots = [pf86, pf];
        string[] years = ["2022", "2019", "18"];
        string[] editions = ["BuildTools", "Community", "Professional", "Enterprise"];

        foreach (var root in roots)
        {
            if (string.IsNullOrEmpty(root)) continue;
            foreach (var year in years)
            {
                foreach (var ed in editions)
                {
                    var candidate = Path.Combine(root, "Microsoft Visual Studio", year, ed, "VC", "Auxiliary", "Build", "vcvars64.bat");
                    if (File.Exists(candidate)) return candidate;
                }
            }
        }
        return null;
    }
}
