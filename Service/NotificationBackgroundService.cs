using CAPA.Interfaces;
using CAPA.Models;

namespace CAPA.Service
{
    // NotificationBackgroundService.cs (IHostedService)

    public class NotificationBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public NotificationBackgroundService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await CheckForOverdueActions();
                // Wait for 2 hours before checking again
                await Task.Delay(TimeSpan.FromHours(2), stoppingToken);
            }
        }

        private async Task CheckForOverdueActions()
        {
            // Use a service scope to get scoped services (like DbContext)
            using (var scope = _scopeFactory.CreateScope())
            {
                var actionService = scope.ServiceProvider.GetRequiredService<IActionService>();
                var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();

                // 1. Find Open/InProgress actions where DueDate < Now
                var overdueActions = await actionService.GetOverdueActionsAsync();

                foreach (var action in overdueActions)
                {
                    // 2. Mark as Overdue (optional: changes Status to ActionStatus.Overdue)
                    await actionService.MarkActionOverdueAsync(action.Id);

                    // 3. Notify the assigned user and their manager/lead
                    await notificationService.SendNotificationAsync(
                        action.AssignedToId,
                        "URGENT: Action Overdue",
                        $"Action ID {action.Id} is overdue. Please complete immediately.");

                    // 4. Escalation: Notify the Department Lead
                    await notificationService.SendEscalationAsync(
                        action.NonConformity.DepartmentId,
                        $"ESCALATED: Action {action.Id} is overdue.",
                        $"Action ID {action.Id} assigned to user {action.AssignedToId} is overdue. Please review and escalate as necessary.");
                }
            }
        }
    }
}
