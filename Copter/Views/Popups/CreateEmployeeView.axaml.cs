using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Copter.Models;
using Copter.Services;
using Copter.Services.Enums;
using System;
using System.Text.RegularExpressions;
using Copter.Services.Interfaces;
using Task = System.Threading.Tasks.Task;


namespace Copter.Views.Popups
{
    public partial class CreateEmployeeView : Window
    {
        private readonly EmployeeService _employeeService;
        private readonly TextBox _firstNameTextBox;
        private readonly TextBox _middleNameTextBox;
        private readonly TextBox _lastNameTextBox;
        private readonly TextBox _emailTextBox;
        private readonly TextBox _passwordTextBox;
        private readonly ComboBox _roleComboBox;
        private readonly Button _createButton;
        private readonly TextBlock _errorMessageText;
        private readonly IValidationService _validationService;

        public event EventHandler<Employee>? EmployeeCreated;

        public CreateEmployeeView(EmployeeService employeeService,
            IValidationService validationService)
        {
            InitializeComponent();
            _employeeService = employeeService;
            _validationService = validationService;

            _firstNameTextBox = this.FindControl<TextBox>("FirstNameTextBox")!;
            _middleNameTextBox = this.FindControl<TextBox>("MiddleNameTextBox")!;
            _lastNameTextBox = this.FindControl<TextBox>("LastNameTextBox")!;
            _emailTextBox = this.FindControl<TextBox>("EmailTextBox")!;
            _passwordTextBox = this.FindControl<TextBox>("PasswordTextBox")!;
            _roleComboBox = this.FindControl<ComboBox>("RoleComboBox")!;
            _createButton = this.FindControl<Button>("CreateButton")!;
            _errorMessageText = this.FindControl<TextBlock>("ErrorMessageText")!;

            _createButton.Click += OnCreateButtonClick!;
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }


        private async void OnCreateButtonClick(object sender, RoutedEventArgs e)
        {
            var validationResult = _validationService.ValidateEmployeeFields(
                _firstNameTextBox.Text,
                _lastNameTextBox.Text,
                _emailTextBox.Text,
                _passwordTextBox.Text,
                _roleComboBox.SelectedIndex != -1 ? GetRoleIdFromSelectedIndex(_roleComboBox.SelectedIndex) : null
            );

            if (validationResult.IsValid)
            {
                _errorMessageText.IsVisible = false;
                await CreateEmployee();
            }
            else
            {
                _errorMessageText.Text = validationResult.ErrorMessage;
                _errorMessageText.IsVisible = true;
            }
        }


        private static int? GetRoleIdFromSelectedIndex(int index)
        {
            return index switch
            {
                0 => (int)EmployeeRoleEnum.EmployeeRole.Employee,
                1 => (int)EmployeeRoleEnum.EmployeeRole.ProjectManager,
                _ => null
            };
        }


        private async Task CreateEmployee()
        {
            try
            {
                var roleId = _roleComboBox.SelectedIndex == 0
                    ? (int)EmployeeRoleEnum.EmployeeRole.Employee
                    : (int)EmployeeRoleEnum.EmployeeRole.ProjectManager;

                var employee = new Employee
                {
                    FirstName = _firstNameTextBox.Text!,
                    MiddleName = _middleNameTextBox.Text,
                    LastName = _lastNameTextBox.Text!,
                    Email = _emailTextBox.Text!,
                    Password = _passwordTextBox.Text!,
                    RoleId = roleId
                };

                var createdEmployee = await _employeeService.CreateEmployeeAsync(employee);
                EmployeeCreated?.Invoke(this, createdEmployee);

                Close();
            }
            catch (Exception ex)
            {
                _errorMessageText.Text = $"Error creating employee: {ex.Message}";
                _errorMessageText.IsVisible = true;
            }
        }
    }
}