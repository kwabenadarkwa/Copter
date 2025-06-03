using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.ReactiveUI;
using Copter.ViewModels;
using ReactiveUI;

namespace Copter.Views;

public partial class ProjectInfoView : ReactiveUserControl<ProjectInfoViewModel>
{
    public ProjectInfoView()
    {
        InitializeComponent();

        this.WhenActivated(disposables => { });
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}