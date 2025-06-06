using Copter.Models;
using Copter.Models.Configuration;
using Copter.Services;
using Copter.Services.Interfaces;
using Microsoft.Extensions.Configuration;
// using Xunit.Abstractions;
using Task = System.Threading.Tasks.Task;

namespace IntegrationTests.Services;

public class ProjectEmployeeServiceIntegrationTests
{
    // private readonly ITestOutputHelper _testOutputHelper;
    private readonly IProjectEmployeeService _projectEmployeeService;

    // public ProjectEmployeeServiceIntegrationTests(ITestOutputHelper testOutputHelper)
    public ProjectEmployeeServiceIntegrationTests()
    {
        // _testOutputHelper = testOutputHelper;

        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .Build();

        var supabaseSettings = configuration
            .GetSection("Supabase")
            .Get<SupabaseSettings>()!;

        var supabaseService = new SupabaseService(Microsoft.Extensions.Options.Options.Create(supabaseSettings));
        _projectEmployeeService = new ProjectEmployeeService(supabaseService);
    }

    [Fact]
    public async Task GetByProjectIdAsync_ReturnsProjectEmployeeIds()
    {
        // Arrange
        var projectEmployee = new ProjectEmployee
        {
            ProjectId = 1,
            EmployeeId = 104,
        };

        var addedEmployee = await _projectEmployeeService.AddEmployeeToProjectAsync(projectEmployee);

        // Act
        if (addedEmployee != null)
        {
            var result = await _projectEmployeeService.GetEmployeesByProjectId(projectEmployee.ProjectId);

            // Assert
            Assert.NotNull(result);
            Assert.Contains(result, pe => pe.ProjectId == addedEmployee.ProjectId);

            // Cleanup
            await _projectEmployeeService.RemoveEmployeeFromProjectAsync(addedEmployee.ProjectEmployeeId);
        }
    }

    [Fact]
    public async Task GetEmployeeProjectsByIdAsync_ReturnsEmployeeProjects()
    {
        // Arrange 
        var projectEmployee = new ProjectEmployee
        {
            ProjectId = 1,
            EmployeeId = 104,
        };

        var addedEmployee = await _projectEmployeeService.AddEmployeeToProjectAsync(projectEmployee);

        // Act
        var result = await _projectEmployeeService.GetEmployeeProjectsByIdAsync(projectEmployee.EmployeeId);

        // Assert
        Assert.NotNull(result);
        Assert.Contains(result, pe => pe.EmployeeId == projectEmployee.EmployeeId);

        // Cleanup
        if (addedEmployee != null)
        {
            await _projectEmployeeService.RemoveEmployeeFromProjectAsync(addedEmployee.ProjectEmployeeId);
        }
    }

    [Fact]
    public async Task AddEmployeeToProjectAsync_AddsEmployeeToProject()
    {
        // Arrange
        var projectEmployee = new ProjectEmployee
        {
            ProjectId = 1,
            EmployeeId = 104,
        };

        // Act
        var result = await _projectEmployeeService.AddEmployeeToProjectAsync(projectEmployee);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(projectEmployee.ProjectId, result.ProjectId);
        Assert.Equal(projectEmployee.EmployeeId, result.EmployeeId);

        // Cleanup
        await _projectEmployeeService.RemoveEmployeeFromProjectAsync(result.ProjectEmployeeId);
    }

    [Fact]
    public async Task UpdateEmployeeProjectAsync_UpdatesEmployeeProject()
    {
        int updatedProjectId = 4;
        // Arrange
        var projectEmployee = new ProjectEmployee
        {
            ProjectId = 1,
            EmployeeId = 104,
        };

        var addedEmployee = await _projectEmployeeService.AddEmployeeToProjectAsync(projectEmployee);
        Assert.NotNull(addedEmployee);

        // Update the role
        addedEmployee.ProjectId = updatedProjectId;

        // Act
        var result = await _projectEmployeeService.UpdateEmployeeProjectAsync(addedEmployee);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(updatedProjectId, result.ProjectId);

        // Cleanup
        await _projectEmployeeService.RemoveEmployeeFromProjectAsync(result.ProjectEmployeeId);
    }

    [Fact]
    public async Task RemoveEmployeeFromProjectAsync_RemovesEmployeeFromProject()
    {
        // Arrange 
        var projectEmployee = new ProjectEmployee
        {
            ProjectId = 1,
            EmployeeId = 104,
        };

        var addedEmployee = await _projectEmployeeService.AddEmployeeToProjectAsync(projectEmployee);
        Assert.NotNull(addedEmployee);

        // Act
        var result = await _projectEmployeeService.RemoveEmployeeFromProjectAsync(addedEmployee.ProjectEmployeeId);

        // Assert
        Assert.True(result);

        // Verify the employee is no longer in the project
        var employeeProjects = await _projectEmployeeService.GetEmployeeProjectsByIdAsync(projectEmployee.EmployeeId);
        Assert.DoesNotContain(employeeProjects, pe => pe.ProjectEmployeeId == addedEmployee.ProjectEmployeeId);
    }
}