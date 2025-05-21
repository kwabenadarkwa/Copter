namespace UnitTests.Models;

using System.ComponentModel.DataAnnotations;
using Copter.Models;

public class ProjectEmployeeModelValidationTests
{
    private ICollection<ValidationResult> ValidateModel(object model)
    {
        var validationResults = new List<ValidationResult>();
        var ctx = new ValidationContext(model, null, null);
        Validator.TryValidateObject(model, ctx, validationResults, true);
        return validationResults;
    }

    [Fact]
    public void ProjectEmployee_ValidData_PassesValidation()
    {
        // Arrange
        var projectEmployee = new ProjectEmployee
        {
            EmployeeId = 1,
            ProjectId = 1
        };

        // Act
        var validationResults = ValidateModel(projectEmployee);

        // Assert
        Assert.Empty(validationResults);
    }

    [Fact]
    public void EmployeeId_Required_FailsValidation()
    {
        // Arrange
        var projectEmployee = new ProjectEmployee
        {
            EmployeeId = 0,
            ProjectId = 1
        };

        // Act
        var validationResults = ValidateModel(projectEmployee);

        // Assert
        Assert.Contains(validationResults,
            v => v.ErrorMessage != null && v.ErrorMessage.Contains("Employee ID is required"));
    }

    [Fact]
    public void ProjectId_Required_FailsValidation()
    {
        // Arrange
        var projectEmployee = new ProjectEmployee
        {
            EmployeeId = 1,
            ProjectId = 0
        };

        // Act
        var validationResults = ValidateModel(projectEmployee);

        // Assert
        Assert.Contains(validationResults,
            v => v.ErrorMessage != null && v.ErrorMessage.Contains("Project ID is required"));
    }
}