using ReactiveUI;
using System.Threading.Tasks;
using ReactiveUI.Fody.Helpers;
using Copter.Services.Interfaces;
using Copter.Services.Enums;
using Microsoft.Extensions.DependencyInjection;

namespace Copter.ViewModels.Dashboards;

public class AdminDashboardViewModel : ViewModelBase, IRoutableViewModel
{
    private readonly IProjectService _projectService;
    private readonly IEmployeeService _employeeService;

    public string? UrlPathSegment => "admin_dashboard";
    public IScreen HostScreen { get; }

    [Reactive] public int OngoingProjectsCount { get; private set; }
    [Reactive] public int CompletedProjectsCount { get; private set; }
    [Reactive] public int TotalEmployeesCount { get; private set; }
    [Reactive] public bool IsLoading { get; private set; }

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
        try
        {
            IsLoading = true;

            var ongoingTask = _projectService.GetProjectCountByStatusAsync(ProjectStatusEnum.ProjectStatus.InProgress);
            var completedTask = _projectService.GetProjectCountByStatusAsync(ProjectStatusEnum.ProjectStatus.Completed);
            var employeesTask = _employeeService.GetAllEmployeeCountAsync();

            await Task.WhenAll(ongoingTask, completedTask, employeesTask);

            OngoingProjectsCount = await ongoingTask;
            CompletedProjectsCount = await completedTask;
            TotalEmployeesCount = await employeesTask;
        }
        finally
        {
            IsLoading = false;
        }
    }
}