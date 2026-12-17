// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

public partial class MainWindow
{
    // ---- Custom Runners: rename (Launch page, pencil on the card) -----------------------------------------------

    private void ApplyCustomRunnerNames()
    {
        foreach (var p in _profiles.Where(p => p.IsCustom))
            if (_config.CustomRunnerNames.TryGetValue(p.Id, out var name) && !string.IsNullOrWhiteSpace(name))
                p.Name = name;
    }

    private void RenameRunner_Click(object sender, RoutedEventArgs e)
    {
        e.Handled = true;   // not a click on the card
        if (sender is not Button { Tag: RunnerProfile profile } || !profile.IsCustom) return;
        var name = AskText("Rename runner", "Name for this Custom Runner:", profile.Name);
        if (name != null) SetCustomRunnerName(profile, name);
    }

    private void SetCustomRunnerName(RunnerProfile profile, string name)
    {
        name = name.Trim();
        if (name.Length == 0) return;
        if (name.Length > 40) name = name[..40];
        if (name == profile.Name) return;
        profile.Name = name;
        _config.CustomRunnerNames[profile.Id] = name;
        _configService.Save(_config);
        UpdateOneClickState();
    }

    /// <summary>A small window in the launcher's colours with one text box. Null when cancelled.</summary>
    private string? AskText(string title, string label, string initial)
    {
        var box = new TextBox
        {
            Text = initial, Background = Themed("Surface.Field"), Foreground = Themed("Text.Heading"), CaretBrush = Themed("Text.Heading"),
            BorderBrush = Themed("Border.Card"), Padding = new Thickness(10, 8, 10, 8), FontSize = 13, MaxLength = 40
        };
        string? result = null;
        var win = NewDialog(title, 420, 190);
        var ok = new Button { Content = "OK", Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(22, 8, 22, 8), IsDefault = true, Margin = new Thickness(0, 0, 8, 0) };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        ok.Click += (_, _) => { result = box.Text ?? ""; win.Close(); };
        cancel.Click += (_, _) => win.Close();
        win.Content = DialogLayout(new UIElement[] { Txt(label), box }, ok, cancel);
        win.Loaded += (_, _) => { box.Focus(); box.SelectAll(); };
        win.ShowDialog();
        return result;
    }

    /// <summary>A colour token from Themes/ModernTheme.xaml (see <see cref="ThemeBrushes"/>).</summary>
    private static Brush Themed(string key) => ThemeBrushes.Get(key);

    private static TextBlock Txt(string text, double size = 13, string color = "Text.BodyMuted") => new()
    {
        Text = text, FontSize = size, Foreground = Themed(color), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 8)
    };

    private Window NewDialog(string title, double width, double height)
    {
        var win = new Window
        {
            Title = title, Owner = this, Width = width, Height = height, WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Background = Themed("Surface.Dialog"), Foreground = Themed("Text.Heading"), ShowInTaskbar = false, ResizeMode = ResizeMode.CanResize
        };
        ThemeService.ApplyWindowTheme(win);
        win.Loaded += (_, _) => Localizer.Apply(win);   // the launcher language
        return win;
    }

    private static UIElement DialogLayout(IEnumerable<UIElement> body, params Button[] buttons)
    {
        var stack = new StackPanel();
        foreach (var e in body) stack.Children.Add(e);
        return DialogLayout(stack, buttons);
    }

    private static UIElement DialogLayout(UIElement body, params Button[] buttons)
    {
        var grid = new Grid { Margin = new Thickness(20) };
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.Children.Add(body);
        var bar = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 14, 0, 0) };
        foreach (var b in buttons) bar.Children.Add(b);
        Grid.SetRow(bar, 1);
        grid.Children.Add(bar);
        return grid;
    }

    // ---- Home > Quick Play --------------------------------------------------------------------------------------

    // Quick Play for the CNF runners: the setup stores "cnf:original", "cnf:community" or "cnf:amd" as the runner id.
    private static CnfRunner? QuickCnfRunner(string id) => id switch
    {
        "cnf:original" => CnfRunner.Original,
        "cnf:community" => CnfRunner.Community,
        "cnf:amd" => CnfRunner.Amd,
        "cnf:gimzzy" => CnfRunner.Gimzzy,
        _ => null
    };

    private static string QuickCnfId(CnfRunner r) => r switch
    {
        CnfRunner.Community => "cnf:community",
        CnfRunner.Amd => "cnf:amd",
        CnfRunner.Gimzzy => "cnf:gimzzy",
        _ => "cnf:original"
    };

    private static string QuickCnfName(CnfRunner r) => CnfDisplayName(r);

    private CnfRunner? OneClickCnf => QuickCnfRunner(_config.OneClickRunnerId);

    /// <summary>The selected executable exists inside the selected game folder.</summary>
    private bool GameSetupDone => GamePathProblem() == null;

    /// <summary>Settings: the label and the Game Folder card turn red while the Game Folder or the Game Executable is missing.</summary>
    private void UpdateGameSetupIndicators()
    {
        if (SettingsNavLabel == null || GameSetupCard == null) return;
        if (GameSetupDone)
        {
            SettingsNavLabel.ClearValue(TextBlock.ForegroundProperty);
            GameSetupCard.SetResourceReference(Border.BorderBrushProperty, "Border.Card");
            GameSetupCard.BorderThickness = new Thickness(1);
        }
        else
        {
            SettingsNavLabel.SetResourceReference(TextBlock.ForegroundProperty, "Status.DangerStrong");
            GameSetupCard.SetResourceReference(Border.BorderBrushProperty, "Status.DangerStrong");
            GameSetupCard.BorderThickness = new Thickness(2);
        }
    }

    private string? _bannerArtFile;
    private bool _bannerArtApplied;

    /// <summary>A file in the Game Folder. The dump's names come in either case (XBS_Splash.png), which only matters on Linux.</summary>
    private string GameFile(string name)
    {
        var path = Path.Combine(_config.GameFolder, name);
#if AVALONIA
        if (!File.Exists(path) && Directory.Exists(_config.GameFolder))
            return Directory.EnumerateFiles(_config.GameFolder)
                .FirstOrDefault(f => Path.GetFileName(f).Equals(name, StringComparison.OrdinalIgnoreCase)) ?? path;
#endif
        // Some installations keep the picture under game instead.
        var nested = Path.Combine(_config.GameFolder, "game", name);
        return !File.Exists(path) && File.Exists(nested) ? nested : path;
    }

    private BitmapImage? LoadGameImage(string fileName)
    {
        if (string.IsNullOrEmpty(_config.GameFolder)) return null;
        var file = GameFile(fileName);
        if (!File.Exists(file)) return null;
#if AVALONIA
        try { return new BitmapImage(file); }
        catch (Exception) { return null; }
    }
