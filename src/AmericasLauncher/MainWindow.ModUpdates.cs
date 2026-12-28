// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;
#if !AVALONIA
using System.Windows;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// The panel under the mod list: "Check updates for all mods" and "Update all mods". Each mod says which of the
/// runners that have it are behind the newest release, and how to install that release into exactly those runners.
/// Mods that keep no version record are compared file by file with the newest release.
/// </summary>
public partial class MainWindow
{
    /// <summary>An installed mod that is behind: the newest version, the places to update, and how.</summary>
    private sealed record ModUpdate(string Name, string Latest, IReadOnlyList<string> Where, Func<Task> Apply);

    private bool _allModsBusy;

    // Order matters: VISE comes first, because other mods are VISE plugins.
    private (string Name, Func<Task<ModUpdate?>> Check)[] ModUpdateChecks() =>
    [
        ("Vise Mod", CheckViseUpdate), ("World Smith Trainer VI", CheckWorldSmithUpdate), ("Menyoo DX12", CheckMenyooUpdate),
        ("Kerosene", CheckKeroseneUpdate), ("ViceX", CheckViceXUpdate), ("x3GPS", CheckX3GpsUpdate),
        ("Leonida Exchange", CheckLeonidaUpdate), ("PandaMart", CheckPandaMartUpdate), ("Ober Driver", CheckOberUpdate),
        (AuxViCaption, CheckAuxViUpdate), ("Modmee Character Editor", CheckModmeeUpdate),
        ("Custom Radio with Vise Mod", CheckRadioUpdate), ("Exit Game", CheckExitGameUpdate),
        ("JF PC Native Controls", CheckJfUpdate), ("Skip Player Inputs", CheckSkipInputsUpdate),
        ("VarIable Weather Everywhere", CheckVarIableUpdate), ("Truekeys for Vodka", CheckTrueKeysUpdate),
        ("SumoNoir Achievements", CheckAchievementsUpdate), ("VI:MP", CheckVimpUpdate),
        (MkCaption, CheckMkUpdate), (VrCaption, CheckVrUpdate), (SawgrassCaption, CheckSawgrassUpdate),
#if !AVALONIA
        // These install with Windows scripts and programs, so Linux does not offer them.
        (HeroCaption, CheckSuperheroUpdate),
        ("Real Car Logos", CheckCarLogosUpdate), ("Welcome to Miami", CheckMiamiUpdate),
        (BrandsCaption, CheckBrandsUpdate),
        (IPhoneCaption, CheckIPhoneUpdate),
        (LivingCaption, CheckLivingUpdate),
#endif
        (GlareCaption, CheckGlareUpdate),
        (SnowCaption, CheckSnowUpdate),
        (InfernoCaption, CheckInfernoUpdate),
        (GaragesCaption, CheckGaragesUpdate),
        (HelpMeCaption, CheckHelpMeUpdate),
    ];

    private bool AnyModBusy() => _allModsBusy || _viseBusy || _wsBusy || _menyooBusy || _keroseneBusy || _viceXBusy
        || _x3GpsBusy || _lxBusy || _pandaBusy || _oberBusy || _auxViBusy || _modmeeBusy || _radioBusy || _exitGameBusy
        || _jfBusy || _skipInputsBusy || _varIableBusy || _trueKeysBusy || _achBusy || _vimpBusy || _mkBusy || _vrBusy || _sawgrassBusy || _heroBusy || _zbgcBusy || _viseFileBusy || _snowBusy || _infernoBusy || _livingBusy || CarLogos.Busy || Miami.Busy;

    private async void CheckAllMods_Click(object sender, RoutedEventArgs e) => await RunAllModsAsync(install: false);

    private async void UpdateAllMods_Click(object sender, RoutedEventArgs e) => await RunAllModsAsync(install: true);

