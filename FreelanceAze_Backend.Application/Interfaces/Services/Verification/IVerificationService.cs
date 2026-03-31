using FreelanceAze_Backend.Application.DTOs.Verification;

namespace FreelanceAze_Backend.Application.Interfaces.Services.Verification;

public interface IVerificationService
{
    Task<VerificationOverviewDto> GetOverviewAsync(string userId);
    Task<VerificationOverviewDto> CreateTicketAsync(string userId, CreateVerificationTicketRequestDto request);
    Task<List<AdminVerificationTicketDto>> GetAdminTicketsAsync(string? search, string? status);
    Task<AdminVerificationTicketDto> ReviewTicketAsync(Guid ticketId, ReviewVerificationTicketRequestDto request);
}
