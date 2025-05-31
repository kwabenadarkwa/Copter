using ReactiveUI;

namespace Copter.ViewModels.SideBars;

public class AdminSideBarViewModel(IScreen screen):ViewModelBase, IRoutableViewModel
{
    public string UrlPathSegment => "admin_sidebar";
    public IScreen HostScreen { get; } = screen;
}