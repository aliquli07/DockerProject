using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Workspace;
using FreelanceAze_Backend.Application.Interfaces.Services.Workspace;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceAze_Backend.Api.Areas.User.Controllers;

[Route("api/workspace/reviews")]
public class WorkspaceReviewsController : UserAreaControllerBase
{
    private readonly IWorkspacePortalService _workspacePortalService;

    public WorkspaceReviewsController(IWorkspacePortalService workspacePortalService)
    {
        _workspacePortalService = workspacePortalService;
    }

    [HttpGet]
    public async Task<IActionResult> GetReviews([FromQuery] string? role, [FromQuery] string? rating)
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _workspacePortalService.GetReviewsAsync(userId, role, rating);
        return Ok(ApiResponse<WorkspaceReviewsResponseDto>.Succeed(result));
    }

    [HttpPatch("{reviewId:guid}/feature")]
    public async Task<IActionResult> ToggleFeatured(Guid reviewId)
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _workspacePortalService.ToggleFeaturedAsync(userId, reviewId);
        return Ok(ApiResponse<WorkspaceReviewDto>.Succeed(result));
    }
}
