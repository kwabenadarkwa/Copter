using Copter.Models;
using Postgrest.Models;
using Postgrest.Responses;

namespace Copter.Services;

public interface ITaskService
{
    /// <summary>
    /// Gets all tasks from the database
    /// </summary>
    /// <returns>A collection of tasks</returns>
    Task<ModeledResponse<List<Models.Task>>> GetAllTasksAsync();
    
    /// <summary>
    /// Gets a task by its ID
    /// </summary>
    /// <param name="taskId">The ID of the task to retrieve</param>
    /// <returns>The requested task</returns>
    Task<Models.Task> GetTaskByIdAsync(int taskId);
    
    /// <summary>
    /// Gets all tasks for a specific project
    /// </summary>
    /// <param name="projectId">The ID of the project</param>
    /// <returns>A collection of tasks for the project</returns>
    Task<List<Models.Task>> GetTasksByProjectIdAsync(int projectId);
    
    /// <summary>
    /// Creates a new task
    /// </summary>
    /// <param name="task">The task to create</param>
    /// <returns>The created task</returns>
    Task<Models.Task> CreateTaskAsync(Models.Task task);
    
    /// <summary>
    /// Updates an existing task
    /// </summary>
    /// <param name="task">The task with updated information</param>
    /// <returns>The updated task</returns>
    Task<Models.Task> UpdateTaskAsync(Models.Task task);
    
    /// <summary>
    /// Deletes a task by its ID
    /// </summary>
    /// <param name="taskId">The ID of the task to delete</param>
    /// <returns>True if the task was deleted, false otherwise</returns>
    Task<bool> DeleteTaskAsync(int taskId);
    
    /// <summary>
    /// Updates the status of a task
    /// </summary>
    /// <param name="taskId">The ID of the task</param>
    /// <param name="statusId">The new status ID</param>
    /// <returns>The updated task</returns>
    Task<Models.Task> UpdateTaskStatusAsync(int taskId, int statusId);
    
    /// <summary>
    /// Sets the completion date of a task to the current date and time
    /// </summary>
    /// <param name="taskId">The ID of the task</param>
    /// <returns>The updated task</returns>
    Task<Models.Task> CompleteTaskAsync(int taskId);
}
