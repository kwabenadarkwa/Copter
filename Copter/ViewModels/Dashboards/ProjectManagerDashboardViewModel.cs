using System;
using System.Collections.ObjectModel;
using Copter.Models;
using Copter.Services.Enums;
using Copter.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using Task = System.Threading.Tasks.Task;

namespace Copter.ViewModels.Dashboards
{
    public class ProjectManagerDashboardViewModel : ViewModelBase, IRoutableViewModel
    {
        private readonly IProjectService _projectService;
        private readonly IProjectEmployeeService _projectEmployeeService;
        private readonly IAuthService _authService;

        public string UrlPathSegment => "project_manager_dashboard";
        public IScreen HostScreen { get; }

        [Reactive] public int OngoingProjectsCount { get; set; }
        [Reactive] public int CompletedProjectsCount { get; set; }
        [Reactive] public ObservableCollection<Project> OngoingProjects { get; set; } = new();
        [Reactive] public bool HasNoOngoingProjects { get; set; } = false;

        public ProjectManagerDashboardViewModel(IScreen screen)
        {
            HostScreen = screen;
            _projectService = App.Services.GetRequiredService<IProjectService>();
            _projectEmployeeService = App.Services.GetRequiredService<IProjectEmployeeService>();
            _authService = App.Services.GetRequiredService<IAuthService>();

            _ = LoadDashboardDataAsync();
        }

        private async Task LoadDashboardDataAsync()
        {
            if (_authService.CurrentEmployee == null) return;

            int currentEmployeeId = _authService.CurrentEmployee.EmployeeId;

            try
            {
                // Get all projects where the current user is assigned as a project manager
                var employeeProjects = await _projectEmployeeService.GetEmployeeProjectsByIdAsync(currentEmployeeId);
                var managedProjects = new ObservableCollection<Project>();
                var completedManagedProjects = new ObservableCollection<Project>();

                foreach (var projectEmployee in employeeProjects)
                {
                    var project = await _projectService.GetProjectByIdAsync(projectEmployee.ProjectId);
                    if (project != null)
                    {
                        if (project.StatusId == (int)ProjectStatusEnum.ProjectStatus.Completed)
                        {
                            completedManagedProjects.Add(project);
                        }
                        else
                        {
                            managedProjects.Add(project);
                        }
                    }
                }

                // Update counts and project lists
                OngoingProjectsCount = managedProjects.Count;
                CompletedProjectsCount = completedManagedProjects.Count;
                OngoingProjects = managedProjects;
                HasNoOngoingProjects = OngoingProjects.Count == 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading dashboard data: {ex.Message}");
            }
        }
    }
}