    private async Task RunAllModsAsync(bool install)
    {
        if (AnyModBusy())
        {
            AllModsStatusText.Text = Localizer.T("Another mod is being installed or checked. Wait for it to finish.");
            return;
        }
        if (install && (_launchCts != null || _sessions.Count > 0 || ModBusy()))
        {
            AllModsStatusText.Text = Localizer.T("Close the game first, then update the mods.");
            return;
        }

        _allModsBusy = true;
        CheckAllModsButton.IsEnabled = UpdateAllModsButton.IsEnabled = false;
        // The cards' own buttons wait, so nothing installs into the same folder twice at once.
        ModDetailHost.IsEnabled = false;
        var found = new List<string>();
        var updated = new List<string>();
        var errors = new List<string>();
        try
        {
            foreach (var (name, check) in ModUpdateChecks())
            {
                AllModsStatusText.Text = string.Format(Localizer.T("Checking {0}..."), name);
                try
                {
                    if (await check() is not { } update) continue;
                    var line = $"{update.Name} {update.Latest}: {string.Join(", ", update.Where)}";
                    if (!install) { found.Add(line); continue; }

                    AllModsStatusText.Text = string.Format(Localizer.T("Updating {0}..."), name);
                    await update.Apply();
                    // Several installers report their own failures, so look again before calling it updated.
                    if (await check() is { } still)
                        errors.Add($"{name}: {string.Join(", ", still.Where)}");
                    else updated.Add(line);
                }
                catch (Exception ex) { errors.Add($"{name}: {ex.Message}"); }
            }
        }
        finally
        {
            _allModsBusy = false;
            CheckAllModsButton.IsEnabled = UpdateAllModsButton.IsEnabled = true;
            ModDetailHost.IsEnabled = true;
            RefreshModsPage();
        }

        var parts = new List<string>();
        if (found.Count > 0) parts.Add(Localizer.T("Updates available:") + Environment.NewLine + string.Join(Environment.NewLine, found));
        if (updated.Count > 0) parts.Add(Localizer.T("Updated:") + Environment.NewLine + string.Join(Environment.NewLine, updated));
        if (errors.Count > 0) parts.Add(Localizer.T("Could not check or update:") + Environment.NewLine + string.Join(Environment.NewLine, errors));
        if (parts.Count == 0) parts.Add(Localizer.T("All installed mods are up to date."));
        AllModsStatusText.Text = string.Join(Environment.NewLine, parts);
    }

    private static bool SameTag(string? a, string? b) => string.Equals(ViseNorm(a), ViseNorm(b), StringComparison.OrdinalIgnoreCase);

    private static string Sha(Stream stream) => Convert.ToHexString(SHA256.HashData(stream));

    private static string? ShaOf(string path)
    {
        if (!File.Exists(path)) return null;
        using var stream = File.OpenRead(path);
        return Sha(stream);
    }

    private static string? ZipSha(ZipArchive zip, string fileName)
    {
        var entry = zip.Entries.FirstOrDefault(e => e.Name.Equals(fileName, StringComparison.OrdinalIgnoreCase));
        if (entry == null) return null;
        using var stream = entry.Open();
        return Sha(stream);
    }

    private static ModUpdate? Behind(string name, string latest, IEnumerable<string> where, Func<Task> apply)
    {
        var list = where.ToList();
        return list.Count == 0 ? null : new ModUpdate(name, latest, list, apply);
    }

    private async Task<ModUpdate?> CheckViseUpdate()
    {
        if (ViseInstalledRows().Count == 0) return null;
        var tag = await ViseLatestTagAsync() ?? throw new InvalidOperationException("no release was found.");
        _viseLatestTag = tag;
        var rows = ViseInstalledRows().Where(r => !SameTag(ViseInstalledVersion(r.Dir), tag)).ToList();
        return Behind("Vise Mod", tag, rows.Select(r => r.T.Runner.Title), async () =>
        {
            var script = await ViseUninstallerAsync();
            foreach (var r in rows)
            {
                var code = await ViseRunScriptAsync(script, new[] { "/install", r.Dir }, "vise-install");
                _runnerLogs.Get(r.T.Runner.Id).Write($"[VISE] update in {r.Dir}: exit {code}");
                if (code != 0) throw new InvalidOperationException($"{r.T.Runner.Title}: {ViseCodeText(code)}");
            }
        });
    }

