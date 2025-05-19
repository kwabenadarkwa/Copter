namespace Copter.Services;

using Supabase;

public interface ISupabaseService
{
    Client GetClient();
}