using JwtWithIdentity_Application.Interfaces.Repositories;
using JwtWithIdentity_Domain.Entities;
using JwtWithIdentity_Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace JwtWithIdentity_Persistence.Repositories;

public class ConversationRepository : IConversationRepository
{
    private readonly AppDbContext _context;

    public ConversationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Conversation>> GetByUserIdAsync(string userId)
    {
        return await _context.Conversations
            .AsNoTracking()
            .Include(conversation => conversation.UserOne)
            .Include(conversation => conversation.UserTwo)
            .Include(conversation => conversation.Messages.Where(message => !message.IsDeleted))
                .ThenInclude(message => message.SenderUser)
            .Where(conversation =>
                !conversation.IsDeleted &&
                (conversation.UserOneId == userId || conversation.UserTwoId == userId))
            .ToListAsync();
    }

    public async Task<Conversation?> GetByIdForUserAsync(Guid conversationId, string userId)
    {
        return await _context.Conversations
            .AsNoTracking()
            .Include(conversation => conversation.UserOne)
            .Include(conversation => conversation.UserTwo)
            .Include(conversation => conversation.Messages.Where(message => !message.IsDeleted))
                .ThenInclude(message => message.SenderUser)
            .FirstOrDefaultAsync(conversation =>
                !conversation.IsDeleted &&
                conversation.Id == conversationId &&
                (conversation.UserOneId == userId || conversation.UserTwoId == userId));
    }

    public async Task<Conversation?> GetForUpdateAsync(Guid conversationId, string userId)
    {
        return await _context.Conversations
            .Include(conversation => conversation.UserOne)
            .Include(conversation => conversation.UserTwo)
            .Include(conversation => conversation.Messages.Where(message => !message.IsDeleted))
                .ThenInclude(message => message.SenderUser)
            .FirstOrDefaultAsync(conversation =>
                !conversation.IsDeleted &&
                conversation.Id == conversationId &&
                (conversation.UserOneId == userId || conversation.UserTwoId == userId));
    }

    public async Task AddMessageAsync(ConversationMessage message)
    {
        await _context.ConversationMessages.AddAsync(message);
    }

    public void Update(Conversation conversation)
    {
        _context.Conversations.Update(conversation);
    }
}
