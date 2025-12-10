namespace CAPA.Interfaces
{
    public interface INotificationService
    {
        // Send notification to a single user
        Task SendNotificationAsync(string recipientUserId, string subject, string body, NotificationType type = NotificationType.Email);

        // Send notification to all users in a specific role (e.g., all QA Managers)
        Task SendNotificationToRoleAsync(string roleName, string subject, string body, NotificationType type = NotificationType.Email);

        // Send a system-generated alert (e.g., escalation)
        Task SendEscalationAsync(int departmentId, string subject, string body);

        // Method to create an in-app notification record
        Task CreateInAppNotificationAsync(string recipientUserId, string message, string link);
    }

}


