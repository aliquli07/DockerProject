using FreelanceAze_Backend.Application.DTOs.Workspace;
using FreelanceAze_Backend.Application.Interfaces.Infrastructure;
using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Application.Interfaces.Services.Workspace;
using FreelanceAze_Backend.Domain.Entities;

namespace FreelanceAze_Backend.Application.Services.Workspace;

public class WorkspaceMessageService : IWorkspaceMessageService
{
    private readonly IConversationRepository _conversationRepository;
    private readonly IWorkspaceRealtimeNotifier _workspaceRealtimeNotifier;
    private readonly IUnitOfWork _unitOfWork;

    public WorkspaceMessageService(
        IConversationRepository conversationRepository,
        IUnitOfWork unitOfWork,
        IWorkspaceRealtimeNotifier workspaceRealtimeNotifier)
    {
        _conversationRepository = conversationRepository;
        _unitOfWork = unitOfWork;
        _workspaceRealtimeNotifier = workspaceRealtimeNotifier;
    }

    public async Task<List<ConversationListItemDto>> GetConversationIndexAsync(string currentUserId, string? search, string? status)
    {
        var conversations = await _conversationRepository.GetByUserIdAsync(currentUserId);

        var items = conversations
            .Select(conversation => MapConversationListItem(conversation, currentUserId))
            .OrderByDescending(item => item.UpdatedAt)
            .ToList();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normalizedSearch = search.Trim().ToLowerInvariant();
            items = items
                .Where(item =>
                    item.Title.ToLowerInvariant().Contains(normalizedSearch) ||
                    item.Participant.ToLowerInvariant().Contains(normalizedSearch) ||
                    item.LastMessage.ToLowerInvariant().Contains(normalizedSearch))
                .ToList();
        }

        var normalizedStatus = (status ?? "all").Trim().ToLowerInvariant();
        if (normalizedStatus == "unread")
        {
            items = items.Where(item => item.UnreadCount > 0).ToList();
        }
        else if (normalizedStatus != "all")
        {
            items = items.Where(item => item.Status == normalizedStatus).ToList();
        }

