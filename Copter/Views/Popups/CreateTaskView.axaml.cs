using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Copter.Models;
using Copter.Services.Enums;
using Copter.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using Task = Copter.Models.Task;

namespace Copter.Views.Popups
{
    public partial class CreateTaskView : Window
    {
        private readonly ITaskService _taskService;
        private readonly IProjectService _projectService;
        private readonly TextBox _titleTextBox;
        private readonly TextBox _descriptionTextBox;
        private readonly ComboBox _statusComboBox;
        private readonly ComboBox _employeeComboBox;
        private readonly Button _addButton;
        private readonly TextBlock _errorMessageText;
        private readonly int _projectId;
        private List<Employee> _projectEmployees = new List<Employee>();

        public event EventHandler<Task>? TaskCreated;

        public CreateTaskView(ITaskService taskService, IProjectService projectService, int projectId,
            string projectTitle)
        {
            InitializeComponent();
            _taskService = taskService;
            _projectService = projectService;
            _projectId = projectId;

            this.Title = $"Add Task to {projectTitle}";

            try
            {
                _titleTextBox = this.FindControl<TextBox>("TitleTextBox")!;
                _descriptionTextBox = this.FindControl<TextBox>("DescriptionTextBox")!;
                _statusComboBox = this.FindControl<ComboBox>("StatusComboBox")!;
                _employeeComboBox = this.FindControl<ComboBox>("EmployeeComboBox")!;
                _addButton = this.FindControl<Button>("AddButton")!;
                _errorMessageText = this.FindControl<TextBlock>("ErrorMessageText")!;

                _addButton.Click += OnAddButtonClick;

                LoadProjectEmployeesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing CreateTaskView: {ex.Message}");
                if (_errorMessageText != null)
                {
                    _errorMessageText.Text = $"Error initializing view: {ex.Message}";
                    _errorMessageText.IsVisible = true;
                // Make the error visible to the user
                }
            }
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }

        private async void LoadProjectEmployeesAsync()
        {
            try
            {
                var response = await _projectService.GetProjectEmployeesAsync(_projectId);
                if (response?.Models != null)
                {
                    _projectEmployees = response.Models.ToList();

                    foreach (var employee in _projectEmployees)
                    {
                        _employeeComboBox.Items.Add($"{employee.FirstName} {employee.LastName}");
                    }
                }
                else
                {
                    _errorMessageText.Text = "No employees found for this project.";
                    _errorMessageText.IsVisible = true;
                }
            }
            catch (Exception ex)
            {
                _errorMessageText.Text = $"Error loading employees: {ex.Message}";
                _errorMessageText.IsVisible = true;
            }
        }

        private async void OnAddButtonClick(object? sender, RoutedEventArgs e)
        {
            if (ValidateFields())
            {
                _errorMessageText.IsVisible = false;
                await CreateTask();
            }
            else
            {
                _errorMessageText.IsVisible = true;
            }
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(_titleTextBox.Text))
            {
                _errorMessageText.Text = "Title is required.";
                return false;
            }

            if (_statusComboBox.SelectedIndex == -1)
            {
                _errorMessageText.Text = "Please select a status.";
                return false;
            }

            if (_employeeComboBox.SelectedIndex == -1)
            {
                _errorMessageText.Text = "Please assign an employee.";
                return false;
            }

            return true;
        }

        private TaskStatusEnum.TaskStatus GetStatusFromSelectedIndex(int index)
        {
            return index switch
            {
                0 => TaskStatusEnum.TaskStatus.NotStarted,
                1 => TaskStatusEnum.TaskStatus.InProgress,
                2 => TaskStatusEnum.TaskStatus.Completed,
                _ => TaskStatusEnum.TaskStatus.NotStarted // Default to Not Started
            };
        }

        private async System.Threading.Tasks.Task CreateTask()
        {
            try
            {
                var status = GetStatusFromSelectedIndex(_statusComboBox.SelectedIndex);

                if (_employeeComboBox.SelectedIndex < 0 || _employeeComboBox.SelectedIndex >= _projectEmployees.Count)
                {
                    _errorMessageText.Text = "Invalid employee selection.";
                    _errorMessageText.IsVisible = true;
                    return;
                }

                int employeeId = _projectEmployees[_employeeComboBox.SelectedIndex].EmployeeId;

                var task = new Task
                {
                    Title = _titleTextBox.Text!,
                    Description = _descriptionTextBox.Text ?? string.Empty,
                    StatusId = (int)status,
                    ProjectId = _projectId,
                    EmployeeId = employeeId,
                    AssignmentDate = DateTime.UtcNow,
                    CompletionDate = status == TaskStatusEnum.TaskStatus.Completed ? DateTime.UtcNow : null
                };

                var createdTask = await _taskService.CreateTaskAsync(task);
                if (createdTask != null)
                {
                    TaskCreated?.Invoke(this, createdTask);
                    Close();
                }
                else
                {
                    _errorMessageText.Text = "Failed to create task. Please try again.";
                    _errorMessageText.IsVisible = true;
                }
            }
            catch (Exception ex)
            {
                _errorMessageText.Text = $"Error creating task: {ex.Message}";
                _errorMessageText.IsVisible = true;
            }
        }
    }
}