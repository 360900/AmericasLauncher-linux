// SPDX-License-Identifier: GPL-2.0-only
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
#endif
using AmericasLauncher.Services;
using static AmericasLauncher.Services.Localizer;

namespace AmericasLauncher.Controls;

internal partial class PortwatchBrowser : UserControl
{
    private sealed record Choice(string? Key, string Label)
    {
        public override string ToString() => Label;
    }
    private sealed record Row(PortwatchMod Item)
    {
        public string Subtitle => T(PortwatchCatalog.Categories[Item.Category]) + "  ·  " + Item.Author;
        public string Icon => Item.Category switch
        {
            "menus" => "\uE700", "graphics" => "\uE7F4", "hooks" => "\uE943", "multiplayer" => "\uE716",
            "fixes" => "\uE90F", "launchers" => "\uE768", "fun" => "\uE7FC", _ => "\uE71D"
        };
        public override string ToString() => Item.Name;
    }

    private readonly TaskCompletionSource _closed = new(TaskCreationOptions.RunContinuationsAsynchronously);
    internal bool IsBusy => _operation != null;
    internal event Action<bool>? InstallingChanged;
    private readonly Func<IReadOnlyList<PortwatchRunner>> _runners;
    private readonly Func<string, PortwatchRunner?> _current;
    private readonly PortwatchClient _client;
    private PortwatchCatalog? _catalog;
    private CancellationTokenSource? _operation;
    private PortwatchPackage? _package;
    private PortwatchRunner? _destination;
    private bool _closing;
    private bool _filtering;
    private PortwatchMod? Selected => (Results.SelectedItem as Row)?.Item;
    private string? Build => (Runner.SelectedItem as Choice)?.Key;
    internal string? BuiltIn { get; private set; }

    internal PortwatchBrowser(Func<IReadOnlyList<PortwatchRunner>> runners,
        Func<string, PortwatchRunner?> current, PortwatchClient? client = null)
    {
        _runners = runners;
        _current = current;
        _client = client ?? new PortwatchClient();
        InitializeComponent();
        Exit.Tag = RightToLeft ? "\uE72A" : "\uE72B";
        Loaded += (_, _) => Search.Focus();
        Category.Items.Add(new Choice(null, T("All categories")));
        foreach (var pair in PortwatchCatalog.Categories) Category.Items.Add(new Choice(pair.Key, T(pair.Value)));
        Category.SelectedIndex = 0;
        Sort.ItemsSource = new[] { T("Most liked"), T("Newest"), T("Name") };
        Sort.SelectedIndex = 0;
        Actions.Visibility = Details.Visibility = Visibility.Collapsed;
    }

    internal async Task BrowseAsync()
    {
        Localizer.Apply(this);
        await ReloadAsync();
        await _closed.Task;
    }

    internal void Close()
    {
        _closing = true;
        if (_operation != null)
        {
            // Wait for staging or rollback to finish before releasing the runner settings.
            _operation.Cancel();
            return;
        }
        _package?.Dispose();
        _closed.TrySetResult();
    }

    internal void GoBack()
    {
        if (_operation != null) _operation.Cancel();
        else if (_package != null) LeavePreview();
        else Close();
    }

    private void Exit_Click(object sender, RoutedEventArgs e) => GoBack();
    private async void Refresh_Click(object sender, RoutedEventArgs e) => await ReloadAsync();
    private Task ReloadAsync() => RunAsync("Loading Portwatch mods…", LoadCatalogAsync, refreshing: true);

    private async Task LoadCatalogAsync(CancellationToken token)
    {
        // Keep the current results and the user's live filter choices until a replacement is ready.
        var fresh = await _client.FetchAsync(token);
        token.ThrowIfCancellationRequested();
        var runners = _runners();
        var previous = Build;
        var onlyWorking = Compatible.IsChecked == true;
        _filtering = true;
        try
        {
            Runner.Items.Clear();
            Runner.Items.Add(new Choice(null, T(runners.Count == 0 ? "No eligible runners" : "Choose a runner")));
            foreach (var runner in runners) Runner.Items.Add(new Choice(runner.Build, runner.Name));
            Runner.SelectedIndex = runners.ToList().FindIndex(r => r.Build == previous) + 1;
            Runner.IsEnabled = runners.Count > 0;
            Compatible.IsEnabled = Build != null;
            Compatible.IsChecked = onlyWorking && Build != null;
        }
        finally { _filtering = false; }

        var refreshing = _catalog != null;
        _catalog = fresh;
        Filter(refreshing);
        Notify(fresh.SnapshotOnly ? "Live reports are unavailable. Showing Portwatch’s published catalog." : "");
    }

