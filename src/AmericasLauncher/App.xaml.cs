// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Windows;

namespace AmericasLauncher;

public partial class App : Application
{
    public App()
    {
        DispatcherUnhandledException += (_, e) =>
        {
            e.Handled = true;
            // An error in a button's code (a file in use, a full disk) must not close the launcher while a game or a
            // download is running: it is logged and shown, and the launcher stays open. It still closes when the
            // window never came up, or when errors keep coming, since then nothing useful is left to keep open.
            var now = DateTime.UtcNow;
            _recentErrors.RemoveAll(t => now - t > TimeSpan.FromSeconds(30));
            _recentErrors.Add(now);
            var canContinue = MainWindow is { IsLoaded: true } && _recentErrors.Count <= 3;
            ReportCrash(e.Exception, closing: !canContinue);
            if (!canContinue) Shutdown(1);
        };
        AppDomain.CurrentDomain.UnhandledException += (_, e) => ReportCrash(e.ExceptionObject as Exception);
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        // Started by the self-updater: wait for the old version to exit, then delete the files it left behind.
        Services.LauncherUpdateService.FinishUpdate(e.Args);
        if (Services.Paths.IsPortable)
        {
            try
            {
                Directory.CreateDirectory(Services.Paths.Root);
                using var probe = new FileStream(Path.Combine(Services.Paths.Root, Path.GetRandomFileName()),
                    FileMode.CreateNew, FileAccess.Write, FileShare.None, 1, FileOptions.DeleteOnClose);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                Services.LocBox.Show("Portable mode needs a writable folder. Move the launcher to a folder you can write to."
                    + "\n\n" + Services.Paths.Root + "\n" + ex.Message, "Americas Launcher", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown(1);
                return;
            }
        }
        // Migrate once before the window, services or shortcut handler use runner IDs.
        var args = e.Args;
        var profiles = Services.ConfigService.LoadProfiles();
        var startup = Services.RunnerIdMigration.Run(Services.Paths.Root, profiles, args);
        Services.ThemeService.Apply(startup.Config.Theme);
        Exit += (_, _) => Services.ThemeService.Shutdown();
        base.OnStartup(e);
        new MainWindow(startup, profiles, args).Show();
    }

    private readonly List<DateTime> _recentErrors = new();

    [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
    private static extern int MessageBoxW(IntPtr owner, string text, string caption, uint type);

    private static void ReportCrash(Exception? ex, bool closing = true)
    {
        var text = ex?.ToString() ?? "Unknown error";
        // Append, so the first error of a crash loop is kept next to the last one.
        try
        {
            var dir = Services.Paths.Root;
            Directory.CreateDirectory(dir);
            File.AppendAllText(Path.Combine(dir, "crash.log"),
                DateTime.Now + Environment.NewLine + text + Environment.NewLine + new string('-', 60) + Environment.NewLine);
        }
        catch { /* logging must never crash the app */ }

        var message = closing
            ? text
            : Services.Localizer.T("Something went wrong. The launcher stays open; restart it if it does not behave as expected. The details are also in crash.log.")
              + "\n\n" + text;
        var caption = closing ? "Americas Launcher crashed" : "Americas Launcher";
        try
        {
            Services.LocBox.Show(message, caption, MessageBoxButton.OK, MessageBoxImage.Error);
        }
        catch
        {
            // The WPF message box can fail while its own text is measured (font lookup). Use the native one instead.
            try { MessageBoxW(IntPtr.Zero, message, caption, 0x10); }
            catch { /* nothing else to show */ }
        }
    }
}
