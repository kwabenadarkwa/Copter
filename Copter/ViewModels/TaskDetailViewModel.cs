using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive.Linq;
using System.Windows.Input;
using Copter.Models;
using Copter.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using Task = System.Threading.Tasks.Task;

namespace Copter.ViewModels;

public class TaskDetailViewModel : ViewModelBase, IRoutableViewModel
{
    private readonly ITaskService _taskService;
    private readonly IMessageService _messageService;
    private readonly IEmployeeService _employeeService;
    private readonly IAuthService _authService;

    public string UrlPathSegment { get; } = Guid.NewGuid().ToString().Substring(0, 5);
    public IScreen HostScreen { get; }

    [Reactive] public string ProjectName { get; set; } = string.Empty;
    [Reactive] public string TaskTitle { get; set; } = string.Empty;
    [Reactive] public string TaskDescription { get; set; } = string.Empty;
    [Reactive] public int TaskId { get; set; }
    [Reactive] public int StatusId { get; set; }
    [Reactive] public string NewMessage { get; set; } = string.Empty;
    [Reactive] public bool IsLoading { get; set; } = false;

    [Reactive] public bool CanDeleteTask { get; private set; }
    [Reactive] public ObservableCollection<MessageViewModel> Messages { get; private set; } = new();
    [Reactive] public string AssigneeName { get; set; } = "Unassigned";
    [Reactive] public string AssigneeImageUrl { get; set; } = string.Empty;
    [Reactive] public string AssigneeInitials { get; set; } = "UA";

    [Reactive] public int? AssigneeId { get; set; }
    [Reactive] public string? AssigneeEmail { get; set; }
    [Reactive] public bool HasMessages { get; private set; }

    [Reactive] public bool IsNotStartedStatus { get; private set; }
    [Reactive] public bool IsInProgressStatus { get; private set; }
    [Reactive] public bool IsCompletedStatus { get; private set; }
    [Reactive] public bool CanChangeTaskStatus { get; private set; }

    public ICommand SendMessageCommand { get; }
    public ICommand ChangeStatusCommand { get; }
    public ICommand CompleteTaskCommand { get; }
    public ICommand DeleteTaskCommand { get; }

    private const int NotStartedStatusId = 1;
    private const int InProgressStatusId = 2;
    private const int CompletedStatusId = 3;

    public TaskDetailViewModel(IScreen screen, ITaskService taskService, IMessageService messageService,
        IEmployeeService employeeService, Project project, IAuthService authService)
    {
        HostScreen = screen;
        _taskService = taskService;
        _messageService = messageService;
        _employeeService = employeeService;
        _authService = authService;

        SendMessageCommand = ReactiveCommand.CreateFromTask(SendMessageAsync);
        ChangeStatusCommand = ReactiveCommand.CreateFromTask<int>(async (statusId) =>
        {
            if (!CanChangeTaskStatus)
                return;
            await ChangeStatusAsync(statusId);
        });
        CompleteTaskCommand = ReactiveCommand.CreateFromTask(CompleteTaskAsync);
        DeleteTaskCommand = ReactiveCommand.CreateFromTask(DeleteTaskAsync);
        ProjectName = project.Title;


        this.WhenAnyValue(x => x.StatusId)
            .Subscribe(statusId =>
            {
                IsNotStartedStatus = statusId == NotStartedStatusId;
                IsInProgressStatus = statusId == InProgressStatusId;
                IsCompletedStatus = statusId == CompletedStatusId;
            });
    }

