// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;

namespace AmericasLauncher;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        // Linux mode: "--wait-file PATH" stands for the game running on the Linux side; it exits when PATH appears.
        var i = Array.IndexOf(args, "--wait-file");
        if (i >= 0 && i + 1 < args.Length)
        {
            while (!File.Exists(args[i + 1])) Thread.Sleep(1000);
            Environment.Exit(0);
        }

        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>().UsePlatformDetect().WithInterFont().LogToTrace();
}
