using System.Collections.ObjectModel;
using System.Linq;
using ReactiveUI;
using Copter.Models;
using ReactiveUI.Fody.Helpers;
using Copter.Services.Interfaces;
using Copter.Services.Enums;
using Microsoft.Extensions.DependencyInjection;
using Task = System.Threading.Tasks.Task;

namespace Copter.ViewModels.Dashboards;

public class AdminDashboardViewModel : ViewModelBase, IRoutableViewModel
{
    private readonly IProjectService _projectService;
    private readonly IEmployeeService _employeeService;

    public string UrlPathSegment => "admin_dashboard";
    public IScreen HostScreen { get; }

    [Reactive] public int OngoingProjectsCount { get; private set; }
    [Reactive] public int CompletedProjectsCount { get; private set; }
    [Reactive] public int TotalEmployeesCount { get; private set; }

    [Reactive] public ObservableCollection<Project> OngoingProjects { get; private set; } = [];
    [Reactive] public bool HasNoOngoingProjects { get; private set; } = false;

    public AdminDashboardViewModel(IScreen screen)
    {
        //TODO: think about if it is necessary to create a new instance of dashboard every time
        // Console.WriteLine("Admin Dashboard Created");
        HostScreen = screen;

        _projectService = App.Services.GetRequiredService<IProjectService>();
        _employeeService = App.Services.GetRequiredService<IEmployeeService>();

        _ = LoadDashboardDataAsync();
    }

    private async Task LoadDashboardDataAsync()
    {
        //TODO: add some error handling for when things are not able to load
        var ongoingTask = _projectService.GetProjectCountByStatusAsync(ProjectStatusEnum.ProjectStatus.InProgress);
        var completedTask = _projectService.GetProjectCountByStatusAsync(ProjectStatusEnum.ProjectStatus.Completed);
        var employeesTask = _employeeService.GetAllEmployeeCountAsync();

        var ongoingResponse = _projectService.GetProjectsByStatusAsync(ProjectStatusEnum.ProjectStatus.InProgress);

        await Task.WhenAll(ongoingTask, completedTask, employeesTask, ongoingResponse);

        OngoingProjectsCount = await ongoingTask;
        CompletedProjectsCount = await completedTask;
        TotalEmployeesCount = await employeesTask;
        var projects = ongoingResponse.Result.Models.Take(6).ToList();
        OngoingProjects = new ObservableCollection<Project>(projects);
        HasNoOngoingProjects = OngoingProjects.Count == 0;
    }
}