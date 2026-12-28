// SPDX-License-Identifier: GPL-2.0-only
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

// Home > Quick Play > New Setup and the welcome wizard share this installation dialog.
// Install downloads a ready-to-run package for Vodka and VIctory - Bogdy. For Vodka-RDNA
// and SandBar it downloads the source and builds it before enabling "Save and finish setup".
// A linked executable is already installed. Save its settings without changing the player's files.
// Vodka and Vodka-RDNA also save the chosen console and resolution. MiniXS has its own dialog
// below. CNF asks its setup questions in the console on Launch Game.
public partial class MainWindow
{
    /// <summary>True once a Quick Play setup has been saved (the welcome setup waits for it).</summary>
    internal bool QuickSetupSaved => !string.IsNullOrWhiteSpace(_config.OneClickRunnerId);

    /// <summary>The welcome setup's runner buttons: the same runner as the New Setup choice, without the list.</summary>
    internal void StartQuickSetupFromWelcome(string tag, Window owner) =>
        RouteNewSetup(_runnerRegistry.FindCard(tag), owner);

    /// <summary>The welcome setup's "Other runners" button: the New Setup list, on top of the welcome setup.</summary>
    internal void ShowNewSetupFromWelcome(Window owner) => ShowNewSetup(owner);

    private void ShowQuickSetupDialog(RunnerProfile profile, Window? owner = null)
    {
        var log = _runnerLogs.WriterFor(profile.Id);
        var showConsoleAndResolution = profile.Supports(RunnerCapability.VodkaSettings);
        var method = RunnerService.InstallationMethodForUpdate(profile);
        var busy = false;
        var saved = false;

        var body = new StackPanel();
        RadioButton? seriesX = null;
        ComboBox? resolution = null;
        if (showConsoleAndResolution)
        {
            body.Children.Add(Txt(Localizer.T("Xbox console"), 14, "Text.Heading"));
            var consoles = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 6, 0, 16) };
            var x = ConsoleModeFor(profile) == "x";
            consoles.Children.Add(new RadioButton { Content = Localizer.T("Series S"), GroupName = "QuickSetupConsole", IsChecked = !x, Margin = new Thickness(0, 0, 28, 0), Foreground = Themed("Text.Body") });
            seriesX = new RadioButton { Content = Localizer.T("Series X"), GroupName = "QuickSetupConsole", IsChecked = x, Foreground = Themed("Text.Body") };
            consoles.Children.Add(seriesX);
            body.Children.Add(consoles);