    private async Task<ModUpdate?> CheckWorldSmithUpdate()
    {
        if (WorldSmithInstalledRunners().Count == 0) return null;
        if (!await WorldSmithFetchLatestAsync()) throw new InvalidOperationException("the release could not be read.");
        var (tag, url) = (_wsLatestTag!, _wsLatestUrl!);
        var keys = WorldSmithInstalledRunners().Where(k => !SameTag(_config.WorldSmithInstalled[k], tag)).ToList();
        return Behind("World Smith Trainer VI", tag, keys.Select(WorldSmithRunnerName), async () =>
        {
            using var dll = await ModPackage.DownloadAsync(DownloadHttp, url);
            foreach (var key in keys)
            {
                var folder = WorldSmithModsFolder(key);
                ModPackage.Install(dll, folder, WorldSmithFile, folder);
                _config.WorldSmithInstalled[key] = tag;
                _configService.Save(_config);
            }
        });
    }

    private async Task<ModUpdate?> CheckAchievementsUpdate()
    {
        if (AchievementsInstalledRunners().Count == 0) return null;
        if (!await AchievementsFetchLatestAsync()) throw new InvalidOperationException("the release could not be read.");
        var (tag, url) = (_achLatestTag!, _achLatestUrl!);
        var keys = AchievementsInstalledRunners().Where(k => !SameTag(_config.AchievementsInstalled[k], tag)).ToList();
        return Behind("SumoNoir Achievements", tag, keys.Select(AchievementsRunnerName), async () =>
        {
            using var dll = await ModPackage.DownloadAsync(DownloadHttp, url);
            foreach (var key in keys)
            {
                var folder = AchievementsModsFolder(key);
                ModPackage.Install(dll, folder, AchievementsFile, folder);
                _config.AchievementsInstalled[key] = tag;
                _configService.Save(_config);
            }
        });
    }

    /// <summary>Menyoo records no version, so its dxgi.dll is compared with the newest package's.</summary>
    private async Task<ModUpdate?> CheckMenyooUpdate()
    {
        List<(MenyooTarget Target, string Dir)> Installed() =>
            MenyooWhere((_, dir) => File.Exists(Path.Combine(dir, "Uninstall-Menyoo.cmd")));
        if (Installed().Count == 0) return null;
        var release = await MenyooService.FetchLatestAsync();
        var package = await MenyooService.PrepareAsync(release);
        var latest = Directory.EnumerateFiles(package, "dxgi.dll", SearchOption.AllDirectories).Select(ShaOf).ToHashSet();
        if (latest.Count == 0) throw new InvalidDataException("the newest package has no dxgi.dll to compare with.");
        var rows = Installed().Where(r => !latest.Contains(ShaOf(Path.Combine(r.Dir, "dxgi.dll")))).ToList();
        return Behind("Menyoo DX12", release.Tag, rows.Select(r => r.Target.Runner.Title), async () =>
        {
            foreach (var (target, dir) in rows)
            {
                MenyooRun(dir, "Update-Menyoo.cmd", Array.Empty<string>(),
                    $"Update Menyoo DX12 for {target.Runner.Title} ({dir})", "Running the Menyoo updater...");
                while (_menyooBusy) await Task.Delay(500);
            }
        });
    }

