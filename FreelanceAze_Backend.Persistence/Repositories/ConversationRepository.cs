using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace FreelanceAze_Backend.Persistence.Repositories;

public class ConversationRepository(AppDbContext context)
    : GenericWriteRepository<Conversation>(context), IConversationRepository
{
    public Task<List<Conversation>> GetByUserIdAsync(string userId) =>
        ConversationQuery(asNoTracking: true)
            .Where(conversation =>
                (conversation.UserOneId == userId || conversation.UserTwoId == userId))
            .ToListAsync();

    public Task<Conversation?> GetByIdForUserAsync(Guid conversationId, string userId) =>
        ConversationQuery(asNoTracking: true)
            .FirstOrDefaultAsync(conversation =>
                conversation.Id == conversationId &&
                (conversation.UserOneId == userId || conversation.UserTwoId == userId));

    public Task<Conversation?> GetByParticipantPairAsync(string firstUserId, string secondUserId) =>
        ConversationQuery()
            .FirstOrDefaultAsync(conversation =>
                ((conversation.UserOneId == firstUserId && conversation.UserTwoId == secondUserId) ||
                 (conversation.UserOneId == secondUserId && conversation.UserTwoId == firstUserId)));

    public Task<Conversation?> GetForUpdateAsync(Guid conversationId, string userId) =>
        ConversationQuery()
            .FirstOrDefaultAsync(conversation =>
                conversation.Id == conversationId &&
                (conversation.UserOneId == userId || conversation.UserTwoId == userId));

    public Task AddMessageAsync(ConversationMessage message) => AddEntityAsync(message);

    private IQueryable<Conversation> ConversationQuery(bool asNoTracking = false) =>
        ActiveQuery(asNoTracking)
            .Include(conversation => conversation.UserOne)
                .ThenInclude(user => user.TalentProfile)
            .Include(conversation => conversation.UserTwo)
                .ThenInclude(user => user.TalentProfile)
            .Include(conversation => conversation.Messages.Where(message => !message.IsDeleted))
                .ThenInclude(message => message.SenderUser);
}
