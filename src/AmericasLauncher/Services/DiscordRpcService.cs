// SPDX-License-Identifier: GPL-2.0-only
using DiscordRPC;

namespace AmericasLauncher.Services;

public static class DiscordRpcService
{
    private const string AppId = "1579582139551326421";
    private const string LargeImageKey = "logo";
    private const string LargeImageText = "Americas Launcher";

    private static DiscordRpcClient? _client;
    private static readonly object _gate = new();
    private static string? _currentBuild;
    private static Timestamps _timestamps = Timestamps.Now;

    public static bool IsEnabled { get; private set; }
    public static bool ShowBuild { get; private set; } = true;

    public static void SetEnabled(bool enabled)
    {
        lock (_gate)
        {
            IsEnabled = enabled;
            if (enabled)
            {
                StartLocked();
                ApplyPresenceLocked();
            }
            else
            {
                StopLocked();
            }
        }
    }

    /// <summary>Controls whether the active build name ("Build: ...") is included in Discord Rich Presence.</summary>
    public static void SetShowBuild(bool showBuild)
    {
        lock (_gate)
        {
            ShowBuild = showBuild;
            if (!IsEnabled) return;
            StartLocked();
            ApplyPresenceLocked();
        }
    }

    /// <summary>Shows "GTA VI / Build: {buildName}" while a build is running.</summary>
    public static void SetBuild(string? buildName)
    {
        lock (_gate)
        {
            _currentBuild = string.IsNullOrWhiteSpace(buildName) ? null : buildName.Trim();
            _timestamps = Timestamps.Now;
            if (!IsEnabled) return;
            StartLocked();
            ApplyPresenceLocked();
        }
    }

    /// <summary>Returns to the idle "In the launcher" status.</summary>
    public static void ClearBuild() => SetBuild(null);

    public static void Shutdown()
    {
        lock (_gate)
        {
            StopLocked();
        }
    }

    private static void StartLocked()
    {
        if (string.IsNullOrWhiteSpace(AppId) || AppId.StartsWith("REPLACE_", StringComparison.Ordinal))
            return;
        if (_client is { IsDisposed: false })
            return;

        try
        {
            var client = new DiscordRpcClient(AppId);
            client.OnReady += (_, _) =>
            {
                lock (_gate)
                {
                    if (ReferenceEquals(_client, client) && IsEnabled)
                        ApplyPresenceLocked();
                }
            };
            _client = client;
            client.Initialize();
        }
        catch
        {
            try { _client?.Dispose(); } catch { }
            _client = null;
        }
    }

    private static void ApplyPresenceLocked()
    {
        var client = _client;
        if (client is not { IsDisposed: false })
            return;

        var presence = new RichPresence
        {
            Assets = new Assets
            {
                LargeImageKey = LargeImageKey,
                LargeImageText = LargeImageText
            },
            Timestamps = _timestamps
        };

        if (!string.IsNullOrWhiteSpace(_currentBuild))
        {
            presence.Details = "GTA VI";
            if (ShowBuild)
                presence.State = "Build: " + _currentBuild;
        }
        else
        {
            presence.Details = "In the launcher";
        }

        try { client.SetPresence(presence); } catch { }
    }

    private static void StopLocked()
    {
        var client = _client;
        _client = null;
        if (client == null)
            return;

        try { client.ClearPresence(); } catch { }
        try { client.Dispose(); } catch { }
    }
}
