// SPDX-License-Identifier: GPL-2.0-only
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AmericasLauncher.Models;

/// <summary>The startup check only needs to remember the notice. Always fetch fresh download details.</summary>
public sealed record LauncherCheck(DateTimeOffset CheckedAt, string Version, bool UpdateAvailable, string? LatestVersion = null)
{
    public bool CanReuse(DateTimeOffset now, string version, bool autoUpdate) =>
        Version == version && now >= CheckedAt && now - CheckedAt < TimeSpan.FromHours(10)
        && !(UpdateAvailable && autoUpdate);
}

public sealed class AppConfig
{
    // Startup may save migrated settings before the user edits anything. Keep
    // fields written by other launcher versions when rewriting the file.
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalSettings { get; set; }

    /// <summary>Darner page: the folder darner.exe was downloaded to (next to the game files and exe).</summary>
    public string DarnerFolder { get; set; } = "";

    /// <summary>Set once the Vodka runtime window has been shown after the first release install.</summary>
    public bool VodkaRuntimePromptShown { get; set; }

    /// <summary>Set once the old %LOCALAPPDATA%\larp folder has been moved into the Vodka folder.</summary>
    public bool VodkaLegacyFolderMoved { get; set; }

    /// <summary>Set once the one-time notice about the removed mods has been shown after the first release install.</summary>
    public bool VodkaReleaseNoticeShown { get; set; }

    /// <summary>FoxHound: the release tag of the FoxHound zip that was unpacked.</summary>
    public string FoxHoundTag { get; set; } = "";
    public string ReVIctoryTag { get; set; } = "";
    public string CnfTag { get; set; } = "";
    public string CnfCommunityTag { get; set; } = "";
    public LarpCityHdr? CommunityHdr { get; set; }
    public string CnfAmdTag { get; set; } = "";
    /// <summary>Linux: the installed Community CNF-Larp is its Linux build (Play runs its linux/run.sh).</summary>
    public bool CnfCommunityLinux { get; set; }

    /// <summary>Linux: the LarpCity platform was moved from the Windows default to the Linux build, once.</summary>
    public bool CnfLinuxPlatformSet { get; set; }

    /// <summary>Linux: start games with the MangoHud overlay.</summary>
    public bool MangoHud { get; set; }
    public string CnfGimzzyTag { get; set; } = "";
    /// <summary>
    /// IDs of CNF runners whose configure was started and did not finish. Their files are
    /// in place, but the runner is not set up: Quick Play runs configure again before it calls the setup completed.
    /// </summary>
    public List<string> CnfConfigurePending { get; set; } = new();
    /// <summary>The community fix (larpcity/larp) applied to CNF's larp.exe; empty when none. Cleared when the normal runner is installed.</summary>
    public string CnfFixTag { get; set; } = "";
    /// <summary>The CNF-Larp folder the user chose or moved it to; empty = %LOCALAPPDATA%\CNF-Larp.</summary>
    public string CnfFolder { get; set; } = "";
    /// <summary>The Larpcity (Community CNF-Larp) folder the user chose or moved it to; empty = %LOCALAPPDATA%\CNF-Larp-Community.</summary>
    public string CnfCommunityFolder { get; set; } = "";
    /// <summary>The Larp-AMD folder the user chose or moved it to; empty = %LOCALAPPDATA%\CNF-Larp-AMD.</summary>
    public string CnfAmdFolder { get; set; } = "";
    /// <summary>Runner ID of the last CNF panel opened, empty until a panel is selected.</summary>
    public string CnfSelected { get; set; } = "";

    /// <summary>Sidebar shown as an icon rail instead of the full menu.</summary>
    public bool SidebarCollapsed { get; set; }
    /// <summary>"New" tags the player has already opened (MainWindow.NewTags.cs).</summary>
    public List<string> SeenNewTags { get; set; } = new();

