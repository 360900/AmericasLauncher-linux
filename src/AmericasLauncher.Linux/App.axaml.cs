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
            desktop.MainWindow = new MainWindow();
        base.OnFrameworkInitializationCompleted();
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
