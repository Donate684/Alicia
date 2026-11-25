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

        return builder
            .WithInterFont()
            .LogToTrace();
    }
}
