// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;

namespace AmericasLauncher;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        Dispatcher.UIThread.UnhandledException += (_, e) =>
        {
            ReportCrash(e.Exception);
            e.Handled = true;
            Current.Shutdown(1);
        };
        AppDomain.CurrentDomain.UnhandledException += (_, e) => ReportCrash(e.ExceptionObject as Exception);
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            if (PortableProblem() is { } problem)
            {
                var box = new Window { Title = "Americas Launcher", Width = 480, SizeToContent = Avalonia.Controls.SizeToContent.Height,
                    Content = new Avalonia.Controls.TextBlock { Text = problem, Margin = new Avalonia.Thickness(24), TextWrapping = Avalonia.Media.TextWrapping.Wrap } };
                box.Closed += (_, _) => desktop.Shutdown(1);
                desktop.MainWindow = box;
            }
            else
            {
                var args = desktop.Args ?? [];
                var profiles = Services.ConfigService.LoadProfiles();
                var startup = Services.RunnerIdMigration.Run(Services.Paths.Root, profiles, args);
                Services.ThemeService.Apply(startup.Config.Theme);
                desktop.Exit += (_, _) => Services.ThemeService.Shutdown();
                desktop.MainWindow = new MainWindow(startup, profiles, args);
            }
        }
        base.OnFrameworkInitializationCompleted();
    }

    /// <summary>Portable mode needs a folder that takes files, and symbolic links for the Wine prefix (no FAT or exFAT).</summary>
    private static string? PortableProblem()
    {
        if (!Services.Paths.IsPortable) return null;
        try
        {
            Directory.CreateDirectory(Services.Paths.Root);
            var link = Path.Combine(Services.Paths.Root, Path.GetRandomFileName());
            File.CreateSymbolicLink(link, ".");
            File.Delete(link);
            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return Services.Localizer.T("Portable mode needs a writable folder on a Linux file system (not FAT or exFAT). Move the launcher there.")
                + "\n\n" + Services.Paths.Root + "\n" + ex.Message;
        }
    }

    private static void ReportCrash(Exception? ex)
    {
        var text = ex?.ToString() ?? "Unknown error";
        try
        {
            Directory.CreateDirectory(Services.Paths.Root);
            File.WriteAllText(Path.Combine(Services.Paths.Root, "crash.log"), DateTime.Now + Environment.NewLine + text);
        }
        catch { /* logging must never crash the app */ }
        Console.Error.WriteLine(text);
        try { MessageBox.Show(text, "Americas Launcher crashed", MessageBoxButton.OK, MessageBoxImage.Error); }
        catch { /* no UI left to show it */ }
    }
}
