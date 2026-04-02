using FreelanceAze_Backend.Domain.Entities;

namespace FreelanceAze_Backend.Application.Interfaces.Repositories;

public interface IVerificationRepository : IGenericWriteRepository<VerificationTicket>
{
    Task<AppUser?> GetUserByIdAsync(string userId);
    Task<AppUser?> GetUserForUpdateAsync(string userId);
    Task<VerificationTicket?> GetLatestTicketByUserIdAsync(string userId);
    Task<bool> HasPendingTicketAsync(string userId);
    Task<List<VerificationTicket>> GetTicketsAsync(string? search, string? status);
    Task<VerificationTicket?> GetTicketByIdAsync(Guid ticketId);
    Task<VerificationTicket?> GetTicketForUpdateAsync(Guid ticketId);
    void UpdateUser(AppUser user);
}
