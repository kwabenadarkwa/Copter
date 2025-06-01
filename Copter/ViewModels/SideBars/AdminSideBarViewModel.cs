using System;
using System.Reactive;
using Copter.ViewModels.Dashboards;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;

namespace Copter.ViewModels.SideBars;

public class AdminSideBarViewModel : ViewModelBase
{
    [Reactive] public string SelectedSection { get; set; } = "Dashboard";

    public ReactiveCommand<Unit, IObservable<IRoutableViewModel>> NavigateToDashboardCommand { get; }
    public ReactiveCommand<Unit, IObservable<IRoutableViewModel>> NavigateToSettingsCommand { get; }

    //TODO: refactor to use enums instead of strings
    public bool IsDashboardSelected => SelectedSection == "Dashboard";
    public bool IsSettingsSelected => SelectedSection == "Settings";

    public AdminSideBarViewModel(IScreen screen)
    {
        var screen1 = screen;

        this.WhenAnyValue(x => x.SelectedSection)
            .Subscribe(_ =>
            {
                this.RaisePropertyChanged(nameof(IsDashboardSelected));
                this.RaisePropertyChanged(nameof(IsSettingsSelected));
            });

        NavigateToDashboardCommand = ReactiveCommand.Create(() =>
        {
            SelectedSection = "Dashboard";
            return screen1.Router.Navigate.Execute(new AdminDashboardViewModel(screen1));
        });

        NavigateToSettingsCommand = ReactiveCommand.Create(() =>
        {
            SelectedSection = "Settings";
            return screen1.Router.Navigate.Execute(new SettingsViewModel(screen1));
        });
    }
}