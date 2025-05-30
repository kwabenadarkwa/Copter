using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.ReactiveUI;
using Copter.ViewModels;
using Copter.ViewModels.Dashboards;

namespace Copter.Views.Dashboards;

public partial class ProjectManagerDashboardView : ReactiveUserControl<ProjectManagerDashboardViewModel>
{
    public ProjectManagerDashboardView()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}