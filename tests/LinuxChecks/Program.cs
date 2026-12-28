// SPDX-License-Identifier: GPL-2.0-only
// What behaves differently on Linux. Run on Linux: dotnet run --project tests/LinuxChecks
// An argument names a downloaded get-runtimes.ps1 of Vodka, to check that today's script can still be read.
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using AmericasLauncher.Services;

if (!OperatingSystem.IsLinux()) { Console.WriteLine("These checks are for Linux."); return; }

void Check(bool ok, string what) { if (!ok) throw new Exception("Failed: " + what); Console.WriteLine("PASS " + what); }

{
    var registry = new AmericasLauncher.Models.RunnerRegistry([new() { Id = "sandbar" }, new() { Id = "vodka" }, new() { Id = "vodka-continued" }, new() { Id = "darner" }]);
    string[] gone = ["vodka-rdna", "lmb", "coroq", "tequila", "sandbar"];
    var listed = registry.Cards.Concat(registry.LaunchGameCards).Concat(registry.OtherRunnerCards([]))
        .Concat(registry.QuickPlayCards).Concat(registry.SteamCards([])).Select(card => card.RunnerId).ToList();
    Check(!listed.Intersect(gone, StringComparer.OrdinalIgnoreCase).Any() && gone.All(id => registry.FindCard(id) == null),
        "runners that do not run on Linux are not offered");
    Check(new[] { "vodka", "vodka-continued", "pengvin", "darner" }.All(id => registry.FindCard(id) != null), "the other runners still are");
    Check(AmericasLauncher.Models.RunnerRegistry.WithoutUnoffered("Works with: Vodka, Vodka-RDNA, Larp More Better, Larp-AMD, Tequila.")
        == "Works with: Vodka, Larp-AMD.", "a Works with line leaves them out");
    AmericasLauncher.Services.Localizer.SetLanguage("de");
    Check(AmericasLauncher.Services.Localizer.T("Works with: Darner, Larpcity (Community), Larp-AMD, Vodka, VIctory - Bogdy")
        .StartsWith("Funktioniert mit: Darner", StringComparison.Ordinal), "a shortened Works with line is still translated");
    AmericasLauncher.Services.Localizer.SetLanguage("en");
}
async Task<bool> Refused(Func<Task> action)
{
    try { await action(); return false; }
    catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException) { return true; }
}

