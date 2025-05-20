using Copter.Models;
using Copter.Services;
using Microsoft.Extensions.Configuration;
using Supabase;
using Xunit.Abstractions;
using Task = System.Threading.Tasks.Task;

namespace IntegrationTests.Services;

//git tracking
public class EmployeeServiceIntegrationTests
{
    private readonly ITestOutputHelper _testOutputHelper;
    private readonly IEmployeeService _employeeService;

    public EmployeeServiceIntegrationTests(ITestOutputHelper testOutputHelper)
    {
        _testOutputHelper = testOutputHelper;
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();

        var url = configuration["Supabase:Url"] ?? string.Empty;
        var key = configuration["Supabase:Key"] ?? string.Empty;


        var supabaseClient = new Client(url, key);

        _employeeService = new EmployeeService(supabaseClient);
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
}
