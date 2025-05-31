using Avalonia.Markup.Xaml;
using Avalonia.ReactiveUI;
using Copter.ViewModels;

namespace Copter.Views;

public partial class AppContainerView : ReactiveUserControl<AppContainerViewModel>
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