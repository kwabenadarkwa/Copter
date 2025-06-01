using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Copter.Models;
using Copter.Services;
using Copter.Services.Enums;
using System;
using System.Text.RegularExpressions;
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

        public event EventHandler<Employee>? EmployeeCreated;

        public CreateEmployeeView(EmployeeService employeeService)
        {
            InitializeComponent();
            _employeeService = employeeService;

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
            var validationMessage = ValidateInputs();
            if (string.IsNullOrEmpty(validationMessage))
            {
                _errorMessageText.IsVisible = false;
                await CreateEmployee();
            }
            else
            {
                _errorMessageText.Text = validationMessage;
                _errorMessageText.IsVisible = true;
            }
        }

        private string ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(_firstNameTextBox.Text))
                return "First Name is required.";

            if (string.IsNullOrWhiteSpace(_lastNameTextBox.Text))
                return "Last Name is required.";

            if (string.IsNullOrWhiteSpace(_emailTextBox.Text))
                return "Email is required.";

            if (string.IsNullOrWhiteSpace(_passwordTextBox.Text))
                return "Password is required.";

            if (_roleComboBox.SelectedIndex == -1)
                return "Please select a Role.";

            if (!IsValidEmail(_emailTextBox.Text))
                return "Please enter a valid email address.";

            if (_passwordTextBox.Text.Length < 6)
                return "Password must be at least 6 characters long.";

            return string.Empty;
        }

        private bool IsValidEmail(string email)
        {
            const string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        private async Task CreateEmployee()
        {
            try
            {
                int roleId = _roleComboBox.SelectedIndex == 0 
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
