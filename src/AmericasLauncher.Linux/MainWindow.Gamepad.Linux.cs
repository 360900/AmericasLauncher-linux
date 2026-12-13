// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;
using Avalonia.VisualTree;

namespace AmericasLauncher;

// Controller navigation, as MainWindow.Gamepad.cs does it on Windows: D-pad / left stick moves focus, A clicks the
// focused control, B returns to the sidebar, LB/RB switch pages, Start is Quick Play. Dialogs work the same way.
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
        SaveNavButton, SaveBackupNavButton, ModsNavButton, PortStatusNavButton, SettingsNavButton,
    };

    private static Control? Focused(TopLevel top) => top.FocusManager?.GetFocusedElement() as Control;

    // The navigation method makes the theme draw its focus ring, as it does for the keyboard.
    private static void FocusByController(InputElement? element) => element?.Focus(NavigationMethod.Directional);

    private static void Move(Control from, GamepadService.Nav nav)
    {
        var direction = nav is GamepadService.Nav.Up or GamepadService.Nav.Left ? NavigationDirection.Previous : NavigationDirection.Next;
        if (TopLevel.GetTopLevel(from)?.FocusManager?.FindNextElement(direction) is InputElement next)
        {
            FocusByController(next);
            (next as Control)?.BringIntoView();
        }
    }

    private void MoveControllerFocus(GamepadService.Nav nav)
    {
        TopLevel top = (TopLevel?)ActiveControllerDialog() ?? this;
        var focused = Focused(top);
        if (focused == null)
        {
            if (ReferenceEquals(top, this)) FocusByController(NavButtons().FirstOrDefault(b => b.IsChecked == true) ?? HomeNavButton);
            else FocusFirst(top);
            return;
        }
        // The sidebar is a radio group: Up and Down step through its items by position.
        if (focused is RadioButton item && NavButtons().Contains(item) && nav is GamepadService.Nav.Up or GamepadService.Nav.Down)
        {
            var items = NavButtons().Where(b => b.IsEnabled && b.IsVisible).ToList();
            var index = items.IndexOf(item);
            var target = nav == GamepadService.Nav.Up ? index - 1 : index + 1;
            if (index >= 0 && target >= 0 && target < items.Count) FocusByController(items[target]);
            return;
        }
        if (focused is ComboBox { IsDropDownOpen: true } open)
        {
            var step = nav == GamepadService.Nav.Up ? -1 : 1;
            open.SelectedIndex = Math.Clamp(open.SelectedIndex + step, 0, Math.Max(open.ItemCount - 1, 0));
            return;
        }
        Move(focused, nav);
    }

    private static void FocusFirst(Visual root) =>
        FocusByController(root.GetVisualDescendants().OfType<InputElement>()
            .FirstOrDefault(e => e.Focusable && e.IsEffectivelyVisible && e.IsEffectivelyEnabled));

    private void ControllerConfirm()
    {
        TopLevel top = (TopLevel?)ActiveControllerDialog() ?? this;
        switch (Focused(top))
        {
            case ComboBox combo: combo.IsDropDownOpen = !combo.IsDropDownOpen; break;
            case TabItem tab: tab.IsSelected = true; break;
            case Button { IsEffectivelyEnabled: true } button: ClickControl(button); break;
            case null when !ReferenceEquals(top, this): FocusFirst(top); break;
        }
    }

    private static void ClickControl(Button button)
    {
        if (button is RadioButton radio) radio.IsChecked = true;
        else if (button is ToggleButton toggle) toggle.IsChecked = toggle.IsChecked != true;
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        if (button.Command?.CanExecute(button.CommandParameter) == true) button.Command.Execute(button.CommandParameter);
    }

    private void ControllerStart()
    {
        if (OneClickPlayButton is not { IsEffectivelyEnabled: true, IsEffectivelyVisible: true }) return;
        OneClickPlay_Click(OneClickPlayButton, new RoutedEventArgs());
    }

    private void ControllerBack()
    {
        if (ActiveControllerDialog() is { } dialog)
        {
            if (Focused(dialog) is ComboBox { IsDropDownOpen: true } open) open.IsDropDownOpen = false;
            else if (dialog.GetVisualDescendants().OfType<Button>().FirstOrDefault(b => b.IsCancel && b.IsEffectivelyVisible) is { } cancel)
                ClickControl(cancel);
            else dialog.Close();
            return;
        }
        if (Focused(this) is RadioButton item && NavButtons().Contains(item)) return;
        FocusByController(NavButtons().FirstOrDefault(b => b.IsChecked == true) ?? HomeNavButton);
    }

    private void CycleNavPage(int step)
    {
        var items = NavButtons().Where(b => b.IsEnabled && b.IsVisible).ToList();
        if (items.Count == 0) return;
        var current = items.FindIndex(b => b.IsChecked == true);
        var next = items[(Math.Max(current, 0) + step + items.Count) % items.Count];
        next.IsChecked = true;   // Nav_Checked loads the page
        FocusByController(next);
    }

    private static void CycleDialogTab(Avalonia.Controls.Window dialog, int step)
    {
        if (dialog.GetVisualDescendants().OfType<TabControl>().FirstOrDefault(t => t.IsEffectivelyVisible) is not { ItemCount: > 0 } tabs) return;
        tabs.SelectedIndex = (Math.Max(tabs.SelectedIndex, 0) + step + tabs.ItemCount) % tabs.ItemCount;
        FocusByController(tabs.ContainerFromIndex(tabs.SelectedIndex));
    }

    /// <summary>The active window when it is a dialog owned (directly or through another dialog) by this window.</summary>
    private Avalonia.Controls.Window? ActiveControllerDialog()
    {
        if (IsActive) return null;
        if (Application.Current?.ApplicationLifetime is not Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime app) return null;
        foreach (var w in app.Windows)
        {
            if (!w.IsActive) continue;
            for (var owner = w.Owner; owner != null; owner = (owner as Avalonia.Controls.Window)?.Owner)
                if (ReferenceEquals(owner, this)) return w;
            return null;
        }
        return null;
    }

    private void ControllerNav_Changed(object sender, RoutedEventArgs e)
    {
        if (_config is null) return;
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

    // Avalonia's progress bar animates its own busy state.
    private void WireProgressSweep() { }
}
