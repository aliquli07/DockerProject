using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using FreelanceAze_Backend.Application.Interfaces.Infrastructure;
using Microsoft.AspNetCore.Http;

namespace FreelanceAze_Backend.Infrastructure.Services.Workspace;

public class WorkspaceRealtimeNotifier : IWorkspaceRealtimeNotifier
{
    private readonly ConcurrentDictionary<string, ConcurrentDictionary<Guid, WorkspaceSocketConnection>> _connections = new();
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task HandleConnectionAsync(HttpContext context)
    {
        if (!context.WebSockets.IsWebSocketRequest)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            return;
        }

        var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }

        using var socket = await context.WebSockets.AcceptWebSocketAsync();
        var connectionId = Guid.NewGuid();
        var bucket = _connections.GetOrAdd(userId, _ => new ConcurrentDictionary<Guid, WorkspaceSocketConnection>());
        bucket[connectionId] = new WorkspaceSocketConnection(socket);

        try
        {
            await ReceiveLoopAsync(socket, context.RequestAborted);
        }
        finally
        {
            if (_connections.TryGetValue(userId, out var connections))
            {
                connections.TryRemove(connectionId, out _);

                if (connections.IsEmpty)
                {
                    _connections.TryRemove(userId, out _);
                }
            }

            if (socket.State is WebSocketState.Open or WebSocketState.CloseReceived)
            {
                await socket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closed", CancellationToken.None);
            }
        }
    }

    public async Task NotifyConversationUpdatedAsync(Guid conversationId, IEnumerable<string> userIds, CancellationToken cancellationToken = default)
    {
        var payload = JsonSerializer.Serialize(
            new WorkspaceRealtimeEnvelope("conversation.updated", conversationId),
            JsonOptions);

        var recipients = userIds
            .Where(userId => !string.IsNullOrWhiteSpace(userId))
            .Distinct(StringComparer.Ordinal)
            .ToList();

        foreach (var userId in recipients)
        {
            await SendToUserAsync(userId, payload, cancellationToken);
        }
    }

    private async Task SendToUserAsync(string userId, string payload, CancellationToken cancellationToken)
    {
        if (!_connections.TryGetValue(userId, out var connections) || connections.IsEmpty)
            return;

        var buffer = Encoding.UTF8.GetBytes(payload);
        var segment = new ArraySegment<byte>(buffer);
        var staleConnections = new List<Guid>();

        foreach (var entry in connections)
        {
            var connection = entry.Value;

            if (connection.Socket.State != WebSocketState.Open)
            {
                staleConnections.Add(entry.Key);
                continue;
            }

            await connection.SendLock.WaitAsync(cancellationToken);

            try
            {
                if (connection.Socket.State == WebSocketState.Open)
                {
                    await connection.Socket.SendAsync(segment, WebSocketMessageType.Text, true, cancellationToken);
                }
                else
                {
                    staleConnections.Add(entry.Key);
                }
            }
            catch
            {
                staleConnections.Add(entry.Key);
            }
            finally
            {
                connection.SendLock.Release();
            }
        }

        foreach (var connectionId in staleConnections)
        {
            connections.TryRemove(connectionId, out _);
        }
    }

    private static async Task ReceiveLoopAsync(WebSocket socket, CancellationToken cancellationToken)
    {
        var buffer = new byte[1024];

        while (!cancellationToken.IsCancellationRequested && socket.State == WebSocketState.Open)
        {
            var result = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), cancellationToken);

            if (result.MessageType == WebSocketMessageType.Close)
                break;
        }
    }

    private sealed class WorkspaceSocketConnection
    {
        public WorkspaceSocketConnection(WebSocket socket)
        {
            Socket = socket;
        }

        public WebSocket Socket { get; }
        public SemaphoreSlim SendLock { get; } = new(1, 1);
    }

    private sealed record WorkspaceRealtimeEnvelope(string Type, Guid ConversationId);
}
