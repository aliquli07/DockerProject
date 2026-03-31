using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Profile;
using FreelanceAze_Backend.Application.Interfaces.Services.Profile;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceAze_Backend.Api.Areas.User.Controllers;

[Route("api/profile")]
public class ProfileController : UserAreaControllerBase
{
    private readonly IProfileService _profileService;

    public ProfileController(IProfileService profileService)
    {
        _profileService = profileService;
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUserProfile()
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _profileService.GetCurrentUserProfileAsync(userId);
        return Ok(ApiResponse<CurrentUserProfileDto>.Succeed(result));
    }

    [HttpPatch("me")]
    public async Task<IActionResult> UpdateCurrentUserProfile([FromBody] UpdateCurrentUserProfileRequestDto request)
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _profileService.UpdateCurrentUserProfileAsync(userId, request);
        return Ok(ApiResponse<CurrentUserProfileDto>.Succeed(result, "Profile updated successfully."));
    }

    [HttpGet("dashboard-summary")]
    public async Task<IActionResult> GetDashboardSummary()
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _profileService.GetSummaryAsync(userId);
        return Ok(ApiResponse<ProfileSummaryDto>.Succeed(result));
    }

    [HttpGet("tasks")]
    public async Task<IActionResult> GetTasks()
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _profileService.GetTasksAsync(userId);
        return Ok(ApiResponse<List<ProfileTaskItemDto>>.Succeed(result));
    }

    [HttpGet("listings")]
    public async Task<IActionResult> GetListings()
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _profileService.GetListingsAsync(userId);
        return Ok(ApiResponse<List<ProfileListingItemDto>>.Succeed(result));
    }

    [HttpPatch("listings/{listingId:guid}/status")]
    public async Task<IActionResult> UpdateListingStatus(Guid listingId, [FromBody] UpdateProfileListingStatusRequestDto request)
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _profileService.UpdateListingStatusAsync(userId, listingId, request.Status);
        return Ok(ApiResponse<ProfileListingItemDto>.Succeed(result));
    }

    [HttpGet("proposals")]
    public async Task<IActionResult> GetProposals()
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _profileService.GetProposalsAsync(userId);
        return Ok(ApiResponse<List<ProfileProposalItemDto>>.Succeed(result));
    }

    [HttpPatch("proposals/{proposalId:guid}/status")]
    public async Task<IActionResult> UpdateProposalStatus(Guid proposalId, [FromBody] UpdateProfileProposalStatusRequestDto request)
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _profileService.UpdateProposalStatusAsync(userId, proposalId, request.Status);
        return Ok(ApiResponse<ProfileProposalItemDto>.Succeed(result));
    }

    [HttpGet("reviews")]
    public async Task<IActionResult> GetReviews()
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _profileService.GetReviewsAsync(userId);
        return Ok(ApiResponse<List<ProfileReviewItemDto>>.Succeed(result));
    }

    [HttpGet("saved")]
    public async Task<IActionResult> GetSavedItems()
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _profileService.GetSavedItemsAsync(userId);
        return Ok(ApiResponse<List<ProfileSavedItemDto>>.Succeed(result));
    }

    [HttpDelete("saved/{savedItemId:guid}")]
    public async Task<IActionResult> RemoveSavedItem(Guid savedItemId)
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        await _profileService.RemoveSavedItemAsync(userId, savedItemId);
        return Ok(ApiResponse<string>.Succeed("ok"));
    }

    [HttpGet("notifications")]
    public async Task<IActionResult> GetNotifications()
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _profileService.GetNotificationsAsync(userId);
        return Ok(ApiResponse<List<ProfileNotificationItemDto>>.Succeed(result));
    }

    [HttpPatch("notifications/{notificationId:guid}/read")]
    public async Task<IActionResult> MarkNotificationRead(Guid notificationId, [FromBody] MarkProfileNotificationReadRequestDto request)
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _profileService.MarkNotificationReadAsync(userId, notificationId);
        return Ok(ApiResponse<ProfileNotificationItemDto>.Succeed(result));
    }

    [HttpGet("messages")]
    public async Task<IActionResult> GetMessages()
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _profileService.GetMessagesAsync(userId);
        return Ok(ApiResponse<List<ProfileMessageItemDto>>.Succeed(result));
    }

    [HttpPatch("messages/{messageId:guid}/read")]
    public async Task<IActionResult> MarkMessageRead(Guid messageId, [FromBody] MarkProfileMessageReadRequestDto request)
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _profileService.MarkMessageReadAsync(userId, messageId);
        return Ok(ApiResponse<ProfileMessageItemDto>.Succeed(result));
    }
}
