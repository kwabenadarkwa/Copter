using System.Collections.Generic;
using System.Threading.Tasks;
using Copter.Models;
using Supabase;
using Supabase.Postgrest.Responses;

namespace Copter.Services;

public class TaskService : ITaskService
{
    private readonly ISupabaseService _supabaseService;

    public TaskService(ISupabaseService supabaseService)
    {
        _supabaseService = supabaseService;
    }

    public async Task<Models.Task> GetTaskByIdAsync(int taskId)
    {
        var client = _supabaseService.GetClient();
        return await client.From<Models.Task>()
            .Where(t => t.TaskId == taskId)
            .Single();
    }

    public async Task<ModeledResponse<Models.Task>> GetTasksByProjectIdAsync(int projectId)
    {
        var client = _supabaseService.GetClient();
        return await client.From<Models.Task>()
            .Where(t => t.ProjectId == projectId)
            .Get();
    }

    public async Task<Models.Task> CreateTaskAsync(Models.Task task)
    {
        var client = _supabaseService.GetClient();
        var response = await client.From<Models.Task>()
            .Insert(task);
        
        return response.Models.Count > 0 ? response.Models[0] : null;
    }

    public async Task<Models.Task> UpdateTaskAsync(Models.Task task)
    {
        var client = _supabaseService.GetClient();
        var response = await client.From<Models.Task>()
            .Where(t => t.TaskId == task.TaskId)
            .Update(task);
        
        return response.Models.Count > 0 ? response.Models[0] : null;
    }

    public async Task<bool> DeleteTaskAsync(int taskId)
    {
        var client = _supabaseService.GetClient();
        var response = await client.From<Models.Task>()
            .Where(t => t.TaskId == taskId)
            .Delete();
        
        return response.Models.Count > 0;
    }

    public async Task<Models.Task> UpdateTaskStatusAsync(int taskId, int statusId)
    {
        var task = await GetTaskByIdAsync(taskId);
        if (task == null)
            return null;
        
        task.StatusId = statusId;
        return await UpdateTaskAsync(task);
    }

    public async Task<Models.Task> CompleteTaskAsync(int taskId)
    {
        var task = await GetTaskByIdAsync(taskId);
        if (task == null)
            return null;
        
        // Assuming status ID 3 is for "Completed" based on typical project management systems
        // You may need to adjust this value based on your actual TaskStatus enum/values
        task.StatusId = 3; // Completed status
        task.CompletionDate = System.DateTime.UtcNow;
        
        return await UpdateTaskAsync(task);
    }
}
