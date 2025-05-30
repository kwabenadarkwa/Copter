using System.Threading.Tasks;
using Supabase.Postgrest.Responses;

namespace Copter.Services.Interfaces;

public interface ITaskService
{
    Task<Models.Task?> GetTaskByIdAsync(int taskId);
    Task<ModeledResponse<Models.Task>> GetTasksByProjectIdAsync(int projectId);
    Task<Models.Task?> CreateTaskAsync(Models.Task task);
    Task<Models.Task?> UpdateTaskAsync(Models.Task task);
    Task<bool> DeleteTaskAsync(int taskId);
    Task<Models.Task?> UpdateTaskStatusAsync(int taskId, int statusId);
    Task<Models.Task?> CompleteTaskAsync(int taskId);
}