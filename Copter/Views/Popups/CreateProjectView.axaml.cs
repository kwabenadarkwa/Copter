
using System;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Copter.Models;
using Copter.Services.Interfaces;
using Copter.ViewModels;
using Copter.ViewModels.Popups;

namespace Copter.Views.Popups
{
    public partial class CreateProjectView : Window
    {
        public event EventHandler<Project> ProjectCreated;

        public CreateProjectView(IProjectService projectService, IAuthService authService, 
            IProjectEmployeeService projectEmployeeService)
        {
            var viewModel = new CreateProjectViewModel(projectService, authService, projectEmployeeService);
            
            viewModel.CloseRequested += (_, _) => Close();
            viewModel.ProjectCreated += (_, project) => ProjectCreated?.Invoke(this, project);
            
            DataContext = viewModel;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}