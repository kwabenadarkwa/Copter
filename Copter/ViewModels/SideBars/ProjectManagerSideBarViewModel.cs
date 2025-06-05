using System;
using System.Collections.ObjectModel;
using System.Reactive;
using Avalonia.Controls;
using Copter.Models;
using Copter.Services.Enums;
using Copter.Services.Interfaces;
using Copter.ViewModels.Dashboards;
using Copter.Views.Popups;
using Microsoft.Extensions.DependencyInjection;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using Task = System.Threading.Tasks.Task;

namespace Copter.ViewModels.SideBars
{
    public class ProjectManagerSideBarViewModel : ViewModelBase, IRoutableViewModel
    {
        private readonly IProjectService _projectService;
        private readonly IProjectEmployeeService _projectEmployeeService;
        private readonly IAuthService _authService;
        private Window? _parentWindow;

        public string UrlPathSegment => "project_manager_sidebar";
        public IScreen HostScreen { get; }

        [Reactive] public string SelectedSection { get; set; } = "dashboard";
        [Reactive] public string UserFullName { get; set; } = string.Empty;
        [Reactive] public string UserRole { get; set; } = string.Empty;
        [Reactive] public string UserImageUrl { get; set; } = string.Empty;
        [Reactive] public string UserInitials { get; set; } = string.Empty;
        [Reactive] public ObservableCollection<Project> OngoingProjects { get; set; } = new();
        [Reactive] public Project? SelectedProject { get; set; }
        [Reactive] public bool HasNoProjects { get; set; } = false;

        public ReactiveCommand<Unit, IRoutableViewModel> NavigateToDashboardCommand { get; }
        public ReactiveCommand<Unit, IRoutableViewModel> NavigateToSettingsCommand { get; }
        public ReactiveCommand<Unit, Unit> LogoutCommand { get; }
        public ReactiveCommand<Unit, Unit> AddProjectCommand { get; }
        public ReactiveCommand<Project, Unit> SelectProjectCommand { get; }

        public bool IsDashboardSelected => SelectedSection == "dashboard";
        public bool IsSettingsSelected => SelectedSection == "settings";
        public bool IsProjectSelected => SelectedSection == "project";


        public ProjectManagerSideBarViewModel(IScreen screen)
        {
            HostScreen = screen;
            _projectService = App.Services.GetRequiredService<IProjectService>();
            _projectEmployeeService = App.Services.GetRequiredService<IProjectEmployeeService>();
            _authService = App.Services.GetRequiredService<IAuthService>();
            var taskService = App.Services.GetRequiredService<ITaskService>();
            var employeeService = App.Services.GetRequiredService<IEmployeeService>();
            var messageService = App.Services.GetRequiredService<IMessageService>();

            // Add this property changed subscription for the selected section
            this.WhenAnyValue(x => x.SelectedSection)
                .Subscribe(_ =>
                {
                    this.RaisePropertyChanged(nameof(IsDashboardSelected));
                    this.RaisePropertyChanged(nameof(IsSettingsSelected));
                    this.RaisePropertyChanged(nameof(IsProjectSelected));
                });

            NavigateToDashboardCommand = ReactiveCommand.CreateFromObservable(() =>
            {
                SelectedSection = "dashboard";
                return HostScreen.Router.Navigate.Execute(new ProjectManagerDashboardViewModel(HostScreen));
            });

            NavigateToSettingsCommand = ReactiveCommand.CreateFromObservable(() =>
            {
                SelectedSection = "settings";
                return HostScreen.Router.Navigate.Execute(new SettingsViewModel(HostScreen));
            });

            AddProjectCommand = ReactiveCommand.Create(OpenAddProjectDialog);
            SelectProjectCommand = ReactiveCommand.Create<Project>(project =>
            {
                SelectedSection = "project";
                SelectedProject = project;

                var projectInfoViewModel = new ProjectInfoViewModel(
                    HostScreen,
                    taskService,
                    employeeService,
                    messageService,
                    _projectService);

                _ = projectInfoViewModel.LoadProjectAsync(project);

                HostScreen.Router.Navigate.Execute(projectInfoViewModel);
            });

            LogoutCommand = ReactiveCommand.CreateFromTask(async () =>
            {
                await _authService.ClearCurrentEmployeeAsync();

                var mainViewModel = App.Services.GetRequiredService<IScreen>();
                mainViewModel.Router.Navigate.Execute(new LoginViewModel(mainViewModel));
            });

            LoadUserData();
            _ = LoadProjectsAsync();

            this.WhenAnyValue(x => x.OngoingProjects)
                .Subscribe(projects => HasNoProjects = projects.Count == 0);
        }

        public void SetParentWindow(Window window)
        {
            _parentWindow = window;
        }

        public void OpenAddProjectDialog()
        {
            if (_parentWindow == null) return;

            var createProjectDialog = new CreateProjectView(_projectService, _authService, _projectEmployeeService);
            createProjectDialog.ProjectCreated += (_, _) => _ = LoadProjectsAsync();
            createProjectDialog.ShowDialog(_parentWindow);
        }

        public async Task LoadProjectsAsync()
        {
            if (_authService.CurrentEmployee == null) return;

            var currentEmployeeId = _authService.CurrentEmployee.EmployeeId;

            var employeeProjects = await _projectEmployeeService.GetEmployeeProjectsByIdAsync(currentEmployeeId);
            var managedProjects = new ObservableCollection<Project>();

            foreach (var projectEmployee in employeeProjects)
            {
                var project = await _projectService.GetProjectByIdAsync(projectEmployee.ProjectId);
                if (project != null)
                {
                    managedProjects.Add(project);
                }
            }

            OngoingProjects = managedProjects;
        }

        private void LoadUserData()
        {
            if (_authService.CurrentEmployee != null)
            {
                var employee = _authService.CurrentEmployee;
                UserFullName = $"{employee.FirstName} {employee.LastName}";
                UserRole = "Project Manager";
                UserImageUrl = employee.ImageUrl!;

                if (!string.IsNullOrEmpty(employee.FirstName) && !string.IsNullOrEmpty(employee.LastName))
                {
                    UserInitials = $"{employee.FirstName[0]}{employee.LastName[0]}".ToUpper();
                }
            }
        }
    }
}