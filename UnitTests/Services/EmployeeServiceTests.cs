namespace UnitTests.Services;

using System.ComponentModel.DataAnnotations;
using Copter.Models;

public class EmployeeModelValidationTests
{
    private ICollection<ValidationResult> ValidateModel(object model)
    {
        var validationResults = new List<ValidationResult>();
        var ctx = new ValidationContext(model, null, null);
        Validator.TryValidateObject(model, ctx, validationResults, true);
        return validationResults;
    }

    [Fact]
    public void Employee_ValidData_PassesValidation()
    {
        // Arrange
        var employee = new Employee
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com",
            Password = "password123",
            RoleId = 1,
            PhoneNumber = "1234567890"
        };

        // Act
        var validationResults = ValidateModel(employee);

        // Assert
        Assert.Empty(validationResults);
    }

    [Theory]
    [InlineData("", "First name is required")]
    [InlineData("A", "First name must be between 2 and 120 characters")]
    [InlineData(
        "Lorem ipsum dolor sit amet consectetur adipiscing elit sed do eiusmod tempor incididunt ut labore et dolore magna aliqua Ut enim ad minim veniam quis nostrud exercitation",
        "First name must be between 2 and 120 characters")]
    public void FirstName_InvalidData_FailsValidation(string firstName, string expectedError)
    {
        // Arrange
        var employee = new Employee
        {
            FirstName = firstName,
            LastName = "Doe",
            Email = "john.doe@example.com",
            Password = "password123",
            RoleId = 1
        };

        // Act
        var validationResults = ValidateModel(employee);

        // Assert
        Assert.Contains(validationResults,
            v => v.ErrorMessage != null && v.ErrorMessage.Contains(expectedError));
    }

    [Theory]
    [InlineData("", "Last name is required")]
    [InlineData("A", "Last name must be between 2 and 120 characters")]
    public void LastName_InvalidData_FailsValidation(string lastName, string expectedError)
    {
        // Arrange
        var employee = new Employee
        {
            FirstName = "John",
            LastName = lastName,
            Email = "john.doe@example.com",
            Password = "password123",
            RoleId = 1
        };

        // Act
        var validationResults = ValidateModel(employee);

        // Assert
        Assert.Contains(validationResults,
            v => v.ErrorMessage != null && v.ErrorMessage.Contains(expectedError));
    }

    [Theory]
    [InlineData("", "Email is required")]
    [InlineData("notanemail", "Invalid email address")]
    [InlineData("invalid@", "Invalid email address")]
    [InlineData("@invalid.com", "Invalid email address")]
    public void Email_InvalidData_FailsValidation(string email, string expectedError)
    {
        // Arrange
        var employee = new Employee
        {
            FirstName = "John",
            LastName = "Doe",
            Email = email,
            Password = "password123",
            RoleId = 1
        };

        // Act
        var validationResults = ValidateModel(employee);

        // Assert
        Assert.Contains(validationResults,
            v => v.ErrorMessage != null && v.ErrorMessage.Contains(expectedError));
    }

    [Theory]
    [InlineData("", "Password is required")]
    [InlineData("12345", "Password must be between 8 and 120 characters")]
    public void Password_InvalidData_FailsValidation(string password, string expectedError)
    {
        // Arrange
        var employee = new Employee
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com",
            Password = password,
            RoleId = 1
        };

        // Act
        var validationResults = ValidateModel(employee);

        // Assert
        Assert.Contains(validationResults,
            v => v.ErrorMessage != null && v.ErrorMessage.Contains(expectedError));
    }

    [Theory]
    [InlineData("notaphone")]
    [InlineData("123-abc-4567")]
    public void PhoneNumber_InvalidData_FailsValidation(string phoneNumber)
    {
        // Arrange
        var employee = new Employee
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com",
            Password = "password123",
            PhoneNumber = phoneNumber,
            RoleId = 1
        };

        // Act
        var validationResults = ValidateModel(employee);

        // Assert
        Assert.Contains(validationResults,
            v => v.ErrorMessage != null && v.ErrorMessage.Contains("Invalid phone number"));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void RoleId_InvalidData_FailsValidation(int roleId)
    {
        // Arrange
        var employee = new Employee
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com",
            Password = "password123",
            RoleId = roleId
        };

        // Act
        var validationResults = ValidateModel(employee);

        // Assert
        Assert.Contains(validationResults,
            v => v.ErrorMessage != null && v.ErrorMessage.Contains("Role ID must be greater than 0 and less than 3"));
    }

    [Fact]
    public void MiddleName_TooLong_FailsValidation()
    {
        // Arrange
        var employee = new Employee
        {
            FirstName = "John",
            LastName = "Doe",
            MiddleName = new string('A', 121), 
            Email = "john.doe@example.com",
            Password = "password123",
            RoleId = 1
        };

        // Act
        var validationResults = ValidateModel(employee);

        // Assert
        Assert.Contains(validationResults,
            v => v.ErrorMessage != null && v.ErrorMessage.Contains("Middle name must be between 2 and 120 characters"));
    }
}