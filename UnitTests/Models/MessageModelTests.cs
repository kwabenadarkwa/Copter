namespace UnitTests.Models;

using System.ComponentModel.DataAnnotations;
using Copter.Models;

public class MessageModelValidationTests
{
    private ICollection<ValidationResult> ValidateModel(object model)
    {
        var validationResults = new List<ValidationResult>();
        var ctx = new ValidationContext(model, null, null);
        Validator.TryValidateObject(model, ctx, validationResults, true);
        return validationResults;
    }

    [Fact]
    public void Message_ValidData_PassesValidation()
    {
        // Arrange
        var message = new Message
        {
            MessageText = "Valid message text",
            SendDate = DateTime.Now,
            TaskId = 1
        };

        // Act
        var validationResults = ValidateModel(message);

        // Assert
        Assert.Empty(validationResults);
    }

    [Theory]
    [InlineData("", "Message text is required")]
    [InlineData("a", "Message text must be between 2 and 1000 characters")]
    public void MessageText_InvalidData_FailsValidation(string messageText, string expectedError)
    {
        // Arrange
        var message = new Message
        {
            MessageText = messageText,
            SendDate = DateTime.Now,
            TaskId = 1
        };

        // Act
        var validationResults = ValidateModel(message);

        // Assert
        Assert.Contains(validationResults,
            v => v.ErrorMessage != null && v.ErrorMessage.Contains(expectedError));
    }

    [Fact]
    public void TaskId_Required_FailsValidation()
    {
        // Arrange
        var message = new Message
        {
            MessageText = "Valid message text",
            SendDate = DateTime.Now,
            TaskId = 0
        };

        // Act
        var validationResults = ValidateModel(message);

        // Assert
        Assert.Contains(validationResults,
            v => v.ErrorMessage != null && v.ErrorMessage.Contains("Task ID is required"));
    }
}