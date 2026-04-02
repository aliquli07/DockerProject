using FreelanceAze_Backend.Domain.Entities;

namespace FreelanceAze_Backend.Application.Interfaces.Repositories;

public interface IMarketplaceCatalogRepository
{
    Task<List<Category>> GetActiveCategoriesAsync();
    Task<List<TalentProfile>> GetTalentProfilesAsync();
    Task<TalentProfile?> GetTalentProfileByIdAsync(Guid talentProfileId);
    Task<List<AppUser>> GetActiveUsersAsync();
    Task<List<PricingPackage>> GetActivePricingPackagesAsync();
    Task<List<JobPost>> GetVisibleJobPostsAsync(int limit);
    Task<JobPost?> GetVisibleJobPostByIdAsync(Guid jobPostId);
}
