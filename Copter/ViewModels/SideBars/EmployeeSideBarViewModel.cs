using System;
using System.Collections.ObjectModel;
using System.Reactive;
using Avalonia.Controls;
using Copter.Models;
using Copter.Services.Interfaces;
using Copter.ViewModels.Dashboards;
using Microsoft.Extensions.DependencyInjection;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using Task = System.Threading.Tasks.Task;

namespace Copter.ViewModels.SideBars;

public class EmployeeSideBarViewModel : ViewModelBase, IRoutableViewModel
{
    private readonly IProjectService _projectService;
    private readonly IProjectEmployeeService _projectEmployeeService;
    private readonly IAuthService _authService;

    public string UrlPathSegment => "employee_sidebar";
    public IScreen HostScreen { get; }

    [Reactive] public string SelectedSection { get; set; } = "Dashboard";
    [Reactive] public string UserFullName { get; private set; } = string.Empty;
    [Reactive] public string UserRole { get; private set; } = "Employee";
    [Reactive] public string UserImageUrl { get; private set; } = string.Empty;
    [Reactive] public string UserInitials { get; private set; } = string.Empty;
    [Reactive] public ObservableCollection<Project> OngoingProjects { get; private set; } = new();
    [Reactive] public Project? SelectedProject { get; set; }
    [Reactive] public bool HasNoProjects { get; private set; }

    public ReactiveCommand<Unit, IRoutableViewModel> NavigateToDashboardCommand { get; }
    public ReactiveCommand<Unit, IRoutableViewModel> NavigateToSettingsCommand { get; }
    public ReactiveCommand<Unit, Unit> LogoutCommand { get; }
    public ReactiveCommand<Unit, Unit> RefreshProjectsCommand { get; }
    public ReactiveCommand<Project, Unit> SelectProjectCommand { get; }

    public bool IsDashboardSelected => SelectedSection == "Dashboard";
    public bool IsSettingsSelected => SelectedSection == "Settings";
    public bool IsProjectSelected => SelectedSection == "Project";

    public EmployeeSideBarViewModel(IScreen screen)
    {
        HostScreen = screen;

        _projectService = App.Services.GetRequiredService<IProjectService>();
        _projectEmployeeService = App.Services.GetRequiredService<IProjectEmployeeService>();
        _authService = App.Services.GetRequiredService<IAuthService>();

        NavigateToDashboardCommand = ReactiveCommand.CreateFromObservable(() =>
        {
            SelectedSection = "Dashboard";
            return HostScreen.Router.Navigate.Execute(new EmployeeDashboardViewModel(HostScreen));
        });

        NavigateToSettingsCommand = ReactiveCommand.CreateFromObservable(() =>
        {
            SelectedSection = "Settings";
            return HostScreen.Router.Navigate.Execute(new SettingsViewModel(HostScreen));
        });

        LogoutCommand = ReactiveCommand.CreateFromTask(async () =>
        {
            await _authService.ClearCurrentEmployeeAsync();

            var mainViewModel = App.Services.GetRequiredService<IScreen>();
            mainViewModel.Router.Navigate.Execute(new LoginViewModel(mainViewModel));
        });

        RefreshProjectsCommand = ReactiveCommand.CreateFromTask(LoadProjectsAsync);

        SelectProjectCommand = ReactiveCommand.Create<Project>(project =>
        {
            SelectedProject = project;
            SelectedSection = "Project";

            var projectInfoViewModel = new ProjectInfoViewModel(
                HostScreen,
                App.Services.GetRequiredService<ITaskService>(),
                App.Services.GetRequiredService<IEmployeeService>(),
                App.Services.GetRequiredService<IMessageService>(),
                _projectService,
                _authService
            );

            _ = projectInfoViewModel.LoadProjectAsync(project);

            HostScreen.Router.Navigate.Execute(projectInfoViewModel);
        });

        LoadUserData();
        RefreshProjectsCommand.Execute().Subscribe();

        this.WhenAnyValue(x => x.OngoingProjects.Count)
            .Subscribe(count => HasNoProjects = count == 0);

        this.WhenAnyValue(x => x.SelectedSection)
            .Subscribe(_ =>
            {
                this.RaisePropertyChanged(nameof(IsDashboardSelected));
                this.RaisePropertyChanged(nameof(IsSettingsSelected));
                this.RaisePropertyChanged(nameof(IsProjectSelected));
            });
    }



    private async Task LoadProjectsAsync()
    {
        try
        {
            OngoingProjects.Clear();

            if (_authService.CurrentEmployee == null)
                return;

            var projectEmployees =
                await _projectEmployeeService.GetEmployeeProjectsByIdAsync(_authService.CurrentEmployee.EmployeeId);

            foreach (var projectEmployee in projectEmployees)
            {
                var project = await _projectService.GetProjectByIdAsync(projectEmployee.ProjectId);
                if (project != null)
                {
                    OngoingProjects.Add(project);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading projects: {ex.Message}");
        }
    }

    private void LoadUserData()
    {
        if (_authService.CurrentEmployee != null)
        {
            var employee = _authService.CurrentEmployee;
            UserFullName = $"{employee.FirstName} {employee.LastName}";
            UserRole = "Employee";
            UserImageUrl = employee.ImageUrl ?? string.Empty;

            if (!string.IsNullOrEmpty(employee.FirstName) && !string.IsNullOrEmpty(employee.LastName))
            {
                UserInitials = $"{employee.FirstName[0]}{employee.LastName[0]}";
            }
        }
    }
}