    private void Filters_Changed(object sender, RoutedEventArgs e)
    {
        Hint.Visibility = (Search.Text ?? "").Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        if (!_filtering && _catalog != null) Filter();
    }

    private void Runner_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (_filtering) return;
        Compatible.IsEnabled = Build != null;
        if (Build == null) Compatible.IsChecked = false;
        if (_catalog != null) Filter();
    }

    private void Filter(bool refreshing = false)
    {
        if (_catalog == null) return;
        var previous = Selected?.Id;
#if AVALONIA
        var scroll = refreshing ? Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(Results).OfType<ScrollViewer>().FirstOrDefault() : null;
#else
        var scroll = refreshing ? Results.Template?.FindName("Scroller", Results) as ScrollViewer : null;
#endif
        double offset = scroll == null ? 0 : ScrollOffset(scroll);
        var search = (Search.Text ?? "").Trim();
        var category = (Category.SelectedItem as Choice)?.Key;
        var build = Compatible.IsChecked == true ? Build : null;
        var matches = _catalog.Mods.Where(m => m.Matches(search, category, build));
        var sorted = Sort.SelectedIndex switch
        {
            1 => matches.OrderByDescending(m => m.Listed),
            2 => matches.OrderBy(m => m.Name, StringComparer.CurrentCultureIgnoreCase),
            _ => matches.OrderByDescending(m => m.Likes).ThenByDescending(m => m.Stars)
        };
        var rows = sorted.Select(m => new Row(m)).ToList();
        // Keeping the same project while changing runner does not raise SelectionChanged.
        // Refresh compatibility and discard any release choice made for the old runner.
        _filtering = true;
        try
        {
            Results.ItemsSource = rows;
            Results.SelectedItem = rows.Find(r => r.Item.Id == previous)
                ?? rows.FirstOrDefault(r => r.Item.Category != "launchers") ?? rows.FirstOrDefault();
        }
        finally { _filtering = false; }
        bool sameProject = refreshing && previous != null && previous == Selected?.Id;
        ShowDetails(sameProject);
        if (sameProject && scroll != null) ScrollTo(scroll, offset);
        else if (Results.SelectedItem != null) Results.ScrollIntoView(Results.SelectedItem);
        Count.Text = $"{rows.Count} / {_catalog.Mods.Count}";
        Empty.Text = rows.Count == 0 ? T("No matching mods. Try a different search or filter.") : "";
        Empty.Visibility = rows.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

#if AVALONIA
    private static double ScrollOffset(ScrollViewer view) => view.Offset.Y;
    private static void ScrollTo(ScrollViewer view, double offset) => view.Offset = view.Offset.WithY(offset);
#else
    private static double ScrollOffset(ScrollViewer view) => view.VerticalOffset;
    private static void ScrollTo(ScrollViewer view, double offset) => view.ScrollToVerticalOffset(offset);
#endif

    private void Results_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (!_filtering) ShowDetails();
    }

    private void ShowDetails(bool keepPosition = false)
    {
        if (_operation == null) Notify("");
        Files.Visibility = Visibility.Collapsed;
        Files.ItemsSource = null;
        var mod = Selected;
        Actions.Visibility = Details.Visibility = mod == null ? Visibility.Collapsed : Visibility.Visible;
        if (mod == null) return;
        if (!keepPosition) Details.ScrollToTop();
        Badge.Text = T(PortwatchCatalog.Categories[mod.Category]) + (mod.Version.Length > 0 ? "  ·  " + mod.Version : "");
        ModName.Text = mod.Name;
        Repo.Text = mod.Host + "/" + mod.Repo;
        Summary.Text = mod.Description.Length > 0 ? mod.Description : T("See the creator’s page for details.");
        Reports.ItemsSource = mod.Reports;
        ReportNote.Text = mod.Reports.Count == 0 ? T("No compatibility reports yet.") : "";
        RunnerNote.Text = mod.BuiltIn != null ? T("Choose a runner in the built-in installer.")
            : !mod.CanCheckRelease ? T("Follow the creator’s setup instructions for this project.")
            : Build == null ? T(Runner.Items.Count == 1 ? "Install a supported runner, then refresh." : "Choose a runner to review the install.")
            : Compatibility(mod);
        Review.Content = T(mod.BuiltIn != null ? "Open installer" : mod.CanCheckRelease ? "Review install" : "View project");
        Review.IsEnabled = !mod.CanCheckRelease || Build != null;
    }

    private string Compatibility(PortwatchMod mod)
    {
        var report = mod.Reports.FirstOrDefault(w => w.Build == Build);
        return report == null ? T("No reports for this runner. Check compatibility with the creator.")
            : report.Label + "  ·  " + T(report.Positive ? "Reported working" : "Compatibility is uncertain. Check the creator’s instructions.");
    }

    private void Files_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (Files.Visibility == Visibility.Visible) Review.IsEnabled = Files.SelectedItem != null;
    }

    private async void Review_Click(object sender, RoutedEventArgs e)
    {
        if (_operation != null || Selected is not { } mod) return;
        if (mod.BuiltIn != null) { BuiltIn = mod.BuiltIn; Close(); return; }
        if (!mod.CanCheckRelease) { Open(mod.RepoUrl); return; }
        if (Build is not { } build) return;
        await RunAsync("Checking the latest release…", async token =>
        {
            var runner = _current(build);
            if (runner == null) throw new IOException("The runner changed or is busy. Check the selection and try again.");
            if (Files.SelectedItem is not PortwatchAsset asset)
            {
                var choices = await _client.ReleasesAsync(mod, token);
                token.ThrowIfCancellationRequested();
                if (choices.Count == 0) { Notify("No supported release file with a SHA-256 was found. Open the creator’s page."); return; }
                if (choices.Count > 1)
                {
                    Files.ItemsSource = choices;
                    Files.Visibility = Visibility.Visible;
                    Review.IsEnabled = false;
                    Notify("Choose the release file for your runner.");
                    return;
                }
                asset = choices[0];
            }
            if (asset.Repo != mod.Repo) throw new InvalidDataException("The selection changed. Try again.");
            Progress.IsIndeterminate = false;
            Progress.Value = 0;
            BusyLabel.Text = T("Downloading and checking files…") + "  " + asset.Name;
            var progress = new Progress<long>(bytes =>
            {
                if (_operation?.Token == token) Progress.Value = (double)bytes / asset.Size;
            });
            using var file = await _client.DownloadAsync(asset, progress, token);
            var ready = await Task.Run(() => PortwatchPackage.Prepare(file, asset.Name, runner, token), token);
            try
            {
                token.ThrowIfCancellationRequested();
                if (mod != Selected || Build != build || _current(build) != runner)
                    throw new IOException("The runner changed or is busy. Check the selection and try again.");
                PreviewName.Text = $"{mod.Name}  {asset.Tag}   →   {runner.Name}";
                PreviewSource.Text = $"{mod.RepoUrl}  ·  {asset.Label}";
                PreviewDigest.Text = "SHA-256  " + asset.Sha256;
                PreviewCompatibility.Text = Compatibility(mod);
                if (runner.Build is "revictory" or "victory-bogdy" or "victory-sandbar" && ready.UsesModsFolder)
                    PreviewCompatibility.Text += "\n" + T("VIctory runners share their mods folder.");
                InstallPaths.ItemsSource = ready.Paths.ToList();
            }
            catch { ready.Dispose(); throw; }
            _package = ready;
            _destination = runner;
            Catalog.Visibility = Visibility.Collapsed;
            Preview.Visibility = Visibility.Visible;
            ReviewScroll.ScrollToTop();
            Refresh.Visibility = Visibility.Collapsed;
            Notify("");
        });
        if (_closing) return;
        if (_package != null) Back.Focus();
        else if (Files.IsVisible && Files.SelectedItem == null)
        {
            Files.Focus();
            Files.IsDropDownOpen = true;
        }
    }

    private async void Install_Click(object sender, RoutedEventArgs e)
    {
        if (_package is not { } package || _destination is not { } runner || _operation != null) return;
        await RunAsync("Installing…", async token =>
        {
            InstallingChanged?.Invoke(true);
            try
            {
                await Task.Run(() => package.Install(() => Dispatcher.Invoke(() => _current(runner.Build)), token), token);
                Notify(T("Installed") + "  ·  " + Selected?.Name + "  →  " + runner.Name);
            }
            finally
            {
                InstallingChanged?.Invoke(false);
                LeavePreview();
            }
        });
    }

    private void LeavePreview()
    {
        _package?.Dispose();
        _package = null;
        _destination = null;
        InstallPaths.ItemsSource = null;
        Preview.Visibility = Visibility.Collapsed;
        Catalog.Visibility = Refresh.Visibility = Visibility.Visible;
        if (_operation == null) Review.Focus();
    }

    private async Task RunAsync(string message, Func<CancellationToken, Task> action, bool refreshing = false)
    {
        if (_operation != null || _closing) return;
        using var cancellation = _operation = new CancellationTokenSource();
        // Browsing remains available on refresh. Only a release review locks its input choices.
        Catalog.IsEnabled = refreshing;
        Actions.IsEnabled = Preview.IsEnabled = Refresh.IsEnabled = false;
        Progress.IsIndeterminate = true;
        Toolbar.Visibility = Visibility.Collapsed;
        Busy.Visibility = Visibility.Visible;
        BusyLabel.Text = T(message);
        Notify("");
        try { await action(cancellation.Token); }
        catch (OperationCanceledException) { Notify(cancellation.IsCancellationRequested ? "Cancelled." : "The request timed out. Try again."); }
        catch (HttpRequestException ex) when (ex.StatusCode is HttpStatusCode.Forbidden or HttpStatusCode.TooManyRequests)
        { Notify("GitHub is limiting requests. Try again later or open the creator’s page."); }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        { Notify("No published release was found. Open the creator’s page."); }
        catch (Exception ex) { Notify(ex.Message); }
        finally
        {
            _operation = null;
            Busy.Visibility = Visibility.Collapsed;
            Toolbar.Visibility = Visibility.Visible;
            Catalog.IsEnabled = Actions.IsEnabled = Preview.IsEnabled = Refresh.IsEnabled = true;
            if (_closing) Close();
        }
    }

    private void Notify(string message)
    {
        Feedback.Visibility = message.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
        Status.Text = T(message);
        Status.ToolTip = Status.Text;
    }

    private void Browser_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape && !new[] { Category, Sort, Runner, Files }.Any(box => box.IsDropDownOpen))
        {
            GoBack();
            e.Handled = true;
        }
#if AVALONIA
        if (e.Key == Key.F && e.KeyModifiers == KeyModifiers.Control && Catalog.IsVisible)
#else
        if (e.Key == Key.F && Keyboard.Modifiers == ModifierKeys.Control && Catalog.IsVisible)
#endif
        {
            Search.Focus();
            Search.SelectAll();
            e.Handled = true;
        }
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => _operation?.Cancel();
    private void Back_Click(object sender, RoutedEventArgs e) => LeavePreview();
    private void Site_Click(object sender, RoutedEventArgs e) => Open("https://portwatch-vi.xyz/mods/");
    private void Project_Click(object sender, RoutedEventArgs e) => Open(Selected?.ProjectUrl);
    private void Source_Click(object sender, RoutedEventArgs e) => Open(Selected?.RepoUrl);
    private void Open(string? url)
    {
        if (url == null) return;
        try { AmericasLauncher.Services.ExternalLink.Open(url); }
        catch (Win32Exception ex) { Notify(ex.Message); }
    }
}
