using Copter.Services.Interfaces;

namespace Copter.Services;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Models.Configuration;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSupabaseServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var supabaseSettings = configuration.GetSection("Supabase");
        services.Configure<SupabaseSettings>(supabaseSettings);

        services.AddSingleton<ISupabaseService, SupabaseService>();
        services.AddSingleton<IValidationService, ValidationService>();
        services.AddSingleton<IAuthService, AuthService>();

        services.AddScoped<ITaskService, TaskService>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<IProjectEmployeeService, ProjectEmployeeService>();
        services.AddScoped<IMessageService, MessageService>();

        return services;
    }
}