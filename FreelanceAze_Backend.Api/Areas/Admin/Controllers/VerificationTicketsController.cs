using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Verification;
using FreelanceAze_Backend.Application.Interfaces.Services.Verification;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceAze_Backend.Api.Areas.Admin.Controllers;

[Route("api/admin/verification-tickets")]
public class VerificationTicketsController : AdminAreaControllerBase
{
    private readonly IVerificationService _verificationService;

    public VerificationTicketsController(IVerificationService verificationService)
    {
        _verificationService = verificationService;
    }

    [HttpGet]
    [AuditTrail("Admin / Verifikasiya", "verification biletlərinin açılması", "Verification biletləri açıldı.", FailureMessage = "Verification biletlərini açmaq mümkün olmadı.")]
    public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] string? status)
    {
        var result = await _verificationService.GetAdminTicketsAsync(search, status);
        return Ok(ApiResponse<List<AdminVerificationTicketDto>>.Succeed(result));
    }

    [HttpPatch("{ticketId:guid}")]
    [AuditTrail("Admin / Verifikasiya", "verification biletinə baxılması", "Verification bileti üzrə qərar verildi.", FailureMessage = "Verification biletini cavablandırmaq mümkün olmadı.")]
    public async Task<IActionResult> Review(Guid ticketId, [FromBody] ReviewVerificationTicketRequestDto request)
    {
        var result = await _verificationService.ReviewTicketAsync(ticketId, request);
        return Ok(ApiResponse<AdminVerificationTicketDto>.Succeed(result, "Verification ticket reviewed successfully."));
    }
}
