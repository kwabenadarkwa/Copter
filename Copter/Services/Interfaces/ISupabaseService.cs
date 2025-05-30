using Supabase;

namespace Copter.Services.Interfaces;

public interface ISupabaseService
{
    Client GetClient();
}