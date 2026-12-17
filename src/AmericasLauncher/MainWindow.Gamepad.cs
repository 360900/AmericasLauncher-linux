// Windows only: src/AmericasLauncher.Linux has its own version.
#if !AVALONIA
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher;

// Controller navigation: D-pad / left stick moves focus, A clicks the focused control,
// B returns focus to the sidebar, LB/RB switch between sidebar pages.
// The same works inside the launcher's dialogs (see the dialog section below).
// Paused while neither the window nor one of its dialogs is active, a game is running, or the setting is off.
public partial class MainWindow
{
    private GamepadService? _gamepad;

    private void InitControllerNavigation()
    {
        _gamepad = new GamepadService(() =>
            (IsActive || ActiveControllerDialog() != null) && _runningProcess == null && _config.EnableControllerNavigation);
        _gamepad.Navigate += MoveControllerFocus;
        _gamepad.Confirm += ControllerConfirm;
        _gamepad.Back += ControllerBack;
        _gamepad.PreviousTab += () => { if (ActiveControllerDialog() is { } d) CycleDialogTab(d, -1); else CycleNavPage(-1); };
        _gamepad.NextTab += () => { if (ActiveControllerDialog() is { } d) CycleDialogTab(d, 1); else CycleNavPage(1); };
        _gamepad.StartPressed += ControllerStart;
        _gamepad.Start();
        Closed += (_, _) => _gamepad?.Dispose();
    }

    // In visual order, top to bottom.
    private IEnumerable<RadioButton> NavButtons() => new[]
    {
        HomeNavButton, ReleaseNotesNavButton, LaunchNavButton, CnfNavButton, NvidiaNavButton,
        SaveNavButton, ModsNavButton, PortStatusNavButton, SettingsNavButton,
    };

    private void MoveControllerFocus(GamepadService.Nav nav)
    {
        if (ActiveControllerDialog() is { } dialog)
        {
            MoveDialogFocus(dialog, nav);
            ShowControllerFocus();
            return;
        }
        if (Keyboard.FocusedElement is not UIElement focused)
        {
            (NavButtons().FirstOrDefault(b => b.IsChecked == true) ?? HomeNavButton).Focus();
            ShowControllerFocus();
            return;
        }

        // The sidebar is a radio group. WPF's focus traversal skips the other radio buttons of a group, so Up and Down
        // step through the menu items by their position in the list instead.
        if (focused is RadioButton focusedNav && NavButtons().Contains(focusedNav) && nav is GamepadService.Nav.Up or GamepadService.Nav.Down)
        {
            var items = NavButtons().Where(b => b.IsEnabled && b.IsVisible).ToList();
            var index = items.IndexOf(focusedNav);
            if (index < 0) return;
            var target = nav == GamepadService.Nav.Up ? index - 1 : index + 1;
            if (target >= 0 && target < items.Count) items[target].Focus();
            ShowControllerFocus();
            return;
        }

        // Left/Right and the content follow the visual order of the focusable items.
        var direction = nav is GamepadService.Nav.Up or GamepadService.Nav.Left
            ? FocusNavigationDirection.Previous
            : FocusNavigationDirection.Next;
        focused.MoveFocus(new TraversalRequest(direction));
        ShowControllerFocus();
    }

    private void ControllerConfirm()
    {
        if (ActiveControllerDialog() is { } dialog)
        {
            DialogConfirm(dialog);
            ShowControllerFocus();
            return;
        }
        if (Keyboard.FocusedElement is not ButtonBase { IsEnabled: true, IsVisible: true } button)
            return;
        ClickControl(button);
    }

    private static void ClickControl(ButtonBase button)
    {
        // A raw ClickEvent bypasses ButtonBase.OnClick, so toggle state and ICommand execution are skipped.
        // Use the control automation pattern to invoke the same action as a real click.
        var peer = UIElementAutomationPeer.CreatePeerForElement(button);
        if (peer?.GetPattern(PatternInterface.Toggle) is IToggleProvider toggle)
            toggle.Toggle();
        else if (peer?.GetPattern(PatternInterface.Invoke) is IInvokeProvider invoke)
            invoke.Invoke();
        else
            button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
    }

    // Start plays Quick Play, the same as pressing its Play button (only when that button is shown and enabled).
    private void ControllerStart()
    {
        if (OneClickPlayButton is not { IsEnabled: true, IsVisible: true }) return;
        OneClickPlay_Click(OneClickPlayButton, new RoutedEventArgs());
    }

    private void ControllerBack()
    {
        if (ActiveControllerDialog() is { } dialog)
        {
            DialogBack(dialog);
            return;
        }
        if (PortwatchHost.Content is Controls.PortwatchBrowser browser && browser.IsVisible)
        {
            browser.GoBack();
            return;
        }
        if (Keyboard.FocusedElement is RadioButton focusedNav && NavButtons().Contains(focusedNav)) return;
        (NavButtons().FirstOrDefault(b => b.IsChecked == true) ?? HomeNavButton).Focus();
        ShowControllerFocus();
    }

