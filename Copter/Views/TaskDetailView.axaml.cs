using System;
using System.Reactive;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Markup.Xaml;
using Avalonia.ReactiveUI;
using Copter.Services.Enums;
using Copter.Services.Interfaces;
using Copter.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using ReactiveUI;

namespace Copter.Views
{
    public partial class TaskDetailView : ReactiveUserControl<TaskDetailViewModel>
    {
        private readonly ITaskService? _taskService;
        private readonly IMessageService? _messageService;
        private readonly IEmployeeService? _employeeService;
        private bool _isInitializing = true;

        public TaskDetailView()
        {
            InitializeComponent();

            try
            {
                _taskService = App.Services.GetRequiredService<ITaskService>();
                _messageService = App.Services.GetRequiredService<IMessageService>();
                _employeeService = App.Services.GetRequiredService<IEmployeeService>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing TaskDetailView: {ex.Message}");
            }

            this.WhenAnyValue(x => x.DataContext)
                .Subscribe(_ =>
                {
                    if (DataContext != null)
                    {
                        _isInitializing = false;
                    }
                });
        }

        public TaskDetailView(int taskId) : this()
        {
            if (ViewModel != null && _taskService != null && _messageService != null && _employeeService != null)
            {
                ViewModel.LoadTaskAsync(taskId).ConfigureAwait(false);
            }
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }

        private void OnStatusSelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (_isInitializing || sender is not ComboBox comboBox || ViewModel == null)
                return;

            int selectedIndex = comboBox.SelectedIndex;

            var newStatus = (TaskStatusEnum.TaskStatus)(selectedIndex + 1);

            ViewModel.ChangeStatusCommand.Execute((int)newStatus);
        }

        private void OnMessageInputKeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && !e.KeyModifiers.HasFlag(KeyModifiers.Shift) && ViewModel != null)
            {
                ViewModel.SendMessageCommand.Execute(Unit.Default);
                e.Handled = true;
            }
        }
    }
}