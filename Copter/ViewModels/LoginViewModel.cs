using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using System.Windows.Input;
using Copter.Services.Interfaces;

namespace Copter.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    [ObservableProperty] private string? _email;
    [ObservableProperty] private string? _password;
    [ObservableProperty] private string? _message;
    [ObservableProperty] private bool _hasMessage;

    public ICommand LoginCommand { get; }

    public LoginViewModel()
    {
        LoginCommand = new AsyncRelayCommand(ExecuteLoginAsync);
    }

    private async Task ExecuteLoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            Message = "Please enter both email and password";
            return;
        }

        try
        {
            var employeeService = App.Services.GetRequiredService<IEmployeeService>();
            var employee = await employeeService.LoginAsync(Email, Password);

            if (employee != null)
            {
                // Handle navigation or set current user
                Message = "Login successful!";
            }
            else
            {
                Message = "Invalid email or password";
            }
        }
        catch (Exception ex)
        {
            Message = "Login failed";
            Console.WriteLine(ex.Message);
        }
    }

    partial void OnMessageChanged(string? value)
    {
        HasMessage = !string.IsNullOrEmpty(value);
    }
}