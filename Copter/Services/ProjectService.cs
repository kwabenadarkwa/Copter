using Copter.Services.Enums;
using Copter.Services.Interfaces;

namespace Copter.Services;

using System.Linq;
using Supabase.Postgrest;
using Supabase.Postgrest.Responses;
using Models;
using System.Threading.Tasks;
using System.Collections.Generic;

public class ProjectService : IProjectService
{
    private readonly Supabase.Client _supabaseClient;

    public ProjectService(ISupabaseService supabaseService)
    {
        _supabaseClient = supabaseService.GetClient();
    }

    public async Task<ModeledResponse<Project>> GetAllProjectsAsync()
    {
        return await _supabaseClient
            .From<Project>()
            .Get();
    }

    public async Task<Project?> GetProjectByIdAsync(int projectId)
    {
        var result = await _supabaseClient
            .From<Project>()
            .Filter("projectId", Constants.Operator.Equals, projectId)
            .Get();

        return result.Models.FirstOrDefault();
    }

    public async Task<Project> CreateProjectAsync(Project project)
    {
        var response = await _supabaseClient
            .From<Project>()
            .Insert(project);

        return response.Models.First();
    }

    public async Task<Project> UpdateProjectAsync(Project project)
    {
        var response = await _supabaseClient
            .From<Project>()
            .Filter("projectId", Constants.Operator.Equals, project.ProjectId).Update(project);

        return response.Models.First();
    }

    public async Task<bool> DeleteProjectAsync(int projectId)
    {
        await _supabaseClient
            .From<Project>()
            .Filter("projectId", Constants.Operator.Equals, projectId)
            .Delete();

        return true;
    }

    public async Task<ModeledResponse<Employee>> GetProjectEmployeesAsync(int projectId)
    {
        var projectEmployees = await _supabaseClient
            .From<ProjectEmployee>()
            .Filter("projectId", Constants.Operator.Equals, projectId)
            .Get();

        var employeeIds = projectEmployees.Models.Select(pe => pe.EmployeeId).ToList();

        return await _supabaseClient
            .From<Employee>()
            .Filter("employeeId", Constants.Operator.In, employeeIds)
            .Get();
    }

    public async Task<ModeledResponse<Project>> GetProjectsByStatusAsync(ProjectStatusEnum.ProjectStatus status)
    {
        return await _supabaseClient
            .From<Project>()
            .Filter("statusId", Constants.Operator.Equals, (int)status)
            .Get();
    }

    public async Task<int> GetProjectCountByStatusAsync(ProjectStatusEnum.ProjectStatus status)
    {
        var response = await _supabaseClient
            .From<Project>()
            .Filter("statusId", Constants.Operator.Equals, (int)status)
            .Get();

        return response.Models.Count;
    }


    public async Task<ModeledResponse<Employee>> GetNotProjectEmployeesAsync(int projectId)
    {
        var projectEmployees = await _supabaseClient
            .From<ProjectEmployee>()
            .Filter("projectId", Constants.Operator.Equals, projectId)
            .Get();

        var assignedEmployeeIds = projectEmployees.Models.Select(pe => pe.EmployeeId).ToList();

        if (assignedEmployeeIds.Count == 0)
        {
            return await _supabaseClient
                .From<Employee>()
                .Not("roleId", Constants.Operator.In, new List<int> { 1, 2 })
                .Get();
        }

        var query = _supabaseClient
            .From<Employee>()
            .Not("employeeId", Constants.Operator.In, assignedEmployeeIds)
            .Not("roleId", Constants.Operator.In, new List<int> { 1, 2 });

        return await query.Get();
    }
}