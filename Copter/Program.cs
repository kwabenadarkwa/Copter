using System;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.ReactiveUI;
using Avalonia.Svg.Skia;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Copter.Services;
using Copter.ViewModels;
using Copter.ViewModels.Dashboards;
using Copter.ViewModels.SideBars;
using Copter.Views;
using Copter.Views.Dashboards;
using Copter.Views.SideBars;
using ReactiveUI;
using SkiaSharp;

namespace Copter;

public static class Program
{
    private static IConfiguration Configuration { get; set; } = null!;

    public static void Main(string[] args)
    {
        Console.WriteLine($"SkiaSharp Version: {typeof(SKObject).Assembly.GetName().Version.ToString()}");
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
    {
        GC.KeepAlive(typeof(SvgImageExtension).Assembly);
        // GC.KeepAlive(typeof(Svg.Controls.Skia.Avalonia.Svg).Assembly);
        return AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace()
            .UseReactiveUI()
            .AfterSetup(AfterSetupCallback);
    }

    private static void AfterSetupCallback(AppBuilder builder)
    {
        if (Design.IsDesignMode) return;
        var services = new ServiceCollection();

        {
            services.AddSingleton(Configuration);
            services.AddSupabaseServices(Configuration);
            services.AddSendGridServices(Configuration);

            services.AddSingleton<IScreen, MainViewModel>();


            //TODO: should probably abstract this out to some function 
            // Register view-viewmodel associations
            Splat.Locator.CurrentMutable.Register(() => new LoginView(), typeof(IViewFor<LoginViewModel>));
            Splat.Locator.CurrentMutable.Register(() => new SettingsView(), typeof(IViewFor<SettingsViewModel>));
            Splat.Locator.CurrentMutable.Register(() => new ProjectInfoView(), typeof(IViewFor<ProjectInfoViewModel>));

            // Register the new container view
            Splat.Locator.CurrentMutable.Register(() => new AppContainerView(),
                typeof(IViewFor<AppContainerViewModel>));

            // Register sidebar views
            Splat.Locator.CurrentMutable.Register(() => new AdminSideBarView(),
                typeof(IViewFor<AdminSideBarViewModel>));
            Splat.Locator.CurrentMutable.Register(() => new ProjectManagerSideBarView(),
                typeof(IViewFor<ProjectManagerSideBarViewModel>));
            Splat.Locator.CurrentMutable.Register(() => new EmployeeSideBarView(),
                typeof(IViewFor<EmployeeSideBarViewModel>));

            // Existing dashboard registrations
            Splat.Locator.CurrentMutable.Register(() => new AdminDashboardView(),
                typeof(IViewFor<AdminDashboardViewModel>));
            Splat.Locator.CurrentMutable.Register(() => new EmployeeDashboardView(),
                typeof(IViewFor<EmployeeDashboardViewModel>));
            Splat.Locator.CurrentMutable.Register(() => new ProjectManagerDashboardView(),
                typeof(IViewFor<ProjectManagerDashboardViewModel>));

            Splat.Locator.CurrentMutable.Register(() => new TaskDetailView(),
                typeof(IViewFor<TaskDetailViewModel>));

            Splat.Locator.CurrentMutable.Register(() => new EmployeesView(),
                typeof(IViewFor<EmployeesViewModel>));

            var serviceProvider = services.BuildServiceProvider();
            App.Services = serviceProvider;
        }
    }
}