// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Runtime.InteropServices;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

// The first-start welcome setup: three pages in a fixed-size window with no title bar and no close button.
// It ends only with Finish, which every page can reach (Next reads "Skip" while a page is not done). It is shown
// modally over the launcher, so nothing behind it can be clicked: a runner that needs one of the launcher's own
// pages ends the setup first (FinishAndContinue).
public partial class WelcomeSetupWindow : Window
{
    private const int PageCount = 3;

    private readonly MainWindow _owner;
    private readonly AppConfig _config;
    private readonly FrameworkElement[] _pages;
    private readonly Border[] _dots;
    private readonly TextBlock[] _dotTexts;
    private readonly TextBlock[] _stepTexts;
    private int _page;
    private bool _finished;

    /// <summary>What the launcher does once this window has closed, or null.</summary>
    internal Action? AfterClose { get; private set; }

#if AVALONIA
    private TranslateTransform PageOffset => (TranslateTransform)PageHost.RenderTransform!;
#endif

    public WelcomeSetupWindow(MainWindow owner, AppConfig config)
    {
        InitializeComponent();
        _owner = owner;
        _config = config;
        Owner = owner;
        _pages = new FrameworkElement[] { Page0, Page1, Page2 };
        _dots = new[] { Dot0, Dot1, Dot2 };
        _dotTexts = new[] { DotText0, DotText1, DotText2 };
        _stepTexts = new[] { StepText0, StepText1, StepText2 };

        // Set the language before the handler is attached, so the restored value does not count as a change.
        LanguageBox.SelectedValue = Localizer.Language;
        LanguageBox.SelectionChanged += Language_Changed;

        // A setup that ran in another window is seen when this one is back.
        Activated += (_, _) => UpdateState();
#if !AVALONIA
        SourceInitialized += (_, _) => { RoundCorners(); ThemeService.ApplyWindowTheme(this); };
#endif
        Loaded += (_, _) =>
        {
            // A screen smaller than 1280x720 (at this Windows scale) gets the largest size that fits.
            var area = SystemParameters.WorkArea;
            if (Width > area.Width) Width = area.Width;
            if (Height > area.Height) Height = area.Height;
            Localizer.Apply(this);
            ShowPage(0);
        };
        // Only Finish may close the window. Alt+F4 and the system menu are refused until then.
        Closing += (_, e) => { if (!_finished) e.Cancel = true; };
    }

    private bool GameChosen => !string.IsNullOrWhiteSpace(_config.GameFolder) && !string.IsNullOrWhiteSpace(_config.GameExe);

    private void ShowPage(int page)
    {
        if (page < 0 || page >= PageCount) return;
        var changed = page != _page;
        _page = page;
        for (var i = 0; i < PageCount; i++)
            _pages[i].Visibility = i == page ? Visibility.Visible : Visibility.Collapsed;
        PageScroller.ScrollToTop();
        UpdateState();
        if (changed) AnimatePage();
    }

    private void AnimatePage()
    {
#if !AVALONIA
        if (!SystemParameters.ClientAreaAnimation) return;   // animations are turned off in Windows
        var time = TimeSpan.FromMilliseconds(240);
        var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
        PageHost.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, time) { EasingFunction = ease });
        PageOffset.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(14, 0, time) { EasingFunction = ease });
