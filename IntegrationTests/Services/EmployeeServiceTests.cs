using Copter.Models;
using Copter.Models.Configuration;
using Copter.Services;
using Copter.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Xunit.Abstractions;
using Task = System.Threading.Tasks.Task;

namespace IntegrationTests.Services;

public class EmployeeServiceIntegrationTests
{
    private readonly ITestOutputHelper _testOutputHelper;
    private readonly IEmployeeService _employeeService;


    public EmployeeServiceIntegrationTests(ITestOutputHelper testOutputHelper)
    {
        _testOutputHelper = testOutputHelper;

        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .Build();

        var supabaseSettings = configuration
            .GetSection("Supabase")
            .Get<SupabaseSettings>()!;

        var supabaseService = new SupabaseService(Microsoft.Extensions.Options.Options.Create(supabaseSettings));
        _employeeService = new EmployeeService(supabaseService);
    }

    [Fact]
    public async Task GetAllEmployeesAsync_ReturnsAllEmployees()
    {
        var allEmployees = await _employeeService.GetAllEmployeesAsync();
        Assert.NotNull(allEmployees);
        _testOutputHelper.WriteLine(allEmployees.Content);
    }

    [Fact]
    public async Task UpdateEmployeeAsync_UpdatesEmployee()
    {
        string updateName = "Updated";
        var newEmployee = new Employee
        {
            FirstName = "Test",
            LastName = "User",
            Email = $"test{Guid.NewGuid()}@example.com",
            RoleId = 1,
            Password = "<PASSWORD>"
        };

        var createdEmployee = await _employeeService.CreateEmployeeAsync(newEmployee);
        createdEmployee.FirstName = updateName;
        var updatedEmployee = await _employeeService.UpdateEmployeeAsync(createdEmployee);

        // Assert
        Assert.NotNull(updatedEmployee);
        Assert.Equal(updatedEmployee.FirstName, updateName);
        Assert.Equal(updatedEmployee.Email, createdEmployee.Email);

        // Cleanup 
        await _employeeService.DeleteEmployeeAsync(createdEmployee.EmployeeId);
    }

    [Fact]
    public async Task CreateAndGetEmployee_CreatesAndRetrievesEmployee()
    {
        var newEmployee = new Employee
        {
            FirstName = "Test",
            LastName = "User",
            Email = $"test{Guid.NewGuid()}@example.com",
            RoleId = 1,
            Password = "<PASSWORD>"
        };

        // Act
        var createdEmployee = await _employeeService.CreateEmployeeAsync(newEmployee);
        var retrievedEmployee = await _employeeService.GetEmployeeByIdAsync(createdEmployee.EmployeeId);

        // Assert
        Assert.NotNull(createdEmployee);
        Assert.NotNull(retrievedEmployee);
        Assert.Equal(newEmployee.Email, retrievedEmployee.Email);
        Assert.Equal(newEmployee.FirstName, retrievedEmployee.FirstName);

        // Cleanup 
        await _employeeService.DeleteEmployeeAsync(createdEmployee.EmployeeId);
    }

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ReturnsEmployee()
    {
        // Arrange
        string email = "test@example.com";
        string password = "password123";

        var newEmployee = new Employee
        {
            FirstName = "Test",
            LastName = "User",
            Email = email,
            RoleId = 1,
            Password = password
        };

        var createdEmployee = await _employeeService.CreateEmployeeAsync(newEmployee);

        // Act
        var result = await _employeeService.LoginAsync(email, password);

        _testOutputHelper.WriteLine($"Login result: {result}");
        // Assert
        Assert.NotNull(result);
        Assert.Equal(email, result.Email);
        Assert.Equal(createdEmployee.EmployeeId, result.EmployeeId);

        // Cleanup
        await _employeeService.DeleteEmployeeAsync(createdEmployee.EmployeeId);
    }

    [Fact]
    public async Task LoginAsync_WithInvalidCredentials_ReturnsNull()
    {
        // Arrange
        var newEmployee = new Employee
        {
            FirstName = "Test",
            LastName = "User",
            Email = $"test{Guid.NewGuid()}@example.com",
            RoleId = 1,
            Password = "correctpassword"
        };

        var createdEmployee = await _employeeService.CreateEmployeeAsync(newEmployee);
        string email = createdEmployee.Email;
        string password = "wrongpassword";

        // Act
        var result = await _employeeService.LoginAsync(email, password);

        // Assert
        Assert.Null(result);

        // Cleanup
        await _employeeService.DeleteEmployeeAsync(createdEmployee.EmployeeId);
    }

    [Fact]
    public async Task GetAllEmployeeCountAsync_ReturnsCorrectCount()
    {
        // Arrange
        var initialCount = await _employeeService.GetAllEmployeeCountAsync();

        var testEmployee = new Employee
        {
            FirstName = "TestCount",
            LastName = "User",
            Email = $"testcount_{Guid.NewGuid()}@example.com",
            RoleId = 1,
            Password = "<PASSWORD>"
        };

        var createdEmployee = await _employeeService.CreateEmployeeAsync(testEmployee);

        // Act
        var updatedCount = await _employeeService.GetAllEmployeeCountAsync();

        // Assert
        Assert.Equal(initialCount + 1, updatedCount);
        _testOutputHelper.WriteLine($"Initial count: {initialCount}, Updated count: {updatedCount}");

        // Cleanup
        await _employeeService.DeleteEmployeeAsync(createdEmployee.EmployeeId);

        // Verify cleanup
        var countAfterCleanup = await _employeeService.GetAllEmployeeCountAsync();
        Assert.Equal(initialCount, countAfterCleanup);
    }
}