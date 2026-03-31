using FreelanceAze_Backend.Domain.Entities;

namespace FreelanceAze_Backend.Application.Interfaces.Repositories;

public interface IMarketplacePortalRepository
{
    Task<List<Category>> GetActiveCategoriesAsync();
    Task<List<TalentProfile>> GetTalentProfilesAsync();
    Task<TalentProfile?> GetTalentProfileByIdAsync(Guid talentProfileId);
    Task<List<AppUser>> GetActiveUsersAsync();
    Task<List<PricingPackage>> GetActivePricingPackagesAsync();
    Task<List<JobPost>> GetVisibleJobPostsAsync(int limit);
    Task<JobPost?> GetVisibleJobPostByIdAsync(Guid jobPostId);
    Task<int> CountActiveVisibleJobPostsByUserAsync(string userId, DateTime utcNow);
    Task<List<JobPost>> GetJobPostsByUserIdAsync(string userId);
    Task<JobPost?> GetJobPostByIdForUserAsync(Guid jobPostId, string userId);
    Task<List<RefreshToken>> GetRefreshTokensByUserIdAsync(string userId);
    Task<RefreshToken?> GetRefreshTokenByIdForUserAsync(Guid refreshTokenId, string userId);
    Task<List<SavedTalentProfile>> GetSavedTalentProfilesByUserIdAsync(string userId);
    Task<SavedTalentProfile?> GetSavedTalentProfileByIdAsync(Guid savedItemId, string userId);
    Task<SavedTalentProfile?> GetSavedTalentProfileByUserAndTalentAsync(string userId, Guid talentProfileId);
    Task AddSavedTalentProfileAsync(SavedTalentProfile savedTalentProfile);
    void RemoveSavedTalentProfile(SavedTalentProfile savedTalentProfile);
    Task<List<WorkspaceNotification>> GetWorkspaceNotificationsByUserIdAsync(string userId);
    Task<WorkspaceNotification?> GetWorkspaceNotificationByIdAsync(Guid notificationId, string userId);
    Task AddWorkspaceNotificationAsync(WorkspaceNotification notification);
    void UpdateWorkspaceNotification(WorkspaceNotification notification);
    Task<List<WorkspaceProposal>> GetWorkspaceProposalsByUserIdAsync(string userId);
    Task<WorkspaceProposal?> GetWorkspaceProposalByIdAsync(Guid proposalId, string userId);
    Task<WorkspaceProposal?> GetWorkspaceProposalByUserAndTalentAsync(string userId, Guid talentProfileId);
    Task<WorkspaceProposal?> GetWorkspaceProposalByUserAndJobPostAsync(string userId, Guid jobPostId);
    Task AddWorkspaceProposalAsync(WorkspaceProposal proposal);
    void UpdateWorkspaceProposal(WorkspaceProposal proposal);
    Task<List<WalletTransaction>> GetWalletTransactionsByUserIdAsync(string userId);
    Task AddWalletTransactionAsync(WalletTransaction transaction);
    Task<List<WorkspaceReview>> GetWorkspaceReviewsByUserIdAsync(string userId);
    Task<WorkspaceReview?> GetWorkspaceReviewByIdAsync(Guid reviewId, string userId);
    Task AddWorkspaceReviewAsync(WorkspaceReview review);
    void UpdateWorkspaceReview(WorkspaceReview review);
    Task<UserSecurityPreference?> GetUserSecurityPreferenceByUserIdAsync(string userId);
    Task<UserSecurityPreference?> GetUserSecurityPreferenceForUpdateAsync(string userId);
    Task AddUserSecurityPreferenceAsync(UserSecurityPreference preference);
    void UpdateUserSecurityPreference(UserSecurityPreference preference);
    Task<AppUser?> GetUserByIdAsync(string userId);
    void UpdateRefreshToken(RefreshToken refreshToken);
    void UpdateJobPost(JobPost jobPost);
}
