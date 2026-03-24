using System.Security.Claims;
using JwtWithIdentity_Application.Common.Responses;
using JwtWithIdentity_Application.DTOs.Profile;
using JwtWithIdentity_Application.Interfaces.Services.Profile;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtWithIdentity_Api.Areas.User.Controllers;

[Authorize]
[ApiController]
[Route("api/profile")]
public class ProfileController : ControllerBase
{
    private readonly IProfileService _profileService;

    public ProfileController(IProfileService profileService)
    {
        _profileService = profileService;
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUserProfile()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized(ApiResponse<string>.Fail("Unauthorized"));

        var result = await _profileService.GetCurrentUserProfileAsync(userId);
        return Ok(ApiResponse<CurrentUserProfileDto>.Succeed(result));
    }

    [HttpPatch("me")]
    public async Task<IActionResult> UpdateCurrentUserProfile([FromBody] UpdateCurrentUserProfileRequestDto request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized(ApiResponse<string>.Fail("Unauthorized"));

        var result = await _profileService.UpdateCurrentUserProfileAsync(userId, request);
        return Ok(ApiResponse<CurrentUserProfileDto>.Succeed(result, "Profile updated successfully."));
    }

    [HttpGet("dashboard-summary")]
    public async Task<IActionResult> GetDashboardSummary()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized(ApiResponse<string>.Fail("Unauthorized"));

        var result = await _profileService.GetSummaryAsync(userId);
        return Ok(ApiResponse<ProfileSummaryDto>.Succeed(result));
    }

    [HttpGet("tasks")]
    public IActionResult GetTasks()
    {
        return Ok(ApiResponse<List<object>>.Succeed(new List<object>()));
    }

    [HttpGet("listings")]
    public IActionResult GetListings()
    {
        return Ok(ApiResponse<List<object>>.Succeed(new List<object>()));
    }

    [HttpGet("proposals")]
    public IActionResult GetProposals()
    {
        return Ok(ApiResponse<List<object>>.Succeed(new List<object>()));
    }

    [HttpGet("reviews")]
    public IActionResult GetReviews()
    {
        return Ok(ApiResponse<List<object>>.Succeed(new List<object>()));
    }

    [HttpGet("saved")]
    public IActionResult GetSavedItems()
    {
        return Ok(ApiResponse<List<object>>.Succeed(new List<object>()));
    }

    [HttpGet("notifications")]
    public IActionResult GetNotifications()
    {
        return Ok(ApiResponse<List<object>>.Succeed(new List<object>()));
    }

    [HttpGet("messages")]
    public IActionResult GetMessages()
    {
        return Ok(ApiResponse<List<object>>.Succeed(new List<object>()));
    }
}
