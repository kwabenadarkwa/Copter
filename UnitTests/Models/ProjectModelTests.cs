namespace UnitTests.Models;

using System.ComponentModel.DataAnnotations;
using Copter.Models;
using Xunit;

public class ProjectModelValidationTests
{
    private ICollection<ValidationResult> ValidateModel(object model)
    {
        var validationResults = new List<ValidationResult>();
        var ctx = new ValidationContext(model, null, null);
        Validator.TryValidateObject(model, ctx, validationResults, true);
        return validationResults;
    }

    [Fact]
    public void Project_ValidData_PassesValidation()
    {
        // Arrange
        var project = new Project
        {
            Title = "Valid Project Title",
            StatusId = 1,
            PercentageComplete = 50,
            Description = "Valid description"
        };

        // Act
        var validationResults = ValidateModel(project);

        // Assert
        Assert.Empty(validationResults);
    }

    [Theory]
    [InlineData("", "Project title is required")]
    [InlineData("a", "Title must be between 1 and 200 characters")]
    public void Title_InvalidData_FailsValidation(string title, string expectedError)
    {
        // Arrange
        var project = new Project
        {
            Title = title,
            StatusId = 1,
            PercentageComplete = 50
        };

        // Act
        var validationResults = ValidateModel(project);

        // Assert
        Assert.Contains(validationResults,
            v => v.ErrorMessage != null && v.ErrorMessage.Contains(expectedError));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void PercentageComplete_InvalidRange_FailsValidation(int percentage)
    {
        // Arrange
        var project = new Project
        {
            Title = "Valid Title",
            StatusId = 1,
            PercentageComplete = percentage
        };

        // Act
        var validationResults = ValidateModel(project);

        // Assert
        Assert.Contains(validationResults,
            v => v.ErrorMessage != null && v.ErrorMessage.Contains("Percentage complete must be between 0 and 100"));
    }

    [Fact]
    public void Description_TooLong_FailsValidation()
    {
        // Arrange
        var project = new Project
        {
            Title = "Valid Title",
            StatusId = 1,
            PercentageComplete = 50,
            Description = new string('A', 2001)
        };

        // Act
        var validationResults = ValidateModel(project);

        // Assert
        Assert.Contains(validationResults,
            v => v.ErrorMessage != null && v.ErrorMessage.Contains("Description cannot exceed 2000 characters"));
    }
}