using System;
using System.IO;
using Avalonia;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Copter.Services;

namespace Copter;

public static class Program
{
    public static IConfiguration Configuration { get; private set; }

    public static void Main(string[] args)
    {
        String settingsPath = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
        
        Configuration = new ConfigurationBuilder()
            .AddJsonFile(settingsPath, optional: false)
            .AddEnvironmentVariables()
            .Build();

        BuildAvaloniaApp()
            .StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace()
            .AfterSetup(AfterSetupCallback);

    private static void AfterSetupCallback(AppBuilder builder)
    {
        var services = new ServiceCollection();
        services.AddSingleton(Configuration);
        services.AddSupabaseServices(Configuration);
        services.AddSingleton<IEmployeeService, EmployeeService>();
        services.AddSingleton<IProjectService, ProjectService>();
        services.AddSingleton<IProjectEmployeeService, ProjectEmployeeService>();
        var serviceProvider = services.BuildServiceProvider();

        App.Services = serviceProvider;
    }
}