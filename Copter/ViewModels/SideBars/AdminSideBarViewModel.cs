using System;
using System.Reactive;
using Copter.ViewModels.Dashboards;
using ReactiveUI;

namespace Copter.ViewModels.SideBars;

public class AdminSideBarViewModel:ViewModelBase
{
    public ReactiveCommand<Unit, IObservable<IRoutableViewModel>> NavigateToDashboardCommand { get; }
    public ReactiveCommand<Unit, IObservable<IRoutableViewModel>> NavigateToSettingsCommand { get; }
    
    public AdminSideBarViewModel(IScreen screen)
    {
        var screen1 = screen;
        
        NavigateToDashboardCommand = ReactiveCommand.Create(() => 
            screen1.Router.Navigate.Execute(new AdminDashboardViewModel(screen1)));
        
        NavigateToSettingsCommand = ReactiveCommand.Create(() => 
            screen1.Router.Navigate.Execute(new SettingsViewModel(screen1)));
    }

}