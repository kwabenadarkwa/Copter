using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.ReactiveUI;
using Copter.ViewModels;

namespace Copter.Views
{
    public partial class EmployeesView : ReactiveUserControl<EmployeesViewModel>
    {
        public EmployeesView()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}