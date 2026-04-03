using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace FreelanceAze_Backend.Persistence.Repositories;

public class WalletRepository(AppDbContext context) : RepositoryBase(context), IWalletRepository
{
    public async Task<List<WalletTransaction>> GetWalletTransactionsByUserIdAsync(string userId)
    {
        return await ActiveQuery<WalletTransaction>(asNoTracking: true)
            .Where(transaction => transaction.UserId == userId)
            .OrderByDescending(transaction => transaction.CreatedAt)
            .ToListAsync();
    }

    public Task<WalletTransaction?> GetWalletTransactionByIdAsync(Guid transactionId) =>
        ActiveQuery<WalletTransaction>()
            .FirstOrDefaultAsync(transaction => transaction.Id == transactionId);

    public Task AddWalletTransactionAsync(WalletTransaction transaction) => AddEntityAsync(transaction);

    public void UpdateWalletTransaction(WalletTransaction transaction) => UpdateEntity(transaction);

    public Task<WalletTopUpSession?> GetWalletTopUpSessionByIdAsync(Guid sessionId) =>
        ActiveQuery<WalletTopUpSession>()
            .Include(session => session.WalletTransaction)
            .FirstOrDefaultAsync(session => session.Id == sessionId);

    public Task<WalletTopUpSession?> GetWalletTopUpSessionByIdForUserAsync(Guid sessionId, string userId) =>
        ActiveQuery<WalletTopUpSession>(asNoTracking: true)
            .Include(session => session.WalletTransaction)
            .FirstOrDefaultAsync(session => session.Id == sessionId && session.UserId == userId);

    public Task<WalletTopUpSession?> GetWalletTopUpSessionByProviderReferenceAsync(string providerReference) =>
        ActiveQuery<WalletTopUpSession>()
            .Include(session => session.WalletTransaction)
            .FirstOrDefaultAsync(session => session.ProviderReference == providerReference);

    public Task AddWalletTopUpSessionAsync(WalletTopUpSession session) => AddEntityAsync(session);

    public void UpdateWalletTopUpSession(WalletTopUpSession session) => UpdateEntity(session);
}
