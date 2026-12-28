// SPDX-License-Identifier: GPL-2.0-only
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>One public VI:MP server, as the masterlist gives it.</summary>
public sealed class VimpServerRow
{
    public string Name { get; init; } = "";
    /// <summary>host:port, what <c>vimp play</c> takes.</summary>
    public string Address { get; init; } = "";
    public int Players { get; init; }
    public int? MaxPlayers { get; init; }
    public string Version { get; init; } = "";
    public bool Locked { get; init; }
    public bool Official { get; init; }

    public string PlayersText => MaxPlayers is > 0 ? $"{Players} / {MaxPlayers}" : Players.ToString();
    public string VersionText => Version.Length == 0 ? "-" : Version;
    public Visibility OfficialVisibility => Official ? Visibility.Visible : Visibility.Collapsed;
    public Visibility LockedVisibility => Locked ? Visibility.Visible : Visibility.Collapsed;
}

/// <summary>A runner VI:MP is installed for, as the Servers tab offers it.</summary>
internal sealed record VimpPlayTarget(BuiltInRunner Runner, string Program)
{
    public override string ToString() => Runner.Title;
}

/// <summary>
/// Mods > Servers (a tab shown once VI:MP is installed): the public VI:MP servers (masterlist.vimp.app, the list VI:MP's own window shows) and Join, which runs
/// <c>vimp play host:port</c> for the runner picked in "Play on": vimp.exe starts that runner's game connected to the
/// server. Joining needs VI:MP installed for that runner (Mods page); until it is, the page says so.
/// </summary>
public partial class MainWindow
{
    private const string VimpMasterlist = "https://masterlist.vimp.app/servers";
    private readonly ObservableCollection<VimpServerRow> _vimpServers = new();
    private List<VimpServerRow> _vimpAllServers = new();
    private bool _vimpServersLoading;
    private bool _vimpJoining;
    private bool _vimpServersFilling;

    private async void ServersRefresh_Click(object sender, RoutedEventArgs e) => await LoadVimpServersAsync();

    private void ServersInstall_Click(object sender, RoutedEventArgs e) => ShowVimpMod();

    /// <summary>Opening the tab: the runners again (one may have been installed since) and a fresh list.</summary>
    private async Task OpenServersPageAsync()
    {
        RefreshVimpServersRunners();
        await LoadVimpServersAsync();
    }

    private async Task LoadVimpServersAsync()
    {
        if (_vimpServersLoading || ServersList == null) return;
        _vimpServersLoading = true;
        ServersRefreshButton.IsEnabled = false;
        ServersUpdatedText.Text = "Loading...";
        try
        {
            using var client = ModHttpClient();
            client.Timeout = TimeSpan.FromSeconds(10);
            var json = await client.GetStringAsync(VimpMasterlist);
            _vimpAllServers = ParseVimpServers(json);
            ServersUpdatedText.Text = $"{_vimpAllServers.Count} servers · {_vimpAllServers.Sum(s => s.Players)} players · updated {DateTime.Now:HH:mm}";
        }
        catch (Exception ex)
        {
            ServersUpdatedText.Text = "Could not load the list: " + ex.Message;
        }
        finally
        {
            _vimpServersLoading = false;
            ServersRefreshButton.IsEnabled = true;
            FilterVimpServers();
        }
    }

    /// <summary>
    /// <c>{"servers":[{"name","ip","port","players","max_players","version","locked","official"}]}</c>, official servers
    /// first and then the fullest. An entry without an address and port is left out, and so is a repeated address.
    /// </summary>
    internal static List<VimpServerRow> ParseVimpServers(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var list = doc.RootElement.ValueKind == JsonValueKind.Array ? doc.RootElement
            : doc.RootElement.TryGetProperty("servers", out var s) && s.ValueKind == JsonValueKind.Array ? s
            : throw new InvalidDataException("The list has no servers.");

        static string Str(JsonElement e, string name) =>
            e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString()!.Trim() : "";
        static int? Num(JsonElement e, string name) =>
            e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out var n) ? n : null;
        static bool Flag(JsonElement e, string name) =>
            e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.True;

