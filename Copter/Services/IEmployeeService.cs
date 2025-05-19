namespace Copter.Services;
using Supabase.Postgrest.Responses;


using Models;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IEmployeeService
{
    Task<ModeledResponse<Employee>> GetAllEmployeesAsync();
    Task<Employee?> GetEmployeeByIdAsync(int employeeId);
    Task<Employee?> GetEmployeeByEmailAsync(string email);
    Task<Employee> CreateEmployeeAsync(Employee employee);
    Task<Employee> UpdateEmployeeAsync(Employee employee);
    Task<bool> DeleteEmployeeAsync(int employeeId);
}