    /// <summary>Kerosene records no version either: Kerosene.asi is compared with both of the newest release's builds.</summary>
    private async Task<ModUpdate?> CheckKeroseneUpdate()
    {
        static List<string> Folders() => KeroseneService.InstalledEntries().Select(l => l.Split('|'))
            .Where(p => p.Length == 4 && File.Exists(Path.Combine(p[3].Trim(), "Kerosene.asi")))
            .Select(p => p[3].Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        if (Folders().Count == 0) return null;
        var release = await KeroseneService.FetchLatestAsync();
        var latest = new HashSet<string?>();
        string larp = "";
        foreach (var kind in new[] { KeroseneService.Kind.Larp, KeroseneService.Kind.Victory })
        {
            var package = await KeroseneService.PrepareAsync(release, kind);
            if (kind == KeroseneService.Kind.Larp) larp = package;
            foreach (var file in Directory.EnumerateFiles(package, "Kerosene.asi", SearchOption.AllDirectories))
                latest.Add(ShaOf(file));
        }
        if (latest.Count == 0) throw new InvalidDataException("the newest package has no Kerosene.asi to compare with.");
        var behind = Folders().Where(f => !latest.Contains(ShaOf(Path.Combine(f, "Kerosene.asi")))).ToList();
        return Behind("Kerosene", release.Tag, behind, async () =>
        {
            KeroseneRun(larp, "update.bat", new[] { "/y", "/nopause" }, $"Update Kerosene to {release.Tag}", "Running the Kerosene updater...");
            while (_keroseneBusy) await Task.Delay(500);
        });
    }

    private async Task<ModUpdate?> CheckViceXUpdate()
    {
        if (_viceX.Installed().Count == 0) return null;
        var releases = await ViceXService.ListAsync(ApiHttp);
        if (releases.Count == 0) throw new InvalidOperationException("No ViceX release with a vX.Y.Z tag was found.");
        var release = releases[0];
        var installed = _viceX.Installed();
        var targets = ViceXTargets().Where(t => installed.TryGetValue(t.Runner.Id, out var tag) && !SameTag(tag, release.Tag)).ToList();
        return Behind("ViceX", release.Tag, targets.Select(t => t.Runner.Title), async () =>
        {
            foreach (var target in targets)
            {
                var log = _runnerLogs.WriterFor(target.Runner.Id);
                var mods = await ViceXService.DownloadModsAsync(ApiHttp, release, log, CancellationToken.None);
                _viceX.InstallFor(target.Runner.Id, target.ModsFolder, mods, release.Tag, log);
            }
        });
    }

    private async Task<ModUpdate?> CheckX3GpsUpdate()
    {
        if (_x3Gps.Installed().Count == 0) return null;
        var releases = await X3GpsService.ListAsync(ApiHttp);
        if (releases.Count == 0) throw new InvalidOperationException("No x3GPS release with a vX.Y.Z tag was found.");
        var release = releases[0];
        var installed = _x3Gps.Installed();
        var targets = X3GpsTargets().Where(t => installed.TryGetValue(t.Runner.Id, out var tag) && !SameTag(tag, release.Tag)).ToList();
        return Behind("x3GPS", release.Tag, targets.Select(t => t.Runner.Title), async () =>
        {
            foreach (var target in targets)
            {
                var log = _runnerLogs.WriterFor(target.Runner.Id);
                var dll = await X3GpsService.DownloadDllAsync(ApiHttp, release, log, CancellationToken.None);
                _x3Gps.InstallFor(target.Runner.Id, target.ModsFolder, dll, release.Tag);
            }
        });
    }

    private async Task<ModUpdate?> CheckLeonidaUpdate()
    {
        if (InstalledLeonidaManifests().Count == 0) return null;
        using var http = ModHttpClient();
        var release = await LeonidaService.LatestAsync(http);
        var behind = InstalledLeonidaManifests().Where(m => !SameTag(m.Tag, release.Tag)).Select(m => m.RunnerId).ToHashSet();
        return Behind("Leonida Exchange", release.Tag, behind.Select(Models.BuiltInRunners.TitleFor), () =>
            LeonidaInstallAsync(LeonidaUsableRunners().Where(t => behind.Contains(t.Runner.Id)).ToList()));
    }

    private async Task<ModUpdate?> CheckPandaMartUpdate()
    {
        if (PandaMartInstalledRows().Count == 0) return null;
        var release = await PandaMartService.FetchLatestAsync();
        _pandaLatestTag = release.Tag;
        var rows = SameTag(_config.PandaMartInstalledTag, release.Tag) ? [] : PandaMartInstalledRows();
        return Behind("PandaMart", release.Tag, rows.Select(r => r.T.Runner.Title), async () =>
        {
            void Log(string line) => _runnerLogs.Get(Models.RunnerIds.Vodka).Write("PandaMart: " + line);
            foreach (var row in rows)
            {
                try { await PandaMartService.InstallToViseAsync(release, row.Dir, false, Log); }
                catch (PandaMartService.UnverifiedReleaseException) when (InstallUnchecked("PandaMart"))
                { await PandaMartService.InstallToViseAsync(release, row.Dir, true, Log); }
            }
            _config.PandaMartInstalledTag = release.Tag;
            _configService.Save(_config);
        });
    }

    private static bool InstallUnchecked(string mod) => LocBox.Show(
        $"This {mod} release has no SHA-256 list, so its download cannot be checked. Install it anyway?",
        mod, MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes;

    private async Task<ModUpdate?> CheckOberUpdate()
    {
        if (OberInstalledRows().Count == 0) return null;
        var tag = await OberLatestTagAsync() ?? throw new InvalidOperationException("no release was found.");
        _oberLatestTag = tag;
        var rows = OberInstalledRows().Where(r => !SameTag(r.Tag, tag)).ToList();
        return Behind("Ober Driver", tag, rows.Select(r => r.T.Runner.Title), async () =>
        {
            var scripts = await OberDownloadScriptsAsync(tag);
            foreach (var row in rows)
            {
                var target = Path.Combine(row.Dir, "scripts");
                OberCopyTree(scripts, target);
                File.WriteAllText(Path.Combine(target, OberMarker), tag + Environment.NewLine);
                _runnerLogs.Get(row.T.Runner.Id).Write($"[Ober Driver] updated to {tag}");
            }
        });
    }

    private async Task<ModUpdate?> CheckAuxViUpdate()
    {
        if (AuxViInstalledRows().Count == 0) return null;
        var tag = (await AuxViService.FetchLatestAsync(ApiHttp)).Tag;
        _auxViLatestTag = tag;
        var rows = AuxViInstalledRows().Where(r => AuxViService.Outdated(r.Dir, tag)).ToList();
        return Behind(AuxViCaption, tag, rows.Select(r => r.T.Runner.Title),
            () => AuxViInstallIntoAsync(rows.Select(r => (r.T, r.Dir)).ToList()));
    }

    private async Task<ModUpdate?> CheckModmeeUpdate()
    {
        List<(MenyooTarget Target, string Dir)> Installed() => MenyooWhere((_, dir) => IsModmeeInstalledIn(dir));
        if (Installed().Count == 0) return null;
        using var client = ModHttpClient();
        using var doc = JsonDocument.Parse(await client.GetStringAsync(ModmeeLatestApi));
        var (tag, url) = FindModmeeZip(doc.RootElement);
        if (url == null) throw new InvalidDataException("the newest release has no zip.");
        using var zip = new ZipArchive(new MemoryStream(await client.GetByteArrayAsync(url)));
        var latest = ZipSha(zip, "modmee.asi") ?? throw new InvalidDataException("the newest zip has no modmee.asi.");
        var rows = Installed().Where(r => ShaOf(Path.Combine(ModmeePluginsDir(r.Dir), "modmee.asi")) != latest).ToList();
        return Behind("Modmee Character Editor", tag, rows.Select(r => r.Target.Runner.Title), async () =>
        {
            using var download = ModHttpClient();
            foreach (var row in rows) await InstallModmeeFromUrlAsync(download, url, tag, row.Dir);
        });
    }

    private async Task<ModUpdate?> CheckRadioUpdate()
    {
        if (RadioInstalledRows().Count == 0) return null;
        if (!await RadioFetchLatestAsync()) throw new InvalidOperationException("the release could not be read.");
        var (tag, url) = (_radioLatestTag!, _radioLatestUrl!);
        var rows = RadioInstalledRows().Where(r => !SameTag(_config.RadioInstalled.GetValueOrDefault(r.T.Runner.Id), tag)).ToList();
        return Behind("Custom Radio with Vise Mod", tag, rows.Select(r => r.T.Runner.Title), async () =>
        {
            var package = await RadioDownloadAndUnpackAsync(tag, url);
            var commands = new List<string[]>();
            foreach (var (t, exeDir) in rows)
            {
                var args = new List<string> { "/install", t.Folder()! };
                if (File.Exists(Path.Combine(exeDir, "vise_core.dll"))) args.Add("/skipvise");
                commands.Add(args.ToArray());
                _config.RadioInstalled[t.Runner.Id] = tag;
            }
            _configService.Save(_config);
            RadioRun(package, commands, $"Update Custom Radio with Vise Mod to {tag}", "Running the Custom Radio with Vise Mod installer...");
            while (_radioBusy) await Task.Delay(500);
        });
    }

    /// <summary>
    /// The DLL mods that keep one tag for all runners. Each was installed into one runner at a time, so copies that
    /// differ from each other are behind too, even when the recorded tag is the newest.
    /// </summary>
    private static bool SharedTagBehind(string installedTag, string latest, IEnumerable<string> files) =>
        !SameTag(installedTag, latest) || files.Select(ShaOf).Distinct().Count() > 1;

    private async Task<ModUpdate?> CheckExitGameUpdate()
    {
        List<ExitGameTarget> Installed() => ExitGameTargets().Where(t => ExitGameService.DllInstalled(t.ModsFolder)).ToList();
        if (Installed().Count == 0) return null;
        var release = await ExitGameService.FetchLatestAsync();
        _exitGameLatestTag = release.Tag;
        var targets = SharedTagBehind(_config.ExitGameInstalledTag, release.Tag,
            Installed().Select(t => Path.Combine(t.ModsFolder, ExitGameService.DllName))) ? Installed() : [];
        return Behind("Exit Game", release.Tag, targets.Select(t => t.Runner.Title), async () =>
        {
            string dll;
            try { dll = await ExitGameService.PrepareAsync(release, allowUnverified: false); }
            catch (ExitGameService.UnverifiedReleaseException) when (InstallUnchecked("Exit Game"))
            { dll = await ExitGameService.PrepareAsync(release, allowUnverified: true); }
            foreach (var t in targets) ExitGameService.CopyDll(dll, t.ModsFolder);
            _config.ExitGameInstalledTag = release.Tag;
            _configService.Save(_config);
        });
    }

    private async Task<ModUpdate?> CheckSkipInputsUpdate()
    {
        List<SkipInputsTarget> Installed() => SkipInputsTargets().Where(t => SkipPlayerInputsService.DllInstalled(t.ModsFolder)).ToList();
        if (Installed().Count == 0) return null;
        var release = await SkipPlayerInputsService.FetchLatestAsync();
        _skipInputsLatestTag = release.Tag;
        var targets = SharedTagBehind(_config.SkipInputsInstalledTag, release.Tag,
            Installed().Select(t => Path.Combine(t.ModsFolder, SkipPlayerInputsService.DllName))) ? Installed() : [];
        return Behind("Skip Player Inputs", release.Tag, targets.Select(t => t.Runner.Title), async () =>
        {
            string dll;
            try { dll = await SkipPlayerInputsService.PrepareAsync(release, allowUnverified: false); }
            catch (SkipPlayerInputsService.UnverifiedReleaseException) when (InstallUnchecked("Skip Player Inputs"))
            { dll = await SkipPlayerInputsService.PrepareAsync(release, allowUnverified: true); }
            foreach (var t in targets) SkipPlayerInputsService.CopyDll(dll, t.ModsFolder);
            _config.SkipInputsInstalledTag = release.Tag;
            _configService.Save(_config);
        });
    }

    private async Task<ModUpdate?> CheckJfUpdate()
    {
        List<JfTarget> Installed() => JfTargets().Where(t => JfPcNativeControlsService.DllInstalled(t.ModsFolder)).ToList();
        if (Installed().Count == 0) return null;
        var release = await JfPcNativeControlsService.FetchLatestAsync();
        _jfLatestTag = release.Tag;
        var targets = SharedTagBehind(_config.JfPcInstalledTag, release.Tag,
            Installed().Select(t => Path.Combine(t.ModsFolder, "native_input.dll"))) ? Installed() : [];
        return Behind("JF PC Native Controls", release.Tag, targets.Select(t => t.Runner.Title), async () =>
        {
            string dll;
            try { dll = await JfPcNativeControlsService.PrepareAsync(release, allowUnverified: false); }
            catch (JfPcNativeControlsService.UnverifiedReleaseException) when (InstallUnchecked("JF PC Native Controls"))
            { dll = await JfPcNativeControlsService.PrepareAsync(release, allowUnverified: true); }
            foreach (var t in targets)
            {
                JfPcNativeControlsService.CopyDll(dll, t.ModsFolder);
                if (t.UsesEnv) JfPcNativeControlsService.ApplyEnv(t.RunnerFolder);
            }
            _config.JfPcInstalledTag = release.Tag;
            _configService.Save(_config);
        });
    }

    private async Task<ModUpdate?> CheckVarIableUpdate()
    {
        List<(MenyooTarget Target, string Mods)> Installed() => MenyooTargets()
            .Select(t => (Target: t, Mods: ModsDirFor(t.Runner.Id)))
            .Where(r => r.Mods != null && IsVarIableIn(r.Mods)).Select(r => (r.Target, r.Mods!)).ToList();
        if (Installed().Count == 0) return null;
        using var client = ModHttpClient();
        var json = await client.GetStringAsync(VarIableLatestApi);
        using var doc = JsonDocument.Parse(json);
        var tag = TagOfRelease(doc.RootElement);
        var url = FindAssetUrl(doc.RootElement, n => n.Equals(VarIableDll, StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidDataException($"the newest release has no {VarIableDll}.");
        var published = DownloadCheck.PublishedHashes(json, VarIableDll);
        if (published.Length == 0)
            published = [Convert.ToHexString(SHA256.HashData(await client.GetByteArrayAsync(url)))];
        var rows = Installed().Where(r => !published.Contains(ShaOf(Path.Combine(r.Mods, VarIableDll)), StringComparer.OrdinalIgnoreCase)).ToList();
        return Behind("VarIable Weather Everywhere", tag, rows.Select(r => r.Target.Runner.Title), async () =>
        {
            using var release = JsonDocument.Parse(json);
            foreach (var row in rows) await InstallVarIableAsync(release.RootElement, row.Mods);
        });
    }

    private async Task<ModUpdate?> CheckTrueKeysUpdate()
    {
        if (TrueKeysGameFolder() is not { } dir || !TrueKeysInstalledIn(dir)) return null;
        var release = await TrueKeysService.FetchLatestAsync();
        _trueKeysLatestTag = release.Tag;
        return Behind("Truekeys for Vodka", release.Tag,
            SameTag(_config.TrueKeysInstalledTag, release.Tag) ? [] : [dir], () => TrueKeysRunAsync(install: true));
    }

    private async Task<ModUpdate?> CheckVimpUpdate()
    {
        if (VimpInstalledRunners().Count == 0 || VimpInstalledVersion() is not { } version) return null;
        var channel = version.Contains('-') ? "staging" : "stable";
        var releases = await VimpReleasesAsync();
        if (NewestVimp(releases, channel) is not { } newest) return null;
        var tag = TagOfRelease(newest);
        var rows = CompareVimpVersions(tag, version) > 0 ? VimpInstalledRunners() : [];
        return Behind("VI:MP", tag, rows.Select(r => r.Target.Runner.Title), async () =>
        {
            if (VimpExe() is not { } exe) throw new InvalidOperationException("vimp.exe is missing.");
            var (code, output) = await RunVimpAsync(exe, TimeSpan.FromMinutes(10), "update", "--to", channel);
            if (code != 0) throw new InvalidOperationException(LastLines(output, 2));
            foreach (var (target, exeDir) in rows) await InstallVimpClientAsync(target, exeDir);
        });
    }
}