    /// <summary>Sidebar: the runner pages under Launch are folded away.</summary>
    public bool LaunchMenuCollapsed { get; set; }
    public string ReVIctoryFolder { get; set; } = "";

    /// <summary>The folder MiniXS lives in (a minixs folder inside it). Empty = %LocalAppData%.</summary>
    public string MiniXsFolder { get; set; } = "";

    /// <summary>A MiniXS folder the player already had. Empty: the launcher's own.</summary>
    public string MiniXsLinkedDir { get; set; } = "";

    /// <summary>Runners the player already had: runner id to its exe.</summary>
    public Dictionary<string, string> LinkedRunners { get; set; } = new();
    public string FoxHoundFolder { get; set; } = "";
    // A player can explicitly adopt an existing copy even in a launcher's default folder.
    public List<string> PlayerRunnerFolders { get; set; } = new();
    // Older configs did not distinguish downloads from manually supplied executables.
    public string LauncherInstalledDarnerExe { get; set; } = "";
    public string LauncherInstalledReVIctoryExe { get; set; } = "";

    /// <summary>Darner page: the release tag of the darner.exe that was downloaded.</summary>
    public string DarnerTag { get; set; } = "";



    /// <summary>Custom Runner id -> the name the user gave it (Launch page, pencil on the card).</summary>
    public Dictionary<string, string> CustomRunnerNames { get; set; } = new();

    /// <summary>The Custom Runner slot ids ("custom", "custom2", "custom3") shown on the Launch page, in the order they were added.</summary>
    public List<string> AddedCustomRunners { get; set; } = new();

    /// <summary>Runner ids starred on the Launch page. Starred runners are listed first.</summary>
    public List<string> FavoriteRunnerIds { get; set; } = new();

    /// <summary>Home > Quick Play: the runner of the finished setup ("" = no setup).</summary>
    public string OneClickRunnerId { get; set; } = "";

    /// <summary>Mods > Servers: runner ID used by Join.</summary>
    public string VimpRunner { get; set; } = "";
    /// <summary>Mods > Servers: the name over the player's head on VI:MP servers ("" = VI:MP's own default).</summary>
    public string VimpPlayerName { get; set; } = "";

    public string GameFolder { get; set; } = "";
    public string GameExe { get; set; } = "";

    /// <summary>The first-start search found the game and the player answered: it does not run by itself again.</summary>
    public bool GameSearchDone { get; set; }
    public string SelectedRunnerId { get; set; } = RunnerIds.Darner;
    /// <summary>Apply each runner's recommended settings when it starts (your own Launch Options win over them).</summary>
    public bool UseRecommended { get; set; } = true;
    public bool AutoUpdate { get; set; } = false;
    public bool LimitStartupChecks { get; set; }
    public LauncherCheck? LastLauncherCheck { get; set; }

