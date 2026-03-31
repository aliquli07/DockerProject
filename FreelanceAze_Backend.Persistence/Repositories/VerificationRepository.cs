using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Domain.Enums;
using FreelanceAze_Backend.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace FreelanceAze_Backend.Persistence.Repositories;

public class VerificationRepository : IVerificationRepository
{
    private readonly AppDbContext _context;

    public VerificationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<AppUser?> GetUserByIdAsync(string userId)
    {
        return await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.Id == userId);
    }

    public async Task<AppUser?> GetUserForUpdateAsync(string userId)
    {
        return await _context.Users
            .FirstOrDefaultAsync(user => user.Id == userId);
    }

    public async Task<VerificationTicket?> GetLatestTicketByUserIdAsync(string userId)
    {
        return await _context.VerificationTickets
            .AsNoTracking()
            .Where(ticket => !ticket.IsDeleted && ticket.UserId == userId)
            .OrderByDescending(ticket => ticket.CreatedAt)
            .FirstOrDefaultAsync();
    }

    public async Task<bool> HasPendingTicketAsync(string userId)
    {
        return await _context.VerificationTickets.AnyAsync(ticket =>
            !ticket.IsDeleted &&
            ticket.UserId == userId &&
            ticket.Status == VerificationTicketStatus.Pending);
    }

    public async Task AddTicketAsync(VerificationTicket ticket)
    {
        await _context.VerificationTickets.AddAsync(ticket);
    }

    public async Task<List<VerificationTicket>> GetTicketsAsync(string? search, string? status)
    {
        var query = _context.VerificationTickets
            .AsNoTracking()
            .Include(ticket => ticket.User)
            .Where(ticket => !ticket.IsDeleted);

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

    public async Task<VerificationTicket?> GetTicketByIdAsync(Guid ticketId)
    {
        return await _context.VerificationTickets
            .AsNoTracking()
            .Include(ticket => ticket.User)
            .FirstOrDefaultAsync(ticket => !ticket.IsDeleted && ticket.Id == ticketId);
    }

    public async Task<VerificationTicket?> GetTicketForUpdateAsync(Guid ticketId)
    {
        return await _context.VerificationTickets
            .Include(ticket => ticket.User)
            .FirstOrDefaultAsync(ticket => !ticket.IsDeleted && ticket.Id == ticketId);
    }

    public void UpdateTicket(VerificationTicket ticket)
    {
        _context.VerificationTickets.Update(ticket);
    }

    public void UpdateUser(AppUser user)
    {
        _context.Users.Update(user);
    }
}
