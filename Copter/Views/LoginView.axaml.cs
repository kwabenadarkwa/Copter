namespace Copter.Views;

using Avalonia.Controls;
using Avalonia.Markup.Xaml;

public partial class LoginView : Window 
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