using JwtWithIdentity_Application.Common.Responses;
using JwtWithIdentity_Application.DTOs.Verification;
using JwtWithIdentity_Application.Interfaces.Services.Verification;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtWithIdentity_Api.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/admin/verification-tickets")]
public class VerificationTicketsController : ControllerBase
{
    private readonly IVerificationService _verificationService;

    public VerificationTicketsController(IVerificationService verificationService)
    {
        _verificationService = verificationService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] string? status)
    {
        var result = await _verificationService.GetAdminTicketsAsync(search, status);
        return Ok(ApiResponse<List<AdminVerificationTicketDto>>.Succeed(result));
    }

    [HttpPatch("{ticketId:guid}")]
    public async Task<IActionResult> Review(Guid ticketId, [FromBody] ReviewVerificationTicketRequestDto request)
    {
        var result = await _verificationService.ReviewTicketAsync(ticketId, request);
        return Ok(ApiResponse<AdminVerificationTicketDto>.Succeed(result, "Verification ticket reviewed successfully."));
    }
}
