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
    private Window? _parentWindow;
    
    [Reactive] public string SelectedSection { get; set; } = "Dashboard";
    [Reactive] public string UserFullName { get; private set; } = string.Empty;
    [Reactive] public string UserRole { get; private set; } = string.Empty;
    [Reactive] public string UserImageUrl { get; private set; } = string.Empty;
    [Reactive] public string UserInitials { get; private set; } = "AM";
    [Reactive] public ObservableCollection<Project> OngoingProjects { get; private set; } = new();

    public ReactiveCommand<Unit, IObservable<IRoutableViewModel>> NavigateToDashboardCommand { get; }
    public ReactiveCommand<Unit, IObservable<IRoutableViewModel>> NavigateToSettingsCommand { get; }
    public ReactiveCommand<Unit, Unit> LogoutCommand { get; }
    public ReactiveCommand<Unit, Unit> RefreshProjectsCommand { get; }
    public ReactiveCommand<Unit, Unit> AddProjectCommand { get; }

    public bool HasNoProjects => OngoingProjects.Count == 0;
    
    //TODO: refactor to use enums instead of strings
    public bool IsDashboardSelected => SelectedSection == "Dashboard";
    public bool IsSettingsSelected => SelectedSection == "Settings";

    public AdminSideBarViewModel(IScreen screen)
    {
        var screen1 = screen;
        _authService = App.Services.GetService<IAuthService>();
        _projectService = App.Services.GetService<IProjectService>();

        LoadUserData();
        
        // Initialize commands
        RefreshProjectsCommand = ReactiveCommand.CreateFromTask(LoadProjectsAsync);
        AddProjectCommand = ReactiveCommand.Create(OpenAddProjectDialog);
        
        this.WhenAnyValue(x => x.SelectedSection)
            .Subscribe(_ =>
            {
                this.RaisePropertyChanged(nameof(IsDashboardSelected));
                this.RaisePropertyChanged(nameof(IsSettingsSelected));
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

        LogoutCommand = ReactiveCommand.CreateFromTask(async () =>
        {
            await _authService!.ClearCurrentEmployeeAsync();

            var mainViewModel = App.Services.GetRequiredService<IScreen>();
            mainViewModel.Router.Navigate.Execute(new LoginViewModel(mainViewModel));
        });
        
        // Load projects when the viewmodel is initialized
        _ = LoadProjectsAsync();
    }

    public void SetParentWindow(Window window)
    {
        _parentWindow = window;
    }
    
    private void OpenAddProjectDialog()
    {
        if (_parentWindow == null || _projectService == null) return;
        
        var createProjectDialog = new CreateProjectView(_projectService);
        createProjectDialog.ProjectCreated += (sender, project) =>
        {
            // Add the new project to the list if it's in progress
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
            // Get ongoing projects
            var projectsResponse = await _projectService.GetProjectsByStatusAsync(
                ProjectStatusEnum.ProjectStatus.InProgress);
            
            OngoingProjects.Clear();
            foreach (var project in projectsResponse.Models)
            {
                OngoingProjects.Add(project);
            }
            
            // Notify that HasNoProjects property might have changed
            this.RaisePropertyChanged(nameof(HasNoProjects));
        }
        catch (Exception ex)
        {
            // Handle error - you might want to log this or display a notification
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