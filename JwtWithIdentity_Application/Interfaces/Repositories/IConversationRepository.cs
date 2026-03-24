using JwtWithIdentity_Domain.Entities;

namespace JwtWithIdentity_Application.Interfaces.Repositories;

public interface IConversationRepository
{
    Task<List<Conversation>> GetByUserIdAsync(string userId);
    Task<Conversation?> GetByIdForUserAsync(Guid conversationId, string userId);
    Task<Conversation?> GetForUpdateAsync(Guid conversationId, string userId);
    Task AddMessageAsync(ConversationMessage message);
    void Update(Conversation conversation);
}
