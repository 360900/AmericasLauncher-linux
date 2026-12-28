// SPDX-License-Identifier: GPL-2.0-only
using static AmericasLauncher.Models.InstallationKind;
using static AmericasLauncher.Models.ExistingInstallationKind;
using static AmericasLauncher.Models.RunnerCapability;

using System.Text.RegularExpressions;

namespace AmericasLauncher.Models;

/// <summary>
/// Definitions are shared. Each window indexes its own mutable profiles so edits to a custom
/// name or URL are visible everywhere without copying them into the registry.
/// </summary>
internal sealed class RunnerRegistry
{
    private const RunnerCapability VodkaFamilyCapabilities = DirectRuntime | ConsolePicker | ConsoleArgument | VodkaSettings
        | RequiresD3D12 | VodkaBuildTools | NvidiaProfile;

    private sealed record CnfVariant(CnfRunner Variant, BuiltInRunner Runner, string Description, bool IsNew = false);

    private static readonly CnfVariant[] CnfVariantsInSetupOrder =
    [
        new(CnfRunner.Original, BuiltInRunners.CnfOriginal, "The original Larp CNF build."),
        new(CnfRunner.Community, BuiltInRunners.CnfCommunity, "Community CNF-Larp"),
        new(CnfRunner.Amd, BuiltInRunners.CnfAmd, "Community Larp for AMD Gpu"),
        new(CnfRunner.Gimzzy, BuiltInRunners.CnfGimzzy, "Gimzzy - Based from Larp", IsNew: true)
    ];

    private static readonly Dictionary<CnfRunner, CnfVariant> CnfVariantsByRunner =
        CnfVariantsInSetupOrder.ToDictionary(entry => entry.Variant);

    private static RunnerDefinition CnfEntry(CnfRunner runner, RunnerPage page) =>
        new(CnfId(runner), page, [CnfPackage],
            launcherOptions: new(CanCloseOnStart: false, CanCloseOnExit: true), cnf: runner,
            existingInstallation: runner == CnfRunner.Gimzzy ? null : new(Folder, @"bin\larp.exe"));

    // Default order on each page before favourites. Moving a CNF entry between lists changes
    // which page checks it for updates. Both lists open the same CNF panel.
    private static readonly RunnerDefinition[] ListedDefinitions =
    [
#if AVALONIA
        // A native Linux program with its own installer and settings window (PengVInService).
        new(RunnerIds.PengVIn, RunnerPage.LaunchGame, [DedicatedRelease],
            launcherOptions: new(CanCloseOnStart: false, CanCloseOnExit: false)),
#endif
        new(RunnerIds.Vodka, RunnerPage.OtherRunners, [GitHubRelease],
            launcherOptions: new(CanCloseOnStart: true, CanCloseOnExit: true),
            capabilities: VodkaFamilyCapabilities | ProPreset | SharedQuickSetup | FirstLaunchNotice | FirstInstallPresets,
            launchOptions: LaunchOptionFormat.Larp,
            existingInstallation: new(Executable, "vodka.exe", PreferredForUnknownBuild: true)),
        new(RunnerIds.VodkaRdna, RunnerPage.LaunchGame, [ChannelSource],
            launcherOptions: new(CanCloseOnStart: true, CanCloseOnExit: true),
            capabilities: VodkaFamilyCapabilities | ShaderReplacement | SharedQuickSetup | FirstLaunchNotice | FirstInstallPresets,
            launchOptions: LaunchOptionFormat.Larp, existingInstallation: new(Executable, "vodka.exe")),
        new(RunnerIds.VodkaContinued, RunnerPage.LaunchGame, [GitHubRelease],
            launcherOptions: new(CanCloseOnStart: true, CanCloseOnExit: true),
            capabilities: VodkaFamilyCapabilities | ProPreset | SharedQuickSetup | FirstLaunchNotice | FirstInstallPresets,
            launchOptions: LaunchOptionFormat.Larp, existingInstallation: new(Executable, "vodka-continued.exe")),
        CnfEntry(CnfRunner.Community, RunnerPage.LaunchGame),
        CnfEntry(CnfRunner.Amd, RunnerPage.LaunchGame),
        new(RunnerIds.Bogdy, RunnerPage.LaunchGame, [BogdyPackage],
            launcherOptions: new(CanCloseOnStart: true, CanCloseOnExit: true),
            capabilities: DirectRuntime | ConsolePicker | SharedQuickSetup,
            existingInstallation: new(ExistingInstallationKind.None, "victory-amd.exe")),
        new(RunnerIds.Lmb, RunnerPage.LaunchGame, [LmbPackage],
            launcherOptions: new(CanCloseOnStart: true, CanCloseOnExit: true)),
        new(RunnerIds.Tequila, RunnerPage.LaunchGame, [DedicatedRelease],
            launcherOptions: new(CanCloseOnStart: false, CanCloseOnExit: false)),
        new(RunnerIds.Coroq, RunnerPage.LaunchGame, [DedicatedRelease],
            launcherOptions: new(CanCloseOnStart: true, CanCloseOnExit: true)),
        new(RunnerIds.Darner, RunnerPage.LaunchGame, [DedicatedRelease],
            launcherOptions: new(CanCloseOnStart: false, CanCloseOnExit: false),
            existingInstallation: new(Folder, "darner.exe", AllowEmptyFolder: true)),

        new(RunnerIds.Sandbar, RunnerPage.OtherRunners, [GitSource],
            launcherOptions: new(CanCloseOnStart: true, CanCloseOnExit: true),
            capabilities: SharedQuickSetup,
            existingInstallation: new(Executable, "victory.exe")),
        new(RunnerIds.FoxHound, RunnerPage.OtherRunners, [DedicatedRelease],
            launcherOptions: new(CanCloseOnStart: false, CanCloseOnExit: false),
            capabilities: ExternalConsole,
            existingInstallation: new(Folder, "Foxhound.exe", AllowEmptyFolder: true)),
        new(RunnerIds.ReVictory, RunnerPage.OtherRunners, [DedicatedRelease],
            launcherOptions: new(CanCloseOnStart: false, CanCloseOnExit: false),
            existingInstallation: new(Folder, "victory.exe", AllowEmptyFolder: true)),
        new(RunnerIds.MiniXs, RunnerPage.OtherRunners, [DedicatedRelease],
            launcherOptions: new(CanCloseOnStart: false, CanCloseOnExit: false),
            existingInstallation: new(Folder, "MiniXS.exe")),

        CnfEntry(CnfRunner.Original, RunnerPage.OtherRunners),
        CnfEntry(CnfRunner.Gimzzy, RunnerPage.OtherRunners)
    ];

