using FreelanceAze_Backend.Application.DTOs.Marketplace;
using FreelanceAze_Backend.Application.Interfaces.Services.Marketplace;

namespace FreelanceAze_Backend.Application.Services.Marketplace;

public class MarketplaceContentService : IMarketplaceContentService
{
    private readonly MarketplaceContentQueryService _queryService;
    private readonly MarketplaceTaskDetailService _taskDetailService;
    private readonly MarketplaceTaskInteractionService _taskInteractionService;

    public MarketplaceContentService(
        MarketplaceContentQueryService queryService,
        MarketplaceTaskDetailService taskDetailService,
        MarketplaceTaskInteractionService taskInteractionService)
    {
        _queryService = queryService;
        _taskDetailService = taskDetailService;
        _taskInteractionService = taskInteractionService;
    }

    public Task<List<string>> GetPopularCategoriesAsync()
        => _queryService.GetPopularCategoriesAsync();

    public Task<List<CategoryOverviewItemDto>> GetCategoryOverviewAsync()
        => _queryService.GetCategoryOverviewAsync();

    public Task<List<MarketplaceTestimonialDto>> GetFeaturedTestimonialsAsync()
        => _queryService.GetFeaturedTestimonialsAsync();

    public Task<List<string>> GetFeaturedMemberCategoriesAsync()
        => _queryService.GetFeaturedMemberCategoriesAsync();

    public Task<FeaturedMembersResponseDto> GetFeaturedMembersAsync(
        string? currentUserId,
        string? category,
        string? search,
        string? budget,
        string? sort,
        int page,
        int limit)
        => _queryService.GetFeaturedMembersAsync(currentUserId, category, search, budget, sort, page, limit);

    public Task<ExploreMembersResponseDto> GetExploreMembersAsync(
        string? search,
        string? seller,
        string? category,
        string? duration,
        decimal? minBudget,
        decimal? maxBudget,
        string? sort)
        => _queryService.GetExploreMembersAsync(search, seller, category, duration, minBudget, maxBudget, sort);

    public Task<SavedTalentResponseDto> ToggleSavedTalentAsync(string userId, Guid talentProfileId, bool isSaved)
        => _taskInteractionService.ToggleSavedTalentAsync(userId, talentProfileId, isSaved);

    public Task<List<PricingPlanDto>> GetPricingPlansAsync(string? billingPeriod)
        => _queryService.GetPricingPlansAsync(billingPeriod);

    public Task<List<BlogSummaryDto>> GetLatestBlogsAsync(int limit)
        => _queryService.GetLatestBlogsAsync(limit);

    public Task<List<LiveJobCardDto>> GetLiveJobsAsync(int limit)
        => _queryService.GetLiveJobsAsync(limit);

    public Task<TaskDetailDto> GetTaskDetailBySlugAsync(string slug)
        => _taskDetailService.GetTaskDetailBySlugAsync(slug);

    public Task<StartTaskConversationResponseDto> StartTaskConversationAsync(string currentUserId, string slug, StartTaskConversationRequestDto request)
        => _taskInteractionService.StartTaskConversationAsync(currentUserId, slug, request);
}
