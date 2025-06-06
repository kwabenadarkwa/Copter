using System;
using System.Collections.ObjectModel;
using System.Reactive;
using Copter.Models;
using Copter.Services.Enums;
using Copter.Services.Interfaces;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using Task = System.Threading.Tasks.Task;

namespace Copter.ViewModels;

public class EmployeesViewModel : ViewModelBase, IRoutableViewModel
{
    private readonly IEmployeeService _employeeService;

    public string UrlPathSegment => "Employees";
    public IScreen HostScreen { get; }

    [Reactive] public ObservableCollection<Employee> Employees { get; private set; } = new();
    [Reactive] public Employee? SelectedEmployee { get; set; }
    [Reactive] public bool IsLoading { get; private set; }
    [Reactive] public string SearchText { get; set; } = string.Empty;
    [Reactive] public bool HasNoEmployees { get; private set; }

    public ReactiveCommand<Unit, Unit> RefreshCommand { get; }
    public ReactiveCommand<Employee, Unit> DeleteEmployeeCommand { get; }

    public EmployeesViewModel(IScreen screen, IEmployeeService employeeService)
    {
        HostScreen = screen;
        _employeeService = employeeService;

        RefreshCommand = ReactiveCommand.CreateFromTask(LoadEmployeesAsync);
        DeleteEmployeeCommand = ReactiveCommand.CreateFromTask<Employee>(DeleteEmployeeAsync);

        _ = LoadEmployeesAsync();
    }

    private async Task LoadEmployeesAsync()
    {
        IsLoading = true;
        try
        {
            var response = await _employeeService.GetAllEmployeesAsync();

            Employees.Clear();
            foreach (var employee in response.Models)
            {
                if (employee.RoleId != (int)EmployeeRoleEnum.EmployeeRole.Admin)
                {
                    Employees.Add(employee);
                }
            }


            HasNoEmployees = Employees.Count == 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading employees: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task DeleteEmployeeAsync(Employee employee)
    {
        try
        {
            var result = await _employeeService.DeleteEmployeeAsync(employee.EmployeeId);
            if (result)
            {
                Employees.Remove(employee);
                HasNoEmployees = Employees.Count == 0;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting employee: {ex.Message}");
        }
    }
}