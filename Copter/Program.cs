using System;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.ReactiveUI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Copter.Services;

namespace Copter;

public static class Program
{
    public static IConfiguration Configuration { get; private set; }

    public static void Main(string[] args)
    {
        InitializeConfiguration();

        BuildAvaloniaApp()
            .StartWithClassicDesktopLifetime(args);
    }

    private static void InitializeConfiguration()
    {
        String settingsPath = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");

        Configuration = new ConfigurationBuilder()
            .AddJsonFile(settingsPath, optional: false)
            .AddEnvironmentVariables()
            .Build();
    }

    private static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace()
            .UseReactiveUI()
            .AfterSetup(AfterSetupCallback);

    private static void AfterSetupCallback(AppBuilder builder)
    {
        if (Design.IsDesignMode) return;
        var services = new ServiceCollection();

        {
            services.AddSingleton(Configuration);
            services.AddSupabaseServices(Configuration);
            var serviceProvider = services.BuildServiceProvider();
            App.Services = serviceProvider;
        }
    }
}