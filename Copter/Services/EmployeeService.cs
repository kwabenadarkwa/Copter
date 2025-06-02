using System.Linq;
using Copter.Services.Enums;
using Copter.Services.Interfaces;
using Copter.Utils;
using Supabase.Postgrest.Responses;

namespace Copter.Services;

using Supabase.Postgrest;
using Models;
using System.Threading.Tasks;

public class EmployeeService : IEmployeeService
{
    private readonly Supabase.Client _supabaseClient;

    public EmployeeService(ISupabaseService supabaseService)
    {
        _supabaseClient = supabaseService.GetClient();
    }

    public async Task<ModeledResponse<Employee>> GetAllEmployeesAsync()
    {
        return await _supabaseClient
            .From<Employee>()
            .Get();
    }

    public async Task<Employee?> GetEmployeeByIdAsync(int employeeId)
    {
        var result = await _supabaseClient
            .From<Employee>()
            .Filter("employeeId", Constants.Operator.Equals, employeeId)
            .Get();

        return result.Models.FirstOrDefault();
    }

    public async Task<Employee?> GetEmployeeByEmailAsync(string email)
    {
        var result = await _supabaseClient
            .From<Employee>()
            .Filter("email", Constants.Operator.Equals, email)
            .Get();

        return result.Models.FirstOrDefault();
    }

    public async Task<Employee> CreateEmployeeAsync(Employee employee)
    {
        employee.ImageUrl = ImageLinkGenerator.GenerateRandomAvatarUrl();
        var response = await _supabaseClient
            .From<Employee>()
            .Insert(employee);

        return response.Models.First();
    }

    public async Task<Employee> UpdateEmployeeAsync(Employee employee)
    {
        var response = await _supabaseClient
                .From<Employee>()
                .Filter("employeeId", Constants.Operator.Equals, employee.EmployeeId)
                .Update(employee)
            ;

        return response.Models.First();
    }

    public async Task<bool> DeleteEmployeeAsync(int employeeId)
    {
        await _supabaseClient
            .From<Employee>()
            .Filter("employeeId", Constants.Operator.Equals, employeeId)
            .Delete();

        return true;
    }

    public async Task<Employee?> LoginAsync(string email, string password)
    {
        var employee = await _supabaseClient.From<Employee>().Filter("email", Constants.Operator.Equals, email)
            .Filter("password", Constants.Operator.Equals, password).Single();
        return employee;
    }

    public async Task<int> GetAllEmployeeCountAsync()
    {
        var employees = await _supabaseClient
            .From<Employee>()
            .Filter("roleId", Constants.Operator.NotEqual, (int)EmployeeRoleEnum.EmployeeRole.Admin)
            .Get();

        return employees.Models.Count;
    }
}