            body.Children.Add(Txt(Localizer.T("Resolution"), 14, "Text.Heading"));
            resolution = new ComboBox { Style = (Style)FindResource("ModernComboBox"), Margin = new Thickness(0, 6, 0, 0), MinWidth = 260, HorizontalAlignment = HorizontalAlignment.Left };
            foreach (var (tag, label) in VodkaResolutions) resolution.Items.Add(new ComboBoxItem { Content = label, Tag = tag });
            var savedResolution = _config.Resolution.GetValueOrDefault(profile.Definition.Id, "default");
            resolution.SelectedItem = resolution.Items.Cast<ComboBoxItem>()
                .FirstOrDefault(i => string.Equals(i.Tag as string, savedResolution, StringComparison.OrdinalIgnoreCase))
                ?? resolution.Items[0];
            body.Children.Add(resolution);
        }

        var status = Txt("", 14, "Text.Muted");
        status.Margin = new Thickness(0, 22, 0, 0);
        var buildNote = Txt(Localizer.T(BuildWaitNote), 14, "Accent.Gold");
        buildNote.Visibility = Visibility.Collapsed;
        body.Children.Add(status);
        body.Children.Add(buildNote);

        var install = new Button { Content = Localizer.T("Install"), Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(22, 8, 22, 8), Margin = new Thickness(0, 0, 8, 0) };
        var save = new Button { Content = Localizer.T("Save and finish setup"), Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(22, 8, 22, 8), Margin = new Thickness(0, 0, 8, 0), IsEnabled = false };
        var cancel = new Button { Content = Localizer.T("Cancel"), Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };

        var win = NewDialog($"New Setup: {profile.DisplayName}", 620, showConsoleAndResolution ? 480 : 340);
        if (owner != null) win.Owner = owner;
        win.Content = DialogLayout(body, install, save, cancel);

        // A linked copy can be used as-is. If it moved, the player must fix the
        // link on the runner card before this setup can launch the game.
        if (RunnerService.LinkedExe(profile) is { } linked)
        {
            install.Visibility = Visibility.Collapsed;
            save.IsEnabled = RunnerInstalled(profile);
            status.Text = Localizer.T(save.IsEnabled ? "Using your copy" : "Your copy is no longer there") + "\n" + linked;
        }

        install.Click += async (_, _) =>
        {
            if (method is not { } installation || !RequireGamePaths()) return;
            busy = true;
            install.IsEnabled = cancel.IsEnabled = false;
            try
            {
                var prepareInstallation = InstallerFor(profile, installation).PrepareSetup
                    ?? throw new InvalidOperationException($"No Quick Setup installer for {profile.Id}.");
                status.Text = Localizer.T("Installing");
                if (!await prepareInstallation())
                {
                    status.Text = Localizer.T("The install did not finish. Check the log.");
                    install.IsEnabled = true;
                    return;
                }
                status.Text = Localizer.T("Install Done");
                if (installation.RequiresBuild())
                {
                    status.Text = Localizer.T("Building");
                    buildNote.Visibility = Visibility.Visible;
                    // Install already fetched the source, even when Review Before Build is off.
                    var built = await _runners.BuildSourceAsync(profile, _config, log, useExistingSource: true);
                    buildNote.Visibility = Visibility.Collapsed;
                    if (!built)
                    {
                        status.Text = Localizer.T("The build did not finish. Check the log.");
                        install.IsEnabled = true;
                        return;
                    }
                    status.Text = Localizer.T("Build Done");
                }
                save.IsEnabled = true;
            }
            catch (Exception ex)
            {
                buildNote.Visibility = Visibility.Collapsed;
                status.Text = "ERROR: " + ex.Message;
                log("ERROR: " + ex.Message);
                install.IsEnabled = true;
            }
            finally
            {
                busy = false;
                cancel.IsEnabled = true;
            }
        };

        save.Click += (_, _) =>
        {
            // The console and resolution are kept only when the setup is saved.
            if (showConsoleAndResolution && seriesX != null)
            {
                _config.ConsoleMode[profile.Definition.Id] = seriesX.IsChecked == true ? "x" : "s";
                _config.Resolution[profile.Definition.Id] = (resolution?.SelectedItem as ComboBoxItem)?.Tag as string ?? "default";
            }
            _config.OneClickRunnerId = profile.Id;
            _configService.Save(_config);
            _quickPlayUpdateReady = false;
            saved = true;
            win.Close();
        };
        // Nothing closes the window while the install or build runs.
        win.Closing += (_, e) => { if (busy) e.Cancel = true; };
        win.ShowDialog();

        if (!saved) return;
        OneClickStatusText.Text = "";
        FinishNewSetup();
        if (SelectedProfile == profile) _ = RefreshVersionAsync();
    }

    /// <summary>New Setup > MiniXS: Install, then Save and finish setup. MiniXS has nothing to build.</summary>
    private void ShowMiniXsQuickSetup(Window? owner)
    {
        var busy = false;
        var saved = false;
        var status = Txt("", 14, "Text.Muted");
        status.Margin = new Thickness(0, 22, 0, 0);
        var body = new StackPanel();
        body.Children.Add(Txt(Localizer.T("MiniXS installs its latest stable release. Nothing needs to be built."), 14, "Text.Body"));
        body.Children.Add(status);

        var install = new Button { Content = Localizer.T("Install"), Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(22, 8, 22, 8), Margin = new Thickness(0, 0, 8, 0) };
        var save = new Button { Content = Localizer.T("Save and finish setup"), Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(22, 8, 22, 8), Margin = new Thickness(0, 0, 8, 0), IsEnabled = false };
        var cancel = new Button { Content = Localizer.T("Cancel"), Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };

        var win = NewDialog("New Setup: MiniXS", 620, 280);
        if (owner != null) win.Owner = owner;
        win.Content = DialogLayout(body, install, save, cancel);

        install.Click += async (_, _) =>
        {
            if (!RequireGamePaths()) return;
            busy = true;
            install.IsEnabled = cancel.IsEnabled = false;
            status.Text = Localizer.T("Installing");
            var installed = await MiniXsInstallAsync(stable: true, pickedTag: null);
            busy = false;
            cancel.IsEnabled = true;
            if (!installed)
            {
                status.Text = Localizer.T("The install did not finish. Check the log.");
                install.IsEnabled = true;
                return;
            }
            status.Text = Localizer.T("Install Done");
            save.IsEnabled = true;
        };
        save.Click += (_, _) =>
        {
            _config.OneClickRunnerId = RunnerIds.MiniXs;
            _configService.Save(_config);
            _quickPlayUpdateReady = false;
            saved = true;
            win.Close();
        };
        win.Closing += (_, e) => { if (busy) e.Cancel = true; };
        win.ShowDialog();

        if (!saved) return;
        FinishNewSetup();
    }

    /// <summary>Shared end of a saved New Setup: the Home card shows the runner, and the user is told it is done.</summary>
    private void FinishNewSetup()
    {
        UpdateOneClickState();
        LocBox.Show("Setup completed.", "Quick Play", MessageBoxButton.OK, MessageBoxImage.Information);
        HomeNavButton.IsChecked = true;
    }

    /// <summary>Shown while a build runs: it can take a long time.</summary>
    internal const string BuildWaitNote = "Building can take 5 to 10 minutes. Please wait.";
}
