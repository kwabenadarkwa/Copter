using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Copter.ViewModels.SideBars;

namespace Copter.Views.SideBars
{
    public partial class AdminSideBarView : UserControl
    {
        public AdminSideBarView()
        {
            InitializeComponent();

            this.AttachedToVisualTree += (s, e) =>
            {
                if (DataContext is AdminSideBarViewModel viewModel)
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
}