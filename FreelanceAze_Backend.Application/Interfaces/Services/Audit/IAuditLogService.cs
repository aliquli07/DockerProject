using FreelanceAze_Backend.Application.DTOs.Audit;

namespace FreelanceAze_Backend.Application.Interfaces.Services.Audit;

public interface IAuditLogService
{
    Task LogAsync(CreateAuditLogRequestDto request, CancellationToken cancellationToken = default);
    Task<List<AuditLogListItemDto>> GetLogsAsync(
        string? search,
        string? actorType,
        string? category,
        bool? isSuccessful,
        int take,
        CancellationToken cancellationToken = default);
}