    private void CycleNavPage(int step)
    {
        var items = NavButtons().Where(b => b.IsEnabled && b.IsVisible).ToList();
        if (items.Count == 0) return;
        var current = items.FindIndex(b => b.IsChecked == true);
        var next = items[(Math.Max(current, 0) + step + items.Count) % items.Count];
        next.IsChecked = true;   // Nav_Checked loads the page
        next.Focus();
        ShowControllerFocus();
    }

    // ---- Dialogs owned by the main window (NewDialog and the like) ----------------------------------------------
    // The D-pad moves through the dialog's focusable controls, A activates the focused one, B cancels or closes
    // the dialog, LB/RB switch the tabs of a tab strip. An open ComboBox list takes Up/Down, A picks, B closes it.

    /// <summary>The active window when it is a dialog owned (directly or through another dialog) by this window.</summary>
    private Window? ActiveControllerDialog()
    {
        if (IsActive) return null;
        foreach (Window w in Application.Current.Windows)
        {
            if (!w.IsActive) continue;
            for (var owner = w.Owner; owner != null; owner = owner.Owner)
                if (owner == this) return w;
            return null;
        }
        return null;
    }

    private static void MoveDialogFocus(Window dialog, GamepadService.Nav nav)
    {
        var focused = Keyboard.FocusedElement as DependencyObject;
        if (OpenComboOf(focused) is not null)
        {
            // Same as the arrow keys: move the highlight in the list; A picks it.
            if (focused is UIElement item && nav is GamepadService.Nav.Up or GamepadService.Nav.Down)
                SendKey(item, nav == GamepadService.Nav.Up ? Key.Up : Key.Down);
            return;
        }
        if (focused is not UIElement element || focused == dialog)
        {
            FocusFirstInDialog(dialog);
            return;
        }
        // A tab strip lets only its selected tab take focus, so Left/Right step through the tabs instead.
        if (focused is TabItem tab && nav is GamepadService.Nav.Left or GamepadService.Nav.Right
            && ItemsControl.ItemsControlFromItemContainer(tab) is TabControl tabs)
        {
            SelectAdjacentTab(tabs, nav == GamepadService.Nav.Right ? 1 : -1);
            return;
        }
        var direction = nav is GamepadService.Nav.Up or GamepadService.Nav.Left
            ? FocusNavigationDirection.Previous
            : FocusNavigationDirection.Next;
        element.MoveFocus(new TraversalRequest(direction));
        BringFocusedIntoView();
    }

    private static void DialogConfirm(Window dialog)
    {
        var focused = Keyboard.FocusedElement as DependencyObject;
        if (OpenComboOf(focused) is { } open)
        {
            // Enter picks the highlighted item and closes the list, as with the keyboard.
            if (focused is UIElement item) SendKey(item, Key.Enter);
            open.IsDropDownOpen = false;
            open.Focus();
            return;
        }
        switch (focused)
        {
            case null:
            case Window:
                FocusFirstInDialog(dialog);
                break;
            case ButtonBase { IsEnabled: true, IsVisible: true } button:   // Button, CheckBox, ToggleButton, Expander header
                ClickControl(button);
                break;
            case TabItem { IsEnabled: true } tab:
                tab.IsSelected = true;
                break;
            default:
                if (ComboOf(focused) is { IsEnabled: true } combo) combo.IsDropDownOpen = true;
                break;   // a TextBox keeps its focus
        }
    }

    private static void DialogBack(Window dialog)
    {
        if (OpenComboOf(Keyboard.FocusedElement as DependencyObject) is { } open)
        {
            open.IsDropDownOpen = false;   // keeps the old selection, like Esc
            open.Focus();
            ShowControllerFocus();
            return;
        }
        if (FindVisual<Button>(dialog, b => b.IsCancel && b.IsEnabled && b.IsVisible) is { } cancel)
            ClickControl(cancel);
        else
            dialog.Close();
    }

    private static void CycleDialogTab(Window dialog, int step)
    {
        DependencyObject? d = Keyboard.FocusedElement as DependencyObject;
        while (d != null && d is not TabControl)
            d = d switch
            {
                TabItem tab => ItemsControl.ItemsControlFromItemContainer(tab),
                Visual or System.Windows.Media.Media3D.Visual3D => VisualTreeHelper.GetParent(d),
                _ => LogicalTreeHelper.GetParent(d)
            };
        var tabs = d as TabControl ?? FindVisual<TabControl>(dialog, t => t.IsVisible);
        if (tabs != null) SelectAdjacentTab(tabs, step);
        ShowControllerFocus();
    }

