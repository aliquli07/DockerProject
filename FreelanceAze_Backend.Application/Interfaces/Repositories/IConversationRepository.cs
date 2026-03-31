using FreelanceAze_Backend.Domain.Entities;

namespace FreelanceAze_Backend.Application.Interfaces.Repositories;

public interface IConversationRepository
{
    Task<List<Conversation>> GetByUserIdAsync(string userId);
    Task<Conversation?> GetByIdForUserAsync(Guid conversationId, string userId);
    Task<Conversation?> GetByParticipantPairAsync(string firstUserId, string secondUserId);
    Task<Conversation?> GetForUpdateAsync(Guid conversationId, string userId);
    Task AddAsync(Conversation conversation);
    Task AddMessageAsync(ConversationMessage message);
    void Update(Conversation conversation);
}