    /// <summary>Show "Playing Americas Launcher" as Discord Rich Presence while the launcher is running.</summary>
    public bool DiscordRpcEnabled { get; set; } = true;
    /// <summary>Show the active build name ("Build: ...") in Discord Rich Presence while a game is running.</summary>
    public bool DiscordRpcShowBuild { get; set; } = true;
    /// <summary>Keys of the first-launch notices the player closed with its X (MainWindow.FirstLaunchNotice.cs).</summary>
    public List<string> DismissedFirstLaunchNotices { get; set; } = new();
    /// <summary>How many times each runner was started, by its play key. The first-launch notices hide after three starts.</summary>
    public Dictionary<string, int> GameStarts { get; set; } = new();
    /// <summary>Shortcut dialog: name a shortcut "&lt;game&gt; - (&lt;runner&gt;)" (on) or just "&lt;game&gt;". The last choice is kept.</summary>
    public bool ShortcutRunnerInName { get; set; } = true;
    public bool SteamShowGameName { get; set; }
    public string SteamGameName { get; set; } = "Grand Theft Auto 6";
    /// <summary>Settings > Steam: what Play in Steam starts. "" = the launcher alone; else a --play id (vodka, cnf-community ...).</summary>
    public string SteamRunnerId { get; set; } = "";
    /// <summary>Settings > Steam: the console passed with --console when the runner reads it ("x" or "s").</summary>
    public string SteamConsole { get; set; } = "x";
    /// <summary>Settings > Steam: --exit-on-close, so Steam sees the game end.</summary>
    public bool SteamExitOnClose { get; set; } = true;
    /// <summary>Settings > Steam: --tray, the launcher starts hidden in the notification area.</summary>
    public bool SteamTray { get; set; } = true;
    /// <summary>Settings > Steam: --close-on-start, the launcher closes once the game runs (then --exit-on-close is left out).</summary>
    public bool SteamCloseOnStart { get; set; }
    /// <summary>Settings > Steam: the shortcut starts the runner's exe itself, not the launcher, for the Steam overlay and recording (#972).</summary>
    public bool SteamDirect { get; set; }
    /// <summary>The truekeys release tag the launcher installed (empty when unknown or not installed).</summary>
    public string TrueKeysInstalledTag { get; set; } = "";
    /// <summary>The Exit Game release the launcher installed (empty when unknown or not installed).</summary>
    public string ExitGameInstalledTag { get; set; } = "";
    public string PandaMartInstalledTag { get; set; } = "";
    public string JfPcInstalledTag { get; set; } = "";
    /// <summary>The Skip Player Inputs release the launcher installed (empty when unknown or not installed).</summary>
    public string SkipInputsInstalledTag { get; set; } = "";

    /// <summary>Xbox (XInput) controller moves focus and clicks in the launcher. Paused while a game runs.</summary>
    public bool EnableControllerNavigation { get; set; } = true;

    /// <summary>Launcher language code, including "fa" for Persian, "ar" for Arabic and "uk" for Ukrainian and "ro" for Romanian.</summary>
    public string Language { get; set; } = "en";

    /// <summary>Launcher colour theme: "dark", "light", or "system".</summary>
    public string Theme { get; set; } = "dark";

    /// <summary>
    /// First-start welcome setup. null = not decided yet (set on the first start after this version). false = still to
    /// do (a fresh install that was closed before Finish). true = done or skipped.
    /// </summary>
    public bool? WelcomeSetupDone { get; set; }

    /// <summary>Interface size in percent (50 to 100). Smaller fits a 4K TV set to 300% scaling.</summary>
    public double UiScale { get; set; } = 100;
    public bool StartMaximized { get; set; }

    /// <summary>
    /// On (default): "Update Source" only downloads and "Build" only builds, so new runner code can be checked in between.
    /// Off: one "Install / Update" button downloads and builds a runner.
    /// </summary>
    public bool ReviewBeforeBuild { get; set; } = false;
    /// <summary>
    /// Set once Review Before Build has been switched off for everyone (the new default). After that, the player's own
    /// choice is kept, so turning it back on stays on.
    /// </summary>
    public bool ReviewDefaultOff { get; set; }
    public string? PendingUpdateNotes { get; set; }
    public string? PendingUpdateVersion { get; set; }
    public string CustomRunnersDir { get; set; } = "";
    public string CustomCacheDir { get; set; } = "";
    /// <summary>Vodka's folder (data and cache). Empty = %LOCALAPPDATA%\larp.</summary>
    public string VodkaRoot { get; set; } = "";
    public string VodkaInstallDir { get; set; } = "";
    public string VodkaContinuedDir { get; set; } = "";
    public string LmbDir { get; set; } = "";
    public string CustomRunnerGitUrl { get; set; } = "";
    public string OneClickCnfConsole { get; set; } = "";
    public string CnfCommunityPlatform { get; set; } = "Windows-Nvidia";
    public string CustomRunner2GitUrl { get; set; } = "";
    public string CustomRunner3GitUrl { get; set; } = "";

