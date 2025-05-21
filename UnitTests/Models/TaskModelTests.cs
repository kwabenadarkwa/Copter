using Xunit.Abstractions;

namespace UnitTests.Models;

using System.ComponentModel.DataAnnotations;
using Copter.Models;

public class TaskModelValidationTests
{
    private readonly ITestOutputHelper _testOutputHelper;

    public TaskModelValidationTests(ITestOutputHelper testOutputHelper)
    {
        _testOutputHelper = testOutputHelper;
    }

    private ICollection<ValidationResult> ValidateModel(object model)
    {
        var validationResults = new List<ValidationResult>();
        var ctx = new ValidationContext(model, null, null);
        Validator.TryValidateObject(model, ctx, validationResults, true);
        return validationResults;
    }

    [Fact]
    public void Task_ValidData_PassesValidation()
    {
        // Arrange
        var task = new Task
        {
            Title = "Valid Task Title",
            StatusId = 1,
            ProjectId = 1,
            Description = "Valid description"
        };

        // Act
        var validationResults = ValidateModel(task);

        // Assert
        Assert.Empty(validationResults);
    }

    [Theory]
    [InlineData("", "Task title is required")]
    [InlineData("a", "Title must be between 2 and 200 characters")]
    public void Title_InvalidData_FailsValidation(string title, string expectedError)
    {
        // Arrange
        var task = new Task
        {
            Title = title,
            StatusId = 1,
            ProjectId = 1
        };

        // Act
        var validationResults = ValidateModel(task);

        // Assert
        Assert.Contains(validationResults,
            v => v.ErrorMessage != null && v.ErrorMessage.Contains(expectedError));
    }

    [Fact]
    public void Description_TooLong_FailsValidation()
    {
        // Arrange
        var task = new Task
        {
            Title = "Valid Title",
            StatusId = 1,
            ProjectId = 1,
            Description = new string('A', 2001)
        };

        // Act
        var validationResults = ValidateModel(task);

        // Assert
        Assert.Contains(validationResults,
            v => v.ErrorMessage != null && v.ErrorMessage.Contains("Description cannot exceed 2000 characters"));
    }

    [Fact]
    public void StatusId_Required_FailsValidation()
    {
        // Arrange
        var task = new Task
        {
            Title = "Valid Title",
            StatusId = 0,  
            ProjectId = 1
        };

        // Act
        var validationResults = ValidateModel(task);

        // Assert
        Assert.Contains(validationResults,
            v => v.ErrorMessage != null && v.ErrorMessage.Contains("Status ID is required"));
    }

    [Fact]
    public void ProjectId_Required_FailsValidation()
    {
        // Arrange
        var task = new Task
        {
            Title = "Valid Title",
            StatusId = 1,
            ProjectId = 0 
        };

        // Act
        var validationResults = ValidateModel(task);

        // Assert
        Assert.Contains(validationResults,
            v => v.ErrorMessage != null && v.ErrorMessage.Contains("Project ID is required"));
    }
}