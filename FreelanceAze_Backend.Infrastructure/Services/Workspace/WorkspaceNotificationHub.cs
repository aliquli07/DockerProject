using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace FreelanceAze_Backend.Infrastructure.Services.Workspace;

[Authorize]
public class WorkspaceNotificationHub : Hub
{
    public const string NotificationsChangedEvent = "notifications.changed";

    public override async Task OnConnectedAsync()
    {
        var userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!string.IsNullOrWhiteSpace(userId))
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, BuildUserGroupName(userId));
        }

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!string.IsNullOrWhiteSpace(userId))
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, BuildUserGroupName(userId));
        }

        await base.OnDisconnectedAsync(exception);
    }

    public static string BuildUserGroupName(string userId)
    {
        return $"workspace-user:{userId}";
    }
}
