using System.Threading.Tasks;
namespace Copter.Services.Interfaces;

public interface ISendGridService
{
    Task SendTaskAssignmentEmailAsync(string toEmail, string recipientName, string taskTitle, string projectName);
    Task SendTaskCompletionEmailAsync(string toEmail, string recipientName, string taskTitle, string projectName);
    Task SendTaskDeletionEmailAsync(string toEmail, string recipientName, string taskTitle, string projectName);
    Task SendProjectAssignmentEmailAsync(string toEmail, string recipientName, string projectName);
}