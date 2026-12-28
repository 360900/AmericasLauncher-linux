// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Linux only: the Shortcut button, "Show in application menu" and "Uninstall Americas Launcher" in Settings.
/// </summary>
public partial class MainWindow
{
    private const string UninstallCaption = "Uninstall Americas Launcher";

    private void InitDesktopSettings()
    {
        if (LauncherUpdateService.LauncherPath is not { } exe) return;
        try
        {
            LinuxDesktop.RepairMenuEntry(exe);
            AppMenuToggle.IsChecked = LinuxDesktop.InMenu(exe);
        }
        catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException)
        {
            SetStatus("Could not read the application menu entry: " + ex.Message, "Status.Danger");
        }
    }

    private void AppMenu_CheckedChanged(object? sender, RoutedEventArgs e)
    {
        if (LauncherUpdateService.LauncherPath is not { } exe) return;
        var wanted = AppMenuToggle.IsChecked == true;
        try
        {
            if (wanted == LinuxDesktop.InMenu(exe)) return;
            if (wanted)
            {
                WriteLauncherIcon();
                LinuxDesktop.AddToMenu(exe);
            }
            else LinuxDesktop.RemoveFromMenu();
        }
        catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException)
        {
            LocBox.Show("Could not change the application menu: " + ex.Message, "Show in application menu",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            AppMenuToggle.IsChecked = !wanted;
        }
    }

    /// <summary>The launcher's logo as a file, for menu entries and shortcuts to name.</summary>
    private static void WriteLauncherIcon()
    {
        var file = LinuxDesktop.IconFile;
        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(file)!);
        using var logo = Avalonia.Platform.AssetLoader.Open(new Uri("avares://AmericasLauncher/assets/logo.png"));
        using var target = System.IO.File.Create(file);
        logo.CopyTo(target);
    }

    /// <summary>The game's Xbox logo for a shortcut's icon, else the launcher's own.</summary>
    private string LinuxShortcutIcon(Action<string> log)
    {
        try
        {
            if (ShortcutService.FindGameLogo(GameImageFolders()) is { } logo)
            {
                // A copy in the launcher's folder: the shortcut keeps its icon when the game is moved.
                var copy = System.IO.Path.Combine(Paths.Root, "shortcuts", "game.png");
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(copy)!);
                System.IO.File.Copy(logo, copy, overwrite: true);
                return copy;
            }
            WriteLauncherIcon();
        }
        catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException)
        {
            log("[!!] Shortcut icon not written: " + ex.Message);
        }
        return LinuxDesktop.IconFile;
    }

    private static CheckBox ShortcutBox(string text, bool on) => new()
    {
        Content = text, IsChecked = on, Margin = new Thickness(0, 0, 0, 8), FontSize = 13, Foreground = ThemeBrushes.Get("Text.Primary")
    };

    private void CreateLinuxShortcut(RunnerCard card, string? console, string? preset)
    {
        var exe = LauncherUpdateService.LauncherPath;
        if (string.IsNullOrWhiteSpace(exe) || !System.IO.File.Exists(exe))
        {
            LocBox.Show("Could not determine the launcher executable path.", ShortcutCaption, MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var runnerName = preset == null ? card.Title : $"{card.Title} - {preset}";
        var game = ShortcutGameName();
        string NameFor(bool withRunner) => withRunner ? $"{game} - ({runnerName})" : game;

        var options = card.Definition.LauncherOptions;
        var menuBox = ShortcutBox("Application menu", true);
        var desktopBox = ShortcutBox("Desktop", true);
        var runnerNameBox = ShortcutBox("Put the runner's name in the shortcut's name", _config.ShortcutRunnerInName);
        var minimizedBox = ShortcutBox("Keep the launcher minimized", true);
        var closeOnStartBox = ShortcutBox("Close the launcher once the game has started", false);
        closeOnStartBox.IsVisible = options.CanCloseOnStart;
        var closeBox = ShortcutBox("Close the launcher when the game exits", true);
        closeBox.IsVisible = options.CanCloseOnExit;
        closeOnStartBox.IsCheckedChanged += (_, _) => closeBox.IsEnabled = closeOnStartBox.IsChecked != true;

        var ok = new Button { Content = "Create", Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(18, 8, 18, 8), IsDefault = true };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true, Margin = new Thickness(8, 0, 0, 0) };
        var win = NewDialog(ShortcutCaption, 480, 400);
        win.Height = double.NaN;   // as tall as its content
        win.SizeToContent = SizeToContent.Height;
        ok.Click += (_, _) =>
        {
            if (desktopBox.IsChecked != true && menuBox.IsChecked != true)
            {
                LocBox.Show(win, "Choose the Desktop, the application menu or both.", ShortcutCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            win.DialogResult = true;
        };
        var title = Txt($"\"{NameFor(_config.ShortcutRunnerInName)}\"", 14, "Text.Heading");
        runnerNameBox.IsCheckedChanged += (_, _) => title.Text = $"\"{NameFor(runnerNameBox.IsChecked == true)}\"";
        win.Content = DialogLayout(new UIElement[]
        {
            title,
            Txt("Starts the game with this runner, the same as pressing Launch or Play here. Put it on:"),
            menuBox,
            desktopBox,
            runnerNameBox,
            Txt("While the game runs:", 13, "Text.Heading"),
            minimizedBox,
            closeOnStartBox,
            closeBox
        }, ok, cancel);
        if (win.ShowDialog() != true) return;

        var withRunner = runnerNameBox.IsChecked == true;
        if (_config.ShortcutRunnerInName != withRunner)
        {
            _config.ShortcutRunnerInName = withRunner;
            _configService.Save(_config);
        }
        var name = NameFor(withRunner);
        var args = PlayShortcutArguments(card, options, console,
            closeOnStartBox.IsChecked == true, closeBox.IsChecked == true, tray: false);
        if (minimizedBox.IsChecked == true) args += " --minimized";
        var log = _runnerLogs.WriterFor(card.RunnerId);
        var icon = LinuxShortcutIcon(log);

        var folders = new List<string>();
        if (menuBox.IsChecked == true) folders.Add(LinuxDesktop.MenuFolder);
        if (desktopBox.IsChecked == true) folders.Add(LinuxDesktop.DesktopFolder);

        var made = new List<string>();
        var errors = new List<string>();
        foreach (var folder in folders.Where(f => f.Length > 0))
        {
            var path = System.IO.Path.Combine(folder, SafeFileName(name) + ".desktop");
            try
            {
                LinuxDesktop.Write(path, name, $"Starts {game} with {runnerName} through Americas Launcher.", exe, args, icon);
                made.Add(path);
                log($"Shortcut: {path} -> \"{exe}\" {args}");
            }
            catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException)
            {
                errors.Add($"{path}: {ex.Message}");
                log($"[!!] Shortcut not written: {path}: {ex.Message}");
            }
        }

        var lines = new List<string>();
        if (made.Count > 0) lines.Add("Shortcut created:\n" + string.Join("\n", made));
        if (errors.Count > 0) lines.Add("Could not create:\n" + string.Join("\n", errors));
        LocBox.Show(string.Join("\n\n", lines), ShortcutCaption, MessageBoxButton.OK,
            errors.Count > 0 ? MessageBoxImage.Warning : MessageBoxImage.Information);
    }

    private void UninstallLauncher_Click(object? sender, RoutedEventArgs e)
    {
        if (LauncherUpdateService.LauncherPath is not { } exe) return;
        if (!IsEnabled || LauncherBusy || _pengBusy || _pengRunning || _launchCts != null)
        {
            LocBox.Show("Wait for the current operation or game to finish before uninstalling.", UninstallCaption,
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        // A release is one file, with no launcher .dll beside it; a source build has one, and its files stay.
        var released = !System.IO.File.Exists(System.IO.Path.Combine(AppContext.BaseDirectory, "AmericasLauncher.dll"));
        var program = LauncherUpdateService.IsAppImage || released ? exe : null;
        var dataProblem = LinuxDesktop.DataProblem(Paths.Root, _config.GameFolder, _config.GameExe);

        var dataBox = ShortcutBox("Also delete the launcher's data", false);
        dataBox.IsEnabled = dataProblem == null;
        var body = new List<UIElement>
        {
            Txt(program != null
                ? $"This removes the program, its application menu entry and the shortcuts it made:\n{program}"
                : "This removes the application menu entry and the shortcuts it made. This copy was built from source, so its program files are left where they are."),
            dataBox,
            Txt(dataProblem != null ? "The data cannot be deleted from here: " + dataProblem
                : $"{Paths.Root}\nThat is its settings, runners, save backups and the Proton prefix, which holds your game saves and mods."),
            Txt("Your game files stay. So do PengVIn, LMB and any runner folder you moved elsewhere: uninstall those first if you want them gone. Entries you added to Steam are removed in Steam.")
        };

        var remove = new Button { Content = "Uninstall and close", Style = (Style)FindResource("QuietDangerButton"), Padding = new Thickness(18, 8, 18, 8), Margin = new Thickness(0, 0, 8, 0) };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsDefault = true, IsCancel = true };
        var win = NewDialog(UninstallCaption, 560, 420);
        win.Height = double.NaN;   // as tall as its content
        win.SizeToContent = SizeToContent.Height;
        remove.Click += (_, _) => win.DialogResult = true;
        win.Content = DialogLayout(body, remove, cancel);
        if (win.ShowDialog() != true) return;

        var data = dataBox.IsChecked == true ? Paths.Root : null;
        if (data != null && LocBox.Show("Delete the launcher's data, with your game saves and mods? This cannot be undone.",
                UninstallCaption, MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;

        try
        {
            LinuxDesktop.Uninstall(exe, program, data, unpacked: !LauncherUpdateService.IsAppImage);
            // A portable copy that left nothing behind: take its empty data folder and the marker that named it.
            if (data != null && Paths.IsPortable && System.IO.Directory.Exists(Paths.DataHome)
                && !System.IO.Directory.EnumerateFileSystemEntries(Paths.DataHome).Any())
            {
                System.IO.Directory.Delete(Paths.DataHome);
                System.IO.File.Delete(System.IO.Path.Combine(LauncherUpdateService.PortableDir, Paths.PortableMarker));
            }
            // The data folder may have been reached through a link, which now leads nowhere.
            var link = System.IO.Path.Combine(Paths.DataHome, "AmericasLauncher");
            if (data != null && new System.IO.FileInfo(link).LinkTarget != null) System.IO.File.Delete(link);
        }
        catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException)
        {
            LocBox.Show("Could not finish uninstalling: " + ex.Message, UninstallCaption, MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        // Not the usual shutdown, which would write the settings file back into the folder just deleted.
        Environment.Exit(0);
    }
}
