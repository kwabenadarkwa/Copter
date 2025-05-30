using System.Collections.Generic;
using System.Threading.Tasks;
using Copter.Models;

namespace Copter.Services.Interfaces;

public interface IProjectEmployeeService
{
    Task<IEnumerable<ProjectEmployee>> GetEmployeesByProjectId(int projectId);
    Task<IEnumerable<ProjectEmployee>> GetEmployeeProjectsByIdAsync(int employeeId);
    Task<ProjectEmployee?> AddEmployeeToProjectAsync(ProjectEmployee projectEmployee);
    Task<ProjectEmployee?> UpdateEmployeeProjectAsync(ProjectEmployee projectEmployee);
    Task<bool> RemoveEmployeeFromProjectAsync(int projectEmployeeId);
}