    private static readonly Dictionary<string, RunnerDefinition> DefinitionsById =
        ListedDefinitions.ToDictionary(d => d.Id, StringComparer.OrdinalIgnoreCase);

    static RunnerRegistry()
    {
        // Old runners.json files may still contain Project-Kovak. Shortcuts can
        // open its panel, but it no longer has a row in either list.
        DefinitionsById.Add(RunnerIds.Kovak, new(RunnerIds.Kovak, RunnerPage.LaunchGame, [ChannelSource],
            launcherOptions: new(CanCloseOnStart: true, CanCloseOnExit: true),
            capabilities: VodkaFamilyCapabilities | ShaderReplacement, launchOptions: LaunchOptionFormat.Kovak,
            existingInstallation: new(Executable)));
    }

    public static RunnerDefinition Lmb => DefinitionsById[RunnerIds.Lmb];

#if AVALONIA
    // Windows programs that nothing shows running on Linux: their projects ask for Windows or say nothing of Linux,
    // and no Linux player has reported them. The Linux launcher does not offer them. To offer one, take it out here.
    private static readonly (string Id, string Title)[] NotOnLinux =
    [
        (RunnerIds.VodkaRdna, "Vodka-RDNA"), (RunnerIds.Lmb, "Larp More Better"), (RunnerIds.Coroq, "Coroq"),
        (RunnerIds.Tequila, "Tequila"), (RunnerIds.Sandbar, "VIctory - SandBar")
    ];

    public static bool IsOffered(string? id) =>
        !NotOnLinux.Any(runner => string.Equals(runner.Id, id, StringComparison.OrdinalIgnoreCase));

    /// <summary>A comma-separated list of runner names without the ones not offered, such as a mod's "Works with"
    /// line, in any language's commas.</summary>
    public static string WithoutUnoffered(string text)
    {
        const string comma = @"(?:,\s*|\u060C\s*|\u3001|\uFF0C\s*)";
        foreach (var (_, title) in NotOnLinux)
        {
            var name = Regex.Escape(title) + @"(?![\w-])";
            text = Regex.Replace(text, comma + name, "");
            text = Regex.Replace(text, name + comma, "");
        }
        return text;
    }
#else
    public static bool IsOffered(string? id) => true;
#endif

    private static CnfVariant GetCnfVariant(CnfRunner runner) =>
        CnfVariantsByRunner.TryGetValue(runner, out var variant) ? variant : throw new ArgumentOutOfRangeException(nameof(runner));