        var rows = new List<VimpServerRow>();
        foreach (var e in list.EnumerateArray())
        {
            if (e.ValueKind != JsonValueKind.Object) continue;
            var ip = Str(e, "ip");
            var port = Num(e, "port");
            // VI:MP asks servers over IPv4 only, as its own window does.
            if (ip.Length == 0 || ip.Contains(':') || port is not (> 0 and <= 65535)) continue;
            var address = $"{ip}:{port}";
            if (rows.Any(r => string.Equals(r.Address, address, StringComparison.OrdinalIgnoreCase))) continue;
            var name = Str(e, "name");
            rows.Add(new VimpServerRow
            {
                Name = name.Length == 0 ? address : name,
                Address = address,
                Players = Math.Max(0, Num(e, "players") ?? 0),
                MaxPlayers = Num(e, "max_players"),
                Version = Str(e, "version"),
                Locked = Flag(e, "locked"),
                Official = Flag(e, "official"),
            });
        }
        return rows.OrderByDescending(r => r.Official).ThenByDescending(r => r.Players)
            .ThenBy(r => r.Name, StringComparer.OrdinalIgnoreCase).ToList();
    }

    private void ServersSearch_TextChanged(object sender, TextChangedEventArgs e) => FilterVimpServers();

    private void FilterVimpServers()
    {
        if (ServersList == null) return;
        var q = ServersSearchBox.Text.Trim();
        _vimpServers.Clear();
        foreach (var row in _vimpAllServers.Where(r => q.Length == 0
                     || r.Name.Contains(q, StringComparison.OrdinalIgnoreCase)
                     || r.Address.Contains(q, StringComparison.OrdinalIgnoreCase)))
            _vimpServers.Add(row);
        ServersList.ItemsSource ??= _vimpServers;
        ServersEmptyText.Visibility = _vimpServers.Count == 0 && !_vimpServersLoading ? Visibility.Visible : Visibility.Collapsed;
        ServersEmptyText.Text = _vimpAllServers.Count == 0 ? "No servers are online right now." : "No server matches your search.";
    }

    /// <summary>"Play on": the runners VI:MP is installed for, the last one used first. The notice shows when there is none.</summary>
    private void RefreshVimpServersRunners()
    {
        if (ServersRunnerBox == null) return;
        var targets = VimpInstalledRunners()
            .Select(row => new VimpPlayTarget(row.Target.Runner, VimpProgram(row.Target, row.Dir))).ToList();
        _vimpServersFilling = true;
        ServersRunnerBox.ItemsSource = targets;
        ServersRunnerBox.SelectedItem = targets.FirstOrDefault(t => t.Runner.Id == _config.VimpRunner) ?? targets.FirstOrDefault();
        _vimpServersFilling = false;
        if (ServersNameBox.Text.Length == 0) ServersNameBox.Text = _config.VimpPlayerName;

        var ready = targets.Count > 0 && VimpExe() != null;
        ServersInstallNotice.Visibility = ready ? Visibility.Collapsed : Visibility.Visible;
        ServersPlayBar.Visibility = ready ? Visibility.Visible : Visibility.Collapsed;
    }

    private void ServersRunner_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_vimpServersFilling || ServersRunnerBox.SelectedItem is not VimpPlayTarget target) return;
        _config.VimpRunner = target.Runner.Id;
        _configService.Save(_config);
    }

    private void ServersName_LostFocus(object sender, RoutedEventArgs e)
    {
        var name = ServersNameBox.Text.Trim();
        if (name == _config.VimpPlayerName) return;
        _config.VimpPlayerName = name;
        _configService.Save(_config);
    }

    private async void ServersJoin_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.Tag is not VimpServerRow server || _vimpJoining) return;
        if (VimpExe() is not { } exe || ServersRunnerBox.SelectedItem is not VimpPlayTarget target)
        {
            if (LocBox.Show("VI:MP is not installed for any runner yet. Install it now?", "Join server",
                    MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
                ShowVimpMod();
            return;
        }
        if (ModBusy())
        {
            LocBox.Show("A game is already starting or running from the launcher. Close it first.", "Join server",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        string? password = null;
        if (server.Locked && (password = AskVimpPassword(server)) == null) return;

        // A server lets in its own version or newer unless its owner said otherwise: ask before the game loads for nothing.
        string? switchTo = null;
        if (VimpVersionOf(server.Version) is { } wanted && VimpInstalledVersion() is { } have && CompareVimpVersions(have, wanted) < 0)
        {
            var answer = LocBox.Show($"{server.Name} runs VI:MP {wanted} and you have {have}. Switch to {wanted} and join?\n\nNo joins with {have}: most servers refuse an older version.",
                "Join server", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
            if (answer is not (MessageBoxResult.Yes or MessageBoxResult.No)) return;
            if (answer == MessageBoxResult.Yes) switchTo = wanted;
        }
        if (_vimpBusy || _vimpJoining) return;

        var args = new List<string> { "play", server.Address, "--larp", target.Program };
        if (_config.GameExe is { Length: > 0 } game && File.Exists(game)) args.AddRange(new[] { "--game", game });
        var name = ServersNameBox.Text.Trim();
        if (name.Length > 0) args.AddRange(new[] { "--name", name });
        if (password != null) args.AddRange(new[] { "--password", password });

        _vimpJoining = _vimpBusy = true;
        try
        {
            if (switchTo != null)
            {
                ServersJoinStatus.Text = $"Installing VI:MP {switchTo}...";
                var (updated, said) = await RunVimpAsync(exe, TimeSpan.FromMinutes(10), "update", "--to", await VimpPickForAsync(switchTo));
                if (updated != 0) { ServersJoinStatus.Text = "Could not switch the version: " + LastLines(said, 2); return; }
            }
            ServersJoinStatus.Text = $"Starting {target.Runner.Title} on {server.Name}...";
            // vimp play brings the client up to date, starts the game and returns; a minute is plenty for that.
            var (code, output) = await RunVimpAsync(exe, TimeSpan.FromSeconds(90), args.ToArray());
            ServersJoinStatus.Text = code == 0
                ? $"{target.Runner.Title} is starting on {server.Name}. The game connects once it has loaded."
                : "Could not join: " + LastLines(output, 2);
        }
        catch (Exception ex)
        {
            ServersJoinStatus.Text = "Could not join: " + ex.Message;
        }
        finally
        {
            _vimpJoining = _vimpBusy = false;
            RefreshVimpState();
        }
    }

    /// <summary>Asks for a locked server's password; null when the player cancels.</summary>
    private string? AskVimpPassword(VimpServerRow server)
    {
#if AVALONIA
        var box = new TextBox { PasswordChar = '•', Margin = new Thickness(0, 4, 0, 0), Padding = new Thickness(8, 6, 8, 6), MaxLength = 128 };
#else
        var box = new PasswordBox { Margin = new Thickness(0, 4, 0, 0), Padding = new Thickness(8, 6, 8, 6), MaxLength = 128 };
#endif
        var ok = new Button { Content = "Join", Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(18, 8, 18, 8), IsDefault = true };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true, Margin = new Thickness(8, 0, 0, 0) };
        var win = NewDialog("Join server", 440, 230);
        string? result = null;
#if AVALONIA
        ok.Click += (_, _) => { result = box.Text ?? ""; win.Close(); };
#else
        ok.Click += (_, _) => { result = box.Password; win.Close(); };
#endif
        win.Content = DialogLayout(new UIElement[] { Txt($"{server.Name} asks for a password.", 14, "Text.Heading"), box }, ok, cancel);
        win.Loaded += (_, _) => box.Focus();
        win.ShowDialog();
        return result;
    }
}
