using System.Text.RegularExpressions;
using Copter.Models;
using Copter.Services.Interfaces;

namespace Copter.Services
{
    public partial class ValidationService : IValidationService
    {
        private readonly Regex _emailRegex = MyRegex();

        public ValidationResult ValidateEmployee(Employee employee)
        {
            return ValidateEmployeeFields(
                employee.FirstName,
                employee.LastName,
                employee.Email,
                employee.Password,
                employee.RoleId,
                employee.PhoneNumber
            );
        }

        public ValidationResult ValidateEmployeeFields(string? firstName, string? lastName,
            string? email, string? password, int? roleId, string? phoneNumber = null)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                return ValidationResult.Error("First Name is required.");

            if (string.IsNullOrWhiteSpace(lastName))
                return ValidationResult.Error("Last Name is required.");

            if (string.IsNullOrWhiteSpace(email))
                return ValidationResult.Error("Email is required.");


            if (!string.IsNullOrWhiteSpace(email) && !_emailRegex.IsMatch(email))
                return ValidationResult.Error("Please enter a valid email address.");

            if (string.IsNullOrWhiteSpace(password))
                return ValidationResult.Error("Password is required.");


            if (!string.IsNullOrWhiteSpace(password) && password.Length < 6)
                return ValidationResult.Error("Password must be at least 6 characters long.");

            if (roleId is null or < 1)
                return ValidationResult.Error("Please select a valid Role.");

            if (!string.IsNullOrWhiteSpace(phoneNumber) && phoneNumber!.Length != 11)
            {
                return ValidationResult.Error("Phone number must be 11 characters long.");
            }

            return ValidationResult.Success();
        }

        [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled)]
        private static partial Regex MyRegex();
    }
}