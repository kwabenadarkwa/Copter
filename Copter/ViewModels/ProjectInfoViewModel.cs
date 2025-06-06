using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Copter.Models;
using Copter.Services.Enums;
using Copter.Services.Interfaces;
using Copter.ViewModels.Dashboards;
using Copter.ViewModels.SideBars;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using Task = System.Threading.Tasks.Task;

namespace Copter.ViewModels;

public class ProjectInfoViewModel : ViewModelBase, IRoutableViewModel
{
    private readonly ITaskService _taskService;
    private readonly IEmployeeService _employeeService;
    private readonly IMessageService _messageService;
    private readonly IProjectService _projectService;
    private readonly IAuthService _authService;

    public string UrlPathSegment { get; } = Guid.NewGuid().ToString().Substring(0, 5);
    public IScreen HostScreen { get; }

    [Reactive] public string ProjectTitle { get; set; } = "No Project Selected";
    [Reactive] public int CompletionPercentage { get; set; }
    [Reactive] public ObservableCollection<TaskViewModel> NotStartedTasks { get; private set; } = new();
    [Reactive] public ObservableCollection<TaskViewModel> InProgressTasks { get; private set; } = new();
    [Reactive] public ObservableCollection<TaskViewModel> CompletedTasks { get; private set; } = new();

    [Reactive] public bool HasNotStartedTasks { get; private set; }
    [Reactive] public bool HasInProgressTasks { get; private set; }
    [Reactive] public bool HasCompletedTasks { get; private set; }

    [Reactive] public Project? CurrentProject { get; private set; }

    [Reactive] public bool CanCreateTasks { get; private set; }
    [Reactive] public bool CanAddEmployees { get; private set; }

    // New properties for project employees
    [Reactive] public ObservableCollection<EmployeeViewModel> ProjectEmployees { get; private set; } = new();
    [Reactive] public bool HasProjectEmployees { get; private set; }

    public ICommand NavigateToTaskCommand { get; }
    public ICommand DeleteProjectCommand { get; }

    private const int NotStartedStatusId = 1;
    private const int InProgressStatusId = 2;
    private const int CompletedStatusId = 3;

    public ProjectInfoViewModel(IScreen screen, ITaskService taskService, IEmployeeService employeeService,
        IMessageService messageService, IProjectService projectService, IAuthService authService)
    {
        HostScreen = screen;
        _taskService = taskService;
        _employeeService = employeeService;
        _messageService = messageService;
        _projectService = projectService;
        _authService = authService;

        NavigateToTaskCommand = ReactiveCommand.Create<int>(NavigateToTask);
        DeleteProjectCommand = ReactiveCommand.CreateFromTask(DeleteProjectAsync);
    }

    private void NavigateToTask(int taskId)
    {
        var taskDetailViewModel =
            new TaskDetailViewModel(HostScreen, _taskService, _messageService, _employeeService, CurrentProject!,
                _authService);

        HostScreen.Router.Navigate.Execute(taskDetailViewModel).Subscribe();

        taskDetailViewModel.LoadTaskAsync(taskId).ConfigureAwait(false);
    }

