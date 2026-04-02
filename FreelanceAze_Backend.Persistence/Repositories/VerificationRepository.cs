using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Domain.Enums;
using FreelanceAze_Backend.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace FreelanceAze_Backend.Persistence.Repositories;

public class VerificationRepository(AppDbContext context)
    : GenericWriteRepository<VerificationTicket>(context), IVerificationRepository
{
    public Task<AppUser?> GetUserByIdAsync(string userId) =>
        Query<AppUser>(asNoTracking: true)
            .FirstOrDefaultAsync(user => user.Id == userId);

    public Task<AppUser?> GetUserForUpdateAsync(string userId) =>
        Query<AppUser>()
            .FirstOrDefaultAsync(user => user.Id == userId);

    public Task<VerificationTicket?> GetLatestTicketByUserIdAsync(string userId) =>
        ActiveQuery(asNoTracking: true)
            .Where(ticket => ticket.UserId == userId)
            .OrderByDescending(ticket => ticket.CreatedAt)
            .FirstOrDefaultAsync();

    public Task<bool> HasPendingTicketAsync(string userId) =>
        ActiveQuery()
            .AnyAsync(ticket =>
            ticket.UserId == userId &&
            ticket.Status == VerificationTicketStatus.Pending);

    public async Task<List<VerificationTicket>> GetTicketsAsync(string? search, string? status)
    {
        IQueryable<VerificationTicket> query = TicketQuery(asNoTracking: true);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normalizedSearch = search.Trim().ToLowerInvariant();
            query = query.Where(ticket =>
                ticket.Subject.ToLower().Contains(normalizedSearch) ||
                ticket.Message.ToLower().Contains(normalizedSearch) ||
                ((ticket.User.Name + " " + ticket.User.Surname).Trim().ToLower()).Contains(normalizedSearch) ||
                (ticket.User.Email ?? string.Empty).ToLower().Contains(normalizedSearch));
        }

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "all", StringComparison.OrdinalIgnoreCase))
        {
            var normalizedStatus = status.Trim().ToLowerInvariant();
            query = query.Where(ticket => ticket.Status.ToString().ToLower() == normalizedStatus);
        }

        return await query
            .OrderByDescending(ticket => ticket.CreatedAt)
            .ToListAsync();
    }

    public Task<VerificationTicket?> GetTicketByIdAsync(Guid ticketId) =>
        TicketQuery(asNoTracking: true)
            .FirstOrDefaultAsync(ticket => ticket.Id == ticketId);

    public Task<VerificationTicket?> GetTicketForUpdateAsync(Guid ticketId) =>
        TicketQuery()
            .FirstOrDefaultAsync(ticket => ticket.Id == ticketId);

    public void UpdateUser(AppUser user) => UpdateEntity(user);

    private IQueryable<VerificationTicket> TicketQuery(bool asNoTracking = false) =>
        ActiveQuery(asNoTracking).Include(ticket => ticket.User);
}
