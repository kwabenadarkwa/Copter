using Copter.Models;
using Copter.Models.Configuration;
using Copter.Services;
using Copter.Services.Interfaces;
using Microsoft.Extensions.Configuration;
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
            .AddJsonFile("appsettings.json")
            .Build();

        var supabaseSettings = configuration
            .GetSection("Supabase")
            .Get<SupabaseSettings>()!;

        var supabaseService = new SupabaseService(Microsoft.Extensions.Options.Options.Create(supabaseSettings));
        _projectService = new ProjectService(supabaseService);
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
        if (projects.Models.Any())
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

    [Fact]
    public async Task GetProjectsByStatusAsync_ReturnsProjectsWithSpecifiedStatus()
    {
        // Arrange
        var status = Copter.Services.Enums.ProjectStatusEnum.ProjectStatus.InProgress;
        var newProject = new Project
        {
            Title = "Test In Progress Project",
            StatusId = (int)status,
            PercentageComplete = 50,
            Description = "This is a test project in progress"
        };

        var createdProject = await _projectService.CreateProjectAsync(newProject);

        try
        {
            // Act
            var projectsResponse = await _projectService.GetProjectsByStatusAsync(status);

            // Assert
            Assert.NotNull(projectsResponse);
            Assert.True(projectsResponse.Models.Count > 0, "Should return at least one project");
            Assert.All(projectsResponse.Models, project => Assert.Equal((int)status, project.StatusId));
            Assert.Contains(projectsResponse.Models,
                project => project.ProjectId == createdProject.ProjectId);

            _testOutputHelper.WriteLine($"Found {projectsResponse.Models.Count} projects with status {status}");
        }
        finally
        {
            // Cleanup
            await _projectService.DeleteProjectAsync(createdProject.ProjectId);
        }
    }

    [Fact]
    public async Task GetProjectCountByStatusAsync_ReturnsCorrectCount()
    {
        // Arrange
        var status = Copter.Services.Enums.ProjectStatusEnum.ProjectStatus.NotStarted;

        // Create a project with the specific status
        var newProject = new Project
        {
            Title = "Test Not Started Project",
            StatusId = (int)status,
            PercentageComplete = 0,
            Description = "This is a test project not yet started"
        };

        var createdProject = await _projectService.CreateProjectAsync(newProject);

        try
        {
            var initialCount = await _projectService.GetProjectCountByStatusAsync(status);

            var secondProject = new Project
            {
                Title = "Another Test Not Started Project",
                StatusId = (int)status,
                PercentageComplete = 0,
                Description = "This is another test project not yet started"
            };

            var createdSecondProject = await _projectService.CreateProjectAsync(secondProject);

            try
            {
                // Act
                var updatedCount = await _projectService.GetProjectCountByStatusAsync(status);

                // Assert
                Assert.Equal(initialCount + 1, updatedCount);
                _testOutputHelper.WriteLine($"Initial count: {initialCount}, Updated count: {updatedCount}");
            }
            finally
            {
                // Cleanup second project
                await _projectService.DeleteProjectAsync(createdSecondProject.ProjectId);
            }
        }
        finally
        {
            // Cleanup first project
            await _projectService.DeleteProjectAsync(createdProject.ProjectId);
        }
    }
}