using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.ReactiveUI;
using Copter.ViewModels.SideBars;

namespace Copter.Views.SideBars;

public partial class EmployeeSideBarView : ReactiveUserControl<EmployeeSideBarViewModel>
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