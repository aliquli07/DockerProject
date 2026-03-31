using FreelanceAze_Backend.Application.DTOs.Marketplace;

namespace FreelanceAze_Backend.Application.Interfaces.Services.Marketplace;

public interface IMarketplaceContentService
{
    Task<List<string>> GetPopularCategoriesAsync();
    Task<List<CategoryOverviewItemDto>> GetCategoryOverviewAsync();
    Task<List<MarketplaceTestimonialDto>> GetFeaturedTestimonialsAsync();
    Task<List<string>> GetFeaturedMemberCategoriesAsync();
    Task<FeaturedMembersResponseDto> GetFeaturedMembersAsync(
        string? currentUserId,
        string? category,
        string? search,
        string? budget,
        string? sort,
        int page,
        int limit);
    Task<ExploreMembersResponseDto> GetExploreMembersAsync(
        string? search,
        string? seller,
        string? category,
        string? duration,
        decimal? minBudget,
        decimal? maxBudget,
        string? sort);
    Task<SavedTalentResponseDto> ToggleSavedTalentAsync(string userId, Guid talentProfileId, bool isSaved);
    Task<List<PricingPlanDto>> GetPricingPlansAsync(string? billingPeriod);
    Task<List<BlogSummaryDto>> GetLatestBlogsAsync(int limit);
    Task<List<LiveJobCardDto>> GetLiveJobsAsync(int limit);
    Task<TaskDetailDto> GetTaskDetailBySlugAsync(string slug);
    Task<StartTaskConversationResponseDto> StartTaskConversationAsync(string currentUserId, string slug, StartTaskConversationRequestDto request);
}
