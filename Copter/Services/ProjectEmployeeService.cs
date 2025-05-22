using Copter.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Supabase.Postgrest;
using Client = Supabase.Client;

namespace Copter.Services;

public class ProjectEmployeeService : IProjectEmployeeService
{
    private readonly Client _supabaseClient;

    public ProjectEmployeeService(Client supabaseClient)
    {
        _supabaseClient = supabaseClient ?? throw new ArgumentNullException(nameof(supabaseClient));
    }

    public async Task<IEnumerable<ProjectEmployee>> GetEmployeesByProjectId(int projectId)
    {
        var response = await _supabaseClient.From<ProjectEmployee>()
            .Filter("projectId", Constants.Operator.Equals, projectId)
            .Get();

        return response.Models;
    }

    public async Task<IEnumerable<ProjectEmployee>> GetEmployeeProjectsByIdAsync(int employeeId)
    {
        var response = await _supabaseClient.From<ProjectEmployee>()
            .Filter("employeeId", Constants.Operator.Equals, employeeId)
            .Get();

        return response.Models;
    }

    public async Task<ProjectEmployee?> AddEmployeeToProjectAsync(ProjectEmployee projectEmployee)
    {
        var response = await _supabaseClient.From<ProjectEmployee>()
            .Insert(projectEmployee);

        return response.Model;
    }

    public async Task<ProjectEmployee?> UpdateEmployeeProjectAsync(ProjectEmployee projectEmployee)
    {
        var response = await _supabaseClient.From<ProjectEmployee>()
            .Filter("projectEmployeeId", Constants.Operator.Equals, projectEmployee.ProjectEmployeeId)
            .Update(projectEmployee);

        return response.Model;
    }

    public async Task<bool> RemoveEmployeeFromProjectAsync(int projectEmployeeId)
    {
        await _supabaseClient.From<ProjectEmployee>()
            .Filter("projectEmployeeId", Constants.Operator.Equals, projectEmployeeId)
            .Delete();

        return true;
    }
}