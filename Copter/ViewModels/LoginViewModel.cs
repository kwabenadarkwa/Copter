using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;

namespace Copter.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    [ObservableProperty] private string? _email;

    [ObservableProperty] private string? _password;

    [RelayCommand]
    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            return;

        await Task.CompletedTask;
    }
}