    public static BuiltInRunner GetCnfRunner(CnfRunner runner) => GetCnfVariant(runner).Runner;
    public static string CnfId(CnfRunner runner) => GetCnfRunner(runner).Id;
    public static RunnerDefinition GetCnfDefinition(CnfRunner runner) => DefinitionsById[CnfId(runner)];
    public static CnfRunner? CnfFromId(string? id) => FindBuiltInDefinition(id)?.Cnf;
    public static string CnfCardDescription(CnfRunner runner) => GetCnfVariant(runner).Description;
    public static bool IsNewCnfRunner(CnfRunner runner) => GetCnfVariant(runner).IsNew;
    public static string CnfDisplayName(CnfRunner runner) =>
        CnfVariantsByRunner.TryGetValue(runner, out var variant) ? variant.Runner.Title : runner.ToString();

    public static RunnerDefinition? FindBuiltInDefinition(string? id) =>
        string.IsNullOrWhiteSpace(id) ? null : DefinitionsById.GetValueOrDefault(id);

    // Every entry point resolves the same card. A missing saved ID leaves
    // Quick Play unselected instead of launching a different runner.
    private readonly Dictionary<string, RunnerCard> _cardsById = new(StringComparer.OrdinalIgnoreCase);
    public RunnerCard? FindCard(string? id) =>
        string.IsNullOrWhiteSpace(id) || !IsOffered(id) ? null : _cardsById.GetValueOrDefault(id);

    public RunnerCard CnfCard(CnfRunner runner) => _cardsById[CnfId(runner)];
    public RunnerCard LmbCard => _cardsById[RunnerIds.Lmb];

    public static bool IsProfileId(string? id) => ProfileIdConflict(id) == null;

    // Startup, shortcuts and card creation share this check. A profile can
    // own an old shortcut alias such as "Community" if the ID is free.
    private static string? ProfileIdConflict(string? id)
    {
        if (string.IsNullOrWhiteSpace(id)) return "The profile needs an ID.";
        id = id.Trim();
        switch (id.ToLowerInvariant())
        {
            case ReservedRunnerIds.QuickPlay:
                return "This ID starts the Quick Play selection on Home.";
            case ReservedRunnerIds.AddCustomItem:
                return "This ID opens Add Custom Runner.";
        }

        if (id.StartsWith(ReservedRunnerIds.LegacyCnfPrefix, StringComparison.OrdinalIgnoreCase))
            return "The cnf: prefix is reserved for older CNF shortcuts and settings.";

        // Older edited lists may include Original CNF and Gimzzy. Accept those
        // rows for compatibility, but never let them replace a built-in panel.
        return id.ToLowerInvariant() switch
        {
            RunnerIds.Lmb or RunnerIds.CnfCommunity or RunnerIds.CnfAmd =>
                "This ID belongs to a built-in runner card.",
            _ => null
        };
    }

    public static RunnerDefinition GetProfileDefinition(RunnerProfile profile)
    {
        if (!IsProfileId(profile.Id))
            throw new ArgumentException("Expected a profile with a non-reserved runner ID.", nameof(profile));
        if (DefinitionsById.TryGetValue(profile.Id, out var known)) return known;

        // Hand-added Git profiles and custom slots can both run the player's own executable.
        // Only custom slots also offer to install a release from the configured repository.
        InstallationKind[] methods = profile.IsCustom ? [GitSource, GitHubRelease] : [GitSource];
        return new RunnerDefinition(profile.Id, RunnerPage.OtherRunners, methods,
            launcherOptions: new(CanCloseOnStart: true, CanCloseOnExit: true),
            capabilities: profile.SupportsConsole ? ConsolePicker | ConsoleArgument : RunnerCapability.None,
            existingInstallation: new(Executable));
    }

    private readonly Dictionary<string, RunnerProfile> _profilesById = new(StringComparer.OrdinalIgnoreCase);
    internal sealed record SkippedProfile(string Id, string Name, string Reason);
    public IReadOnlyList<SkippedProfile> SkippedProfiles { get; }
    public IReadOnlyList<RunnerProfile> ConfiguredProfiles { get; }
    public IReadOnlyList<RunnerProfile> DedicatedProfiles { get; }
    public IReadOnlyList<RunnerCard> LaunchGameCards { get; }
    // Favourites first, each group in its original order, so removing a star restores a card's default position.
    public IEnumerable<RunnerCard> LaunchGameCardsInDisplayOrder => LaunchGameCards.OrderByDescending(card => card.IsFavorite);
    // Opening Launch Game selects the row shown at the top: the first favourite, if any.
    public RunnerCard? DefaultLaunchGameCard => LaunchGameCardsInDisplayOrder.FirstOrDefault();
    public IEnumerable<RunnerCard> Cards => _cardsById.Values.Where(card => IsOffered(card.RunnerId));

