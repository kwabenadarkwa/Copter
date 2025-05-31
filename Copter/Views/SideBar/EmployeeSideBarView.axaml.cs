using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Copter.Views.SideBar;

public partial class EmployeeSideBarView : UserControl
{
    public EmployeeSideBarView()
    {
        InitializeComponent();
    }
    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}