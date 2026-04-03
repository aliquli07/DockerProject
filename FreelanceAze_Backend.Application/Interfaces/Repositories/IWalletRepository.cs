using FreelanceAze_Backend.Domain.Entities;

namespace FreelanceAze_Backend.Application.Interfaces.Repositories;

public interface IWalletRepository
{
    Task<List<WalletTransaction>> GetWalletTransactionsByUserIdAsync(string userId);
    Task<WalletTransaction?> GetWalletTransactionByIdAsync(Guid transactionId);
    Task AddWalletTransactionAsync(WalletTransaction transaction);
    void UpdateWalletTransaction(WalletTransaction transaction);
    Task<WalletTopUpSession?> GetWalletTopUpSessionByIdAsync(Guid sessionId);
    Task<WalletTopUpSession?> GetWalletTopUpSessionByIdForUserAsync(Guid sessionId, string userId);
    Task<WalletTopUpSession?> GetWalletTopUpSessionByProviderReferenceAsync(string providerReference);
    Task AddWalletTopUpSessionAsync(WalletTopUpSession session);
    void UpdateWalletTopUpSession(WalletTopUpSession session);
}
