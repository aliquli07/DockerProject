namespace FreelanceAze_Backend.Application.Interfaces.Infrastructure;

public interface IWorkspaceNotificationRealtimeNotifier
{
    Task NotifyNotificationsChangedAsync(string userId, CancellationToken cancellationToken = default);
}
