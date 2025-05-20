namespace Copter.Services;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Copter.Models.Configuration;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSupabaseServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var supabaseSettings = configuration.GetSection("Supabase");
        services.Configure<SupabaseSettings>(supabaseSettings);
        services.AddSingleton<ISupabaseService, SupabaseService>();
        return services;
    }
}