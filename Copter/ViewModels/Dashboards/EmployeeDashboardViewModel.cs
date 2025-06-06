using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive;
using Copter.Models;
using Copter.Services.Enums;
using Copter.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;

namespace Copter.ViewModels.Dashboards
{
    public class EmployeeDashboardViewModel : ViewModelBase, IRoutableViewModel
    {
        private readonly ITaskService _taskService;
        private readonly IAuthService _authService;
        private readonly IProjectService _projectService;
        private readonly IProjectEmployeeService _projectEmployeeService;

        public string UrlPathSegment => "employee_dashboard";
        public IScreen HostScreen { get; }

        [Reactive] public ObservableCollection<Project> OngoingProjects { get; private set; } = new();
        [Reactive] public int CompletedTasksCount { get; private set; }
        [Reactive] public int OngoingProjectsCount { get; private set; }
        [Reactive] public int CompletedProjectsCount { get; private set; }
        [Reactive] public bool HasNoOngoingProjects { get; private set; }

        public ReactiveCommand<Unit, Unit> RefreshDashboardCommand { get; }

        public EmployeeDashboardViewModel(IScreen screen)
        {
            HostScreen = screen;

            _taskService = App.Services.GetRequiredService<ITaskService>();
            _authService = App.Services.GetRequiredService<IAuthService>();
            _projectService = App.Services.GetRequiredService<IProjectService>();
            _projectEmployeeService = App.Services.GetRequiredService<IProjectEmployeeService>();

            RefreshDashboardCommand = ReactiveCommand.CreateFromTask(LoadDashboardDataAsync);


            this.WhenAnyValue(x => x.OngoingProjects.Count)
                .Subscribe(count => HasNoOngoingProjects = count == 0);

            _ = LoadDashboardDataAsync();
        }

        private async System.Threading.Tasks.Task LoadDashboardDataAsync()
        {
            if (_authService.CurrentEmployee == null)
                return;

            var employeeId = _authService.CurrentEmployee.EmployeeId;


            var projectEmployees = await _projectEmployeeService.GetEmployeeProjectsByIdAsync(employeeId);
            var projectIds = projectEmployees.Select(pe => pe.ProjectId).ToList();

            int completedTasksCount = 0;

            foreach (var projectId in projectIds)
            {
                var projectTasks = await _taskService.GetTasksByProjectIdAsync(projectId);

                foreach (var task in projectTasks.Models
                             .Where(t => t.EmployeeId == employeeId)
                             .OrderByDescending(t => t.CompletionDate))
                {
                    if (task.StatusId == 3)
                    {
                        completedTasksCount++;
                    }
                }
            }

            CompletedTasksCount = completedTasksCount;

            OngoingProjects.Clear();
            var projects = new System.Collections.Generic.List<Project>();

            foreach (var projectId in projectIds)
            {
                var project = await _projectService.GetProjectByIdAsync(projectId);
                if (project != null)
                {
                    projects.Add(project);

                    if (project.StatusId == (int)ProjectStatusEnum.ProjectStatus.InProgress)
                    {
                        OngoingProjects.Add(project);
                    }
                }
            }

            OngoingProjectsCount = projects.Count(p => p.StatusId == (int)ProjectStatusEnum.ProjectStatus.InProgress);
            CompletedProjectsCount = projects.Count(p => p.StatusId == (int)ProjectStatusEnum.ProjectStatus.Completed);
        }
    }
}