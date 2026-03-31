using FreelanceAze_Backend.Domain.Entities;

namespace FreelanceAze_Backend.Application.Interfaces.Repositories;

public interface IVerificationRepository
{
    Task<AppUser?> GetUserByIdAsync(string userId);
    Task<AppUser?> GetUserForUpdateAsync(string userId);
    Task<VerificationTicket?> GetLatestTicketByUserIdAsync(string userId);
    Task<bool> HasPendingTicketAsync(string userId);
    Task AddTicketAsync(VerificationTicket ticket);
    Task<List<VerificationTicket>> GetTicketsAsync(string? search, string? status);
    Task<VerificationTicket?> GetTicketByIdAsync(Guid ticketId);
    Task<VerificationTicket?> GetTicketForUpdateAsync(Guid ticketId);
    void UpdateTicket(VerificationTicket ticket);
    void UpdateUser(AppUser user);
}
