using ReactiveUI;

namespace Copter.ViewModels.Dashboards;

public class EmployeeDashboardViewModel(IScreen screen) : ViewModelBase, IRoutableViewModel
{
    public string UrlPathSegment => "employee_dashboard";
    public IScreen HostScreen { get; } = screen;
}