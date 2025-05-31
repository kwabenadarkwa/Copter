using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Copter.Views.SideBar;

public partial class ProjectManagerSideBarView : UserControl
{
    public ProjectManagerSideBarView()
    {
        InitializeComponent();
    }
    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}