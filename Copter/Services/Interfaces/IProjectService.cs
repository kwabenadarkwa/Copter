using System.Threading.Tasks;
using Copter.Models;
using Supabase.Postgrest.Responses;

namespace Copter.Services.Interfaces;

public interface IProjectService
{
    Task<ModeledResponse<Project>> GetAllProjectsAsync();
    Task<Project?> GetProjectByIdAsync(int projectId);
    Task<Project> CreateProjectAsync(Project project);
    Task<ModeledResponse<Employee>> GetProjectEmployeesAsync(int projectId);   
    Task<Project> UpdateProjectAsync(Project project);
    Task<bool> DeleteProjectAsync(int projectId);
}