#endif
    }

    private static readonly Brush RailTextBrush = FrozenBrush(Color.FromRgb(0xFF, 0xFF, 0xFF));
    private static readonly Brush RailMutedBrush = FrozenBrush(Color.FromRgb(0xC7, 0xC7, 0xCF));
    private static readonly Brush RailBorderBrush = FrozenBrush(Color.FromRgb(0x52, 0x52, 0x5E));

    private static SolidColorBrush FrozenBrush(Color c)
    {
        var b = new SolidColorBrush(c);
        b.Freeze();
        return b;
    }

    /// <summary>The step list, the game paths and the footer, from what has been set up so far.</summary>
    private void UpdateState()
    {
        // The left rail always sits over the dark skyline art, so its step indicators stay light regardless of theme.
        for (var i = 0; i < PageCount; i++)
        {
            var current = i == _page;
            var passed = i < _page;
            _dots[i].Background = current ? (Brush)FindResource("Welcome.Brand") : Brushes.Transparent;
            _dots[i].BorderBrush = current ? RailTextBrush : RailBorderBrush;
            _dotTexts[i].Text = passed ? "\uE73E" : (i + 1).ToString();
            _dotTexts[i].FontFamily = (FontFamily)FindResource(passed ? "Font.Icon" : "Font.Ui");
            _dotTexts[i].Foreground = RailTextBrush;
            _stepTexts[i].Foreground = current ? RailTextBrush : RailMutedBrush;
            _stepTexts[i].FontWeight = current ? FontWeights.SemiBold : FontWeights.Normal;
        }

        var folderOk = !string.IsNullOrWhiteSpace(_config.GameFolder) && Directory.Exists(_config.GameFolder);
        var problem = _owner.GamePathProblem();
        ShowPathState(FolderIcon, FolderPath, _config.GameFolder, "\uE8B7", folderOk);
        ShowPathState(ExeIcon, ExePath, _config.GameExe, "\uE756", problem == null);
        // A chosen but wrong pair says what is wrong; otherwise the placement rule is shown.
        PathNote.Text = Localizer.T(GameChosen && problem != null ? problem
            : "The game exe must be directly inside the game folder. If it is not, first move the game exe into the game folder.");

        SavedBanner.Visibility = _owner.QuickSetupSaved ? Visibility.Visible : Visibility.Collapsed;
        RecommendText.Visibility = _page == 0 && !GameChosen ? Visibility.Visible : Visibility.Collapsed;
        BackButton.Visibility = _page == 0 ? Visibility.Collapsed : Visibility.Visible;
        var done = _page == 0 ? GameChosen : _owner.QuickSetupSaved;
        NextButton.Content = Localizer.T(_page == PageCount - 1 ? "Finish" : done ? "Next" : "Skip");
    }

    private static void ShowPathState(TextBlock icon, TextBlock text, string path, string glyph, bool ok)
    {
        icon.Text = ok ? "\uE73E" : glyph;   // a check mark once the choice is good
        icon.Foreground = ThemeBrushes.Get(ok ? "Status.Success" : "Text.Muted");
        text.Text = string.IsNullOrWhiteSpace(path) ? "\u2014" : path;
        text.ToolTip = string.IsNullOrWhiteSpace(path) ? null : path;
    }

    private void Step_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string tag } && int.TryParse(tag, out var page)) ShowPage(page);
    }

    private void Back_Click(object sender, RoutedEventArgs e) => ShowPage(_page - 1);

    private void Next_Click(object sender, RoutedEventArgs e)
    {
        if (_page == PageCount - 1) Finish();
        else ShowPage(_page + 1);
    }

    private void Finish()
    {
        _finished = true;
        _config.WelcomeSetupDone = true;
        _owner.SaveSetupProgress();
        DialogResult = true;
    }

    /// <summary>Ends the setup and then runs <paramref name="next"/> in the launcher, where its page and log can be used.</summary>
    internal void FinishAndContinue(Action next)
    {
        AfterClose = next;
        Finish();
    }

    private void Language_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (LanguageBox.SelectedItem is not ComboBoxItem { Tag: string language }) return;
        // The launcher's own language changes too: Localizer updates every open window, this one included.
        _owner.SetupLanguage(language);
        UpdateState();
    }

    private void SelectGameFolder_Click(object sender, RoutedEventArgs e)
    {
        _owner.ChooseGameFolder(this);
        UpdateState();
    }

    private void SelectGameExe_Click(object sender, RoutedEventArgs e)
    {
        _owner.ChooseGameExe(this);
        UpdateState();
    }

    // A runner needs the game. It is asked for here: the launcher's own message would offer Settings, behind this window.
    private bool GameReady()
    {
        if (_owner.GamePathProblem() is not { } problem) return true;
        // With nothing chosen, the launcher's message would send the player to Settings; ask for the two files instead.
        var what = GameChosen ? Localizer.T(problem) : Localizer.T("Select Game folder and exe:").TrimEnd(':', '：', ' ');
        LocBox.Show(this, what + "\n\n" + Localizer.T("You can choose them on the first page of this setup."),
            "Setup your Runner", MessageBoxButton.OK, MessageBoxImage.Information);
        ShowPage(0);
        return false;
    }

    // The runner buttons set the runner up as if it had been picked in New Setup.
    private void RunnerChip_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: string tag } || !GameReady()) return;
        _owner.StartQuickSetupFromWelcome(tag, this);
        if (!_finished) UpdateState();
    }

    private void OtherRunners_Click(object sender, RoutedEventArgs e)
    {
        if (!GameReady()) return;
        _owner.ShowNewSetupFromWelcome(this);
        if (!_finished) UpdateState();
    }

    private void Rail_MouseDown(object sender, MouseButtonEventArgs e)
    {
        // The step buttons handle their own clicks, so this is a drag of the empty part of the rail.
        if (e.ButtonState == MouseButtonState.Pressed) DragMove();
    }

#if !AVALONIA
    // Windows 11 rounds the corners of a window without a title bar only when asked. Older Windows ignores this.
    private void RoundCorners()
    {
        const int cornerPreference = 33, round = 2;
        var value = round;
        _ = DwmSetWindowAttribute(new WindowInteropHelper(this).Handle, cornerPreference, ref value, sizeof(int));
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int size);
#endif
}
