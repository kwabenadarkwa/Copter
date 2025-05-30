using Avalonia.ReactiveUI;
using Copter.ViewModels;

namespace Copter.Views;

using Avalonia.Controls;
using Avalonia.Markup.Xaml;

public partial class LoginView : ReactiveUserControl<LoginViewModel>
{
    public LoginView()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}