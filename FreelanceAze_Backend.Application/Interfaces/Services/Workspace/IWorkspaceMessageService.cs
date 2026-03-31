using FreelanceAze_Backend.Application.DTOs.Workspace;

namespace FreelanceAze_Backend.Application.Interfaces.Services.Workspace;

public interface IWorkspaceMessageService
{
    Task<List<ConversationListItemDto>> GetConversationIndexAsync(string currentUserId, string? search, string? status);
    Task<List<ConversationMessageDto>> GetConversationThreadAsync(Guid conversationId, string currentUserId);
    Task<MarkConversationReadResponseDto> MarkConversationReadAsync(Guid conversationId, string currentUserId);
    Task<ConversationMessageDto> SendReplyAsync(Guid conversationId, string currentUserId, SendConversationMessageRequestDto request);
}
