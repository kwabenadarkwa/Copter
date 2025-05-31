using ReactiveUI;

namespace Copter.ViewModels.SideBars;

public class EmployeeSideBarViewModel(IScreen screen):ViewModelBase, IRoutableViewModel
{
    public string UrlPathSegment => "employee_sidebar";
    public IScreen HostScreen { get; } = screen;
}
    