    private static void SelectAdjacentTab(TabControl tabs, int step)
    {
        var items = Enumerable.Range(0, tabs.Items.Count)
            .Select(i => tabs.ItemContainerGenerator.ContainerFromIndex(i))
            .OfType<TabItem>()
            .Where(t => t.IsEnabled && t.Visibility == Visibility.Visible)
            .ToList();
        if (items.Count == 0) return;
        var current = items.FindIndex(t => t.IsSelected);
        var next = items[(Math.Max(current, 0) + step + items.Count) % items.Count];
        next.IsSelected = true;
        next.Focus();
        next.BringIntoView();
    }

    private static void FocusFirstInDialog(Window dialog)
    {
        dialog.MoveFocus(new TraversalRequest(FocusNavigationDirection.First));
        BringFocusedIntoView();
    }

    private static void BringFocusedIntoView()
    {
        if (Keyboard.FocusedElement is FrameworkElement element) element.BringIntoView();
    }

    /// <summary>The ComboBox a focused element belongs to: the box itself, an item of its list, or its edit box.</summary>
    private static ComboBox? ComboOf(DependencyObject? element) => element switch
    {
        ComboBox combo => combo,
        ComboBoxItem item => ItemsControl.ItemsControlFromItemContainer(item) as ComboBox,
        TextBox { TemplatedParent: ComboBox combo } => combo,
        _ => null
    };

    private static ComboBox? OpenComboOf(DependencyObject? element) =>
        ComboOf(element) is { IsDropDownOpen: true } combo ? combo : null;

    /// <summary>
    /// WPF draws a control's focus ring (FocusVisualStyle) only after keyboard input, so a controller move would leave
    /// Buttons and ComboBoxes unmarked. Draw the theme's ring on them until they lose focus. Controls that mark focus
    /// in their own template (CheckBox, TabItem, TextBox) need nothing.
    /// </summary>
    private static bool IsThemedFocusVisual(Style style) =>
        style == Application.Current.TryFindResource("ModernFocusVisual")
        || style == Application.Current.TryFindResource("RunnerCardFocusVisual")
        || style == Application.Current.TryFindResource("NavSubFocusVisual");

    private static void ShowControllerFocus()
    {
        if (Keyboard.FocusedElement is not FrameworkElement element || element.FocusVisualStyle is not { } style
            || !IsThemedFocusVisual(style)
            || AdornerLayer.GetAdornerLayer(element) is not { } layer
            || layer.GetAdorners(element)?.OfType<ControllerFocusAdorner>().Any() == true)
            return;
        var ring = new ControllerFocusAdorner(element, style);
        layer.Add(ring);
        void Remove(object sender, KeyboardFocusChangedEventArgs e)
        {
            element.LostKeyboardFocus -= Remove;
            layer.Remove(ring);
        }
        element.LostKeyboardFocus += Remove;
    }

    private sealed class ControllerFocusAdorner : Adorner
    {
        private readonly Control _ring;

        public ControllerFocusAdorner(UIElement element, Style style) : base(element)
        {
            IsHitTestVisible = false;
            _ring = new Control { Style = style, Focusable = false, IsHitTestVisible = false };
            AddVisualChild(_ring);
        }

        protected override int VisualChildrenCount => 1;
        protected override Visual GetVisualChild(int index) => _ring;

        protected override Size MeasureOverride(Size constraint)
        {
            _ring.Measure(AdornedElement.RenderSize);
            return AdornedElement.RenderSize;
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            _ring.Arrange(new Rect(AdornedElement.RenderSize));
            return finalSize;
        }
    }

    /// <summary>Sends a key press to the element, so a control handles it as if it came from the keyboard.</summary>
    private static void SendKey(UIElement target, Key key)
    {
        if (PresentationSource.FromVisual(target) is not { } source) return;
        target.RaiseEvent(new KeyEventArgs(Keyboard.PrimaryDevice, source, Environment.TickCount, key) { RoutedEvent = Keyboard.KeyDownEvent });
    }

    private static T? FindVisual<T>(DependencyObject root, Func<T, bool> match) where T : DependencyObject
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            if (child is T found && match(found)) return found;
            if (FindVisual(child, match) is { } deeper) return deeper;
        }
        return null;
    }

    private void ControllerNav_Changed(object sender, RoutedEventArgs e)
    {
        if (_config is null) return;   // the XAML sets IsChecked before the config is loaded
        var enabled = ControllerNavToggle.IsChecked == true;
        if (_config.EnableControllerNavigation == enabled) return;
        _config.EnableControllerNavigation = enabled;
        _configService.Save(_config);
        ApplyControllerNav();
    }

    private void ApplyControllerNav()
    {
        ControllerNavToggle.Content = _config.EnableControllerNavigation
            ? "Controller Navigation: ON"
            : "Controller Navigation: OFF";
    }
}
#endif
