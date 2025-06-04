using System.Collections.Generic;
using System.Threading.Tasks;
using Copter.Models;
using Supabase.Postgrest.Responses;

namespace Copter.Services.Interfaces;

public interface IMessageService
{
        Task<ModeledResponse<Message>> GetMessagesByTaskIdAsync(int projectId);
        Task<Message> CreateMessageAsync(Message message);
}