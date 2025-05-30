using System;
using ReactiveUI.Fody.Helpers;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using System.Reactive;
using System.Reactive.Linq;
using Copter.Services.Interfaces;
using ReactiveUI;

namespace Copter.ViewModels;

public class LoginViewModel : ViewModelBase
{
    [Reactive] public string? Email { get; set; }
    [Reactive] public string? Password { get; set; }
    [Reactive] public string? Message { get; set; }
    [Reactive] public bool HasMessage { get; set; }

    public ReactiveCommand<Unit, Unit> LoginCommand { get; }

    public LoginViewModel()
    {
        LoginCommand = ReactiveCommand.CreateFromTask(ExecuteLoginAsync);

        this.WhenAnyValue(x => x.Message)
            .ObserveOn(RxApp.MainThreadScheduler)
            .Subscribe(message => HasMessage = !string.IsNullOrEmpty(message));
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
}