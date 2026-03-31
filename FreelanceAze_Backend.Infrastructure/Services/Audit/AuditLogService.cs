using FreelanceAze_Backend.Application.DTOs.Audit;
using FreelanceAze_Backend.Application.Interfaces.Services.Audit;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace FreelanceAze_Backend.Infrastructure.Services.Audit;

public class AuditLogService : IAuditLogService
{
    private readonly AppDbContext _context;

    public AuditLogService(AppDbContext context)
    {
        _context = context;
    }

    public async Task LogAsync(CreateAuditLogRequestDto request, CancellationToken cancellationToken = default)
    {
        var entity = new AuditLog
        {
            UserId = request.UserId,
            ActorType = string.IsNullOrWhiteSpace(request.ActorType) ? "Anonim" : request.ActorType,
            ActorName = request.ActorName,
            ActorEmail = request.ActorEmail,
            ActorRoles = request.ActorRoles,
            Category = request.Category,
            ActionName = request.ActionName,
            MessageAz = request.MessageAz,
            DetailsJson = request.DetailsJson,
            HttpMethod = request.HttpMethod,
            Path = request.Path,
            QueryString = request.QueryString,
            IpAddress = request.IpAddress,
            UserAgent = request.UserAgent,
            TraceId = request.TraceId,
            Source = request.Source ?? "HTTP",
            StatusCode = request.StatusCode,
            IsSuccessful = request.IsSuccessful,
            OccurredAt = request.OccurredAt == default ? DateTime.UtcNow : request.OccurredAt
        };

        await _context.AuditLogs.AddAsync(entity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<AuditLogListItemDto>> GetLogsAsync(
        string? search,
        string? actorType,
        string? category,
        bool? isSuccessful,
        int take,
        CancellationToken cancellationToken = default)
    {
        take = Math.Clamp(take, 1, 500);

        var query = _context.AuditLogs
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normalizedSearch = search.Trim();
            query = query.Where(log =>
                (log.MessageAz != null && log.MessageAz.Contains(normalizedSearch)) ||
                (log.ActionName != null && log.ActionName.Contains(normalizedSearch)) ||
                (log.ActorName != null && log.ActorName.Contains(normalizedSearch)) ||
                (log.ActorEmail != null && log.ActorEmail.Contains(normalizedSearch)) ||
                (log.Path != null && log.Path.Contains(normalizedSearch)));
        }

        if (!string.IsNullOrWhiteSpace(actorType))
        {
            var normalizedActorType = actorType.Trim();
            query = query.Where(log => log.ActorType == normalizedActorType);
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            var normalizedCategory = category.Trim();
            query = query.Where(log => log.Category == normalizedCategory);
        }

        if (isSuccessful.HasValue)
        {
            query = query.Where(log => log.IsSuccessful == isSuccessful.Value);
        }

        return await query
            .OrderByDescending(log => log.OccurredAt)
            .Take(take)
            .Select(log => new AuditLogListItemDto
            {
                Id = log.Id,
                UserId = log.UserId,
                ActorType = log.ActorType,
                ActorName = log.ActorName,
                ActorEmail = log.ActorEmail,
                ActorRoles = log.ActorRoles,
                Category = log.Category,
                ActionName = log.ActionName,
                MessageAz = log.MessageAz,
                DetailsJson = log.DetailsJson,
                HttpMethod = log.HttpMethod,
                Path = log.Path,
                QueryString = log.QueryString,
                IpAddress = log.IpAddress,
                UserAgent = log.UserAgent,
                TraceId = log.TraceId,
                Source = log.Source,
                StatusCode = log.StatusCode,
                IsSuccessful = log.IsSuccessful,
                OccurredAt = log.OccurredAt
            })
            .ToListAsync(cancellationToken);
    }
}
