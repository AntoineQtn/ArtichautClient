using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Artichaut.ApiClient;
using Artichaut.Desktop.ViewModels;
using Artichaut.Desktop.Views;
using Microsoft.Extensions.DependencyInjection;

namespace Artichaut.Desktop;

public partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var services = new ServiceCollection();
            ConfigureServices(services);
            var provider = services.BuildServiceProvider();

            desktop.MainWindow = new MainWindow
            {
                DataContext = provider.GetRequiredService<MainWindowViewModel>(),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton<ArtichautSession>();
        services.AddTransient<AuthHeaderHandler>();

        services.AddHttpClient<IAuthClient, AuthApiClient>(c =>
                c.BaseAddress = new Uri("http://localhost:8080"))
            .AddHttpMessageHandler<AuthHeaderHandler>();

        services.AddTransient<MainWindowViewModel>();
    }
}