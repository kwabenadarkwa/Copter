using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Copter.Models.Configuration;
using Copter.Services.Interfaces;

namespace Copter.Services;

public static class SendGridServiceExtensions
{
    public static IServiceCollection AddSendGridServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<SendGridSettings>(configuration.GetSection("SendGrid"));
        services.AddSingleton<ISendGridService, SendGridService>();

        return services;
    }
}