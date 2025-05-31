using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.ReactiveUI;
using Copter.ViewModels.SideBars;

namespace Copter.Views.SideBars;

public partial class AdminSideBarView : ReactiveUserControl<AdminSideBarViewModel>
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