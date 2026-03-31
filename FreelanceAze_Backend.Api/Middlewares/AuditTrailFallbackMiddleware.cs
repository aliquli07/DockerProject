using System.Security.Claims;
using FreelanceAze_Backend.Application.DTOs.Audit;
using FreelanceAze_Backend.Application.Interfaces.Services.Audit;

namespace FreelanceAze_Backend.Api.Middlewares;

public class AuditTrailFallbackMiddleware
{
    private readonly RequestDelegate _next;

    public AuditTrailFallbackMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IAuditLogService auditLogService)
    {
        var startedAt = DateTime.UtcNow;

        await _next(context);

        if (context.Items.ContainsKey("AuditTrailLogged"))
            return;

        if (!context.Request.Path.StartsWithSegments("/api") &&
            !context.Request.Path.StartsWithSegments("/ws/chat"))
            return;

        var statusCode = context.Response.StatusCode == 0
            ? StatusCodes.Status200OK
            : context.Response.StatusCode;

        var isSuccessful = statusCode is >= 200 and < 400;
        var requestPath = context.Request.Path.Value ?? string.Empty;

        var message = statusCode switch
        {
            StatusCodes.Status401Unauthorized => "İcazəsiz giriş cəhdi qeydə alındı.",
            StatusCodes.Status403Forbidden => "Səlahiyyətsiz sorğu qeydə alındı.",
            StatusCodes.Status404NotFound => "Sorğu edilən endpoint tapılmadı.",
            >= 500 => "Sistem səviyyəsində xəta qeydə alındı.",
            _ when requestPath.StartsWith("/ws/chat", StringComparison.OrdinalIgnoreCase) => "Realtime chat bağlantısı üzrə sorğu tamamlandı.",
            _ when isSuccessful => "API sorğusu tamamlandı.",
            _ => "API sorğusu uğursuz oldu."
        };

        var auditRequest = new CreateAuditLogRequestDto
        {
            UserId = context.User.FindFirstValue(ClaimTypes.NameIdentifier),
            ActorType = ResolveActorType(context.User),
            ActorName = context.User.FindFirst("fullName")?.Value
                        ?? context.User.FindFirstValue(ClaimTypes.Name)
                        ?? "Anonim istifadəçi",
            ActorEmail = context.User.FindFirstValue(ClaimTypes.Email),
            ActorRoles = ResolveRoles(context.User),
            Category = requestPath.StartsWith("/ws/chat", StringComparison.OrdinalIgnoreCase) ? "Realtime" : "Fallback",
            ActionName = $"{context.Request.Method} {requestPath}",
            MessageAz = message,
            DetailsJson = $$"""
                            {
                              "sorguYolu": "{{requestPath}}",
                              "queryString": "{{context.Request.QueryString.Value}}",
                              "traceId": "{{context.TraceIdentifier}}"
                            }
                            """,
            HttpMethod = context.Request.Method,
            Path = requestPath,
            QueryString = context.Request.QueryString.HasValue ? context.Request.QueryString.Value : null,
            IpAddress = context.Connection.RemoteIpAddress?.ToString(),
            UserAgent = context.Request.Headers.UserAgent.ToString(),
            TraceId = context.TraceIdentifier,
            Source = requestPath.StartsWith("/ws/chat", StringComparison.OrdinalIgnoreCase) ? "WebSocket" : "HTTP",
            StatusCode = statusCode,
            IsSuccessful = isSuccessful,
            OccurredAt = startedAt
        };

        try
        {
            await auditLogService.LogAsync(auditRequest, context.RequestAborted);
        }
        catch
        {
            // Fallback audit xətası əsas request axınını dayandırmamalıdır.
        }
    }

    private static string ResolveActorType(ClaimsPrincipal user)
    {
        if (user?.Identity?.IsAuthenticated != true)
            return "Anonim";

        if (user.IsInRole("Admin"))
            return "Admin";

        return "İstifadəçi";
    }

    private static string? ResolveRoles(ClaimsPrincipal user)
    {
        var roles = user.FindAll(ClaimTypes.Role)
            .Select(claim => claim.Value)
            .Where(role => !string.IsNullOrWhiteSpace(role))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        return roles.Count == 0 ? null : string.Join(", ", roles);
    }
}
