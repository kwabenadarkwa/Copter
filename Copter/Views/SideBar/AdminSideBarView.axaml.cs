using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Copter.Views.SideBar;

public partial class AdminSideBarView : UserControl
{
    public AdminSideBarView()
    {
        InitializeComponent();
    }
    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}