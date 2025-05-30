using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.ReactiveUI;
using Copter.ViewModels.Dashboards;

namespace Copter.Views.Dashboards;

public partial class AdminDashboardView : ReactiveUserControl<AdminDashboardViewModel> 
{
    public AdminDashboardView()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}