    public async Task LoadProjectAsync(Project? project)
    {
        if (project == null) return;

        CurrentProject = project;
        ProjectTitle = project.Title;

        NotStartedTasks.Clear();
        InProgressTasks.Clear();
        CompletedTasks.Clear();
        ProjectEmployees.Clear();

        var tasksResponse = await _taskService.GetTasksByProjectIdAsync(project.ProjectId);

        // Load project employees
        await LoadProjectEmployeesAsync(project.ProjectId);

        if (_authService.CurrentEmployee != null)
        {
            CanCreateTasks = _authService.CurrentEmployee.RoleId < 3;
            CanAddEmployees = _authService.CurrentEmployee.RoleId < 3;
        }

        if (tasksResponse?.Models == null)
        {
            HasNotStartedTasks = false;
            HasInProgressTasks = false;
            HasCompletedTasks = false;
            return;
        }

        var tasks = tasksResponse.Models;

        int totalTasks = tasks.Count;
        int completedTasksCount = tasks.Count(t => t.StatusId == CompletedStatusId);
        int inProgressTasksCount = tasks.Count(t => t.StatusId == InProgressStatusId);

        CompletionPercentage = totalTasks > 0 ? (completedTasksCount * 100) / totalTasks : 0;

        await UpdateProjectStatusAndCompletionRate(project, totalTasks, completedTasksCount, inProgressTasksCount);

        foreach (var task in tasks)
        {
            try
            {
                var taskVm = await CreateTaskViewModelAsync(task);

                switch (task.StatusId)
                {
                    case NotStartedStatusId:
                        NotStartedTasks.Add(taskVm);
                        break;
                    case InProgressStatusId:
                        InProgressTasks.Add(taskVm);
                        break;
                    case CompletedStatusId:
                        CompletedTasks.Add(taskVm);
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing task {task.TaskId}: {ex.Message}");
            }
        }

        HasNotStartedTasks = NotStartedTasks.Count > 0;
        HasInProgressTasks = InProgressTasks.Count > 0;
        HasCompletedTasks = CompletedTasks.Count > 0;
    }

    private async Task LoadProjectEmployeesAsync(int projectId)
    {
        try
        {
            var employeesResponse = await _projectService.GetProjectEmployeesAsync(projectId);

            if (employeesResponse?.Models == null || !employeesResponse.Models.Any())
            {
                HasProjectEmployees = false;
                return;
            }

            foreach (var employee in employeesResponse.Models)
            {
                // Convert roleId to a readable string based on the actual enum values
                string roleText = employee.RoleId switch
                {
                    (int)EmployeeRoleEnum.EmployeeRole.Admin => "Administrator",
                    (int)EmployeeRoleEnum.EmployeeRole.ProjectManager => "Project Manager",
                    (int)EmployeeRoleEnum.EmployeeRole.Employee => "Employee",
                    _ => "Unknown Role"
                };

                var employeeVm = new EmployeeViewModel
                {
                    EmployeeId = employee.EmployeeId,
                    FullName = $"{employee.FirstName} {employee.LastName}",
                    Role = roleText,
                    ImageUrl = employee.ImageUrl ?? string.Empty,
                    Initials = string.IsNullOrEmpty(employee.FirstName) || string.IsNullOrEmpty(employee.LastName)
                        ? "??"
                        : $"{employee.FirstName[0]}{employee.LastName[0]}"
                };

                ProjectEmployees.Add(employeeVm);
            }

            HasProjectEmployees = ProjectEmployees.Count > 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading project employees: {ex.Message}");
            HasProjectEmployees = false;
        }
    }

    private async Task DeleteProjectAsync()
    {
        if (CurrentProject == null) return;

        try
        {
            await _projectService.DeleteProjectAsync(CurrentProject.ProjectId);

            if (HostScreen is AppContainerViewModel appContainer)
            {
                if (appContainer.SideBarViewModel is AdminSideBarViewModel adminSidebar)
                {
                    adminSidebar.RefreshProjectsCommand.Execute().Subscribe();
                }
                else if (appContainer.SideBarViewModel is ProjectManagerSideBarViewModel pmSidebar)
                {
                    await pmSidebar.LoadProjectsAsync();
                }

                if (_authService.CurrentEmployee?.RoleId == (int)EmployeeRoleEnum.EmployeeRole.Admin)
                {
                    appContainer.Router.Navigate.Execute(new AdminDashboardViewModel(appContainer));
                }
                else if (_authService.CurrentEmployee?.RoleId == (int)EmployeeRoleEnum.EmployeeRole.ProjectManager)
                {
                    appContainer.Router.Navigate.Execute(new ProjectManagerDashboardViewModel(appContainer));
                }
            }
            else
            {
                HostScreen.Router.NavigateBack.Execute();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting project: {ex.Message}");
        }
    }

    private async Task UpdateProjectStatusAndCompletionRate(Project project, int totalTasks, int completedTasksCount,
        int inProgressTasksCount)
    {
        if (project == null) return;

        var updatedProject = new Project
        {
            ProjectId = project.ProjectId,
            Title = project.Title,
            Description = project.Description,
            StartDate = project.StartDate,
            CompletionDate = project.CompletionDate,
            StatusId = project.StatusId,
            PercentageComplete = CompletionPercentage
        };

        if (totalTasks > 0)
        {
            if (completedTasksCount == totalTasks)
            {
                updatedProject.StatusId = (int)ProjectStatusEnum.ProjectStatus.Completed;

                if (project.StatusId != (int)ProjectStatusEnum.ProjectStatus.Completed)
                {
                    updatedProject.CompletionDate = DateTime.Now;
                }
            }
            else if (inProgressTasksCount > 0 || completedTasksCount > 0)
            {
                updatedProject.StatusId = (int)ProjectStatusEnum.ProjectStatus.InProgress;

                if (project.StatusId == (int)ProjectStatusEnum.ProjectStatus.NotStarted && project.StartDate == null)
                {
                    updatedProject.StartDate = DateTime.Now;
                }

                if (project.StatusId == (int)ProjectStatusEnum.ProjectStatus.Completed)
                {
                    updatedProject.CompletionDate = null;
                }
            }
            else
            {
                updatedProject.StatusId = (int)ProjectStatusEnum.ProjectStatus.NotStarted;
                if (project.StatusId != (int)ProjectStatusEnum.ProjectStatus.NotStarted)
                {
                    updatedProject.StartDate = null;
                    updatedProject.CompletionDate = null;
                }
            }
        }

        // Only update if there are changes
        if (updatedProject.StatusId != project.StatusId ||
            updatedProject.PercentageComplete != project.PercentageComplete ||
            updatedProject.StartDate != project.StartDate ||
            updatedProject.CompletionDate != project.CompletionDate)
        {
            try
            {
                await _projectService.UpdateProjectAsync(updatedProject);

                CurrentProject = updatedProject;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating project status: {ex.Message}");
            }
        }
    }

    private async Task<TaskViewModel> CreateTaskViewModelAsync(Models.Task task)
    {
        if (task.EmployeeId is <= 0 or null)
        {
            return new TaskViewModel
            {
                TaskId = task.TaskId,
                Title = task.Title,
                Description =
                    string.IsNullOrEmpty(task.Description) ? "No description" : task.Description,
                StatusId = task.StatusId,
                EmployeeName = "Unassigned",
                EmployeeImageUrl = string.Empty,
                EmployeeInitials = "UA"
            };
        }

        try
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(task.EmployeeId!.Value);

            if (employee == null)
            {
                Console.WriteLine($"Employee with ID {task.EmployeeId} not found for task {task.TaskId}");
                return new TaskViewModel
                {
                    TaskId = task.TaskId,
                    Title = task.Title,
                    Description =
                        string.IsNullOrEmpty(task.Description) ? "No description" : task.Description,
                    StatusId = task.StatusId,
                    EmployeeName = "Unassigned",
                    EmployeeImageUrl = string.Empty,
                    EmployeeInitials = "UA"
                };
            }

            return new TaskViewModel
            {
                TaskId = task.TaskId,
                Title = task.Title,
                Description =
                    string.IsNullOrEmpty(task.Description) ? "No description" : task.Description,
                StatusId = task.StatusId,
                EmployeeName = $"{employee.FirstName} {employee.LastName}",
                EmployeeImageUrl = employee.ImageUrl ?? string.Empty,
                EmployeeInitials = string.IsNullOrEmpty(employee.FirstName) || string.IsNullOrEmpty(employee.LastName)
                    ? "UA"
                    : $"{employee.FirstName[0]}{employee.LastName[0]}"
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching employee for task {task.TaskId}: {ex.Message}");
            return new TaskViewModel
            {
                TaskId = task.TaskId,
                Title = task.Title,
                Description =
                    string.IsNullOrEmpty(task.Description) ? "No description" : task.Description,
                StatusId = task.StatusId,
                EmployeeName = "Unassigned",
                EmployeeImageUrl = string.Empty,
                EmployeeInitials = "UA"
            };
        }
    }
}

public class TaskViewModel : ViewModelBase
{
    public int TaskId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int StatusId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeeImageUrl { get; set; } = string.Empty;
    public string EmployeeInitials { get; set; } = string.Empty;
}

public class EmployeeViewModel : ViewModelBase
{
    public int EmployeeId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string Initials { get; set; } = string.Empty;
}