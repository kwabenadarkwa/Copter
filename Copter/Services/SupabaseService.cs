// Services/SupabaseService.cs

using Copter.Services.Interfaces;

namespace Copter.Services;

using Microsoft.Extensions.Options;
using Supabase;
using Copter.Models.Configuration;

public class SupabaseService : ISupabaseService
{
    private readonly Client _client;

    public SupabaseService(IOptions<SupabaseSettings> settings)
    {
        var options = new SupabaseOptions
        {
            AutoRefreshToken = true,
            AutoConnectRealtime = true
        };

        _client = new Client(
            settings.Value.Url,
            settings.Value.Key,
            options);
    }

    public Client GetClient() => _client;
}