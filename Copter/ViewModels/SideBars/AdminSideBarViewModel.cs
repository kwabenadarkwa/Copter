using System;
using System.Collections.ObjectModel;
using System.Reactive;
using Copter.Models;
using Copter.Services.Enums;
using Copter.Services.Interfaces;
using Copter.ViewModels.Dashboards;
using Microsoft.Extensions.DependencyInjection;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using Task = System.Threading.Tasks.Task;

namespace Copter.ViewModels.SideBars;

public class AdminSideBarViewModel : ViewModelBase
{
    private readonly IAuthService? _authService;
    private readonly IProjectService? _projectService;

    public bool HasNoProjects => OngoingProjects.Count == 0;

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

    //TODO: refactor to use enums instead of strings
    public bool IsDashboardSelected => SelectedSection == "Dashboard";
    public bool IsSettingsSelected => SelectedSection == "Settings";

    public AdminSideBarViewModel(IScreen screen)
    {
        var screen1 = screen;
        _authService = App.Services.GetService<IAuthService>();
        _projectService = App.Services.GetService<IProjectService>();

        LoadUserData();

        RefreshProjectsCommand = ReactiveCommand.CreateFromTask(LoadProjectsAsync);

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

        _ = LoadProjectsAsync();
    }


    private async Task LoadProjectsAsync()
    {
        if (_projectService == null) return;
        try
        {
            var projectsResponse = await _projectService.GetProjectsByStatusAsync(
                ProjectStatusEnum.ProjectStatus.InProgress);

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