#else
        try
        {
            var bmp = new Imaging.BitmapImage();
            bmp.BeginInit();
            bmp.CacheOption = Imaging.BitmapCacheOption.OnLoad;   // the file is not locked
            bmp.UriSource = new Uri(file, UriKind.Absolute);
            bmp.EndInit();
            bmp.Freeze();
            return bmp;
        }
        catch (Exception) { return null; }
    }
#endif

    /// <summary>The cover art the launcher was built with (assets\covers\cover.png or .jpg), or null when there is none.</summary>
    internal static BitmapImage? LoadCoverArt() => CoverArt.Value;

    private static readonly Lazy<BitmapImage?> CoverArt = new(ReadCoverArt);

    private static BitmapImage? ReadCoverArt()
    {
        var assembly = typeof(MainWindow).Assembly;
        var name = assembly.GetManifestResourceNames().FirstOrDefault(n => n.StartsWith("covers/cover.", StringComparison.OrdinalIgnoreCase));
        if (name == null) return null;
        try
        {
            using var stream = assembly.GetManifestResourceStream(name)!;
#if AVALONIA
            return new BitmapImage(stream);
#else
            var bmp = new Imaging.BitmapImage();
            bmp.BeginInit();
            bmp.CacheOption = Imaging.BitmapCacheOption.OnLoad;   // the stream is closed after this
            bmp.StreamSource = stream;
            bmp.EndInit();
            bmp.Freeze();
            return bmp;
#endif
        }
        catch (Exception) { return null; }   // not a picture: the game's splash is used
    }

    /// <summary>Launch, CNF and the runner pages show the cover art, else the game's own splash (xbs_splash.png in the Game
    /// Folder). Without either the banners are a plain dark surface.</summary>
    private void UpdateBannerArt()
    {
#if !AVALONIA
        if (LaunchBannerArt == null || CnfBannerArt == null) return;
#endif
        string? file = string.IsNullOrEmpty(_config.GameFolder) ? null : GameFile("xbs_splash.png");
        if (_bannerArtApplied && file == _bannerArtFile) return;
        _bannerArtApplied = true;
        _bannerArtFile = file;

        if (LoadCoverArt() is { } cover)
        {
            ApplyKeyArt(cover);
            return;
        }
        var art = LoadGameImage("xbs_splash.png");
        if (art == null)
        {
            LaunchBanner.SetResourceReference(BackgroundProperty, "Surface.Card");
            CnfBanner.SetResourceReference(BackgroundProperty, "Surface.Card");
            NvidiaBanner.SetResourceReference(BackgroundProperty, "Surface.Card");
            return;
        }
#if AVALONIA
        foreach (var banner in new[] { LaunchBanner, CnfBanner, NvidiaBanner })
            banner.Background = new ImageBrush(art) { Stretch = Stretch.UniformToFill };
    }
#else
        LaunchBanner.Background = LaunchBannerArt;
        CnfBanner.Background = CnfBannerArt;
        // Launch, CNF and Darner's page show the whole splash the same way, a little higher so the VI sits mid-banner;
        // Launch and CNF are narrower (their list sits beside them), so there it moves right to clear the text.
        PinBannerArt(LaunchBanner, LaunchBannerArt, art, 1400, 0.5, -40, 160);
        PinBannerArt(CnfBanner, CnfBannerArt, art, 1400, 0.5, -40, 160);
        NvidiaBanner.Background = NvidiaBannerArt;
        PinBannerArt(NvidiaBanner, NvidiaBannerArt, art, 1400, 0.5, -40);
    }
#endif

