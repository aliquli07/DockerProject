using JwtWithIdentity_Application.DTOs.Verification;

namespace JwtWithIdentity_Application.Interfaces.Services.Verification;

public interface IVerificationService
{
    Task<VerificationOverviewDto> GetOverviewAsync(string userId);
    Task<VerificationOverviewDto> CreateTicketAsync(string userId, CreateVerificationTicketRequestDto request);
    Task<List<AdminVerificationTicketDto>> GetAdminTicketsAsync(string? search, string? status);
    Task<AdminVerificationTicketDto> ReviewTicketAsync(Guid ticketId, ReviewVerificationTicketRequestDto request);
}
