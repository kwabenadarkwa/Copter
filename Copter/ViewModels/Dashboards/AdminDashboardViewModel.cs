using ReactiveUI;

namespace Copter.ViewModels.Dashboards;

public class AdminDashboardViewModel(IScreen screen) : ViewModelBase, IRoutableViewModel
{
    public string? UrlPathSegment => "admin_dashboard";
    public IScreen HostScreen { get; } = screen;
}