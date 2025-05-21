using System.Collections.Generic;

namespace Copter.Services;
using Supabase.Postgrest.Responses;


using Models;
using System.Threading.Tasks;

public interface IProjectService
{
    Task<ModeledResponse<Project>> GetAllProjectsAsync();
    Task<Project?> GetProjectByIdAsync(int projectId);
    Task<Project> CreateProjectAsync(Project project);
    Task<ModeledResponse<Employee>> GetProjectEmployeesAsync(int projectId);   
    Task<Project> UpdateProjectAsync(Project project);
    Task<bool> DeleteProjectAsync(int projectId);
}