using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.ReactiveUI;
using Copter.Models;
using Copter.Services;
using Copter.Services.Interfaces;
using Copter.ViewModels.Dashboards;
using Copter.Views.Popups;
using Microsoft.Extensions.DependencyInjection;

namespace Copter.Views.Dashboards;

public partial class AdminDashboardView : ReactiveUserControl<AdminDashboardViewModel>
{
    private readonly EmployeeService? _employeeService;

    public AdminDashboardView()
    {
        InitializeComponent();

        _employeeService = App.Services.GetRequiredService<IEmployeeService>() as EmployeeService;

        var createEmployeeButton = this.FindControl<Button>("CreateEmployeeButton");
        createEmployeeButton!.Click += OnCreateEmployeeButtonClick!;
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private async void OnCreateEmployeeButtonClick(object sender, RoutedEventArgs e)
    {
        var createEmployeeDialog = new CreateEmployeeView(_employeeService,App.Services.GetRequiredService<IValidationService>());
        createEmployeeDialog.EmployeeCreated += OnEmployeeCreated!;

        var topLevel = TopLevel.GetTopLevel(this);

        await createEmployeeDialog.ShowDialog((topLevel as Window)!);
    }

    private void OnEmployeeCreated(object sender, Employee employee)
    {
        // Refresh the dashboard data when an employee is created
        if (ViewModel != null)
        {
            var method = ViewModel.GetType().GetMethod("LoadDashboardDataAsync",
                BindingFlags.NonPublic | BindingFlags.Instance);

            if (method != null)
            {
                method.Invoke(ViewModel, null);
            }
        }
    }
}