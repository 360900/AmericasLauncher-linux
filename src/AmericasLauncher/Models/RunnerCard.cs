// SPDX-License-Identifier: GPL-2.0-only
using System.ComponentModel;

namespace AmericasLauncher.Models;

/// <summary>
/// One card per runner and launcher window. Both lists, Quick Play and Steam
/// share the same instance, including when a favourite moves within a list.
/// CNF and LMB have their own launch panels and do not need a profile.
/// </summary>
internal sealed class RunnerCard : INotifyPropertyChanged
{
    public RunnerDefinition Definition { get; }
    public RunnerProfile? Profile { get; }
    public RunnerPage Page => Definition.Page;
    public string RunnerId => Profile?.Id ?? Definition.Id;
    public string Title => Profile?.DisplayName ?? BuiltInRunners.TitleFor(Definition.Id);
    public string? Notes => Cnf is { } variant ? RunnerRegistry.CnfCardDescription(variant) : Profile?.Notes;
    public CnfRunner? Cnf => Definition.Cnf;
    public bool IsLmb => Definition == RunnerRegistry.Lmb;
    public bool IsCustom => Profile?.IsCustom == true;
    public string NewTagKey => "runner:" + RunnerId;

    public string? EmbeddedLogKey => Definition.Supports(RunnerCapability.ExternalConsole) ? null : RunnerId;
    public bool AcceptsConsoleArgument => Cnf is { } variant ? variant != CnfRunner.Gimzzy
        : IsLmb || Definition.Supports(RunnerCapability.ConsoleArgument);

    public event PropertyChangedEventHandler? PropertyChanged;
    private void Notify(string property) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));

    private bool _isFavorite;
    public bool IsFavorite
    {
        get => _isFavorite;
        set
        {
            if (_isFavorite == value) return;
            _isFavorite = value;
            Notify(nameof(IsFavorite));
        }
    }

    // The build's picture on PortWatch, filled in by RunnerLogos. Without one the card shows its cut of the cover.
    // It is a WPF ImageSource, kept as an object because this model is also built without WPF.
    private object? _logo;
    public object? Logo
    {
        get => _logo;
        set
        {
            if (_logo == value) return;
            _logo = value;
            Notify(nameof(Logo));
        }
    }

    public bool IsNew { get; private set; }

    public void MarkSeen()
    {
        if (!IsNew) return;
        IsNew = false;
        Notify(nameof(IsNew));
    }

    // Profile installers already publish health changes. Only standalone
    // panels need to store the result of their installation check here.
    private RunnerHealthState _panelHealth;
    public RunnerHealthState HealthState => Profile?.HealthState ?? _panelHealth;

    public void SetPanelStatus(bool installed, bool hasUpdate)
    {
        if (Profile != null) throw new InvalidOperationException("Use the profile to update this runner's status.");
        var health = !installed ? RunnerHealthState.NotInstalled
            : hasUpdate ? RunnerHealthState.UpdateAvailable : RunnerHealthState.UpToDate;
        if (_panelHealth == health) return;
        _panelHealth = health;
        Notify(nameof(HealthState));
    }

    private RunnerCard(RunnerDefinition definition, RunnerProfile? profile = null)
    {
        Definition = definition;
        Profile = profile;
        IsNew = profile?.IsNew ?? (definition.Cnf is { } variant && RunnerRegistry.IsNewCnfRunner(variant));
        if (profile != null) profile.PropertyChanged += ProfileChanged;
    }

    private void ProfileChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(RunnerProfile.DisplayName)) Notify(nameof(Title));
        if (e.PropertyName == nameof(RunnerProfile.HealthState)) Notify(nameof(HealthState));
    }

    public static RunnerCard ForProfile(RunnerProfile profile)
    {
        if (profile.Definition.Cnf != null)
            throw new ArgumentException("CNF cards use their own panel.", nameof(profile));
        return new(profile.Definition, profile);
    }

    public static RunnerCard ForCnf(CnfRunner runner) => new(RunnerRegistry.GetCnfDefinition(runner));
    public static RunnerCard ForLmb() => new(RunnerRegistry.Lmb);
}
