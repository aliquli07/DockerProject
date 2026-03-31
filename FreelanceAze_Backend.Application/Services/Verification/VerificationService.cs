using FreelanceAze_Backend.Application.DTOs.Verification;
using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Application.Interfaces.Services.Verification;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Domain.Enums;

namespace FreelanceAze_Backend.Application.Services.Verification;

public class VerificationService : IVerificationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IVerificationRepository _verificationRepository;

    public VerificationService(IVerificationRepository verificationRepository, IUnitOfWork unitOfWork)
    {
        _verificationRepository = verificationRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<VerificationOverviewDto> GetOverviewAsync(string userId)
    {
        var user = await _verificationRepository.GetUserByIdAsync(userId);
        if (user is null)
            throw new KeyNotFoundException("User not found.");

        var latestTicket = await _verificationRepository.GetLatestTicketByUserIdAsync(userId);
        return MapOverview(user, latestTicket);
    }

    public async Task<VerificationOverviewDto> CreateTicketAsync(string userId, CreateVerificationTicketRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Subject))
            throw new InvalidOperationException("Verification ticket subject is required.");

        if (string.IsNullOrWhiteSpace(request.Message))
            throw new InvalidOperationException("Verification ticket message is required.");

        var user = await _verificationRepository.GetUserForUpdateAsync(userId);
        if (user is null)
            throw new KeyNotFoundException("User not found.");

        if (user.VerificationStatus == UserVerificationStatus.Verified)
            throw new InvalidOperationException("User is already verified.");

        if (await _verificationRepository.HasPendingTicketAsync(userId))
            throw new InvalidOperationException("A verification ticket is already pending review.");

        var ticket = new VerificationTicket
        {
            UserId = userId,
            Subject = request.Subject.Trim(),
            Message = request.Message.Trim(),
            PortfolioUrl = Normalize(request.PortfolioUrl),
            Status = VerificationTicketStatus.Pending
        };

        await _verificationRepository.AddTicketAsync(ticket);

        user.VerificationStatus = UserVerificationStatus.Pending;
        user.VerificationRequestedAt = DateTime.UtcNow;
        user.VerificationReviewedAt = null;
        user.VerificationNote = null;
        _verificationRepository.UpdateUser(user);

        await _unitOfWork.CommitAsync();

        return MapOverview(user, ticket);
    }

    public async Task<List<AdminVerificationTicketDto>> GetAdminTicketsAsync(string? search, string? status)
    {
        var tickets = await _verificationRepository.GetTicketsAsync(search, status);

        return tickets
            .OrderByDescending(ticket => ticket.CreatedAt)
            .Select(MapAdminTicket)
            .ToList();
    }

    public async Task<AdminVerificationTicketDto> ReviewTicketAsync(Guid ticketId, ReviewVerificationTicketRequestDto request)
    {
        var ticket = await _verificationRepository.GetTicketForUpdateAsync(ticketId);
        if (ticket is null)
            throw new KeyNotFoundException("Verification ticket not found.");

        var user = ticket.User;
        var normalizedStatus = (request.Status ?? string.Empty).Trim().ToLowerInvariant();

        if (normalizedStatus != "approved" && normalizedStatus != "rejected")
            throw new InvalidOperationException("Verification ticket status must be either approved or rejected.");

        ticket.Status = normalizedStatus == "approved"
            ? VerificationTicketStatus.Approved
            : VerificationTicketStatus.Rejected;
        ticket.AdminNote = Normalize(request.AdminNote);
        ticket.ReviewedAt = DateTime.UtcNow;
        _verificationRepository.UpdateTicket(ticket);

        user.VerificationStatus = normalizedStatus == "approved"
            ? UserVerificationStatus.Verified
            : UserVerificationStatus.Rejected;
        user.VerificationReviewedAt = ticket.ReviewedAt;
        user.VerificationNote = ticket.AdminNote;
        _verificationRepository.UpdateUser(user);

        await _unitOfWork.CommitAsync();

        return MapAdminTicket(ticket);
    }

    private static VerificationOverviewDto MapOverview(AppUser user, VerificationTicket? latestTicket)
    {
        var verificationStatus = user.VerificationStatus.ToString();

        return new VerificationOverviewDto
        {
            IsVerified = user.VerificationStatus == UserVerificationStatus.Verified,
            VerificationStatus = verificationStatus,
            CanSubmitTicket = user.VerificationStatus is UserVerificationStatus.Unverified or UserVerificationStatus.Rejected,
            VerificationNote = user.VerificationNote,
            LatestTicket = latestTicket is null ? null : MapTicket(latestTicket)
        };
    }

    private static VerificationTicketDto MapTicket(VerificationTicket ticket)
    {
        return new VerificationTicketDto
        {
            Id = ticket.Id,
            Subject = ticket.Subject,
            Message = ticket.Message,
            PortfolioUrl = ticket.PortfolioUrl,
            Status = ticket.Status.ToString(),
            CreatedAt = FormatDate(ticket.CreatedAt),
            ReviewedAt = ticket.ReviewedAt.HasValue ? FormatDate(ticket.ReviewedAt.Value) : null,
            AdminNote = ticket.AdminNote
        };
    }

    private static AdminVerificationTicketDto MapAdminTicket(VerificationTicket ticket)
    {
        var fullName = $"{ticket.User.Name} {ticket.User.Surname}".Trim();

        return new AdminVerificationTicketDto
        {
            Id = ticket.Id,
            UserId = ticket.UserId,
            FullName = string.IsNullOrWhiteSpace(fullName) ? ticket.User.UserName ?? ticket.User.Email ?? "User" : fullName,
            Email = ticket.User.Email ?? string.Empty,
            Subject = ticket.Subject,
            Message = ticket.Message,
            PortfolioUrl = ticket.PortfolioUrl,
            Status = ticket.Status.ToString(),
            CreatedAt = FormatDate(ticket.CreatedAt),
            ReviewedAt = ticket.ReviewedAt.HasValue ? FormatDate(ticket.ReviewedAt.Value) : null,
            AdminNote = ticket.AdminNote
        };
    }

    private static string FormatDate(DateTime dateTime)
    {
        return dateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm");
    }

    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
