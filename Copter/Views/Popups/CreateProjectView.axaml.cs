using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Copter.Models;
using Copter.Services.Enums;
using Copter.Services.Interfaces;
using System;
using Task = System.Threading.Tasks.Task;

namespace Copter.Views.Popups
{
    public partial class CreateProjectView : Window
    {
        private readonly IProjectService _projectService;
        private readonly TextBox _titleTextBox;
        private readonly TextBox _descriptionTextBox;
        private readonly ComboBox _statusComboBox;
        private readonly Button _addButton;
        private readonly TextBlock _errorMessageText;

        public event EventHandler<Project>? ProjectCreated;

        public CreateProjectView(IProjectService projectService)
        {
            InitializeComponent();
            _projectService = projectService;

            _titleTextBox = this.FindControl<TextBox>("TitleTextBox")!;
            _descriptionTextBox = this.FindControl<TextBox>("DescriptionTextBox")!;
            _statusComboBox = this.FindControl<ComboBox>("StatusComboBox")!;
            _addButton = this.FindControl<Button>("AddButton")!;
            _errorMessageText = this.FindControl<TextBlock>("ErrorMessageText")!;

            // Set default selection for status
            _statusComboBox.SelectedIndex = 0; 

            _addButton.Click += OnAddButtonClick!;
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }

        private async void OnAddButtonClick(object sender, RoutedEventArgs e)
        {
            if (ValidateInput())
            {
                _errorMessageText.IsVisible = false;
                await CreateProject();
            }
            else
            {
                _errorMessageText.Text = "Please fill in all required fields.";
                _errorMessageText.IsVisible = true;
            }
        }

        private bool ValidateInput()
        {
            return !string.IsNullOrWhiteSpace(_titleTextBox.Text) &&
                   !string.IsNullOrWhiteSpace(_descriptionTextBox.Text) &&
                   _statusComboBox.SelectedIndex != -1;
        }

        private ProjectStatusEnum.ProjectStatus GetStatusFromSelectedIndex(int index)
        {
            return index switch
            {
                0 => ProjectStatusEnum.ProjectStatus.NotStarted,
                1 => ProjectStatusEnum.ProjectStatus.InProgress,
                2 => ProjectStatusEnum.ProjectStatus.Completed,
                _ => ProjectStatusEnum.ProjectStatus.NotStarted
            };
        }

        private async Task CreateProject()
        {
            try
            {
                var statusId = (int)GetStatusFromSelectedIndex(_statusComboBox.SelectedIndex);

                var project = new Project
                {
                    Title = _titleTextBox.Text!,
                    Description = _descriptionTextBox.Text!,
                    StatusId = statusId,
                    StartDate = DateTime.UtcNow
                };

                var createdProject = await _projectService.CreateProjectAsync(project);
                ProjectCreated?.Invoke(this, createdProject);

                Close();
            }
            catch (Exception ex)
            {
                _errorMessageText.Text = $"Error creating project: {ex.Message}";
                _errorMessageText.IsVisible = true;
            }
        }
    }
}