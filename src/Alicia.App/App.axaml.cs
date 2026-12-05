using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Styling;
using Microsoft.Extensions.DependencyInjection;
using Alicia.App.ViewModels;
using Alicia.App.Views;
using System;

namespace Alicia.App;

public partial class App : Application
{
    public static IServiceProvider? Services { get; private set; }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public static void ToggleTheme()
    {
        if (Current != null)
        {
            Current.RequestedThemeVariant = Current.ActualThemeVariant == ThemeVariant.Dark
                ? ThemeVariant.Light
                : ThemeVariant.Dark;
        }
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var services = new ServiceCollection();
#if ALICIA_PUBLIC
        services.AddSingleton<PublicMainWindowViewModel>();
        services.AddSingleton<PublicMainWindow>();
#else
        services.AddSingleton<MainWindowViewModel>();
        services.AddSingleton<MainWindow>();
#endif

        Services = services.BuildServiceProvider();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
#if ALICIA_PUBLIC
            desktop.MainWindow = Services.GetRequiredService<PublicMainWindow>();
            desktop.MainWindow.DataContext = Services.GetRequiredService<PublicMainWindowViewModel>();
#else
            desktop.MainWindow = Services.GetRequiredService<MainWindow>();
            desktop.MainWindow.DataContext = Services.GetRequiredService<MainWindowViewModel>();
#endif
        }

        base.OnFrameworkInitializationCompleted();
    }
}
