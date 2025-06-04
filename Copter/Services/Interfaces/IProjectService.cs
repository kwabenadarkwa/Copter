using System.Threading.Tasks;
using Copter.Models;
using Copter.Services.Enums;
using Supabase.Postgrest.Responses;

namespace Copter.Services.Interfaces;

public interface IProjectService
{
    Task<ModeledResponse<Project>> GetAllProjectsAsync();
    Task<Project?> GetProjectByIdAsync(int projectId);
    Task<Project> CreateProjectAsync(Project project);
    Task<ModeledResponse<Employee>> GetProjectEmployeesAsync(int projectId);   
    Task<ModeledResponse<Employee>> GetNotProjectEmployeesAsync(int projectId);   
    Task<Project> UpdateProjectAsync(Project project);
    Task<bool> DeleteProjectAsync(int projectId);
    Task<ModeledResponse<Project>> GetProjectsByStatusAsync(ProjectStatusEnum.ProjectStatus status);

    Task<int> GetProjectCountByStatusAsync(ProjectStatusEnum.ProjectStatus status);
}