#if !AVALONIA
    /// <summary>Draws the art at a fixed width (in DIPs), centred in its banner, instead of stretching it to the banner:
    /// resizing the window then only shows more or less of its sides, and nothing zooms or drifts.</summary>
    private static void PinBannerArt(FrameworkElement host, ImageBrush brush,
                                     ImageSource src, double baseWidth, double anchorY, double shiftY, double shiftX = 0,
                                     Rect? crop = null)
    {
        var box = crop ?? new Rect(0, 0, 1, 1);   // the part of the picture to show, in 0..1 units
        brush.ImageSource = src;
        brush.Viewbox = box;
        brush.Stretch = Stretch.Fill;
        brush.ViewportUnits = BrushMappingMode.Absolute;
        var ratio = src.Width > 0 ? (src.Height * box.Height) / (src.Width * box.Width) : 9.0 / 16;
        void Place()
        {
            var w = host.ActualWidth; var h = host.ActualHeight;
            if (w <= 0 || h <= 0) return;
            // Fixed size, but always wide enough to run past both edges of the banner (shift included, plus a bleed
            // that hides the splash's own dark outer frame), so the art never stops short of the card's edge.
            const double bleed = 24;
            var width = Math.Max(Math.Max(baseWidth, w + 2 * Math.Abs(shiftX) + 2 * bleed), (h + 2 * bleed) / ratio);
            var height = width * ratio;
            // anchorY: 0 = top edge, 0.5 = centred, 1 = bottom edge
            brush.Viewport = new Rect((w - width) / 2 + shiftX, (h - height) * anchorY + shiftY, width, height);
        }
        // Each brush's latest placement lives in the host's Tag, so new art (and the slide layers) follow every resize.
        if (host.Tag is not Dictionary<ImageBrush, Action> placements)
        {
            placements = new Dictionary<ImageBrush, Action>();
            host.Tag = placements;
            host.SizeChanged += (_, _) => { foreach (var place in placements.Values) place(); };
        }
        placements[brush] = Place;
        Place();
    }
#endif

    /// <summary>The Home banner: the game picture (xbs_splash.png in the Game Folder) once Quick Play is set up, else the launcher's own.</summary>
    private void UpdateQuickPlayImage()
    {
        UpdateBannerArt();
        if (QuickPlayImage == null) return;
        var setupDone = OneClickProfile != null || OneClickCnf != null;
        string? file = null;
        string hint;
        if (!GameSetupDone)
            hint = "Choose the Game Folder and the Game Executable in Settings. The game picture will show here once Quick Play is set up.";
        else if (!setupDone)
            hint = "The game picture will show here after the Quick Play setup.";
        else
        {
            file = GameFile("xbs_splash.png");
            if (!File.Exists(file)) { file = null; hint = "xbs_splash.png was not found in the Game Folder."; }
            else hint = "";
        }
        if (file != null)
        {
            var bmp = LoadGameImage("xbs_splash.png");
            if (bmp != null)
            {
                // Cut from the picture's exact centre (ApplyQuickPlayCrop), not from the top left.
                QuickPlayImage.Fill = new ImageBrush(bmp);
                QuickPlayImage.SizeChanged -= QuickPlayImage_SizeChanged;
                QuickPlayImage.SizeChanged += QuickPlayImage_SizeChanged;
                ApplyQuickPlayCrop();
                QuickPlayImage.Visibility = Visibility.Visible;
                QuickPlayImageHint.Visibility = Visibility.Collapsed;
                return;
            }
            hint = "xbs_splash.png could not be read.";
        }
#if AVALONIA
        // No game picture yet: the launcher's own skyline, so Home is never an empty box.
        QuickPlayImage.SizeChanged -= QuickPlayImage_SizeChanged;   // the splash's crop does not apply to it
        QuickPlayImage.Fill = QuickPlayDefaultArt.Value;
        QuickPlayImage.Visibility = Visibility.Visible;
#else
        else hint = found ? "xbs_splash.png could not be read." : "xbs_splash.png was not found in the Game Folder.";
        // No game picture yet: the launcher's own skyline, so Home is never an empty box.
        QuickPlayImage.SizeChanged -= QuickPlayImage_SizeChanged;   // the splash's crop does not apply to it
        QuickPlayImage.Fill = QuickPlayDefaultArt.Value;
        QuickPlayImage.Visibility = Visibility.Visible;
#endif
        QuickPlayImageHint.Text = hint;
        QuickPlayImageHint.Visibility = Visibility.Visible;
    }

#if AVALONIA
    private static readonly Lazy<ImageBrush> QuickPlayDefaultArt = new(() =>
        new ImageBrush(new Bitmap(Avalonia.Platform.AssetLoader.Open(new Uri("avares://AmericasLauncher/assets/background.jpg"))))
        { Stretch = Stretch.UniformToFill });
#else
    private static readonly Lazy<System.Windows.Media.ImageBrush> QuickPlayDefaultArt = new(() =>
        new System.Windows.Media.ImageBrush(new System.Windows.Media.Imaging.BitmapImage(
            new Uri("pack://application:,,,/AmericasLauncher;component/assets/background.jpg")))
        { Stretch = System.Windows.Media.Stretch.UniformToFill });
