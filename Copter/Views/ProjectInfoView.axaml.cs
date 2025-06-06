using System;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Copter.Services.Interfaces;
using Copter.Views.Popups;
using Copter.ViewModels;
using Avalonia.ReactiveUI;
using Microsoft.Extensions.DependencyInjection;

namespace Copter.Views
{
    public partial class ProjectInfoView : ReactiveUserControl<ProjectInfoViewModel>
    {
        private readonly ITaskService? _taskService;
        private readonly IProjectService? _projectService;
        private readonly IProjectEmployeeService? _projectEmployeeService;
        private readonly ISendGridService _sendGridService;
        private readonly IEmployeeService _employeeService;

        public ProjectInfoView()
        {
            InitializeComponent();

            try
            {
                _taskService = App.Services.GetRequiredService<ITaskService>();
                _projectService = App.Services.GetRequiredService<IProjectService>();
                _projectEmployeeService = App.Services.GetRequiredService<IProjectEmployeeService>();
                _sendGridService = App.Services.GetRequiredService<ISendGridService>();
                _employeeService = App.Services.GetRequiredService<IEmployeeService>();

                var addTaskButton = this.FindControl<Button>("AddTaskButton");
                if (addTaskButton != null)
                {
                    addTaskButton.Click += OnAddTaskButtonClick;
                }

                var addEmployeeButton = this.FindControl<Button>("AddEmployeeButton");
                if (addEmployeeButton != null)
                {
                    addEmployeeButton.Click += OnAddEmployeeButtonClick;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing ProjectInfoView: {ex.Message}");
            }
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }

        private async void OnAddTaskButtonClick(object? sender, RoutedEventArgs e)
        {
            if (_taskService == null || _projectService == null) return;

            var viewModel = DataContext as ProjectInfoViewModel;
            if (viewModel == null || viewModel.CurrentProject == null) return;

            var projectId = viewModel.CurrentProject.ProjectId;
            var projectTitle = viewModel.ProjectTitle;

            var createTaskView = new CreateTaskView(
                _taskService,
                _projectService,
                projectId,
                projectTitle
            );

            createTaskView.TaskCreated += OnTaskCreated;

            var topLevel = TopLevel.GetTopLevel(this);
            await createTaskView.ShowDialog(topLevel as Window);
        }

        private async void OnAddEmployeeButtonClick(object? sender, RoutedEventArgs e)
        {
            if (_projectService == null || _projectEmployeeService == null) return;

            var viewModel = DataContext as ProjectInfoViewModel;
            if (viewModel == null || viewModel.CurrentProject == null) return;

            var projectId = viewModel.CurrentProject.ProjectId;
            var projectTitle = viewModel.ProjectTitle;

            var addEmployeeView = new AddEmployeeToProjectView(
                _projectService,
                _projectEmployeeService,
                _sendGridService,
                _employeeService,
                projectId,
                projectTitle
            );

            addEmployeeView.EmployeeAdded += OnEmployeeAdded;

            var topLevel = TopLevel.GetTopLevel(this);
            await addEmployeeView.ShowDialog(topLevel as Window);
        }

        private async void OnTaskCreated(object sender, Copter.Models.Task task)
        {
            if (DataContext is ProjectInfoViewModel viewModel && viewModel.CurrentProject != null)
            {
                await viewModel.LoadProjectAsync(viewModel.CurrentProject);
            }
        }

        private async void OnEmployeeAdded(object sender, Copter.Models.ProjectEmployee projectEmployee)
        {
            if (DataContext is ProjectInfoViewModel viewModel && viewModel.CurrentProject != null)
            {
                await viewModel.LoadProjectAsync(viewModel.CurrentProject);
            }
        }
    }
}