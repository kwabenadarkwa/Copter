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

namespace Copter.ViewModels.SideBars;

public class AdminSideBarViewModel : ViewModelBase
{
    private readonly IAuthService? _authService;
    private readonly IProjectService? _projectService;
    private readonly IProjectEmployeeService? _projectEmployeeService;
    private readonly IEmployeeService? _employeeService;
    private Window? _parentWindow;

    [Reactive] public string SelectedSection { get; set; } = "Dashboard";
    [Reactive] public string UserFullName { get; private set; } = string.Empty;
    [Reactive] public string UserRole { get; private set; } = string.Empty;
    [Reactive] public string UserImageUrl { get; private set; } = string.Empty;
    [Reactive] public string UserInitials { get; private set; } = "AM";
    [Reactive] public ObservableCollection<Project> OngoingProjects { get; private set; } = new();
    [Reactive] public Project? SelectedProject { get; set; }

    public ReactiveCommand<Unit, IObservable<IRoutableViewModel>> NavigateToDashboardCommand { get; }
    public ReactiveCommand<Unit, IObservable<IRoutableViewModel>> NavigateToSettingsCommand { get; }
    public ReactiveCommand<Unit, IObservable<IRoutableViewModel>> NavigateToEmployeesCommand { get; }
    public ReactiveCommand<Unit, Unit> LogoutCommand { get; }
    public ReactiveCommand<Unit, Unit> RefreshProjectsCommand { get; }
    public ReactiveCommand<Unit, Unit> AddProjectCommand { get; }
    public ReactiveCommand<Project, Unit> SelectProjectCommand { get; }

    public bool HasNoProjects => OngoingProjects.Count == 0;

    //TODO: refactor to use enums instead of strings
    public bool IsDashboardSelected => SelectedSection == "Dashboard";
    public bool IsSettingsSelected => SelectedSection == "Settings";
    public bool IsProjectSelected => SelectedSection == "Project";
    public bool IsEmployeesSelected => SelectedSection == "Employees";

    public AdminSideBarViewModel(IScreen screen)
    {
        var screen1 = screen;
        _authService = App.Services.GetService<IAuthService>();
        _projectService = App.Services.GetService<IProjectService>();
        _projectEmployeeService = App.Services.GetService<IProjectEmployeeService>();
        _employeeService = App.Services.GetService<IEmployeeService>();
        var taskService = App.Services.GetService<ITaskService>();
        var messageService = App.Services.GetService<IMessageService>();

        LoadUserData();

        RefreshProjectsCommand = ReactiveCommand.CreateFromTask(LoadProjectsAsync);
        AddProjectCommand = ReactiveCommand.Create(OpenAddProjectDialog);

        SelectProjectCommand = ReactiveCommand.Create<Project>(project =>
        {
            SelectedSection = "Project";
            SelectedProject = project;

            var projectInfoViewModel = new ProjectInfoViewModel(
                screen1,
                taskService!,
                _employeeService!, messageService!, _projectService!, _authService!);

            _ = projectInfoViewModel.LoadProjectAsync(project);

            screen1.Router.Navigate.Execute(projectInfoViewModel);
        });

        this.WhenAnyValue(x => x.SelectedSection)
            .Subscribe(_ =>
            {
                this.RaisePropertyChanged(nameof(IsDashboardSelected));
                this.RaisePropertyChanged(nameof(IsSettingsSelected));
                this.RaisePropertyChanged(nameof(IsProjectSelected));
                this.RaisePropertyChanged(nameof(IsEmployeesSelected));
            });

        NavigateToDashboardCommand = ReactiveCommand.Create(() =>
        {
            SelectedSection = "Dashboard";
            return screen1.Router.Navigate.Execute(new AdminDashboardViewModel(screen1));
        });

        NavigateToSettingsCommand = ReactiveCommand.Create(() =>
        {
            SelectedSection = "Settings";
            return screen1.Router.Navigate.Execute(new SettingsViewModel(screen1));
        });

        NavigateToEmployeesCommand = ReactiveCommand.Create(() =>
        {
            SelectedSection = "Employees";
            return screen1.Router.Navigate.Execute(new EmployeesViewModel(screen1, _employeeService!));
        });

        LogoutCommand = ReactiveCommand.CreateFromTask(async () =>
        {
            await _authService!.ClearCurrentEmployeeAsync();

            var mainViewModel = App.Services.GetRequiredService<IScreen>();
            mainViewModel.Router.Navigate.Execute(new LoginViewModel(mainViewModel));
        });

        _ = LoadProjectsAsync();
    }

    public void SetParentWindow(Window window)
    {
        _parentWindow = window;
    }

    private void OpenAddProjectDialog()
    {
        if (_parentWindow == null || _projectService == null) return;

        var createProjectDialog = new CreateProjectView(_projectService, _authService!, _projectEmployeeService!);
        ;
        createProjectDialog.ProjectCreated += (sender, project) =>
        {
            if (project.StatusId == (int)ProjectStatusEnum.ProjectStatus.InProgress)
            {
                OngoingProjects.Add(project);
                this.RaisePropertyChanged(nameof(HasNoProjects));
            }
        };

        createProjectDialog.ShowDialog(_parentWindow);
    }

    private async Task LoadProjectsAsync()
    {
        if (_projectService == null) return;

        try
        {
            var projectsResponse = await _projectService.GetAllProjectsAsync();

            OngoingProjects.Clear();
            foreach (var project in projectsResponse.Models)
            {
                OngoingProjects.Add(project);
            }

            this.RaisePropertyChanged(nameof(HasNoProjects));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading projects: {ex.Message}");
        }
    }

    private void LoadUserData()
    {
        var employee = _authService!.CurrentEmployee;
        if (employee == null) return;
        UserFullName = $"{employee.FirstName} {employee.LastName}";
        UserRole = "Administrator";

        UserImageUrl = !string.IsNullOrEmpty(employee.ImageUrl)
            ? employee.ImageUrl
            : string.Empty;

        UserInitials = $"{employee.FirstName[0]}{employee.LastName[0]}";
    }
}