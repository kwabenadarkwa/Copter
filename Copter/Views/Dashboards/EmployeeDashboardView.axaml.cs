using Avalonia.Markup.Xaml;
using Avalonia.ReactiveUI;
using Copter.ViewModels.Dashboards;

namespace Copter.Views.Dashboards;

public partial class EmployeeDashboardView : ReactiveUserControl<EmployeeDashboardViewModel>
{
    public EmployeeDashboardView()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}