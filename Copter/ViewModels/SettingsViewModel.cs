using System;
using System.Reactive;
using System.Reactive.Linq;
using Avalonia.Media;
using Copter.Models;
using Copter.Services.Enums;
using Copter.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using Task = System.Threading.Tasks.Task;

namespace Copter.ViewModels
{
    public class SettingsViewModel : ViewModelBase, IRoutableViewModel
    {
        private readonly IAuthService _authService;
        private readonly IEmployeeService _employeeService;
        private Employee? _originalEmployee;
        private readonly IValidationService _validationService;

        public string UrlPathSegment => "settings";
        public IScreen HostScreen { get; }

        [Reactive] public string FirstName { get; set; }
        [Reactive] public string LastName { get; set; }
        [Reactive] public string Email { get; set; }
        [Reactive] public string Password { get; set; }
        [Reactive] public string? PhoneNumber { get; set; }
        [Reactive] public string? ImageUrl { get; set; }

        [Reactive] public int SelectedRoleIndex { get; set; }

        [Reactive] public string? Message { get; set; }
        [Reactive] public bool HasMessage { get; set; }
        [Reactive] public bool IsSuccess { get; set; }
        [Reactive] public IBrush MessageColor { get; set; } = new SolidColorBrush(Colors.Black);

        public ReactiveCommand<Unit, Unit> UpdateProfileCommand { get; }
        public ReactiveCommand<Unit, string> ClearFirstNameCommand { get; }
        public ReactiveCommand<Unit, string> ClearLastNameCommand { get; }
        public ReactiveCommand<Unit, string> ClearEmailCommand { get; }
        public ReactiveCommand<Unit, string> ClearPasswordCommand { get; }
        public ReactiveCommand<Unit, string> ClearPhoneNumberCommand { get; }

        public SettingsViewModel(IScreen screen)
        {
            HostScreen = screen;
            _authService = App.Services.GetRequiredService<IAuthService>();
            _employeeService = App.Services.GetRequiredService<IEmployeeService>();
            _validationService = App.Services.GetRequiredService<IValidationService>();


            // Initialize clear commands
            ClearFirstNameCommand = ReactiveCommand.Create(() => FirstName = string.Empty);
            ClearLastNameCommand = ReactiveCommand.Create(() => LastName = string.Empty);
            ClearEmailCommand = ReactiveCommand.Create(() => Email = string.Empty);
            ClearPasswordCommand = ReactiveCommand.Create(() => Password = string.Empty);
            ClearPhoneNumberCommand = ReactiveCommand.Create(() => PhoneNumber = string.Empty);

            // Initialize update command
            UpdateProfileCommand = ReactiveCommand.CreateFromTask(UpdateProfileAsync);

            // Message visibility and color handling
            this.WhenAnyValue(x => x.Message)
                .ObserveOn(RxApp.MainThreadScheduler)
                .Subscribe(message =>
                {
                    HasMessage = !string.IsNullOrEmpty(message);
                    UpdateMessageColor();
                });

            this.WhenAnyValue(x => x.IsSuccess)
                .ObserveOn(RxApp.MainThreadScheduler)
                .Subscribe(_ => UpdateMessageColor());

            LoadEmployeeData();
        }

        private void UpdateMessageColor()
        {
            MessageColor = IsSuccess
                ? new SolidColorBrush(Color.Parse("#4caf50"))
                : new SolidColorBrush(Color.Parse("#f44336"));
        }

        private void LoadEmployeeData()
        {
            if (_authService.CurrentEmployee != null)
            {
                _originalEmployee = _authService.CurrentEmployee;

                FirstName = _originalEmployee.FirstName;
                LastName = _originalEmployee.LastName;
                Email = _originalEmployee.Email;
                Password = _originalEmployee.Password;
                PhoneNumber = _originalEmployee.PhoneNumber;
                ImageUrl = _originalEmployee.ImageUrl;

                SelectedRoleIndex = (EmployeeRoleEnum.EmployeeRole)_originalEmployee.RoleId switch
                {
                    EmployeeRoleEnum.EmployeeRole.Admin => 0,
                    EmployeeRoleEnum.EmployeeRole.ProjectManager => 1,
                    _ => 2
                };
            }
        }

        private async Task UpdateProfileAsync()
        {
            try
            {
                if (_originalEmployee == null)
                {
                    Message = "No employee data loaded";
                    IsSuccess = false;
                    return;
                }


                int roleId = ((EmployeeRoleEnum.EmployeeRole)SelectedRoleIndex + 1) switch
                {
                    EmployeeRoleEnum.EmployeeRole.Admin => (int)EmployeeRoleEnum.EmployeeRole.Admin,
                    EmployeeRoleEnum.EmployeeRole.ProjectManager => (int)EmployeeRoleEnum.EmployeeRole.ProjectManager,
                    _ => (int)EmployeeRoleEnum.EmployeeRole.Employee
                };

                var validationResult = _validationService.ValidateEmployeeFields(
                    FirstName,
                    LastName,
                    Email,
                    Password,
                    roleId,
                    PhoneNumber
                );

                if (!validationResult.IsValid)
                {
                    Message = validationResult.ErrorMessage;
                    IsSuccess = false;
                    return;
                }

                var updatedEmployee = new Employee
                {
                    EmployeeId = _originalEmployee.EmployeeId,
                    FirstName = FirstName,
                    LastName = LastName,
                    Email = Email,
                    Password = Password,
                    PhoneNumber = PhoneNumber,
                    RoleId = roleId,
                    ImageUrl = _originalEmployee.ImageUrl
                };

                var result = await _employeeService.UpdateEmployeeAsync(updatedEmployee);
                await _authService.SetCurrentEmployeeAsync(result);

                // Update our local reference
                _originalEmployee = result;

                Message = "Profile updated successfully";
                IsSuccess = true;
            }
            catch (Exception ex)
            {
                Message = $"Failed to update profile: {ex.Message}";
                IsSuccess = false;
            }
        }
    }
}