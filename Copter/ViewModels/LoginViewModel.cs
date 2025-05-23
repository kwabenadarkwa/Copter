using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;
using Copter.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Windows.Input;

namespace Copter.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    [ObservableProperty] private string? _email;
    [ObservableProperty] private string? _password;
    [ObservableProperty] private string? _errorMessage;
    [ObservableProperty] private bool _hasErrorMessage;

    public ICommand LoginCommand { get; }

    public LoginViewModel()
    {
        LoginCommand = new AsyncRelayCommand(ExecuteLoginAsync);
    }

    public async Task ExecuteLoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Please enter both email and password";
            return;
        }

        try
        {
            var employeeService = App.Services.GetRequiredService<IEmployeeService>();
            var employee = await employeeService.LoginAsync(Email, Password);

            if (employee != null)
            {
                // Handle navigation or set current user
                ErrorMessage = "Login successful!";
            }
            else
            {
                ErrorMessage = "Invalid email or password";
            }
        }
        catch (System.Exception ex)
        {
            ErrorMessage = "Login failed";
            Console.WriteLine(ex.Message);
        }
    }

    partial void OnErrorMessageChanged(string? value)
    {
        HasErrorMessage = !string.IsNullOrEmpty(value);
    }
}