    public async Task LoadTaskAsync(int taskId)
    {
        IsLoading = true;
        TaskId = taskId;

        try
        {
            var task = await _taskService.GetTaskByIdAsync(taskId);
            if (task == null)
            {
                IsLoading = false;
                return;
            }

            TaskTitle = task.Title;
            TaskDescription = task.Description ?? "No description";
            StatusId = task.StatusId;
            AssigneeId = task.EmployeeId;
            Console.WriteLine($"Task status is gotten: {task.StatusId}");


            if (task.EmployeeId > 0)
            {
                var employee = await _employeeService.GetEmployeeByIdAsync(task.EmployeeId.Value);
                if (employee != null)
                {
                    AssigneeName = $"{employee.FirstName} {employee.LastName}";
                    AssigneeImageUrl = employee.ImageUrl ?? string.Empty;
                    AssigneeEmail = employee.Email;
                    AssigneeInitials = string.IsNullOrEmpty(employee.FirstName) ||
                                       string.IsNullOrEmpty(employee.LastName)
                        ? "UA"
                        : $"{employee.FirstName[0]}{employee.LastName[0]}";
                }
            }

            if (_authService.CurrentEmployee != null)
            {
                bool isAdmin = _authService.CurrentEmployee.RoleId == 1;
                bool isProjectManager = _authService.CurrentEmployee.RoleId == 2;
                bool isAssignedToTask = task.EmployeeId == _authService.CurrentEmployee.EmployeeId;

                CanChangeTaskStatus = isAdmin || isProjectManager || isAssignedToTask;
                CanDeleteTask = isAdmin || isProjectManager || isAssignedToTask;
            }

            await LoadMessagesAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading task: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task LoadMessagesAsync()
    {
        try
        {
            var messagesResponse = await _messageService.GetMessagesByTaskIdAsync(TaskId);
            Messages.Clear();

            if (messagesResponse?.Models == null || messagesResponse.Models.Count == 0)
            {
                HasMessages = false;
                return;
            }

            foreach (var message in messagesResponse.Models.OrderByDescending(m => m.SendDate))
            {
                var sender = "Unknown";
                var initials = "UN";
                var imageUrl = string.Empty;

                if (message.EmployeeId is > 0)
                {
                    var employee = await _employeeService.GetEmployeeByIdAsync(message.EmployeeId.Value);
                    if (employee != null)
                    {
                        sender = $"{employee.FirstName} {employee.LastName}";
                        initials = string.IsNullOrEmpty(employee.FirstName) || string.IsNullOrEmpty(employee.LastName)
                            ? "UN"
                            : $"{employee.FirstName[0]}{employee.LastName[0]}";
                        imageUrl = employee.ImageUrl ?? string.Empty;
                    }
                }

                Messages.Add(new MessageViewModel
                {
                    MessageId = message.MessageId,
                    Text = message.MessageText,
                    SenderName = sender,
                    SenderInitials = initials,
                    SenderImageUrl = imageUrl,
                    Timestamp = message.SendDate.ToString("h:mm tt, d MMMM")
                });
            }

            HasMessages = Messages.Count > 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading messages: {ex.Message}");
        }
    }

    private async Task SendMessageAsync()
    {
        if (string.IsNullOrWhiteSpace(NewMessage))
            return;

        var authService = App.Services.GetRequiredService<IAuthService>();
        try
        {
            var message = new Message
            {
                MessageText = NewMessage,
                TaskId = TaskId,
                SendDate = DateTime.UtcNow,
                EmployeeId = authService.CurrentEmployee!.EmployeeId
            };

            await _messageService.CreateMessageAsync(message);
            NewMessage = string.Empty;

            await LoadMessagesAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error sending message: {ex.Message}");
        }
    }

    private async Task ChangeStatusAsync(int newStatusId)
    {
        try
        {
            await _taskService.UpdateTaskStatusAsync(TaskId, newStatusId);
            StatusId = newStatusId;

            if (newStatusId is InProgressStatusId or CompletedStatusId &&
                AssigneeId.HasValue && !string.IsNullOrEmpty(AssigneeEmail))
            {
                var sendGridService = App.Services.GetRequiredService<ISendGridService>();

                if (newStatusId == InProgressStatusId)
                {
                    await sendGridService.SendTaskAssignmentEmailAsync(
                        AssigneeEmail,
                        AssigneeName,
                        TaskTitle,
                        ProjectName);
                }
                else
                {
                    await sendGridService.SendTaskCompletionEmailAsync(
                        AssigneeEmail,
                        AssigneeName,
                        TaskTitle,
                        ProjectName);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error changing status: {ex.Message}");
        }
    }

    private async Task CompleteTaskAsync()
    {
        try
        {
            await _taskService.CompleteTaskAsync(TaskId);
            StatusId = CompletedStatusId;

            if (AssigneeId.HasValue && !string.IsNullOrEmpty(AssigneeEmail))
            {
                var sendGridService = App.Services.GetRequiredService<ISendGridService>();

                await sendGridService.SendTaskCompletionEmailAsync(
                    AssigneeEmail,
                    AssigneeName,
                    TaskTitle,
                    ProjectName);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error completing task: {ex.Message}");
        }
    }

    private async Task DeleteTaskAsync()
    {
        try
        {
            if (AssigneeId.HasValue && !string.IsNullOrEmpty(AssigneeEmail))
            {
                var sendGridService = App.Services.GetRequiredService<ISendGridService>();

                await sendGridService.SendTaskDeletionEmailAsync(
                    AssigneeEmail,
                    AssigneeName,
                    TaskTitle,
                    ProjectName);
            }

            var success = await _taskService.DeleteTaskAsync(TaskId);
            if (success)
            {
                await HostScreen.Router.NavigateBack.Execute();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting task: {ex.Message}");
        }
    }
}

public class MessageViewModel : ViewModelBase
{
    public int MessageId { get; set; }
    public string Text { get; set; } = string.Empty;
    public string SenderName { get; set; } = string.Empty;
    public string SenderInitials { get; set; } = string.Empty;
    public string SenderImageUrl { get; set; } = string.Empty;
    public string Timestamp { get; set; } = string.Empty;
}