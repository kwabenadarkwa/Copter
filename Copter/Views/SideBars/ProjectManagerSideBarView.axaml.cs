using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.ReactiveUI;
using Copter.ViewModels.SideBars;

namespace Copter.Views.SideBars;

public partial class ProjectManagerSideBarView : ReactiveUserControl<ProjectManagerSideBarViewModel>
{
    public ProjectManagerSideBarView()
    {
        InitializeComponent();

        this.AttachedToVisualTree += (s, e) =>
        {
            if (DataContext is ProjectManagerSideBarViewModel viewModel)
            {
                var topLevel = TopLevel.GetTopLevel(this);
                if (topLevel is Window window)
                {
                    viewModel.SetParentWindow(window);
                }
            }
        };
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}