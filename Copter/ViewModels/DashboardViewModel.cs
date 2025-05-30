using ReactiveUI;

namespace Copter.ViewModels;

public class DashboardViewModel : ViewModelBase, IRoutableViewModel
{
    public string? UrlPathSegment => "dashboard";
    public IScreen HostScreen { get; }

    public DashboardViewModel(IScreen screen)
    {
        HostScreen = screen;
    }
}