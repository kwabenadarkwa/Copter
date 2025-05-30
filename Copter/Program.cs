using System;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.ReactiveUI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Copter.Services;
using Copter.ViewModels;
using Copter.ViewModels.Dashboards;
using Copter.Views;
using Copter.Views.Dashboards;
using ReactiveUI;

namespace Copter;

public static class Program
{
    public static IConfiguration Configuration { get; private set; } = null!;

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

            services.AddSingleton<IScreen, MainViewModel>();
            // services.AddTransient<LoginViewModel>();
            // services.AddTransient<DashboardViewModel>();

            Splat.Locator.CurrentMutable.Register(() => new LoginView(), typeof(IViewFor<LoginViewModel>));
            Splat.Locator.CurrentMutable.Register(() => new DashboardView(), typeof(IViewFor<DashboardViewModel>));
            Splat.Locator.CurrentMutable.Register(() => new AdminDashboardView(),
                typeof(IViewFor<AdminDashboardViewModel>));
            Splat.Locator.CurrentMutable.Register(() => new EmployeeDashboardView(),
                typeof(IViewFor<EmployeeDashboardViewModel>));
            Splat.Locator.CurrentMutable.Register(() => new ProjectManagerDashboardView(),
                typeof(IViewFor<ProjectManagerDashboardViewModel>));
            var serviceProvider = services.BuildServiceProvider();
            App.Services = serviceProvider;
        }
    }
}