var root = Directory.CreateTempSubdirectory("linux-checks-").FullName;
var oldHome = Environment.GetEnvironmentVariable("HOME");
try
{
    // ---- Vodka Runtime: the script's table is followed, and only hash-matching files are kept ----
    var dll = Encoding.UTF8.GetBytes("a runtime");
    var hash = Convert.ToHexString(SHA256.HashData(dll));
    var script = Path.Combine(root, "get-runtimes.ps1");
    File.WriteAllText(script, $$"""
        $base = 'https://example.invalid/sdk'
        $runtimes = @{
            One = @{
                Label = 'One 1.0'
                Folder = 'one'
                Base = "$base/bin"
                Files = @(
                    (New-RuntimeFile 'one.dll' '{{hash}}' 'x64/one.dll')
                )
            }
        }
        """.Replace("\r", ""));
    var asked = new List<string>();
    var served = dll;
    VodkaRuntimeDownload.Fetch = (url, path, _) => { asked.Add(url); File.WriteAllBytes(path, served); return Task.CompletedTask; };
    var out1 = Path.Combine(root, "out");
    await VodkaRuntimeDownload.DownloadAsync(script, ["one"], out1, _ => { });
    Check(asked is ["https://example.invalid/sdk/bin/x64/one.dll"] && File.ReadAllBytes(Path.Combine(out1, "one", "one.dll")).SequenceEqual(dll),
        "a matching runtime file is put in place");
    await VodkaRuntimeDownload.DownloadAsync(script, ["one"], out1, _ => { });
    Check(asked.Count == 1, "a verified file is not downloaded again");
    served = Encoding.UTF8.GetBytes("tampered");
    var out2 = Path.Combine(root, "out2");
    Check(await Refused(() => VodkaRuntimeDownload.DownloadAsync(script, ["one"], out2, _ => { }))
          && !File.Exists(Path.Combine(out2, "one", "one.dll")), "a file with another hash is refused");
    File.WriteAllText(script, File.ReadAllText(script).Replace("'one.dll'", "'../one.dll'"));
    Check(await Refused(() => VodkaRuntimeDownload.DownloadAsync(script, ["one"], out2, _ => { })), "a script writing outside its folder is refused");
    if (args.Length > 0)
    {
        var real = VodkaRuntimeDownload.Parse(File.ReadAllText(args[0]));
        Check(new[] { "D3D12", "SDL3", "DLSS", "DLSSRR", "DLSSINT8", "Streamline", "MFG", "FSR", "XeSS" }.All(real.ContainsKey),
            "today's get-runtimes.ps1 is read: " + string.Join(", ", real.Values.Select(c => $"{c.Key} {c.Files.Count}")));
    }

    // ---- Permissions survive unpacking and moving ----
    var archive = Path.Combine(root, "package.zip");
    using (var zip = ZipFile.Open(archive, ZipArchiveMode.Create))
    {
        var run = zip.CreateEntry("Larp/linux/run.sh");
        run.ExternalAttributes = Convert.ToInt32("100755", 8) << 16;
        using (var w = new StreamWriter(run.Open())) w.Write("#!/bin/sh\n");
        using (var w = new StreamWriter(zip.CreateEntry("Larp/bin/larp.exe").Open())) w.Write("exe");
    }
    var target = Path.Combine(root, "cnf");
    RunnerPackage.Install(archive, target, "bin/larp.exe", _ => false);
    var runSh = Path.Combine(target, "linux", "run.sh");
    Check((File.GetUnixFileMode(runSh) & UnixFileMode.UserExecute) != 0, "a script in a package stays executable");

    var pack = Path.Combine(target, "bin", "pack");
    File.WriteAllText(pack, "read only");
    new FileInfo(pack).IsReadOnly = true;
    var moved = Path.Combine(root, "moved");
    FolderTransfer.CopyThenRemove(target, moved, new Progress<(long, long)>(), FolderTransfer.Measure(target));
    Check(!Directory.Exists(target) && File.Exists(Path.Combine(moved, "bin", "pack"))
          && (File.GetUnixFileMode(Path.Combine(moved, "linux", "run.sh")) & UnixFileMode.UserExecute) != 0,
        "a copied folder keeps permissions and the original is removed");

    // /home -> var/home (Bazzite, Silverblue): a link above the folder is normal; the folder itself must be real.
    var real2 = Directory.CreateDirectory(Path.Combine(root, "var", "home", "games")).FullName;
    Directory.CreateSymbolicLink(Path.Combine(root, "home"), Path.Combine(root, "var", "home"));
    var viaLink = Path.Combine(root, "home", "games", "runner");
    RunnerPackage.Install(archive, viaLink, "bin/larp.exe", _ => false);
    Check(File.Exists(Path.Combine(real2, "runner", "bin", "larp.exe")), "installs below a linked parent folder");
    Directory.CreateSymbolicLink(Path.Combine(root, "linked"), real2);
    Check(await Refused(() => Task.Run(() => FolderTransfer.Move(Path.Combine(root, "linked"), Path.Combine(root, "elsewhere"),
        new Progress<(long, long)>(), 0))), "a linked folder itself is not moved");
    var relocatedTarget = Directory.CreateDirectory(Path.Combine(root, "external-drive", "runner")).FullName;
    var relocatedLink = Path.Combine(root, "runners", "relocated");
    Directory.CreateDirectory(Path.GetDirectoryName(relocatedLink)!);
    Directory.CreateSymbolicLink(relocatedLink, relocatedTarget);
    RunnerPackage.Install(archive, relocatedLink, "bin/larp.exe", _ => false);
    Check(File.Exists(Path.Combine(relocatedTarget, "bin", "larp.exe")), "installs into a relocated (symlinked) runner folder");
    var xwinCmd = Tools.BuildCommand("cargo build --release --locked -p kovak --target x86_64-pc-windows-msvc");
    Check(xwinCmd.Contains("cargo xwin build") && xwinCmd.Split("--target").Length == 2,
        "cargo-xwin build command does not duplicate --target");

    // ---- Finding the game, runners and Steam libraries ----
    var home = Directory.CreateDirectory(Path.Combine(root, "user")).FullName;
    Environment.SetEnvironmentVariable("HOME", home);
    var library = Directory.CreateDirectory(Path.Combine(root, "drive", "SteamLibrary", "steamapps", "common")).FullName;
    var steamapps = Directory.CreateDirectory(Path.Combine(home, ".local", "share", "Steam", "steamapps")).FullName;
    File.WriteAllText(Path.Combine(steamapps, "libraryfolders.vdf"),
        "\"libraryfolders\"\n{\n\t\"0\"\n\t{\n\t\t\"path\"\t\t\"" + Path.Combine(root, "drive", "SteamLibrary") + "\"\n\t}\n}\n");
    Check(InstallFinder.DefaultRoots() is var roots && roots.Contains(library) && !roots.Contains("/"),
        "Steam libraries are searched, the whole system is not");
    var checkout = Path.Combine(root, "checkout");
    var built = Directory.CreateDirectory(Path.Combine(checkout, "target", "x86_64-pc-windows-msvc", "release")).FullName;
    File.WriteAllText(Path.Combine(built, "vodka.exe"), "");
    Check(new InstallFinder([("vodka", "vodka.exe")]).Identify(checkout, new Dictionary<string, string>()) is [{ RunnerId: "vodka" } found] && found.Folder == checkout,
        "a source build made on Linux is found");

    // ---- A log for someone else names no home folder ----
    var preview = LogExport.Preview($"{home}/Games/x.exe Z:{home.Replace('/', '\\')}\\y.log /home/somebody/z /var/home/other/w",
        "", "", home);
    Check(!preview.Contains(home) && !preview.Contains("somebody") && !preview.Contains("other/") && !preview.Contains(home.Replace('/', '\\')),
        "Linux and Proton home paths are hidden");

    // ---- Advice for Linux ----
    var run1 = new RunDiagnosis(null);
    run1.Watch("memory allocation of 4096 bytes failed");
    Check(run1.Finish(1) is { } problem && !problem.Fix.Contains("Windows") && problem.Fix.Contains("swap"), "Linux advice for running out of memory");

    // ---- Mod installers (the Windows releases' batch files, done natively) ----
    string Dir(string name) => Directory.CreateDirectory(Path.Combine(root, name)).FullName;
    void Put(string path, string text = "new")
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text);
    }
    var kero = Dir("kerosene-zip");
    Put($"{kero}/bin/xinput1_4.dll");
    Put($"{kero}/mods/Kerosene.asi");
    Put($"{kero}/mods/ViceHook.dll");
    var larp = Dir("larp");
    Put($"{larp}/bin/XInput1_4.dll", "other");
    Put($"{larp}/mods/Kerosene/settings.ini", "mine");
    ModInstallers.Kerosene(kero, new($"{larp}/mods", $"{larp}/bin"));
    Check(File.ReadAllText($"{larp}/bin/XInput1_4.dll") == "new" && !File.Exists($"{larp}/bin/xinput1_4.dll"),
        "Kerosene's loader replaces a file of the same name in another case");
    Check(Directory.GetFiles($"{larp}/Kerosene-backup", "xinput1_4.dll", SearchOption.AllDirectories) is [var kept] &&
        File.ReadAllText(kept) == "other" && File.ReadAllText($"{larp}/mods/Kerosene/settings.ini") == "mine",
        "Kerosene saves what it replaces and keeps the settings");

    var darner = Dir("darner");
    Put($"{darner}/darner-settings.txt", "FPS=60\nDARNER_MODS=0\n");
    ModInstallers.EnableDarnerMods(darner);
    Check(File.ReadAllLines($"{darner}/darner-settings.txt") is ["FPS=60", "DARNER_MODS=1"], "darner's mods folder is turned on");

    var menyoo = Dir("menyoo-zip");
    Put($"{menyoo}/dxgi.dll", "menyoo");
    Put($"{menyoo}/config/menyooConfig.example.ini", "default");
    Put($"{menyoo}/config/rvas.json", "table2");
    var exeDir = Dir("menyoo-runner");
    Put($"{exeDir}/menyooStuff/menyooConfig.ini", "mine");
    Put($"{exeDir}/menyooStuff/rvas.json", "table1");
    Check(ModInstallers.Menyoo(menyoo, exeDir, "both", "v1") == "dxgi.dll" &&
        File.ReadAllText($"{exeDir}/menyooStuff/menyooConfig.ini") == "mine" &&
        File.ReadAllText($"{exeDir}/menyooStuff/rvas.json") == "table2", "Menyoo keeps the player's settings and updates the address table");
    Check(ModInstallers.RemoveMenyoo(exeDir) && !File.Exists($"{exeDir}/dxgi.dll") && Directory.Exists($"{exeDir}/menyooStuff") &&
        !ModInstallers.RemoveMenyoo(exeDir), "Menyoo is removed, its folder stays");
    Put($"{exeDir}/dxgi.dll", "optiscaler");
    Check(ModInstallers.Menyoo(menyoo, exeDir, "both", "v1") == "version.dll" && File.ReadAllText($"{exeDir}/dxgi.dll") == "optiscaler",
        "another mod's dxgi.dll is left alone");

    var vise = Dir("vise-zip");
    Put($"{vise}/xinput1_4.dll", "vise");
    Put($"{vise}/vise_core.dll");
    Put($"{vise}/vise.ini", "[vise]\nenable_overlay = false\n");
    Put($"{vise}/Install-VISE.cmd");
    var runner = Dir("vise-runner");
    Put($"{runner}/xinput1_4.dll", "weather");
    ModInstallers.Vise(vise, runner);
    Check(File.ReadAllText($"{runner}/xinput1_4.dll.pre-vise.bak") == "weather" && !File.Exists($"{runner}/Install-VISE.cmd"),
        "VISE saves another loader first and copies only its runtime");
    ModInstallers.EnableViseOverlay(runner);
    ModInstallers.Vise(vise, runner);
    Check(File.ReadAllText($"{runner}/vise.ini").Contains("enable_overlay = true"), "a VISE update keeps vise.ini");

    var radio = Dir("radio-zip");
    Put($"{radio}/plugins/gta6-custom-radio.asi");
    Put($"{radio}/plugins/gta6-custom-radio/radio.ini", "default");
    Put($"{runner}/plugins/gta6-custom-radio/radio.ini", "mine");
    ModInstallers.Radio(radio, runner, "v2");
    Check(File.Exists($"{runner}/plugins/gta6-custom-radio.asi") && File.ReadAllText($"{runner}/plugins/gta6-custom-radio/radio.ini") == "mine",
        "the radio keeps the player's settings");
    Check(ModInstallers.RemoveRadio(runner) && Directory.Exists($"{runner}/plugins/gta6-custom-radio"), "the radio is removed, its folder stays");
    Check(await Refused(() => Task.Run(() => ModInstallers.Under(runner, "../x"))), "a path out of the folder is refused");

    // ---- Wine takes the loaders beside the exe ----
    var start = new System.Diagnostics.ProcessStartInfo("x");
    start.Environment["WINEDLLOVERRIDES"] = "d3dcompiler_47=n";
    Proton.UseLocalLoaders(start, runner);
    Check(start.Environment["WINEDLLOVERRIDES"] == "d3dcompiler_47=n;xinput1_4=n,b", "the loader beside the exe is native for Wine");

    // ---- Proton gets the runner as a Windows path, or its output never reaches the log ----
    var runStart = new System.Diagnostics.ProcessStartInfo("x");
    runStart.Environment.Remove("STEAM_COMPAT_INSTALL_PATH");
    Check(Proton.AsWindowsProgram(runStart, "/games/My Runner/larp.exe") == "Z:\\games\\My Runner\\larp.exe"
        && runStart.Environment["STEAM_COMPAT_INSTALL_PATH"] == "/games/My Runner",
        "a runner is started by its Windows path, with its folder shared");

    // ---- Performance report from a MangoHud log ----
    var log = Path.Combine(root, "larp.csv");
    File.WriteAllText(log, "os,cpu,gpu,ram,kernel,driver,cpuscheduler\nArch,x,y,1,6,1,none\n" +
        "fps,frametime,cpu_load,elapsed\n100,10,5,1\n50,20,5,2\n100,10,5,3\n4");
    var report = FrameReport.ReadFile(log);
    Check(report.Intervals == 3 && Math.Abs(report.AverageFps - 75) < 0.01 && report.MaxMs == 20, "a MangoHud log gives a report");

    // ---- The runtime list is written with Windows separators ----
    Check(RuntimeCheck.Manifest().Values.SelectMany(set => set.Files).All(f => !f.Path.Contains('\\')), "runtime paths use Linux separators");

    // ---- Vodka's recommended runtime folders are found, and given to Proton as Windows paths ----
    var runtimes = Directory.CreateDirectory(Path.Combine(root, "vodka build", "release")).FullName;
    Directory.CreateDirectory(Path.Combine(runtimes, "dlss"));
    var vodka = new AmericasLauncher.Models.RunnerProfile { Id = "vodka" };
    Check(LaunchService.ResolvePresetValue(vodka, @"{sourceDir}\dlss", runtimes, runtimes) == Proton.WinPath(Path.Combine(runtimes, "dlss"))
        && LaunchService.ResolvePresetValue(vodka, @"{sourceDir}\fsr", runtimes, runtimes) == null,
        "a runtime folder beside the runner is passed on, a missing one is left unset");

    // ---- A custom runner that takes --console has the console picker (issue 68) ----
    var custom = AmericasLauncher.Models.RunnerRegistry.GetProfileDefinition(new() { Id = "custom", LaunchArgs = "run \"{gameExe}\" --execute" });
    var plain = AmericasLauncher.Models.RunnerRegistry.GetProfileDefinition(new() { Id = "custom2", LaunchArgs = "\"{gameExe}\"" });
    Check(custom.Supports(AmericasLauncher.Models.RunnerCapability.ConsolePicker)
        && !plain.Supports(AmericasLauncher.Models.RunnerCapability.ConsolePicker), "a custom runner that takes --console can choose Series S or X");
    var customRunner = new AmericasLauncher.Models.RunnerProfile { Id = "custom", LaunchArgs = "run \"{gameExe}\" --execute" };
    var chosenByHand = LaunchService.CommandLine(customRunner, new() { ExtraArgs = "--console series-s" }, root, "game.exe", "x", out _);
    Check(chosenByHand.Split("--console").Length == 2 && chosenByHand.EndsWith("--console series-s", StringComparison.Ordinal)
        && LaunchService.CommandLine(customRunner, new(), root, "game.exe", "x", out _).EndsWith("--console series-x", StringComparison.Ordinal),
        "a --console in the launch options is not given twice");

    // ---- The controller is a pad, not any joystick device (issue 62) ----
    // The numbers are real devices: a keyboard's 2.4G receiver, a keyd virtual pointer, an absolute pointer,
    // and a pad at rest.
    Check(!GamepadService.WorksAsAPad(4, 82, -32767, -32767, 0, 0), "a keyboard dongle with parked axes is not a pad");
    Check(!GamepadService.WorksAsAPad(2, 8, -32767, -32767, 0, 0), "a virtual pointer with parked axes is not a pad");
    Check(!GamepadService.WorksAsAPad(2, 1, 16042, 11588, 0, 0), "an absolute pointer is not a pad");
    Check(!GamepadService.WorksAsAPad(2, 4, 0, 0, 0, 0), "a device without the pad's buttons is not a pad");
    Check(GamepadService.WorksAsAPad(6, 16, -120, 90, 0, 0), "a pad at rest passes");
    Check(GamepadService.WorksAsAPad(8, 16, -120, 90, -1, 1), "a pad with a d-pad at rest passes");
    Check(!GamepadService.WorksAsAPad(8, 16, 0, 0, -32767, 0), "a parked d-pad axis does not pass");

    // ---- Saves chosen in the list ----
    var saves = Directory.CreateDirectory(Path.Combine(root, "saves")).FullName;
    var save = Path.Combine(saves, "saves.test.zip");
    File.WriteAllText(save, "zip");
    var url = new Uri(save).AbsoluteUri;
    var chosen = LocalSaveArchive.Inspect(saves, url);
    File.WriteAllText(save, "changed");
    Check(chosen != null && await Refused(() => Task.Run(() => LocalSaveArchive.Delete(saves, url, chosen))), "a changed save is not deleted");
    LocalSaveArchive.Delete(saves, url, LocalSaveArchive.Inspect(saves, url));
    Check(!File.Exists(save), "the chosen save is deleted");

    // ---- PengVIn: the installed build is read from the folder its own installer keeps ----
    var oldData = Environment.GetEnvironmentVariable("XDG_DATA_HOME");
    Environment.SetEnvironmentVariable("XDG_DATA_HOME", Path.Combine(root, "data"));
    try
    {
        Check(!PengVInService.IsInstalled && PengVInService.InstalledCommit() == "", "PengVIn is not installed in an empty home");
        Check(await PengVInService.CheckAsync(refresh: false, _ => { }) == UpdateStatus.NotInstalled, "nothing to check before installing");

        // The source folder holds the installed build's install.sh, which prints the newest release with --check.
        // A tree stands in for the release commit here: git show reads a file from either.
        var source = Path.Combine(PengVInService.DataDir, "src");
        Directory.CreateDirectory(source);
        var latest = new string('a', 40);
        File.WriteAllText(Path.Combine(source, "install.sh"), $"[[ $1 == --check ]] && echo {latest}\n");
        async Task<string> Git(string arguments) =>
            (await ProcessRunner.RunAndCaptureAsync("git", arguments, source)).Trim();
        await Git("init -q");
        await Git("add install.sh");
        var commit = (await Git("write-tree"))[..12];

        var build = Path.Combine(PengVInService.DataDir, "versions", commit + "-check");
        Directory.CreateDirectory(build);
        File.WriteAllText(Path.Combine(build, "pengvin"), "#!/bin/sh\n");
        File.WriteAllText(Path.Combine(build, "channel"), "main " + latest + "\n");
        Directory.CreateSymbolicLink(Path.Combine(PengVInService.DataDir, "current"), build);

        Check(PengVInService.IsInstalled && PengVInService.InstalledCommit() == commit && !PengVInService.Unstable,
            "PengVIn's installed build and channel are read through the current link");
        Check(await PengVInService.CheckAsync(refresh: false, _ => { }) == UpdateStatus.UpdateAvailable, "a newer PengVIn release is offered");

        var game = Path.Combine(root, "game");
        Directory.CreateDirectory(game);
        File.WriteAllText(Path.Combine(game, "game_scarlett_master.exe"), "");
        Check(PengVInService.GameFolderProblem(game)?.Contains("shaders.rpf") == true, "a game folder without shaders.rpf is explained");
        File.WriteAllText(Path.Combine(game, "shaders.rpf"), "");
        Check(PengVInService.GameFolderProblem(game) == null, "a complete game folder is accepted");

        // Uninstall takes the program only: the same folder holds the player's saves and mods.
        var pengSave = Path.Combine(PengVInService.DataDir, "saves", "slot1");
        var mod = Path.Combine(PengVInService.DataDir, "mods", "trainer.so");
        foreach (var file in new[] { pengSave, mod, Path.Combine(LinuxDesktop.MenuFolder, "pengvin.desktop") })
        {
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllText(file, "mine");
        }
        PengVInService.Uninstall();
        Check(!PengVInService.IsInstalled && !Directory.Exists(source) && !Directory.Exists(build)
            && !File.Exists(Path.Combine(LinuxDesktop.MenuFolder, "pengvin.desktop")), "PengVIn's program and menu entry are uninstalled");
        Check(File.Exists(pengSave) && File.Exists(mod), "uninstalling PengVIn keeps saves and mods");

        // ---- The launcher's own menu entry, shortcuts and uninstall ----
        var exe = Path.Combine(root, "AmericasLauncher-v9-linux-x64", "AmericasLauncher");
        Directory.CreateDirectory(Path.GetDirectoryName(exe)!);
        File.WriteAllText(exe, "");
        var shipped = Path.Combine(Path.GetDirectoryName(exe)!, "Data", "runners.json");
        Directory.CreateDirectory(Path.GetDirectoryName(shipped)!);
        File.WriteAllText(shipped, "{}");
        Check(LinuxDesktop.Quote("/a b/$x") == "\"/a b/\\\\$x\"", "a program path is quoted as desktop entries require");
        LinuxDesktop.AddToMenu(exe);
        Check(LinuxDesktop.InMenu(exe) && !LinuxDesktop.InMenu(exe + "x"), "a menu entry belongs to the launcher it starts");
        File.Move(exe, exe + "-moved");
        LinuxDesktop.RepairMenuEntry(exe + "-moved");
        Check(LinuxDesktop.InMenu(exe + "-moved"), "a moved launcher repairs its menu entry");
        File.Move(exe + "-moved", exe);
        LinuxDesktop.RepairMenuEntry(exe);

        var shortcut = Path.Combine(LinuxDesktop.DesktopFolder, "Game - (PengVIn).desktop");
        LinuxDesktop.Write(shortcut, "Game - (PengVIn)", "test", exe, "--play pengvin", "icon");
        var foreign = Path.Combine(LinuxDesktop.DesktopFolder, "other.desktop");
        File.WriteAllText(foreign, "[Desktop Entry]\nTryExec=" + exe + "\n");
        Check(LinuxDesktop.EntriesFor(exe).Count == 2 && File.ReadAllLines(shortcut).Contains($"Exec=\"{exe}\" --play pengvin"),
            "the launcher finds the entries it wrote, and only those");

        var data = Path.Combine(root, "launcherdata");
        var outside = Path.Combine(root, "outside");
        Directory.CreateDirectory(Path.Combine(data, "prefix", "dosdevices"));
        Directory.CreateDirectory(outside);
        File.WriteAllText(Path.Combine(outside, "precious"), "keep");
        Check(LinuxDesktop.DataProblem(data) != null, "a folder without config.json is not deleted as launcher data");
        File.WriteAllText(Path.Combine(data, "config.json"), "{}");
        Check(LinuxDesktop.DataProblem(data, Path.Combine(data, "game"))?.Contains("game") == true, "data holding the game is kept");
        Check(LinuxDesktop.DataProblem(data, game, null) == null, "ordinary launcher data can be deleted");
        // A Proton prefix links the whole disk as drive Z:.
        Directory.CreateSymbolicLink(Path.Combine(data, "prefix", "dosdevices", "z:"), outside);

        LinuxDesktop.Uninstall(exe, exe, data, unpacked: true);
        Check(!Directory.Exists(data) && File.Exists(Path.Combine(outside, "precious")), "uninstall removes links without following them");
        Check(!File.Exists(exe) && !Directory.Exists(Path.GetDirectoryName(exe)) && !File.Exists(LinuxDesktop.MenuEntry)
            && !File.Exists(shortcut) && File.Exists(foreign), "uninstall removes the launcher and its entries, nothing else");
    }
    finally { Environment.SetEnvironmentVariable("XDG_DATA_HOME", oldData); }
}
finally
{
    Environment.SetEnvironmentVariable("HOME", oldHome);
    Directory.Delete(root, recursive: true);
}
