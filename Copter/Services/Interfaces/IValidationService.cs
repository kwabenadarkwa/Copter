using Copter.Models;

namespace Copter.Services.Interfaces
{
    public interface IValidationService
    {
        ValidationResult ValidateEmployee(Employee employee);

        ValidationResult ValidateEmployeeFields(string? firstName, string? lastName, string? email,
            string? password, int? roleId, string? phoneNumber = null);
    }

    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;

        public static ValidationResult Success()
        {
            return new ValidationResult { IsValid = true };
        }

        public static ValidationResult Error(string message)
        {
            return new ValidationResult { IsValid = false, ErrorMessage = message };
        }
    }
}