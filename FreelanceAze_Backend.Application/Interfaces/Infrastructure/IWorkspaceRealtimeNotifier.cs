namespace FreelanceAze_Backend.Application.Interfaces.Infrastructure;

public interface IWorkspaceRealtimeNotifier
{
    Task NotifyConversationUpdatedAsync(Guid conversationId, IEnumerable<string> userIds, CancellationToken cancellationToken = default);
}