        return items;
    }

    public async Task<List<ConversationMessageDto>> GetConversationThreadAsync(Guid conversationId, string currentUserId)
    {
        var conversation = await _conversationRepository.GetByIdForUserAsync(conversationId, currentUserId);
        if (conversation is null)
            throw new KeyNotFoundException("Conversation not found.");

        var lastReadAt = GetLastReadAt(conversation, currentUserId);

        return conversation.Messages
            .Where(message => !message.IsDeleted)
            .OrderBy(message => message.CreatedAt)
            .Select(message => MapConversationMessage(message, currentUserId, lastReadAt))
            .ToList();
    }

    public async Task<MarkConversationReadResponseDto> MarkConversationReadAsync(Guid conversationId, string currentUserId)
    {
        var conversation = await _conversationRepository.GetForUpdateAsync(conversationId, currentUserId);
        if (conversation is null)
            throw new KeyNotFoundException("Conversation not found.");

        SetLastReadAt(conversation, currentUserId, DateTime.UtcNow);
        _conversationRepository.Update(conversation);
        await _unitOfWork.CommitAsync();

        await _workspaceRealtimeNotifier.NotifyConversationUpdatedAsync(
            conversation.Id,
            new[] { conversation.UserOneId, conversation.UserTwoId });

        return new MarkConversationReadResponseDto
        {
            Id = conversationId,
            UnreadCount = 0
        };
    }

    public async Task<ConversationMessageDto> SendReplyAsync(Guid conversationId, string currentUserId, SendConversationMessageRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Text))
            throw new InvalidOperationException("Message text is required.");

        var conversation = await _conversationRepository.GetForUpdateAsync(conversationId, currentUserId);
        if (conversation is null)
            throw new KeyNotFoundException("Conversation not found.");

        var message = new ConversationMessage
        {
            ConversationId = conversation.Id,
            SenderUserId = currentUserId,
            Text = request.Text.Trim()
        };

        await _conversationRepository.AddMessageAsync(message);
        SetLastReadAt(conversation, currentUserId, DateTime.UtcNow);
        _conversationRepository.Update(conversation);
        await _unitOfWork.CommitAsync();

        await _workspaceRealtimeNotifier.NotifyConversationUpdatedAsync(
            conversation.Id,
            new[] { conversation.UserOneId, conversation.UserTwoId });

        var sender = GetSender(conversation, currentUserId);

        return new ConversationMessageDto
        {
            Id = message.Id,
            Sender = GetDisplayName(sender),
            Direction = "outbound",
            Text = message.Text,
            SentAt = FormatDate(message.CreatedAt),
            IsRead = true
        };
    }

    private static ConversationListItemDto MapConversationListItem(Conversation conversation, string currentUserId)
    {
        var otherUser = GetOtherUser(conversation, currentUserId);
        var lastReadAt = GetLastReadAt(conversation, currentUserId);
        var messages = conversation.Messages
            .Where(message => !message.IsDeleted)
            .OrderBy(message => message.CreatedAt)
            .ToList();
        var lastMessage = messages.LastOrDefault();

        return new ConversationListItemDto
        {
            Id = conversation.Id,
            Title = string.IsNullOrWhiteSpace(conversation.Title)
                ? $"Conversation with {GetDisplayName(otherUser)}"
                : conversation.Title,
            Participant = GetDisplayName(otherUser),
            AvatarUrl = ResolveAvatarUrl(otherUser),
            Role = "user",
            UnreadCount = messages.Count(message => IsUnread(message, currentUserId, lastReadAt)),
            LastMessage = lastMessage?.Text ?? string.Empty,
            UpdatedAt = FormatDate(lastMessage?.CreatedAt ?? conversation.UpdatedAt ?? conversation.CreatedAt),
            Status = (conversation.Status ?? "Active").Trim().ToLowerInvariant()
        };
    }

    private static ConversationMessageDto MapConversationMessage(
        ConversationMessage message,
        string currentUserId,
        DateTime? lastReadAt)
    {
        return new ConversationMessageDto
        {
            Id = message.Id,
            Sender = GetDisplayName(message.SenderUser),
            Direction = message.SenderUserId == currentUserId ? "outbound" : "inbound",
            Text = message.Text,
            SentAt = FormatDate(message.CreatedAt),
            IsRead = message.SenderUserId == currentUserId || !IsUnread(message, currentUserId, lastReadAt)
        };
    }

    private static AppUser GetOtherUser(Conversation conversation, string currentUserId)
    {
        return conversation.UserOneId == currentUserId ? conversation.UserTwo : conversation.UserOne;
    }

    private static AppUser GetSender(Conversation conversation, string currentUserId)
    {
        return conversation.UserOneId == currentUserId ? conversation.UserOne : conversation.UserTwo;
    }

    private static DateTime? GetLastReadAt(Conversation conversation, string currentUserId)
    {
        return conversation.UserOneId == currentUserId
            ? conversation.UserOneLastReadAt
            : conversation.UserTwoLastReadAt;
    }

    private static void SetLastReadAt(Conversation conversation, string currentUserId, DateTime value)
    {
        if (conversation.UserOneId == currentUserId)
        {
            conversation.UserOneLastReadAt = value;
        }
        else
        {
            conversation.UserTwoLastReadAt = value;
        }
    }

    private static bool IsUnread(ConversationMessage message, string currentUserId, DateTime? lastReadAt)
    {
        if (message.SenderUserId == currentUserId)
            return false;

        if (!lastReadAt.HasValue)
            return true;

        return message.CreatedAt > lastReadAt.Value;
    }

    private static string GetDisplayName(AppUser user)
    {
        var fullName = $"{user.Name} {user.Surname}".Trim();

        if (!string.IsNullOrWhiteSpace(fullName))
            return fullName;

        return user.UserName ?? user.Email ?? "User";
    }

    private static string ResolveAvatarUrl(AppUser user)
    {
        if (!string.IsNullOrWhiteSpace(user.AvatarUrl))
            return user.AvatarUrl.Trim();

        if (!string.IsNullOrWhiteSpace(user.TalentProfile?.ImageUrl))
            return user.TalentProfile.ImageUrl.Trim();

        return string.Empty;
    }

    private static string FormatDate(DateTime value)
    {
        return value.ToLocalTime().ToString("yyyy-MM-dd HH:mm");
    }
}
