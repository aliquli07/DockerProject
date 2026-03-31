using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Verification;
using FreelanceAze_Backend.Application.Interfaces.Services.Verification;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceAze_Backend.Api.Areas.User.Controllers;

[Route("api/verification")]
public class VerificationController : UserAreaControllerBase
{
    private readonly IVerificationService _verificationService;

    public VerificationController(IVerificationService verificationService)
    {
        _verificationService = verificationService;
    }

    [HttpGet("me")]
    [AuditTrail("Verifikasiya", "verification vəziyyətinin oxunması", "İstifadəçi verification vəziyyətinə baxdı.", FailureMessage = "Verification vəziyyətini oxumaq mümkün olmadı.", IncludeRequestData = false)]
    public async Task<IActionResult> GetOverview()
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _verificationService.GetOverviewAsync(userId);
        return Ok(ApiResponse<VerificationOverviewDto>.Succeed(result));
    }

    [HttpPost("tickets")]
    [AuditTrail("Verifikasiya", "verification bileti yaradılması", "Verification bileti göndərildi.", FailureMessage = "Verification biletini göndərmək mümkün olmadı.")]
    public async Task<IActionResult> CreateTicket([FromBody] CreateVerificationTicketRequestDto request)
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _verificationService.CreateTicketAsync(userId, request);
        return Ok(ApiResponse<VerificationOverviewDto>.Succeed(result, "Verification ticket submitted successfully."));
    }
}
