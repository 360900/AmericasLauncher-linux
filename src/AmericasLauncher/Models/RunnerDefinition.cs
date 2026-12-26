// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Models;

// These names match the sidebar. Quick Play on Home can open a card on either page.
internal enum RunnerPage { LaunchGame, OtherRunners }
internal enum CnfRunner { Original, Community, Amd, Gimzzy }

// How the launcher uses a copy the player already has. A folder-based runner
// resolves its own files relative to that folder. An executable link stores the exact file.
internal enum ExistingInstallationKind { None, Executable, Folder }

// RelativeExe is resolved from the chosen folder for folder installs. An executable
// link can also point to a source build in target/release. Custom profiles may
// supply their own filename, so their layout has no fixed executable name.
internal sealed record InstallationLayout(
    ExistingInstallationKind Kind,
    string? RelativeExe = null,
    bool AllowEmptyFolder = false,
    bool PreferredForUnknownBuild = false)
{
    public static readonly InstallationLayout Unsupported = new(ExistingInstallationKind.None);
}

internal enum InstallationKind
{
    GitSource,        // Build from the profile's Git branch, e.g. SandBar.
    ChannelSource,    // Build the selected channel or pinned tag, e.g. Vodka-RDNA.
    GitHubRelease,    // Install a published binary without building the source.
    BogdyPackage,
    DedicatedRelease,  // Darner, FoxHound, ReVIctory and MiniXS own their install dialogs.
    CnfPackage,
    LmbPackage
}

internal static class InstallationMethods
{
    public static bool RequiresBuild(this InstallationKind method) =>
        method is InstallationKind.GitSource or InstallationKind.ChannelSource;
}

[Flags]
internal enum RunnerCapability
{
    None = 0,
    VodkaSettings = 1,
    ProPreset = 2,           // Adds PS5 Pro to the Series S / Series X switch.
    ShaderReplacement = 4,
    ExternalConsole = 8,
    SharedQuickSetup = 16,   // Uses the common Install and Save dialog on Home.
    FirstLaunchNotice = 32,  // Dismissible warning on the runner card.
    DirectRuntime = 64,      // Resolve runtime files from this profile's executable folder.
    ConsolePicker = 128,     // Bogdy shares the switch but has its own settings dialog.
    ConsoleArgument = 256,   // Pass the Series S/X choice to the game through --console.
    FirstInstallPresets = 512,
    RequiresD3D12 = 1024,    // Ensure the Agility SDK is present before starting the game.
    VodkaBuildTools = 2048,  // Use the MSVC and shader compiler requirements of the Vodka sources.
    NvidiaProfile = 4096     // The runner implements the nvprofile command.
}

// Launch arguments and environment variables follow the executable's option format.
// Build tools and post-build steps are independent of these command-line conventions.
internal enum LaunchOptionFormat { Default, Larp, Kovak }

// Which launcher actions a shortcut may offer. The user's choices are stored
// separately. CNF reports only when play ends. For LMB, SessionStarted detects the game.
internal sealed record LauncherOptions(bool CanCloseOnStart, bool CanCloseOnExit);

/// <summary>
/// Describes one runner independently of what is installed on this machine. The order of
/// InstallationMethods matters. The first method drives the main Install button and New Setup.
/// A custom slot also offers Install Release. After the player chooses it, Play and Update
/// follow the release, while the main button still builds from source.
/// </summary>
internal sealed class RunnerDefinition
{
    public string Id { get; }
    public RunnerPage Page { get; }
    public LauncherOptions LauncherOptions { get; }

    public LaunchOptionFormat LaunchOptions { get; }
    public string? EnvironmentPrefix => LaunchOptions switch
    {
        LaunchOptionFormat.Larp => "LARP_",
        LaunchOptionFormat.Kovak => "KOVAK_",
        _ => null
    };
    public CnfRunner? Cnf { get; }
    public InstallationLayout ExistingInstallation { get; }
    public IReadOnlyList<InstallationKind> InstallationMethods { get; }
    public InstallationKind DefaultInstallationMethod => InstallationMethods[0];
    private readonly RunnerCapability _capabilities;

    public RunnerDefinition(string id, RunnerPage page, InstallationKind[] methods, LauncherOptions launcherOptions,
        RunnerCapability capabilities = RunnerCapability.None, CnfRunner? cnf = null,
        LaunchOptionFormat launchOptions = LaunchOptionFormat.Default,
        InstallationLayout? existingInstallation = null)
    {
        if (methods.Length == 0 || methods.Distinct().Count() != methods.Length)
            throw new ArgumentException("Expected one or more distinct installation methods.", nameof(methods));
        // The profile keeps the user's spelling for paths and settings. Definitions
        // use lowercase IDs so comparisons against RunnerIds are case independent.
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        Id = id.ToLowerInvariant();
        Page = page;
        LauncherOptions = launcherOptions ?? throw new ArgumentNullException(nameof(launcherOptions));
        LaunchOptions = launchOptions;
        ExistingInstallation = existingInstallation ?? InstallationLayout.Unsupported;
        Cnf = cnf;
        InstallationMethods = Array.AsReadOnly(methods.ToArray());
        _capabilities = capabilities;
    }

    public bool Supports(RunnerCapability capability) => (_capabilities & capability) == capability;
    public bool Offers(InstallationKind method) => InstallationMethods.Contains(method);
}
