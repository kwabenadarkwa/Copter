using Avalonia.Markup.Xaml;
using Avalonia.ReactiveUI;
using Copter.ViewModels.SideBars;

namespace Copter.Views.SideBars;

public partial class ProjectManagerSideBarView : ReactiveUserControl<ProjectManagerSideBarViewModel>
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