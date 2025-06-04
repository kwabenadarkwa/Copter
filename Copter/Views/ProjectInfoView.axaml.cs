using System;
using Avalonia.Controls;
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

        public ProjectInfoView()
        {
            InitializeComponent();

            try
            {
                _taskService = App.Services.GetRequiredService<ITaskService>();
                _projectService = App.Services.GetRequiredService<IProjectService>();

                var addTaskButton = this.FindControl<Button>("AddTaskButton");
                if (addTaskButton != null)
                {
                    addTaskButton.Click += OnAddTaskButtonClick;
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

        private async void OnTaskCreated(object sender, Copter.Models.Task task)
        {
            if (DataContext is ProjectInfoViewModel viewModel && viewModel.CurrentProject != null)
            {
                await viewModel.LoadProjectAsync(viewModel.CurrentProject);
            }
        }
    }
}