    private IEnumerable<RunnerCard> SetupCardsInDisplayOrder()
    {
        foreach (var entry in CnfVariantsInSetupOrder)
            yield return CnfCard(entry.Variant);
        if (IsOffered(RunnerIds.Lmb)) yield return LmbCard;

        // Keep runners.json order, then append missing dedicated downloads in
        // catalog order. A profile present in both keeps its position in the file.
        var profiles = ConfiguredProfiles
            .UnionBy(DedicatedProfiles, profile => profile.Id, StringComparer.OrdinalIgnoreCase);
        foreach (var profile in profiles)
        {
            // Legacy CNF rows already have cards above. Kovak is only available via old shortcuts.
            if (profile.Definition.Cnf != null || profile.Definition.Id == RunnerIds.Kovak) continue;
            yield return _cardsById[profile.Id];
        }
    }

    // Darner and MiniXS have setup dialogs. The other dedicated downloads
    // launch from their own cards and have no Home setup to save.
    public IEnumerable<RunnerCard> QuickPlayCards => SetupCardsInDisplayOrder().Where(card =>
        !card.IsCustom && (!card.Definition.Offers(DedicatedRelease)
            || card.Definition.Id is RunnerIds.Darner or RunnerIds.MiniXs));

    public IEnumerable<RunnerCard> SteamCards(IEnumerable<string> addedCustomIds) =>
        SetupCardsInDisplayOrder().Where(card => !card.IsCustom
            || addedCustomIds.Contains(card.RunnerId, StringComparer.OrdinalIgnoreCase));

    // RunnerService manages these executables. Legacy CNF rows and dedicated
    // downloads use their own installation paths and update checks.
    public IEnumerable<RunnerProfile> ExecutableProfiles => ConfiguredProfiles.Where(profile =>
        profile.Definition.Cnf == null && !profile.Definition.Offers(DedicatedRelease));

    // Older versions built Vodka and Bogdy from source. Keep their old directories
    // in the ownership checks even after switching to packaged downloads.
    public IEnumerable<RunnerProfile> ProfilesWithSourceFolders => ConfiguredProfiles.Where(profile =>
        profile.Definition.InstallationMethods.Any(method => method.RequiresBuild())
        || profile.Definition.Id is RunnerIds.Vodka or RunnerIds.Bogdy);

    public RunnerRegistry(IEnumerable<RunnerProfile> profiles)
    {
        var configured = new List<RunnerProfile>();
        var skipped = new List<SkippedProfile>();
        foreach (var profile in profiles)
        {
            if (!IsOffered(profile.Id)) continue;
            if (ProfileIdConflict(profile.Id) is { } reason)
            {
                skipped.Add(new(profile.Id, profile.Name, reason));
                continue;
            }

            configured.Add(profile);
            _profilesById.Add(profile.Definition.Id, profile);
        }
        ConfiguredProfiles = configured.AsReadOnly();
        SkippedProfiles = skipped.AsReadOnly();

        RegisterDedicatedProfiles();
        foreach (var profile in _profilesById.Values)
            if (profile.Definition.Cnf == null)
                _cardsById.Add(profile.Id, RunnerCard.ForProfile(profile));

        foreach (var runner in Enum.GetValues<CnfRunner>())
            _cardsById.Add(CnfId(runner), RunnerCard.ForCnf(runner));
        _cardsById.Add(RunnerIds.Lmb, RunnerCard.ForLmb());

        // Keep the registry's display order. A profile removed from runners.json
        // has no card, while a standalone panel is always available.
        LaunchGameCards = ListedCards(RunnerPage.LaunchGame).ToList().AsReadOnly();

        // Action registration follows the installer, independently of the card's page.
        DedicatedProfiles = ListedDefinitions.Where(entry => entry.Offers(DedicatedRelease))
            .Select(entry => FindProfile(entry.Id)).OfType<RunnerProfile>().ToList().AsReadOnly();
    }

