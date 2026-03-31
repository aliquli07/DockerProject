using FreelanceAze_Backend.Application.Interfaces.Infrastructure;
using Microsoft.AspNetCore.SignalR;

namespace FreelanceAze_Backend.Infrastructure.Services.Workspace;

public class WorkspaceNotificationRealtimeNotifier : IWorkspaceNotificationRealtimeNotifier
{
    private readonly IHubContext<WorkspaceNotificationHub> _hubContext;

    public WorkspaceNotificationRealtimeNotifier(IHubContext<WorkspaceNotificationHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public Task NotifyNotificationsChangedAsync(string userId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Task.CompletedTask;
        }

        return _hubContext.Clients
            .Group(WorkspaceNotificationHub.BuildUserGroupName(userId))
            .SendAsync(
                WorkspaceNotificationHub.NotificationsChangedEvent,
                new
                {
                    Type = WorkspaceNotificationHub.NotificationsChangedEvent,
                    UserId = userId,
                    SentAt = DateTime.UtcNow
                },
                cancellationToken);
    }
}
