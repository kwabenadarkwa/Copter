using System;
using System.Threading.Tasks;
using Copter.Models.Configuration;
using Copter.Services.Interfaces;
using Microsoft.Extensions.Options;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace Copter.Services;

public class SendGridService : ISendGridService
{
    private readonly SendGridClient _client;
    private readonly SendGridSettings _settings;

    public SendGridService(IOptions<SendGridSettings> settings)
    {
        _settings = settings.Value;
        _client = new SendGridClient(_settings.ApiKey);
    }

    public async Task SendTaskAssignmentEmailAsync(string toEmail, string recipientName, string taskTitle,
        string projectName)
    {
        try
        {
            var subject = $"Task Assigned: {taskTitle}";
            var plainTextContent =
                $"Hello {recipientName},\n\nYou have been assigned to task '{taskTitle}' in project '{projectName}'. The task is now In Progress.\n\nRegards,\nCopter Team";
            var htmlContent =
                $"<p>Hello {recipientName},</p><p>You have been assigned to task <strong>'{taskTitle}'</strong> in project <strong>'{projectName}'</strong>. The task is now <em>In Progress</em>.</p><p>Regards,<br>Copter Team</p>";

            await SendEmailAsync(toEmail, recipientName, subject, plainTextContent, htmlContent);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error sending assignment email: {ex.Message}");
        }
    }

    public async Task SendTaskCompletionEmailAsync(string toEmail, string recipientName, string taskTitle,
        string projectName)
    {
        try
        {
            var subject = $"Task Completed: {taskTitle}";
            var plainTextContent =
                $"Hello {recipientName},\n\nThe task '{taskTitle}' in project '{projectName}' has been marked as Completed.\n\nRegards,\nCopter Team";
            var htmlContent =
                $"<p>Hello {recipientName},</p><p>The task <strong>'{taskTitle}'</strong> in project <strong>'{projectName}'</strong> has been marked as <em>Completed</em>.</p><p>Regards,<br>Copter Team</p>";

            await SendEmailAsync(toEmail, recipientName, subject, plainTextContent, htmlContent);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error sending completion email: {ex.Message}");
        }
    }

    private async Task SendEmailAsync(string toEmail, string toName, string subject, string plainTextContent,
        string htmlContent)
    {
        var from = new EmailAddress(_settings.FromEmail, _settings.FromName);
        var to = new EmailAddress(toEmail, toName);
        var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);
        await _client.SendEmailAsync(msg);
    }
}