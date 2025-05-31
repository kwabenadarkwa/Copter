using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Copter.Views;

public partial class AppContainerView : UserControl
{
    public AppContainerView()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}