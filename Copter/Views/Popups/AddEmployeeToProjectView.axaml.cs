using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Copter.Models;
using Copter.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using Supabase.Postgrest.Responses;
using Task = System.Threading.Tasks.Task;

namespace Copter.Views.Popups
{
    public partial class AddEmployeeToProjectView : Window
    {
        private readonly IProjectService _projectService;
        private readonly IProjectEmployeeService _projectEmployeeService;
        private readonly ISendGridService _sendGridService;
        private readonly IEmployeeService _employeeService;
        private readonly ComboBox _employeeComboBox;
        private readonly Button _addButton;
        private readonly TextBlock _errorMessageText;
        private readonly int _projectId;
        private readonly string _projectTitle;
        private List<Employee> _availableEmployees = new List<Employee>();

        public event EventHandler<ProjectEmployee>? EmployeeAdded;

        public AddEmployeeToProjectView(
            IProjectService projectService,
            IProjectEmployeeService projectEmployeeService,
            ISendGridService sendGridService,
            IEmployeeService employeeService,
            int projectId,
            string projectTitle)
        {
            InitializeComponent();
            _projectService = projectService;
            _projectEmployeeService = projectEmployeeService;
            _sendGridService = sendGridService;
            _employeeService = employeeService;
            _projectId = projectId;
            _projectTitle = projectTitle;

            this.Title = $"Add Employee to {projectTitle}";

            try
            {
                _employeeComboBox = this.FindControl<ComboBox>("EmployeeComboBox")!;
                _addButton = this.FindControl<Button>("AddButton")!;
                _errorMessageText = this.FindControl<TextBlock>("ErrorMessageText")!;

                _addButton.Click += OnAddButtonClick;

                LoadAvailableEmployeesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing AddEmployeeToProjectView: {ex.Message}");
                if (_errorMessageText != null)
                {
                    _errorMessageText.Text = $"Error initializing view: {ex.Message}";
                    _errorMessageText.IsVisible = true;
                }
            }
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }

        private async void LoadAvailableEmployeesAsync()
        {
            try
            {
                ModeledResponse<Employee> response = await _projectService.GetNotProjectEmployeesAsync(_projectId);
                if (response?.Models != null)
                {
                    _availableEmployees = response.Models.ToList();

                    foreach (var employee in _availableEmployees)
                    {
                        _employeeComboBox.Items.Add($"{employee.FirstName} {employee.LastName}");
                    }

                    if (_availableEmployees.Count == 0)
                    {
                        _errorMessageText.Text = "No available employees to add to this project.";
                        _errorMessageText.IsVisible = true;
                        _addButton.IsEnabled = false;
                    }
                }
                else
                {
                    _errorMessageText.Text = "Failed to load available employees.";
                    _errorMessageText.IsVisible = true;
                    _addButton.IsEnabled = false;
                }
            }
            catch (Exception ex)
            {
                _errorMessageText.Text = $"Error loading employees: {ex.Message}";
                Console.WriteLine($"Error loading employees: {ex.Message}");
                _errorMessageText.IsVisible = true;
                _addButton.IsEnabled = false;
            }
        }

        private async void OnAddButtonClick(object? sender, RoutedEventArgs e)
        {
            if (ValidateSelection())
            {
                _errorMessageText.IsVisible = false;
                await AddEmployeeToProject();
            }
            else
            {
                _errorMessageText.IsVisible = true;
            }
        }

        private bool ValidateSelection()
        {
            if (_employeeComboBox.SelectedIndex == -1)
            {
                _errorMessageText.Text = "Please select an employee.";
                return false;
            }

            return true;
        }

        private async Task AddEmployeeToProject()
        {
            try
            {
                if (_employeeComboBox.SelectedIndex < 0 || _employeeComboBox.SelectedIndex >= _availableEmployees.Count)
                {
                    _errorMessageText.Text = "Invalid employee selection.";
                    _errorMessageText.IsVisible = true;
                    return;
                }

                Employee selectedEmployee = _availableEmployees[_employeeComboBox.SelectedIndex];
                int employeeId = selectedEmployee.EmployeeId;

                var projectEmployee = new ProjectEmployee
                {
                    EmployeeId = employeeId,
                    ProjectId = _projectId
                };

                var addedEmployee = await _projectEmployeeService.AddEmployeeToProjectAsync(projectEmployee);
                if (addedEmployee != null)
                {
                    // Send email notification to the employee
                    try
                    {
                        // Get employee details to get email
                        var employee = await _employeeService.GetEmployeeByIdAsync(employeeId);
                        if (employee != null && !string.IsNullOrEmpty(employee.Email))
                        {
                            await _sendGridService.SendProjectAssignmentEmailAsync(
                                employee.Email,
                                $"{employee.FirstName} {employee.LastName}",
                                _projectTitle);

                            Console.WriteLine($"Project assignment email sent to {employee.Email}");
                        }
                    }
                    catch (Exception emailEx)
                    {
                        // Log the error but don't stop the flow if email fails
                        Console.WriteLine($"Error sending project assignment email: {emailEx.Message}");
                    }

                    EmployeeAdded?.Invoke(this, addedEmployee);
                    Close();
                }
                else
                {
                    _errorMessageText.Text = "Failed to add employee to project. Please try again.";
                    _errorMessageText.IsVisible = true;
                }
            }
            catch (Exception ex)
            {
                _errorMessageText.Text = $"Error adding employee: {ex.Message}";
                _errorMessageText.IsVisible = true;
            }
        }
    }
}