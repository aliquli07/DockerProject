using System.Security.Claims;
using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Marketplace;
using FreelanceAze_Backend.Application.Interfaces.Services.Marketplace;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceAze_Backend.Api.Controllers;

[ApiController]
[Route("api")]
public class MarketplaceContentController : ControllerBase
{
    private readonly IMarketplaceContentService _marketplaceContentService;

    public MarketplaceContentController(IMarketplaceContentService marketplaceContentService)
    {
        _marketplaceContentService = marketplaceContentService;
    }

    [HttpGet("categories/popular")]
    [AllowAnonymous]
    public async Task<IActionResult> GetPopularCategories()
    {
        var result = await _marketplaceContentService.GetPopularCategoriesAsync();
        return Ok(ApiResponse<List<string>>.Succeed(result));
    }

    [HttpGet("categories/overview")]
    [AllowAnonymous]
    public async Task<IActionResult> GetCategoryOverview()
    {
        var result = await _marketplaceContentService.GetCategoryOverviewAsync();
        return Ok(ApiResponse<List<CategoryOverviewItemDto>>.Succeed(result));
    }

    [HttpGet("testimonials/featured")]
    [AllowAnonymous]
    public async Task<IActionResult> GetFeaturedTestimonials()
    {
        var result = await _marketplaceContentService.GetFeaturedTestimonialsAsync();
        return Ok(ApiResponse<List<MarketplaceTestimonialDto>>.Succeed(result));
    }

    [HttpGet("freelancers/featured/categories")]
    [AllowAnonymous]
    public async Task<IActionResult> GetFeaturedMemberCategories()
    {
        var result = await _marketplaceContentService.GetFeaturedMemberCategoriesAsync();
        return Ok(ApiResponse<List<string>>.Succeed(result));
    }

    [HttpGet("freelancers/featured")]
    [AllowAnonymous]
    public async Task<IActionResult> GetFeaturedMembers(
        [FromQuery] string? category,
        [FromQuery] string? search,
        [FromQuery] string? budget,
        [FromQuery] string? sort,
        [FromQuery] int page = 1,
        [FromQuery] int limit = 6)
    {
        var currentUserId = User.Identity?.IsAuthenticated == true
            ? User.FindFirstValue(ClaimTypes.NameIdentifier)
            : null;

        var result = await _marketplaceContentService.GetFeaturedMembersAsync(
            currentUserId,
            category,
            search,
            budget,
            sort,
            page,
            limit);

        return Ok(ApiResponse<FeaturedMembersResponseDto>.Succeed(result));
    }

    [HttpGet("freelancers/explore")]
    [AllowAnonymous]
    public async Task<IActionResult> GetExploreMembers(
        [FromQuery] string? search,
        [FromQuery] string? seller,
        [FromQuery] string? category,
        [FromQuery] string? duration,
        [FromQuery] decimal? minBudget,
        [FromQuery] decimal? maxBudget,
        [FromQuery] string? sort)
    {
        var result = await _marketplaceContentService.GetExploreMembersAsync(
            search,
            seller,
            category,
            duration,
            minBudget,
            maxBudget,
            sort);

        return Ok(ApiResponse<ExploreMembersResponseDto>.Succeed(result));
    }

    [HttpPatch("freelancers/featured/saved/{talentId:guid}")]
    [Authorize]
    public async Task<IActionResult> ToggleSavedTalent(Guid talentId, [FromBody] SavedTalentResponseDto request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized(ApiResponse<string>.Fail("Unauthorized"));

        var result = await _marketplaceContentService.ToggleSavedTalentAsync(userId, talentId, request.IsSaved);
        return Ok(ApiResponse<SavedTalentResponseDto>.Succeed(result));
    }

    [HttpGet("plans")]
    [AllowAnonymous]
    public async Task<IActionResult> GetPricingPlans([FromQuery] string? billingPeriod)
    {
        var result = await _marketplaceContentService.GetPricingPlansAsync(billingPeriod);
        return Ok(ApiResponse<List<PricingPlanDto>>.Succeed(result));
    }

    [HttpGet("blogs/latest")]
    [AllowAnonymous]
    public async Task<IActionResult> GetLatestBlogs([FromQuery] int limit = 3)
    {
        var result = await _marketplaceContentService.GetLatestBlogsAsync(limit);
        return Ok(ApiResponse<List<BlogSummaryDto>>.Succeed(result));
    }

    [HttpGet("jobs/live")]
    [AllowAnonymous]
    public async Task<IActionResult> GetLiveJobs([FromQuery] int limit = 4)
    {
        var result = await _marketplaceContentService.GetLiveJobsAsync(limit);
        return Ok(ApiResponse<List<LiveJobCardDto>>.Succeed(result));
    }

    [HttpGet("tasks/{slug}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetTaskDetail(string slug)
    {
        var result = await _marketplaceContentService.GetTaskDetailBySlugAsync(slug);
        return Ok(ApiResponse<TaskDetailDto>.Succeed(result));
    }

    [HttpPost("tasks/{slug}/contact")]
    [Authorize]
    public async Task<IActionResult> StartTaskConversation(string slug, [FromBody] StartTaskConversationRequestDto request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized(ApiResponse<string>.Fail("Unauthorized"));

        var result = await _marketplaceContentService.StartTaskConversationAsync(userId, slug, request);
        return Ok(ApiResponse<StartTaskConversationResponseDto>.Succeed(result));
    }
}
