using ReactiveUI;

namespace Copter.ViewModels;

public class SettingsViewModel(IScreen screen) : ViewModelBase, IRoutableViewModel
{
    public string UrlPathSegment => "settings";
    public IScreen HostScreen { get; } = screen;
}