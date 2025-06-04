using System.Linq;
using System.Threading.Tasks;
using Copter.Models;
using Copter.Services.Interfaces;
using Supabase.Postgrest;
using Supabase.Postgrest.Responses;

namespace Copter.Services;

public class MessageService(ISupabaseService supabaseService) : IMessageService
{
    private readonly Supabase.Client _supabaseClient = supabaseService.GetClient();

    public async Task<ModeledResponse<Message>> GetMessagesByTaskIdAsync(int taskId)
    {
        var result = await _supabaseClient
            .From<Message>()
            .Filter("taskId", Constants.Operator.Equals, taskId)
            .Get();

        return result;
    }


    public async Task<Message> CreateMessageAsync(Message message)
    {
        var response = await _supabaseClient
            .From<Message>()
            .Insert(message);

        return response.Models.First();
    }
}