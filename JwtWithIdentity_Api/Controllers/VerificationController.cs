using System.Security.Claims;
using JwtWithIdentity_Application.Common.Responses;
using JwtWithIdentity_Application.DTOs.Verification;
using JwtWithIdentity_Application.Interfaces.Services.Verification;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtWithIdentity_Api.Controllers;

[ApiController]
[Authorize]
[Route("api/verification")]
public class VerificationController : ControllerBase
{
    private readonly IVerificationService _verificationService;

    public VerificationController(IVerificationService verificationService)
    {
        _verificationService = verificationService;
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetOverview()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized(ApiResponse<string>.Fail("Unauthorized"));

        var result = await _verificationService.GetOverviewAsync(userId);
        return Ok(ApiResponse<VerificationOverviewDto>.Succeed(result));
    }

    [HttpPost("tickets")]
    public async Task<IActionResult> CreateTicket([FromBody] CreateVerificationTicketRequestDto request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized(ApiResponse<string>.Fail("Unauthorized"));

        var result = await _verificationService.CreateTicketAsync(userId, request);
        return Ok(ApiResponse<VerificationOverviewDto>.Succeed(result, "Verification ticket submitted successfully."));
    }
}
