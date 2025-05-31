using ReactiveUI;

namespace Copter.ViewModels.SideBars;

public class ProjectManagerSideBarViewModel(IScreen screen):ViewModelBase, IRoutableViewModel
{
    public string UrlPathSegment => "project_manager_sidebar";
    public IScreen HostScreen { get; } = screen;
}