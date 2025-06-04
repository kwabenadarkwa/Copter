using System;
using System.Threading.Tasks;
using Copter.Services.Interfaces;
using Supabase.Postgrest;
using Supabase.Postgrest.Responses;

namespace Copter.Services;

public class TaskService : ITaskService
{
    private readonly Supabase.Client _supabaseClient;

    private const int CompletedStatusId = 3;

    public TaskService(ISupabaseService supabaseService)
    {
        _supabaseClient = supabaseService.GetClient();
    }

    public async Task<Models.Task?> GetTaskByIdAsync(int taskId)
    {
        return await _supabaseClient.From<Models.Task>()
            .Filter("taskId", Constants.Operator.Equals, taskId)
            .Single();
    }

    public async Task<ModeledResponse<Models.Task>> GetTasksByProjectIdAsync(int projectId)
    {
        Console.WriteLine($"Getting tasks for project {projectId}...");
        var tasks = await _supabaseClient.From<Models.Task>()
            .Filter("projectId", Constants.Operator.Equals, projectId)
            .Get();

        /*Console.WriteLine($"Found {tasks.Models.Count} tasks for project {projectId}:");
        foreach (var task in tasks.Models)
        {
            Console.WriteLine($"Task ID: {task.TaskId}, Title: {task.Title}, Status ID: {task.StatusId}");
        }*/


        return tasks;
    }

    public async Task<Models.Task?> CreateTaskAsync(Models.Task task)
    {
        var response = await _supabaseClient.From<Models.Task>()
            .Insert(task);

        return response.Models.Count > 0 ? response.Models[0] : null;
    }

    public async Task<Models.Task?> UpdateTaskAsync(Models.Task task)
    {
        var response = await _supabaseClient.From<Models.Task>()
            .Filter("taskId", Constants.Operator.Equals, task.TaskId)
            .Update(task);

        return response.Models.Count > 0 ? response.Models[0] : null;
    }

    public async Task<bool> DeleteTaskAsync(int taskId)
    {
        await _supabaseClient.From<Models.Task>()
            .Filter("taskId", Constants.Operator.Equals, taskId)
            .Delete();

        return true;
    }

    public async Task<Models.Task?> UpdateTaskStatusAsync(int taskId, int statusId)
    {
        var task = await GetTaskByIdAsync(taskId);
        if (task == null)
            return null;

        task.StatusId = statusId;
        return await UpdateTaskAsync(task);
    }

    public async Task<Models.Task?> CompleteTaskAsync(int taskId)
    {
        var task = await GetTaskByIdAsync(taskId);
        if (task == null)
            return null;

        task.StatusId = CompletedStatusId;
        task.CompletionDate = System.DateTime.UtcNow;

        return await UpdateTaskAsync(task);
    }
}