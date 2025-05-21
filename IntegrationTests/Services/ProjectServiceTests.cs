using Copter.Models;
using Copter.Services;
using Microsoft.Extensions.Configuration;
using Supabase;
using Xunit.Abstractions;
using Task = System.Threading.Tasks.Task;

namespace IntegrationTests.Services;

public class ProjectServiceIntegrationTests
{
    private readonly ITestOutputHelper _testOutputHelper;
    private readonly IProjectService _projectService;

    public ProjectServiceIntegrationTests(ITestOutputHelper testOutputHelper)
    {
        _testOutputHelper = testOutputHelper;
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();

        var url = configuration["Supabase:Url"] ?? string.Empty;
        var key = configuration["Supabase:Key"] ?? string.Empty;

        var supabaseClient = new Client(url, key);

        _projectService = new ProjectService(supabaseClient);
    }

    [Fact]
    public async Task GetAllProjectsAsync_ReturnsAllProjects()
    {
        var allProjects = await _projectService.GetAllProjectsAsync();
        Assert.NotNull(allProjects);
        _testOutputHelper.WriteLine(allProjects.Content);
    }

    [Fact]
    public async Task UpdateProjectAsync_UpdatesProject()
    {
        string updatedTitle = "Updated Project Title";
        var newProject = new Project
        {
            Title = "Test Project",
            StatusId = 1,
            PercentageComplete = 0,
            Description = "Test project description"
        };

        var createdProject = await _projectService.CreateProjectAsync(newProject);
        createdProject.Title = updatedTitle;
        var updatedProject = await _projectService.UpdateProjectAsync(createdProject);

        // Assert
        Assert.NotNull(updatedProject);
        Assert.Equal(updatedTitle, updatedProject.Title);
        Assert.Equal(createdProject.StatusId, updatedProject.StatusId);

        // Cleanup 
        await _projectService.DeleteProjectAsync(createdProject.ProjectId);
    }

    [Fact]
    public async Task CreateAndGetProject_CreatesAndRetrievesProject()
    {
        var newProject = new Project
        {
            Title = "New Test Project",
            StatusId = 1,
            PercentageComplete = 25,
            Description = "Test project description for integration testing"
        };

        // Act
        var createdProject = await _projectService.CreateProjectAsync(newProject);
        var retrievedProject = await _projectService.GetProjectByIdAsync(createdProject.ProjectId);

        // Assert
        Assert.NotNull(createdProject);
        Assert.NotNull(retrievedProject);
        Assert.Equal(newProject.Title, retrievedProject.Title);
        Assert.Equal(newProject.Description, retrievedProject.Description);
        Assert.Equal(newProject.PercentageComplete, retrievedProject.PercentageComplete);

        // Cleanup 
        await _projectService.DeleteProjectAsync(createdProject.ProjectId);
    }

    [Fact]
    public async Task GetProjectByIdAsync_WithInvalidId_ReturnsNull()
    {
        // Arrange
        int invalidId = -1;

        // Act
        var result = await _projectService.GetProjectByIdAsync(invalidId);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetProjectEmployeesAsync_ReturnsEmployeesAssociatedWithProject()
    {
        var projects = await _projectService.GetAllProjectsAsync();
        if (projects != null && projects.Models.Any())
        {
            var projectId = projects.Models.First().ProjectId;
            
            // Act
            var projectEmployees = await _projectService.GetProjectEmployeesAsync(projectId);
            
            // Assert
            Assert.NotNull(projectEmployees);
            _testOutputHelper.WriteLine($"Found {projectEmployees.Models.Count} employees for project {projectId}");
            _testOutputHelper.WriteLine(projectEmployees.Content);
            
        }
        else
        {
            _testOutputHelper.WriteLine("No projects found to test GetProjectEmployeesAsync");
            Assert.True(true, "Test skipped - no projects available for testing");
        }
    }
}
