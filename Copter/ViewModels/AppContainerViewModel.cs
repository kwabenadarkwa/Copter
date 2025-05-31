using ReactiveUI;

namespace Copter.ViewModels;

public class AppContainerViewModel(IScreen screen) : ViewModelBase, IRoutableViewModel
{
    public string? UrlPathSegment => "app_container";
    public IScreen HostScreen { get; } = screen;
}