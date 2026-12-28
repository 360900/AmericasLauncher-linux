// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

/// <summary>
/// A custom slot keeps its ID when the player changes repositories. Share a pending
/// request between the card and the release picker, but discard its result if the
/// slot was cleared or assigned to another repository while GitHub was responding.
/// Accessed on the UI thread.
/// </summary>
internal sealed class CustomReleaseCache(Func<RunnerProfile, Task<IReadOnlyList<GitHubReleases.Release>>> fetch)
{
    private sealed class Slot(string url)
    {
        public string Url { get; } = url;
        public IReadOnlyList<GitHubReleases.Release> Releases { get; set; } = [];
        public DateTime LastRead { get; set; }
        public Task<IReadOnlyList<GitHubReleases.Release>>? Pending { get; set; }
    }

    private readonly Dictionary<string, Slot> _slots = new(StringComparer.OrdinalIgnoreCase);

    public void Invalidate(string id) => _slots.Remove(id);

    public IReadOnlyList<GitHubReleases.Release> Cached(RunnerProfile profile) =>
        _slots.TryGetValue(profile.Id, out var slot) && slot.Url == profile.GitUrl ? slot.Releases : [];

    // A null result means the caller no longer owns the slot. An empty list is
    // a valid response from a repository with no published releases.
    public async Task<IReadOnlyList<GitHubReleases.Release>?> ReadAsync(RunnerProfile profile, bool force = false)
    {
        if (!(profile.IsCustom || profile.Definition.Id == RunnerIds.VodkaContinued) || string.IsNullOrWhiteSpace(profile.GitUrl)) return null;
        var id = profile.Id;
        if (!_slots.TryGetValue(id, out var slot) || slot.Url != profile.GitUrl)
        {
            slot = new Slot(profile.GitUrl);
            _slots[id] = slot;
        }

        if (!force && DateTime.UtcNow - slot.LastRead < TimeSpan.FromMinutes(10)) return slot.Releases;

        // Removing and recreating a slot with the same URL also invalidates the first request.
        bool Current() => _slots.GetValueOrDefault(id) == slot && profile.GitUrl == slot.Url;
        var pending = slot.Pending ??= fetch(profile);
        try
        {
            var releases = await pending;
            if (!Current()) return null;
            slot.Releases = releases;
            slot.LastRead = DateTime.UtcNow;
            return releases;
        }
        catch when (!Current()) { return null; }
        finally
        {
            if (slot.Pending == pending) slot.Pending = null;
        }
    }
}
