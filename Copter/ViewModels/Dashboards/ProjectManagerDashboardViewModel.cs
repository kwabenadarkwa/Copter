using ReactiveUI;

namespace Copter.ViewModels.Dashboards;

public class ProjectManagerDashboardViewModel(IScreen screen) : ViewModelBase, IRoutableViewModel
{
    public string UrlPathSegment => "project_manager_dashboard";
    public IScreen HostScreen { get; } = screen;
}