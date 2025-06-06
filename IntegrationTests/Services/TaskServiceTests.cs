using Copter.Models.Configuration;
using Copter.Services;
using Copter.Services.Interfaces;
using Microsoft.Extensions.Configuration;
// using Xunit.Abstractions;
using Task = System.Threading.Tasks.Task;

namespace IntegrationTests.Services;

public class TaskServiceIntegrationTests
{
    // private readonly ITestOutputHelper _testOutputHelper;
    private readonly ITaskService _taskService;

    // public TaskServiceIntegrationTests(ITestOutputHelper testOutputHelper)
    public TaskServiceIntegrationTests()
    {
        // _testOutputHelper = testOutputHelper;

        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .Build();

        var supabaseSettings = configuration
            .GetSection("Supabase")
            .Get<SupabaseSettings>()!;

        var supabaseService = new SupabaseService(Microsoft.Extensions.Options.Options.Create(supabaseSettings));
        _taskService = new TaskService(supabaseService);
    }

    [Fact]
    public async Task CreateAndGetTask_CreatesAndRetrievesTask()
    {
        // Arrange
        var newTask = new Copter.Models.Task
        {
            Title = "Test Task",
            Description = "Test Description",
            StatusId = 1,
            EmployeeId = 104,
            ProjectId = 1,
            AssignmentDate = DateTime.UtcNow
        };

        // Act
        var createdTask = await _taskService.CreateTaskAsync(newTask);
        var retrievedTask = await _taskService.GetTaskByIdAsync(createdTask!.TaskId);

        // Assert
        Assert.NotNull(createdTask);
        Assert.NotNull(retrievedTask);
        Assert.Equal(newTask.Title, retrievedTask.Title);
        Assert.Equal(newTask.Description, retrievedTask.Description);

        // Cleanup
        await _taskService.DeleteTaskAsync(createdTask.TaskId);
    }

    [Fact]
    public async Task UpdateTaskAsync_UpdatesTask()
    {
        // Arrange
        var newTask = new Copter.Models.Task
        {
            Title = "Original Title",
            Description = "Original Description",
            StatusId = 1,
            ProjectId = 1,
            EmployeeId = 104,
            AssignmentDate = DateTime.UtcNow
        };

        // Act
        var createdTask = await _taskService.CreateTaskAsync(newTask);
        Assert.NotNull(createdTask);

        createdTask.Title = "Updated Title";
        createdTask.Description = "Updated Description";

        var updatedTask = await _taskService.UpdateTaskAsync(createdTask);

        // Assert
        Assert.NotNull(updatedTask);
        Assert.Equal("Updated Title", updatedTask.Title);
        Assert.Equal("Updated Description", updatedTask.Description);

        // Cleanup
        await _taskService.DeleteTaskAsync(createdTask.TaskId);
    }

    [Fact]
    public async Task GetTasksByProjectIdAsync_ReturnsTasksForProject()
    {
        // Arrange
        var projectId = 1;
        var task1 = new Copter.Models.Task
        {
            Title = "Project Task 1",
            ProjectId = projectId,
            StatusId = 1,
            EmployeeId = 104,
        };
        var task2 = new Copter.Models.Task
        {
            Title = "Project Task 2",
            ProjectId = projectId,
            StatusId = 1,
            EmployeeId = 104,
        };

        // Act
        var createdTask1 = await _taskService.CreateTaskAsync(task1);
        var createdTask2 = await _taskService.CreateTaskAsync(task2);

        var projectTasks = await _taskService.GetTasksByProjectIdAsync(projectId);

        // Assert
        Assert.NotNull(projectTasks);
        Assert.Contains(projectTasks.Models, t => t.Title == "Project Task 1");
        Assert.Contains(projectTasks.Models, t => t.Title == "Project Task 2");

        // Cleanup
        if (createdTask1 != null) await _taskService.DeleteTaskAsync(createdTask1.TaskId);
        if (createdTask2 != null) await _taskService.DeleteTaskAsync(createdTask2.TaskId);
    }

    [Fact]
    public async Task CompleteTaskAsync_CompletesTask()
    {
        // Arrange
        var newTask = new Copter.Models.Task
        {
            Title = "Task to Complete",
            StatusId = 1,
            ProjectId = 1,
            EmployeeId = 104,
            AssignmentDate = DateTime.UtcNow
        };

        // Act
        var createdTask = await _taskService.CreateTaskAsync(newTask);
        Assert.NotNull(createdTask);

        var completedTask = await _taskService.CompleteTaskAsync(createdTask.TaskId);

        // Assert
        Assert.NotNull(completedTask);
        Assert.Equal(3, completedTask.StatusId);
        Assert.NotNull(completedTask.CompletionDate);

        // Cleanup
        await _taskService.DeleteTaskAsync(createdTask.TaskId);
    }

    [Fact]
    public async Task UpdateTaskStatusAsync_UpdatesTaskStatus()
    {
        // Arrange
        var newTask = new Copter.Models.Task
        {
            Title = "Status Update Task",
            StatusId = 1,
            ProjectId = 1,
            EmployeeId = 104,
        };

        // Act
        var createdTask = await _taskService.CreateTaskAsync(newTask);
        Assert.NotNull(createdTask);

        var updatedTask = await _taskService.UpdateTaskStatusAsync(createdTask.TaskId, 2);

        // Assert
        Assert.NotNull(updatedTask);
        Assert.Equal(2, updatedTask.StatusId);

        // Cleanup
        await _taskService.DeleteTaskAsync(createdTask.TaskId);
    }
}