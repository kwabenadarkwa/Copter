using ReactiveUI;

namespace Copter.ViewModels;

public class MainViewModel : ViewModelBase, IScreen
{
    public RoutingState Router { get; }

    public MainViewModel()
    {
        Router = new RoutingState();
        Router.Navigate.Execute(new LoginViewModel(this));
    }
}