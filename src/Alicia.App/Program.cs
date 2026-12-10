using Avalonia;
using System;

namespace Alicia.App;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        try
        {
#if ALICIA_PUBLIC
            Alicia.Core.Server.SaveBackupManager.SetDefaultDataDir(
                System.IO.Path.Combine(AppContext.BaseDirectory, "user"));
#endif
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Fatal startup error: {ex}");
            throw;
        }
    }

    public static AppBuilder BuildAvaloniaApp()
    {
        var builder = AppBuilder.Configure<App>()
            .UsePlatformDetect();

        if (OperatingSystem.IsWindows())
        {
            builder.With(new Win32PlatformOptions
            {
                CompositionMode = [Win32CompositionMode.WinUIComposition]
            });
        }

        builder = builder.WithInterFont();
#if !ALICIA_PUBLIC
        builder = builder.LogToTrace();
#endif
        return builder;
    }
}