#endif

    private bool _oneClickUpdateReady;   // the button says "Update" (a check found something)

    private RunnerProfile? OneClickProfile =>
        string.IsNullOrEmpty(_config.OneClickRunnerId) ? null : _profiles.FirstOrDefault(p => p.Id == _config.OneClickRunnerId);

    private void UpdateOneClickState()
    {
        if (OneClickInfoText == null) return;
        var p = OneClickProfile;
        var cnf = OneClickCnf;
        var has = p != null || cnf != null;
        var nvidia = p != null && IsNvidiaProfile(p);
        if (QuickPlayRunnerName != null)
            QuickPlayRunnerName.Text = !has ? "" : cnf is { } rc ? QuickCnfName(rc) : p!.Name;
        OneClickInfoText.Text = has
            ? cnf is { } c
                ? $"Runner: {QuickCnfName(c)}. Check Update, then Play Series S or Series X."
                : $"Runner: {p!.Name}. Check Update, Build, then Play."
            : "Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play.";
        OneClickSetupButton.Visibility = has ? Visibility.Collapsed : Visibility.Visible;
        OneClickCheckButton.Visibility = OneClickPlayButton.Visibility = has ? Visibility.Visible : Visibility.Collapsed;
        OneClickBuildButton.Visibility = has && cnf == null ? Visibility.Visible : Visibility.Collapsed;
        OneClickCheckButton.Content = _oneClickUpdateReady ? "Update" : "Check Update";
        OneClickBuildButton.IsEnabled = has && !nvidia;
        OneClickBuildButton.ToolTip = nvidia ? "Darner has nothing to build: Update downloads darner.exe." : null;
        OneClickChangeButton.IsEnabled = p != null;
        OneClickDeleteButton.IsEnabled = has;
        if (!has) OneClickStatusText.Text = "";
        UpdateQuickPlayImage();
        UpdateGameSetupIndicators();
    }

    private void OneClickGear_Click(object sender, RoutedEventArgs e) => OneClickMenu.IsOpen = !OneClickMenu.IsOpen;

    private void OneClickDelete_Click(object sender, RoutedEventArgs e)
    {
        OneClickMenu.IsOpen = false;
        if (OneClickProfile == null && OneClickCnf == null) return;
        if (LocBox.Show("Delete the Quick Play setup? Installed runners and their settings are kept.", "Delete Setup",
                MessageBoxButton.OKCancel, MessageBoxImage.Question) != MessageBoxResult.OK) return;
        _config.OneClickRunnerId = "";
        _configService.Save(_config);
        _oneClickUpdateReady = false;
        UpdateOneClickState();
    }

    private void OneClickChange_Click(object sender, RoutedEventArgs e)
    {
        OneClickMenu.IsOpen = false;
        if (OneClickProfile is { } p) ShowRunnerSettingsPopup(p, finishSetup: false);
    }

    /// <summary>New Setup from Home: asks before it replaces an existing setup, then shows the list.</summary>
    private void OneClickNewSetup_Click(object sender, RoutedEventArgs e)
    {
        OneClickMenu.IsOpen = false;
        if (OneClickProfile != null || OneClickCnf != null)
        {
            if (LocBox.Show("Start a new setup? It replaces the current one.", "New Setup", MessageBoxButton.OKCancel, MessageBoxImage.Question) != MessageBoxResult.OK)
                return;
        }
        ShowNewSetup(null);
    }

    /// <summary>
    /// The New Setup list: the three CNF runners and Gimzzy, then the launcher's runners. Used from Home and from the
    /// welcome setup (owner = that window, so the list stays on top of it).
    /// </summary>
    internal void ShowNewSetup(Window? owner)
    {
        var items = new List<object>
        {
            new CnfListItem(CnfRunner.Original), new CnfListItem(CnfRunner.Community), new CnfListItem(CnfRunner.Amd), new CnfListItem(CnfRunner.Gimzzy),
        };
        items.AddRange(_profiles.Where(p => !p.IsCustom));   // Custom Runners are not offered in Quick Play
        var list = new ListBox
        {
            ItemsSource = items, DisplayMemberPath = "Name", Background = Themed("Surface.Field"), Foreground = Themed("Text.Heading"),
            BorderBrush = Themed("Border.Card"), FontSize = 13, Height = 260, SelectedIndex = 0
        };
        object? picked = null;
        var win = NewDialog("New Setup", 460, 440);
        if (owner != null) win.Owner = owner;
        var next = new Button { Content = "Next", Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(22, 8, 22, 8), IsDefault = true, Margin = new Thickness(0, 0, 8, 0) };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        next.Click += (_, _) => { picked = list.SelectedItem; if (picked != null) win.Close(); };
        cancel.Click += (_, _) => win.Close();
#if AVALONIA
        list.DoubleTapped += (_, _) =>
#else
        list.MouseDoubleClick += (_, _) =>
#endif
  { picked = list.SelectedItem; if (picked != null) win.Close(); };
        win.Content = DialogLayout(new UIElement[] { Txt("1. Choose the runner for Quick Play:", 14, "Text.Heading"), list }, next, cancel);
        win.ShowDialog();
        RouteNewSetup(picked, owner);
    }

    /// <summary>Starts the setup of the runner chosen in New Setup, or of a runner picked by its button in the welcome setup.</summary>
    internal void RouteNewSetup(object? picked, Window? owner)
    {
        if (picked is CnfListItem cnf)
        {
            // CNF installs on its own page and asks its questions in that page's log, which the welcome setup would
            // cover and block: the welcome setup ends first.
            if (owner is WelcomeSetupWindow welcome) welcome.FinishAndContinue(() => StartCnfQuickSetup(cnf.Runner));
            else StartCnfQuickSetup(cnf.Runner);
            return;
        }
        if (picked is not RunnerProfile profile) return;
        if (profile.Id is "vodka" or "vodka-rdna" or "sandbar" or "victory-bogdy") ShowQuickSetupDialog(profile, owner);   // MainWindow.QuickSetup.cs
        else if (profile.Id == "minixs") ShowMiniXsQuickSetup(owner);
        else ShowRunnerSettingsPopup(profile, finishSetup: true, owner: owner);
    }

    /// <summary>One CNF runner in the New Setup list.</summary>
    internal sealed record CnfListItem(CnfRunner Runner)
    {
        public string Name => CnfDisplayName(Runner);
    }

    /// <summary>The CNF setup started from Quick Play; it is finished when its configure ends.</summary>
    private CnfRunner? _quickSetupCnf;

    /// <summary>Installs the chosen CNF version (when it is not there yet); its configure then finishes the setup.</summary>
    private void StartCnfQuickSetup(CnfRunner r)
    {
        if (GamePathProblem() is { } problem)
        {
            LocBox.Show(problem, "Quick Play", MessageBoxButton.OK, MessageBoxImage.Information);
            ShowGameSettings();
            return;
        }
        if (!OpenCnfSection(r)) return;   // CNF is busy with another version: that one stays the shown one
        if (CnfFilesPresent && !CnfConfigureIsPending(r))
        {
            FinishQuickSetupCnf(r);   // already installed and configured: nothing to download or configure
            return;
        }
        if (_cnfBusy || _cnfRunning)
        {
            LocBox.Show("Wait until CNF has finished.", "Quick Play", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        _quickSetupCnf = r;
        if (CnfFilesPresent) ConfigureQuickSetupCnf();   // installed, but its configure was stopped or failed: only that is run again
        else CnfInstallLast_Click(this, new RoutedEventArgs());
    }

    /// <summary>Runs configure for a CNF version whose files are already there, and ends the setup by its result.</summary>
    private async void ConfigureQuickSetupCnf()
    {
        try
        {
            QuickSetupCnfConfiguring();
            EndQuickSetupCnf(await CnfConfigureAsync());
        }
        catch (Exception ex)
        {
            _quickSetupCnf = null;
            CnfLog("ERROR: " + ex.Message);
        }
    }

    /// <summary>Ends a Quick Play setup that waited on configure: completed when configure finished, not completed otherwise.</summary>
    private void EndQuickSetupCnf(bool configured)
    {
        if (_quickSetupCnf is not { } quick) return;
        if (configured) FinishQuickSetupCnf(quick);
        else FailQuickSetupCnf();
    }

    /// <summary>Configure was stopped or failed: the setup is not saved, and the user is told how to finish it.</summary>
    private void FailQuickSetupCnf()
    {
        _quickSetupCnf = null;
        LocBox.Show("The setup was not completed: configure did not finish. Check the log, then choose this CNF version in Quick Play again to run configure again.",
            "Quick Play", MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    /// <summary>Called when the CNF configure starts: Original CNF needs its answers from the log, so the user is pointed there.</summary>
    private void QuickSetupCnfConfiguring()
    {
        if (_quickSetupCnf != CnfRunner.Original) return;
        Dispatcher.BeginInvoke(new Action(() =>
            LocBox.Show("Please select the required information from the log.", "Quick Play", MessageBoxButton.OK, MessageBoxImage.Information)));
    }

    /// <summary>Saves the CNF version as the Quick Play runner, says the setup is completed and goes back to Home.</summary>
    private void FinishQuickSetupCnf(CnfRunner r)
    {
        _quickSetupCnf = null;
        _config.OneClickRunnerId = QuickCnfId(r);
        _configService.Save(_config);
        _oneClickUpdateReady = false;
        UpdateOneClickState();
        LocBox.Show("Setup completed.", "Quick Play", MessageBoxButton.OK, MessageBoxImage.Information);
        HomeNavButton.IsChecked = true;
    }

    /// <summary>
    /// Shows the runner's own settings (the same controls as on the Nvidia page, or in Settings) in a pop-up: the controls are
    /// moved into the pop-up and put back when it closes. "Save" saves them, closes the pop-up and, for a new setup, finishes it.
    /// </summary>
    private bool ShowRunnerSettingsPopup(RunnerProfile profile, bool finishSetup, bool isNew = false, Window? owner = null)
    {
        Expander host;
        string title;
        if (IsNvidiaProfile(profile))
        {
            host = NvSettingsExpander;
            title = "Darner: DLSS settings";
            LoadNvidiaSettings();
        }
        else if (profile.IsCustom)
        {
            host = CustomRunnersExpander;
            title = isNew ? "New Custom Runner" : $"{profile.Name}: settings";
        }
        else
        {
            host = RunnerSettingsExpander;
            title = $"{profile.Name}: Recommended settings & Launch options";
            _launchOptionsTarget = profile;
            LoadLaunchOptionsEditor();
        }

        if (host.Content is not UIElement content) return false;
        host.Content = null;
        if (profile.IsCustom) { _customPopupSlot = profile.Id; UpdateCustomRunnerBlocks(); }   // this runner's URL only, even if something refreshes the blocks while the pop-up is open
        var restoreCustom = profile.IsCustom ? PrepareCustomBlockForPopup(profile.Id) : null;

        var scroller = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = content };
        var save = new Button
        {
            Content = finishSetup ? "Save and finish setup" : isNew ? "Add runner" : "Save and close", Style = (Style)FindResource("PatriotBlueButton"),
            Padding = new Thickness(22, 8, 22, 8), Margin = new Thickness(0, 0, 8, 0)
        };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        var win = NewDialog(title, profile.IsCustom ? 720 : 940, profile.IsCustom ? 300 : 760);
        if (owner != null) win.Owner = owner;
        win.MinWidth = profile.IsCustom ? 560 : 700;
        if (profile.IsCustom) win.SizeToContent = SizeToContent.Height;   // as tall as its content, no empty gap above the buttons
        var grid = new Grid { Margin = new Thickness(20) };
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        // Custom Runners: the name next to the URL, so a new one is set up in one place.
        TextBox? nameBox = null;
        if (profile.IsCustom)
        {
            nameBox = new TextBox { Text = profile.Name, Style = (Style)FindResource("ModernTextBox"), MaxLength = 40, Margin = new Thickness(0, 8, 0, 16) };
            var header = new StackPanel();
            header.Children.Add(new TextBlock { Text = "Name", FontSize = (double)FindResource("Type.BodyStrong"), FontWeight = FontWeights.SemiBold, Foreground = Themed("Text.Heading") });
            header.Children.Add(nameBox);
            grid.Children.Add(header);
        }

        Grid.SetRow(scroller, 1);
        grid.Children.Add(scroller);
        var barRow = new Grid { Margin = new Thickness(0, 14, 0, 0) };
        Grid.SetRow(barRow, 2);
        var bar = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        bar.Children.Add(save);
        bar.Children.Add(cancel);
        barRow.Children.Add(bar);

        var removeRequested = false;
        if (profile.IsCustom && !isNew)   // a new runner is undone by Cancel
        {
            var remove = new Button { Content = "Remove", Style = (Style)FindResource("QuietDangerButton"), HorizontalAlignment = HorizontalAlignment.Left };
            remove.Click += (_, _) =>
            {
                if (CustomRunnerInUse() || !ConfirmRemoveRunner(win)) return;
                removeRequested = true;
                win.Close();
            };
            barRow.Children.Add(remove);
        }
        grid.Children.Add(barRow);
        win.Content = grid;

        var saved = false;
        save.Click += (_, _) =>
        {
            if (!SaveRunnerSettings(profile)) return;
            if (nameBox != null) SetCustomRunnerName(profile, nameBox.Text);
            saved = true;
            win.Close();
        };
        cancel.Click += (_, _) => win.Close();
        win.Closed += (_, _) =>
        {
            scroller.Content = null;   // the controls go back where they were
            host.Content = content;
            if (profile.IsCustom) { _customPopupSlot = null; restoreCustom?.Invoke(); UpdateCustomRunnerBlocks(); }
        };
        if (nameBox != null) win.Loaded += (_, _) => { nameBox.Focus(); nameBox.SelectAll(); };
        win.ShowDialog();

        if (removeRequested) RemoveCustomRunner(profile);

        if (saved && finishSetup)
        {
            _config.OneClickRunnerId = profile.Id;
            _configService.Save(_config);
            _oneClickUpdateReady = false;
            if (!IsNvidiaProfile(profile) && !IsVodka(profile))
                RunnerBox.SelectedItem = _launchProfiles.FirstOrDefault(p => p.Id == profile.Id);
            UpdateOneClickState();
            OneClickStatusText.Text = "Setup saved. Press Check Update.";
        }
        return saved || removeRequested;
    }

    /// <summary>
    /// The Custom Runner's URL block is shared with Settings. In the pop-up its label says what to enter, a hint shows an
    /// example, and the inline Save is hidden ("Save and close" saves the URL). The returned action puts it all back.
    /// </summary>
    private Action PrepareCustomBlockForPopup(string id)
    {
        var block = CustomBlock(id);
        if (block.Children.Count < 2 || block.Children[0] is not TextBlock label || block.Children[1] is not Grid row)
            return () => { };
        var oldText = label.Text;
        label.Text = "GitHub repository URL";
        label.FontWeight = FontWeights.SemiBold;
        var hint = new TextBlock
        {
            Text = "Example: https://github.com/Marvisak/VIctory (no .git at the end)", FontSize = (double)FindResource("Type.Small"),
            Foreground = Themed("Text.Muted"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0), FlowDirection = FlowDirection.LeftToRight
        };
        block.Children.Insert(1, hint);
        var inlineSave = row.Children.OfType<Button>().FirstOrDefault();
        if (inlineSave != null) inlineSave.Visibility = Visibility.Collapsed;
        return () =>
        {
            label.Text = oldText;
            label.FontWeight = FontWeights.Bold;
            block.Children.Remove(hint);
            if (inlineSave != null) inlineSave.Visibility = Visibility.Visible;
        };
    }

    /// <summary>The app's own confirm dialog for removing a Custom Runner. Cancel is the default.</summary>
    private bool ConfirmRemoveRunner(Window owner)
    {
        var win = NewDialog("Remove", 440, 200);
        win.Owner = owner;
        win.ResizeMode = ResizeMode.NoResize;
        win.SizeToContent = SizeToContent.Height;
        var remove = new Button { Content = "Remove", Style = (Style)FindResource("QuietDangerButton"), Padding = new Thickness(18, 8, 18, 8), Margin = new Thickness(0, 0, 8, 0) };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsDefault = true, IsCancel = true };
        var confirmed = false;
        remove.Click += (_, _) => { confirmed = true; win.Close(); };
        cancel.Click += (_, _) => win.Close();
        var question = Txt("Remove this custom runner?", 14, "Text.Heading");
        question.Margin = new Thickness(0, 0, 0, 4);
        var detail = Txt("Its name and URL are cleared. Installed files are kept.", 12, "Text.Muted");
        detail.Margin = new Thickness(0);
        win.Content = DialogLayout(new UIElement[] { question, detail }, remove, cancel);
        win.Loaded += (_, _) => cancel.Focus();
        win.ShowDialog();
        return confirmed;
    }

    /// <summary>Saves what the pop-up shows; false (pop-up stays open) when something is missing.</summary>
    private bool SaveRunnerSettings(RunnerProfile profile)
    {
        if (IsNvidiaProfile(profile))
        {
            // Locked until the game ran once (it creates the settings file): then there is nothing to save yet.
            if (NvSettingsBody.IsEnabled) NvSaveSettings_Click(this, new RoutedEventArgs());
            return true;
        }
        if (profile.IsCustom)
        {
            var (box, _) = CustomUi(profile.Id);
            if (string.IsNullOrWhiteSpace(box?.Text))
            {
                LocBox.Show("Enter the GitHub URL of this Custom Runner first.", "Custom Runner", MessageBoxButton.OK, MessageBoxImage.Information);
                return false;
            }
            return SaveCustomUrl(profile.Id);
        }
        FlushLaunchOptionsSave();
        return true;
    }

    // Check Update / Update ------------------------------------------------------------------------------------

    private async void OneClickCheck_Click(object sender, RoutedEventArgs e)
    {
        if (OneClickCnf is { } cr)
        {
            if (!OpenCnfSection(cr)) return;   // the CNF page checks for the update and shows the result there
            CnfCheck_Click(this, new RoutedEventArgs());
            return;
        }
        if (OneClickProfile is not { } p) return;

        if (_oneClickUpdateReady)
        {
            if (OneClickBusy(p)) return;
            _oneClickUpdateReady = false;
            UpdateOneClickState();
            if (IsNvidiaProfile(p))
            {
                NvidiaInstall_Click(this, new RoutedEventArgs());
            }
            else
            {
                if (!ShowLaunchRunner(p)) return;
                if ((_config.ReviewBeforeBuild || RunnerService.IsChannelRunner(p)) && !IsBogdy(p)) UpdateSource_Click(this, new RoutedEventArgs());
                else Install_Click(this, new RoutedEventArgs());
            }
            return;
        }

        OneClickCheckButton.IsEnabled = false;
        OneClickStatusText.Text = "Checking...";
        try
        {
            if (IsNvidiaProfile(p))
            {
                if (!NvidiaInstalled) { _oneClickUpdateReady = true; OneClickStatusText.Text = "darner.exe is not downloaded yet. Press Update."; }
                else
                {
                    var latest = (await GetLatestNvidiaAsync()).Tag;
                    if (OneClickProfile != p) return;
                    if (latest.Length == 0) OneClickStatusText.Text = "Could not read the latest release.";
                    else if (!string.Equals(latest, _config.NvidiaTag, StringComparison.OrdinalIgnoreCase))
                    { _oneClickUpdateReady = true; OneClickStatusText.Text = $"A new release is available ({latest}). Press Update."; }
                    else OneClickStatusText.Text = $"Up to date (release {latest}).";
                }
            }
            else if (IsMissingCustomUrl(p))
            {
                OneClickStatusText.Text = "This Custom Runner has no GitHub URL yet. Use the gear > Change Settings.";
            }
            else
            {
                var st = await _runners.CheckForUpdateAsync(p);
                if (OneClickProfile != p) return;
                switch (st)
                {
                    case UpdateStatus.NotChecked: OneClickStatusText.Text = Localizer.T("Installed"); break;
                    case UpdateStatus.UpToDate: OneClickStatusText.Text = "Up to date."; break;
                    case UpdateStatus.UpdateAvailable: _oneClickUpdateReady = true; OneClickStatusText.Text = "A new release is available. Press Update."; break;
                    case UpdateStatus.NotInstalled: _oneClickUpdateReady = true; OneClickStatusText.Text = "Not installed yet. Press Update to download it, then Build."; break;
                    default: OneClickStatusText.Text = "Could not check (offline or git missing)."; break;
                }
            }
        }
        catch (Exception ex)
        {
            if (OneClickProfile == p) OneClickStatusText.Text = "Could not check: " + ex.Message;
        }
        finally
        {
            OneClickCheckButton.IsEnabled = true;
            UpdateOneClickState();
        }
    }

    /// <summary>
    /// True, with a note under the buttons, while the runner's own page is busy (a download, a build or the game).
    /// Quick Play calls the handlers of that page directly, so its buttons being greyed out there does not stop it:
    /// without this, Build started a second build and Play stopped the game that was running.
    /// </summary>
    private bool OneClickBusy(RunnerProfile p)
    {
        var busy = IsNvidiaProfile(p) ? _nvidiaBusy || _nvidiaRunning : Progress.IsIndeterminate || _launchCts != null;
        if (IsVodka(p)) busy |= _cnfBusy || _cnfRunning || _vodkaMoving;
        if (busy) OneClickStatusText.Text = "Something is still running for this runner. Wait until it has finished, or stop the game on its page.";
        return busy;
    }

    // Quick Play and --play must open the right page before using its buttons. Vodka is only in the
    // runner list while its Larp Based card is shown. Never act on a fallback card.
    private bool ShowLaunchRunner(RunnerProfile profile)
    {
        if (IsVodka(profile))
        {
            if (_cnfBusy || _cnfRunning || _vodkaMoving) return false;
            CnfNavButton.IsChecked = true;
            SetVodkaOnCnf(true);
        }
        else
        {
            LaunchNavButton.IsChecked = true;
            var item = _launchProfiles.FirstOrDefault(x => SameId(x.Id, profile.Id));
            if (item == null) return false;
            RunnerBox.SelectedItem = item;
        }
        return SameId(Selected?.Id, profile.Id);
    }

    private void OneClickBuild_Click(object sender, RoutedEventArgs e)
    {
        if (OneClickProfile is not { } p || IsNvidiaProfile(p)) return;
        if (OneClickBusy(p)) return;
        if (!ShowLaunchRunner(p)) return;
        Install_Click(this, new RoutedEventArgs());   // Build with Review Before Build on, else download and build
    }

    private void OneClickPlay_Click(object sender, RoutedEventArgs e)
    {
        if (OneClickCnf == CnfRunner.Gimzzy)
        {
            // Gimzzy keeps its own console choice and starts with play.cmd.
            if (OpenCnfSection(CnfRunner.Gimzzy)) CnfPlay_Click(this, new RoutedEventArgs());
            return;
        }
        if (OneClickCnf != null)
        {
            if (_config.OneClickCnfConsole == "s") { PlayOneClickCnf(true); return; }
            if (_config.OneClickCnfConsole == "x") { PlayOneClickCnf(false); return; }
            OneClickPlayMenu.IsOpen = !OneClickPlayMenu.IsOpen;   // First time: ask Series S / Series X
            return;
        }
        if (OneClickProfile is not { } p) return;
        if (OneClickBusy(p)) return;
        if (IsNvidiaProfile(p))
        {
            NvidiaFramegen_Click(this, new RoutedEventArgs());
            return;
        }
        if (!ShowLaunchRunner(p)) return;
        Launch_Click(this, new RoutedEventArgs());
    }

    private void OneClickChangeConsole_Click(object sender, RoutedEventArgs e)
    {
        OneClickMenu.IsOpen = false;
        OneClickPlayMenu.IsOpen = true;
    }

    private void OneClickPlayS_Click(object sender, RoutedEventArgs e)
    {
        _config.OneClickCnfConsole = "s";
        _configService.Save(_config);
        PlayOneClickCnf(true);
    }

    private void OneClickPlayX_Click(object sender, RoutedEventArgs e)
    {
        _config.OneClickCnfConsole = "x";
        _configService.Save(_config);
        PlayOneClickCnf(false);
    }

    /// <summary>Starts Series S or Series X of the Quick Play CNF version, on the CNF page so its log is visible.</summary>
    private void PlayOneClickCnf(bool seriesS)
    {
        OneClickPlayMenu.IsOpen = false;
        if (OneClickCnf is not { } r) return;
        if (!OpenCnfSection(r)) return;
        if (r == CnfRunner.Gimzzy)
        {
            WriteGimzzyChoice(console: seriesS ? 1 : 0, size: null);
            CnfPlay_Click(this, new RoutedEventArgs());
            return;
        }
        if (seriesS) CnfPlayS_Click(this, new RoutedEventArgs());
        else CnfPlayX_Click(this, new RoutedEventArgs());
    }

    private const double QuickPlayShiftDown = 34;   // 34 px down from centre
    private const double QuickPlayFrame = 40;       // the splash's dark frame, in pixels of a 1920-wide picture

    private void QuickPlayImage_SizeChanged(object sender, SizeChangedEventArgs e) => ApplyQuickPlayCrop();

    /// <summary>
    /// Centre-crops the picture like UniformToFill (equal space left/right and top/bottom), then shifts the
    /// visible part so the picture sits QuickPlayShiftDown pixels lower. The crop is clamped to the picture,
    /// so no empty band appears at the top.
    /// </summary>
#if AVALONIA
    private void ApplyQuickPlayCrop()
    {
        if (QuickPlayImage.Fill is not ImageBrush { Source: Bitmap bmp } brush)
            return;
        double w = QuickPlayImage.Bounds.Width, h = QuickPlayImage.Bounds.Height;
        if (w <= 0 || h <= 0) return;

        // The splash has a dark frame of about 36 px (at 1920 wide) on every side: crop inside it so it never shows as a strip.
        double fullW = bmp.PixelSize.Width, fullH = bmp.PixelSize.Height;
        double frame = QuickPlayFrame * fullW / 1920.0;
        double imgW = fullW - 2 * frame, imgH = fullH - 2 * frame;
        double scale = Math.Max(w / imgW, h / imgH);
        double visW = w / scale, visH = h / scale;
        double x = frame + (imgW - visW) / 2;
        double y = (imgH - visH) / 2 + fullH * (QuickPlayShiftDown / 576.0);
        y = frame + Math.Clamp(y, 0, Math.Max(0, imgH - visH));

        brush.SourceRect = new RelativeRect(x / fullW, y / fullH, visW / fullW, visH / fullH, RelativeUnit.Relative);
        brush.Stretch = Stretch.Fill;
    }
#else
    private void ApplyQuickPlayCrop()
    {
        if (QuickPlayImage.Fill is not ImageBrush brush || brush.ImageSource is not Imaging.BitmapSource bmp)
            return;
        double w = QuickPlayImage.ActualWidth, h = QuickPlayImage.ActualHeight;
        if (w <= 0 || h <= 0) return;

        // The splash has a dark frame of about 36 px (at 1920 wide) on every side: crop inside it so it never shows as a strip.
        double frame = QuickPlayFrame * bmp.PixelWidth / 1920.0;
        double imgW = bmp.PixelWidth - 2 * frame, imgH = bmp.PixelHeight - 2 * frame;
        double scale = Math.Max(w / imgW, h / imgH);          // UniformToFill scale, in DIPs per picture pixel
        double visW = w / scale, visH = h / scale;             // the part of the picture that is visible
        double x = frame + (imgW - visW) / 2;
        // Shift relative to a 1024x576 reference height so 1080p/4K/576p all frame identically
        double y = (imgH - visH) / 2 + bmp.PixelHeight * (QuickPlayShiftDown / 576.0);
        y = frame + Math.Clamp(y, 0, Math.Max(0, imgH - visH));

        brush.ViewboxUnits = BrushMappingMode.RelativeToBoundingBox;
        double fullW = bmp.PixelWidth, fullH = bmp.PixelHeight;   // the Viewbox is relative to the whole picture
        brush.Viewbox = new Rect(x / fullW, y / fullH, visW / fullW, visH / fullH);
        brush.Stretch = Stretch.Fill;
    }
#endif
}
