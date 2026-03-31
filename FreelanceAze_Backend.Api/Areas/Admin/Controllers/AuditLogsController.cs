using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Audit;
using FreelanceAze_Backend.Application.Interfaces.Services.Audit;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceAze_Backend.Api.Areas.Admin.Controllers;

[Route("api/admin/audit-logs")]
public class AuditLogsController : AdminAreaControllerBase
{
    private readonly IAuditLogService _auditLogService;

    public AuditLogsController(IAuditLogService auditLogService)
    {
        _auditLogService = auditLogService;
    }

    [HttpGet]
    [AuditTrail("Audit log", "audit log siyahısının açılması", "Audit log siyahısı açıldı.")]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? search,
        [FromQuery] string? actorType,
        [FromQuery] string? category,
        [FromQuery] bool? isSuccessful,
        [FromQuery] int take = 200)
    {
        var result = await _auditLogService.GetLogsAsync(search, actorType, category, isSuccessful, take);
        return Ok(ApiResponse<List<AuditLogListItemDto>>.Succeed(result));
    }
}
