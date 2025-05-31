using System;
using Copter.ViewModels.Dashboards;
using ReactiveUI;
using Copter.ViewModels.SideBars;
using static Copter.Services.Enums.EmployeeRoleEnum;

namespace Copter.ViewModels;

public class AppContainerViewModel : ViewModelBase, IRoutableViewModel, IScreen
{
    public string UrlPathSegment => "app_container";
    public IScreen HostScreen { get; }
    public RoutingState Router { get; } = new RoutingState();
    public ViewModelBase SideBarViewModel { get; }

    public AppContainerViewModel(IScreen screen, int roleId)
    {
        HostScreen = screen;
        SideBarViewModel = CreateSideBarViewModel(roleId);
        DisplayRoleBasedDashboard(roleId);
        // Router.Navigate.Execute(new DashboardViewModel(this));
    }

    private ViewModelBase CreateSideBarViewModel(int roleId)
    {
        return (EmployeeRole)roleId switch
        {
            EmployeeRole.Admin => new AdminSideBarViewModel(this),
            EmployeeRole.ProjectManager => new ProjectManagerSideBarViewModel(this),
            _ => new EmployeeSideBarViewModel(this)
        };
    }

    private void DisplayRoleBasedDashboard(int roleId)
    {
        switch ((EmployeeRole)roleId)
        {
            case EmployeeRole.Admin:
                Router.Navigate.Execute(new AdminDashboardViewModel(this));
                break;
            case EmployeeRole.ProjectManager:
                Router.Navigate.Execute(new ProjectManagerDashboardViewModel(this));
                break;
            case EmployeeRole.Employee:
                Router.Navigate.Execute(new EmployeeDashboardViewModel(this));
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(roleId), roleId, null);
        }
    }
}