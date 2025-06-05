using System;
using System.Reactive;
using Avalonia.Media;
using Copter.Models;
using Copter.Services.Enums;
using Copter.Services.Interfaces;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using System.Threading.Tasks;
using Task = System.Threading.Tasks.Task;

namespace Copter.ViewModels.Popups
{
    public class CreateProjectViewModel : ViewModelBase
    {
        private readonly IProjectService _projectService;
        private readonly IAuthService _authService;
        private readonly IProjectEmployeeService _projectEmployeeService;

        public event EventHandler CloseRequested;
        public event EventHandler<Project> ProjectCreated;

        [Reactive] public string Title { get; set; } = string.Empty;
        [Reactive] public string Description { get; set; } = string.Empty;
        [Reactive] public DateTimeOffset? StartDate { get; set; } = DateTimeOffset.Now;
        [Reactive] public DateTimeOffset? EndDate { get; set; } = DateTimeOffset.Now.AddMonths(1);

        [Reactive] public string TitleError { get; set; } = string.Empty;
        [Reactive] public string DescriptionError { get; set; } = string.Empty;
        [Reactive] public string StartDateError { get; set; } = string.Empty;
        [Reactive] public string EndDateError { get; set; } = string.Empty;

        [Reactive] public bool HasTitleError { get; set; } = false;
        [Reactive] public bool HasDescriptionError { get; set; } = false;
        [Reactive] public bool HasStartDateError { get; set; } = false;
        [Reactive] public bool HasEndDateError { get; set; } = false;

        [Reactive] public string Message { get; set; } = string.Empty;
        [Reactive] public bool HasMessage { get; set; } = false;
        [Reactive] public bool IsSuccess { get; set; } = false;
        [Reactive] public IBrush MessageColor { get; set; } = new SolidColorBrush(Colors.Black);

        public ReactiveCommand<Unit, Unit> CreateCommand { get; }
        public ReactiveCommand<Unit, Unit> CancelCommand { get; }

        public CreateProjectViewModel(IProjectService projectService, IAuthService authService,
            IProjectEmployeeService projectEmployeeService)
        {
            _projectService = projectService;
            _authService = authService;
            _projectEmployeeService = projectEmployeeService;

            CancelCommand = ReactiveCommand.Create(() => CloseRequested?.Invoke(this, EventArgs.Empty));
            CreateCommand = ReactiveCommand.CreateFromTask(CreateProjectAsync);

            this.WhenAnyValue(x => x.Message)
                .Subscribe(_ => HasMessage = !string.IsNullOrEmpty(Message));

            this.WhenAnyValue(x => x.IsSuccess)
                .Subscribe(_ => MessageColor = IsSuccess
                    ? new SolidColorBrush(Color.Parse("#2e7d32"))
                    : new SolidColorBrush(Color.Parse("#c62828")));
        }

        private async System.Threading.Tasks.Task CreateProjectAsync()
        {
            if (!ValidateForm())
            {
                IsSuccess = false;
                Message = "Please fix the errors before creating the project.";
                return;
            }

            try
            {
                var newProject = new Project
                {
                    Title = Title,
                    Description = Description,
                    StartDate = StartDate?.DateTime ?? DateTime.Now,
                    StatusId = (int)ProjectStatusEnum.ProjectStatus.NotStarted,
                    PercentageComplete = 0
                };

                var createdProject = await _projectService.CreateProjectAsync(newProject);

                // Add the current project manager to the project
                if (_authService.CurrentEmployee != null)
                {
                    var projectEmployee = new ProjectEmployee
                    {
                        EmployeeId = _authService.CurrentEmployee.EmployeeId,
                        ProjectId = createdProject.ProjectId
                    };

                    await _projectEmployeeService.AddEmployeeToProjectAsync(projectEmployee);
                }

                IsSuccess = true;
                Message = "Project created successfully!";
                ProjectCreated?.Invoke(this, createdProject);

                // Close the dialog after a short delay
                await Task.Delay(1500);
                CloseRequested?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                IsSuccess = false;
                Message = $"Error creating project: {ex.Message}";
            }
        }

        private bool ValidateForm()
        {
            bool isValid = true;

            // Validate Title
            if (string.IsNullOrWhiteSpace(Title))
            {
                TitleError = "Title is required";
                HasTitleError = true;
                isValid = false;
            }
            else
            {
                TitleError = string.Empty;
                HasTitleError = false;
            }

            // Validate Description
            if (string.IsNullOrWhiteSpace(Description))
            {
                DescriptionError = "Description is required";
                HasDescriptionError = true;
                isValid = false;
            }
            else
            {
                DescriptionError = string.Empty;
                HasDescriptionError = false;
            }

            // Validate Start Date
            if (StartDate == null)
            {
                StartDateError = "Start date is required";
                HasStartDateError = true;
                isValid = false;
            }
            else
            {
                StartDateError = string.Empty;
                HasStartDateError = false;
            }

            // Validate End Date
            if (EndDate == null)
            {
                EndDateError = "End date is required";
                HasEndDateError = true;
                isValid = false;
            }
            else if (StartDate != null && EndDate < StartDate)
            {
                EndDateError = "End date must be after start date";
                HasEndDateError = true;
                isValid = false;
            }
            else
            {
                EndDateError = string.Empty;
                HasEndDateError = false;
            }

            return isValid;
        }
    }
}