    /// <summary>Custom Runner id ("custom", "custom2", "custom3") -> a local source folder, used instead of the GitHub URL.</summary>
    public Dictionary<string, string> CustomRunnerLocalFolders { get; set; } = new();

    /// <summary>Runner id -> true when Xbox Series S is chosen (legacy, migrated to ConsoleMode).</summary>
    public Dictionary<string, bool> SeriesS { get; set; } = new();

    /// <summary>Runner id -> "x", "s", or "off" (default "x").</summary>
    public Dictionary<string, string> ConsoleMode { get; set; } = new();

    /// <summary>Runner id -> the LARP_RESOLUTION to start with ("default" or a size such as "1920x1080").</summary>
    public Dictionary<string, string> Resolution { get; set; } = new();

    /// <summary>Runner id -> "amd", "nvidia", or "off": the graphics card whose recommended settings are used.</summary>
    public Dictionary<string, string> RunnerGpu { get; set; } = new();

    /// <summary>Runner id -> installed source revision (short git hash).</summary>
    public Dictionary<string, string> InstalledVersions { get; set; } = new();

    /// <summary>Auto Save tracks the installed save name by save source ID.</summary>
    public Dictionary<string, string> AutoSaveInstalled { get; set; } = new();

    /// <summary>Save Backup: back up the best save on its own (on start, every few minutes, and when a game closes).</summary>
    public bool SaveBackupAuto { get; set; } = true;

    /// <summary>Save Backup: minutes between two checks while the launcher is open; 0 = only on start and when a game closes.</summary>
    public int SaveBackupIntervalMinutes { get; set; } = 10;

    /// <summary>Save Backup: which save is the best one, "progress" (most story progress, then newest) or "latest" (newest, then most progress).</summary>
    public string SaveBackupPick { get; set; } = "progress";

    /// <summary>Save Backup: folders the user added beside the runners' own saves folders.</summary>
    public List<string> SaveBackupFolders { get; set; } = new();

    /// <summary>World Smith Trainer VI: runner ID -> installed release tag.</summary>
    public Dictionary<string, string> WorldSmithInstalled { get; set; } = new();
    public Dictionary<string, string> MfgUnlockerInstalled { get; set; } = new();

    /// <summary>MK Trainer VI: runner ID -> installed release tag.</summary>
    public Dictionary<string, string> MkTrainerInstalled { get; set; } = new();
    public Dictionary<string, string> SnowInstalled { get; set; } = new();
    public Dictionary<string, string> InfernoInstalled { get; set; } = new();

    /// <summary>Superhero Mod (SuperGTA): runner ID -> installed release tag.</summary>
    public Dictionary<string, string> SuperheroInstalled { get; set; } = new();

    /// <summary>Real Car Logos: runner ID -> installed release tag.</summary>
    public Dictionary<string, string> CarLogosInstalled { get; set; } = new();

    /// <summary>Welcome to Miami: runner ID -> installed release tag.</summary>
    public Dictionary<string, string> WelcomeToMiamiInstalled { get; set; } = new();

    /// <summary>VR Mod: runner ID -> installed release tag.</summary>
    public Dictionary<string, string> VrModInstalled { get; set; } = new();

    /// <summary>SumoNoir Achievements: runner ID -> installed release tag.</summary>
    public Dictionary<string, string> AchievementsInstalled { get; set; } = new();

    /// <summary>GTA6 Custom Radio: runner key -> installed release tag.</summary>
    public Dictionary<string, string> RadioInstalled { get; set; } = new();

    /// <summary>Play time: runner ID -> the time it has run (MainWindow.PlayTime.cs).</summary>
    public Dictionary<string, PlayTimeEntry> PlayTime { get; set; } = new();
}

public sealed class PlayTimeEntry
{
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalSettings { get; set; }

    /// <summary>The runner's name when it last ran, shown on Home.</summary>
    public string Name { get; set; } = "";
    public long Seconds { get; set; }
    public DateTime? LastPlayed { get; set; }
}
