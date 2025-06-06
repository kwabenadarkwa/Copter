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

            var htmlContent = $@"
            <html>
            <head>
                <style>
                    body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; max-width: 600px; margin: 0 auto; padding: 20px; }}
                    .header {{ background-color: #f39c12; padding: 20px; border-radius: 5px 5px 0 0; text-align: center; color: white; }}
                    .content {{ background-color: #f9f9f9; padding: 20px; border-radius: 0 0 5px 5px; border: 1px solid #ddd; }}
                    .footer {{ margin-top: 20px; font-size: 12px; color: #777; text-align: center; }}
                    .task-info {{ background-color: #fff; padding: 15px; border-left: 4px solid #f39c12; margin: 15px 0; }}
                    .emoji-large {{ font-size: 24px; margin-right: 10px; }}
                </style>
            </head>
            <body>
                <div class='header'>
                    <h2>🚁 New Task Assignment 🚁</h2>
                </div>
                <div class='content'>
                    <p>Hello {recipientName},</p>
                    <p>You have been assigned to a new task in Copter:</p>
                    <div class='task-info'>
                        <p><strong>Task:</strong> {taskTitle}</p>
                        <p><strong>Project:</strong> {projectName}</p>
                        <p><strong>Status:</strong> <span style='color: #f39c12; font-weight: bold;'>In Progress</span> ⏳</p>
                    </div>
                    <p>Please log in to your Copter dashboard to view details and begin working on this task.</p>
                    <p>Thank you for your commitment to the project!</p>
                </div>
                <div class='footer'>
                    <p>This is an automated message from the Copter Project Management System. Please do not reply to this email.</p>
                    <p>© {DateTime.Now.Year} Copter Team</p>
                </div>
            </body>
            </html>";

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

            var htmlContent = $@"
            <html>
            <head>
                <style>
                    body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; max-width: 600px; margin: 0 auto; padding: 20px; }}
                    .header {{ background-color: #27ae60; padding: 20px; border-radius: 5px 5px 0 0; text-align: center; color: white; }}
                    .content {{ background-color: #f9f9f9; padding: 20px; border-radius: 0 0 5px 5px; border: 1px solid #ddd; }}
                    .footer {{ margin-top: 20px; font-size: 12px; color: #777; text-align: center; }}
                    .task-info {{ background-color: #fff; padding: 15px; border-left: 4px solid #27ae60; margin: 15px 0; }}
                    .emoji-large {{ font-size: 24px; margin-right: 10px; }}
                    .celebration {{ text-align: center; margin: 20px 0; font-size: 24px; }}
                </style>
            </head>
            <body>
                <div class='header'>
                    <h2>🚁 Task Completed 🚁</h2>
                </div>
                <div class='content'>
                    <p>Hello {recipientName},</p>
                    <p>Great news! The following task has been completed:</p>
                    <div class='task-info'>
                        <p><strong>Task:</strong> {taskTitle}</p>
                        <p><strong>Project:</strong> {projectName}</p>
                        <p><strong>Status:</strong> <span style='color: #27ae60; font-weight: bold;'>Completed</span> ✅</p>
                    </div>
                    <div class='celebration'>
                        🎉 🎊 🏆 🎯 
                    </div>
                    <p>Thank you for your hard work and dedication to the project!</p>
                </div>
                <div class='footer'>
                    <p>This is an automated message from the Copter Project Management System. Please do not reply to this email.</p>
                    <p>© {DateTime.Now.Year} Copter Team</p>
                </div>
            </body>
            </html>";

            await SendEmailAsync(toEmail, recipientName, subject, plainTextContent, htmlContent);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error sending completion email: {ex.Message}");
        }
    }

    public async Task SendTaskDeletionEmailAsync(string toEmail, string recipientName, string taskTitle,
        string projectName)
    {
        try
        {
            var subject = $"Task Deleted: {taskTitle}";
            var plainTextContent =
                $"Hello {recipientName},\n\nThe task '{taskTitle}' in project '{projectName}' has been deleted.\n\nRegards,\nCopter Team";

            var htmlContent = $@"
            <html>
            <head>
                <style>
                    body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; max-width: 600px; margin: 0 auto; padding: 20px; }}
                    .header {{ background-color: #e74c3c; padding: 20px; border-radius: 5px 5px 0 0; text-align: center; color: white; }}
                    .content {{ background-color: #f9f9f9; padding: 20px; border-radius: 0 0 5px 5px; border: 1px solid #ddd; }}
                    .footer {{ margin-top: 20px; font-size: 12px; color: #777; text-align: center; }}
                    .task-info {{ background-color: #fff; padding: 15px; border-left: 4px solid #e74c3c; margin: 15px 0; }}
                    .emoji-large {{ font-size: 24px; margin-right: 10px; }}
                </style>
            </head>
            <body>
                <div class='header'>
                    <h2>🚁 Task Deleted 🚁</h2>
                </div>
                <div class='content'>
                    <p>Hello {recipientName},</p>
                    <p>This is a notification that the following task has been deleted:</p>
                    <div class='task-info'>
                        <p><strong>Task:</strong> {taskTitle}</p>
                        <p><strong>Project:</strong> {projectName}</p>
                    </div>
                    <p>If you believe this was done in error, please contact your project manager.</p>
                </div>
                <div class='footer'>
                    <p>This is an automated message from the Copter Project Management System. Please do not reply to this email.</p>
                    <p>© {DateTime.Now.Year} Copter Team</p>
                </div>
            </body>
            </html>";

            await SendEmailAsync(toEmail, recipientName, subject, plainTextContent, htmlContent);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error sending deletion email: {ex.Message}");
        }
    }

    public async Task SendProjectAssignmentEmailAsync(string toEmail, string recipientName, string projectName)
    {
        try
        {
            var subject = $"Project Assignment: {projectName}";
            var plainTextContent =
                $"Hello {recipientName},\n\nYou have been assigned to project '{projectName}'. Please log in to your Copter dashboard to view details and begin working on tasks within this project.\n\nRegards,\nCopter Team";

            var htmlContent = $@"
            <html>
            <head>
                <style>
                    body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; max-width: 600px; margin: 0 auto; padding: 20px; }}
                    .header {{ background-color: #3498db; padding: 20px; border-radius: 5px 5px 0 0; text-align: center; color: white; }}
                    .content {{ background-color: #f9f9f9; padding: 20px; border-radius: 0 0 5px 5px; border: 1px solid #ddd; }}
                    .footer {{ margin-top: 20px; font-size: 12px; color: #777; text-align: center; }}
                    .project-info {{ background-color: #fff; padding: 15px; border-left: 4px solid #3498db; margin: 15px 0; }}
                    .emoji-large {{ font-size: 24px; margin-right: 10px; }}
                </style>
            </head>
            <body>
                <div class='header'>
                    <h2>🚁 New Project Assignment 🚁</h2>
                </div>
                <div class='content'>
                    <p>Hello {recipientName},</p>
                    <p>We're excited to inform you that you have been assigned to a new project in Copter:</p>
                    <div class='project-info'>
                        <p><strong>Project:</strong> {projectName}</p>
                    </div>
                    <p>Please log in to your Copter dashboard to view project details and begin working on assigned tasks.</p>
                    <p>Thank you for your commitment and contribution to the team!</p>
                </div>
                <div class='footer'>
                    <p>This is an automated message from the Copter Project Management System. Please do not reply to this email.</p>
                    <p>© {DateTime.Now.Year} Copter Team</p>
                </div>
            </body>
            </html>";

            await SendEmailAsync(toEmail, recipientName, subject, plainTextContent, htmlContent);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error sending project assignment email: {ex.Message}");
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