    private void RegisterDedicatedProfiles()
    {
        // Darner comes from runners.json. FoxHound, ReVIctory and MiniXS normally have
        // no row there. Reuse an existing row if present so the card, Quick Play and
        // shortcuts all see the same name and installation status.
        if (FindProfile(RunnerIds.Darner) is { } darner)
            darner.Author = "  by TrustNo1-Coder";

        void AddDefault(RunnerProfile profile)
        {
            if (IsOffered(profile.Id)) _profilesById.TryAdd(profile.Definition.Id, profile);
        }

#if AVALONIA
        AddDefault(new RunnerProfile
        {
            Id = RunnerIds.PengVIn, Author = "  by the PengVIn team", IsNew = true,
            Notes = "Native Linux runner for AMD Radeon RX 6000, 7000 and 9000 cards. Install builds the newest signed release in a terminal window; Launch Game starts your Game Folder with the profile last picked in PengVIn's own window (the gear opens it)."
        });
#endif
        AddDefault(new RunnerProfile
        {
            Id = RunnerIds.FoxHound, Author = "  by readmet3xt-lab",
            Notes = "Runs standalone. Install downloads the FoxHound zip and unpacks it; Launch Game starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings)."
        });
        AddDefault(new RunnerProfile
        {
            Id = RunnerIds.ReVictory, Author = "  by ReTerryDavis",
            Notes = "Install downloads victory.exe into your Game Folder (set in Settings). Launch Game starts it; Stop Game ends it."
        });
        AddDefault(new RunnerProfile
        {
            Id = RunnerIds.Coroq, Author = "  by InternalEXE", IsNew = true, GitUrl = "https://git.gtahub.st/InternalEXE/coroq",
            Notes = "Installs Coroq-windows-x64.zip into %LOCALAPPDATA%\\coroq. Launch Game starts native\\coroq-engine.exe directly with your Game Executable from Settings."
        });
        AddDefault(new RunnerProfile
        {
            Id = RunnerIds.Tequila, Author = "  by recompdev", IsNew = true, GitUrl = "https://github.com/recompdev/tequila",
            Notes = "Only for Nvidia. Runs tequila.exe from %LocalAppData%\\tequila-n with the Game Folder from Settings. Install downloads tequila-win64.zip from a Tequila release."
        });
        AddDefault(new RunnerProfile
        {
            Id = RunnerIds.MiniXs, Author = "  by Androtim", IsNew = true,
            Notes = "Runs MiniXS.exe from %LocalAppData%\\minixs. Install downloads a MiniXS release; Play starts the Game Executable from Settings in Series S or Series X mode. Runtime downloads the files it needs."
        });
    }

    private IEnumerable<RunnerCard> ListedCards(RunnerPage page) =>
        ListedDefinitions.Where(entry => entry.Page == page)
            .Select(entry => FindCard(entry.Id)).OfType<RunnerCard>();

    // Source profiles come first in file order. A built-in profile can also
    // appear in the catalog, so keep its first occurrence. Custom slots follow
    // in the order the player added them.
    public IEnumerable<RunnerCard> OtherRunnerCards(IEnumerable<string> addedCustomIds)
    {
        var profiles = ExecutableProfiles.Where(profile => !profile.IsCustom)
            .Select(profile => _cardsById[profile.Id])
            .Where(card => card.Page == RunnerPage.OtherRunners);
        foreach (var card in profiles.Union(ListedCards(RunnerPage.OtherRunners)))
            yield return card;
        foreach (var id in addedCustomIds.Distinct(StringComparer.OrdinalIgnoreCase))
            if (FindCard(id) is { IsCustom: true } card)
                yield return card;
    }

    // Discovery recognizes a build even if the player removed its profile. Only
    // configured profiles and the standalone CNF and LMB definitions can be used.
    public static IEnumerable<(string Id, string Exe)> DetectableExecutables =>
        ListedDefinitions.Where(entry => entry.Cnf == null && entry.ExistingInstallation.RelativeExe != null
                && IsOffered(entry.Id))
            .Select(entry => (entry.Id, entry.ExistingInstallation.RelativeExe!));

    public RunnerDefinition? FindDefinition(string? id)
    {
        var definition = FindBuiltInDefinition(id);
        if (definition == Lmb || definition?.Cnf != null) return definition;
        return FindProfile(id)?.Definition;
    }

    public IEnumerable<RunnerDefinition> ImportTargets => ListedDefinitions.Where(entry =>
        entry.ExistingInstallation.Kind != ExistingInstallationKind.None && FindDefinition(entry.Id) != null);

    public string DisplayName(string id) => FindProfile(id)?.DisplayName ?? BuiltInRunners.TitleFor(id);

    public RunnerProfile? FindProfile(string? id) =>
        string.IsNullOrWhiteSpace(id) ? null : _profilesById.GetValueOrDefault(id);
}
