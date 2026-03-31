using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Domain.Enums;
using FreelanceAze_Backend.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace FreelanceAze_Backend.Persistence.Repositories;

public class MarketplacePortalRepository : IMarketplacePortalRepository
{
    private readonly AppDbContext _context;

    public MarketplacePortalRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Category>> GetActiveCategoriesAsync()
    {
        var nowUtc = DateTime.UtcNow;

        return await _context.Categories
            .AsNoTracking()
            .Include(category => category.JobPosts.Where(job =>
                !job.IsDeleted &&
                job.Status == JobStatus.Active &&
                job.Visibility == JobVisibility.Visible &&
                (!job.ExpiresAt.HasValue || job.ExpiresAt > nowUtc)))
            .Where(category => !category.IsDeleted)
            .OrderBy(category => category.Name)
            .ToListAsync();
    }

    public async Task<List<TalentProfile>> GetTalentProfilesAsync()
    {
        var nowUtc = DateTime.UtcNow;

        return await _context.TalentProfiles
            .AsNoTracking()
            .Include(profile => profile.User)
                .ThenInclude(user => user.JobPosts.Where(job =>
                    !job.IsDeleted &&
                    job.Status == JobStatus.Active &&
                    job.Visibility == JobVisibility.Visible &&
                    (!job.ExpiresAt.HasValue || job.ExpiresAt > nowUtc)))
                .ThenInclude(job => job.Category)
            .Include(profile => profile.User)
                .ThenInclude(user => user.JobPosts.Where(job =>
                    !job.IsDeleted &&
                    job.Status == JobStatus.Active &&
                    job.Visibility == JobVisibility.Visible &&
                    (!job.ExpiresAt.HasValue || job.ExpiresAt > nowUtc)))
                .ThenInclude(job => job.MediaItems.Where(item => !item.IsDeleted))
            .Where(profile => !profile.IsDeleted && profile.User.Status != UserStatus.Blocked)
            .OrderByDescending(profile => profile.IsFeatured)
            .ThenByDescending(profile => profile.Rating)
            .ThenBy(profile => profile.Title)
            .ToListAsync();
    }

    public async Task<TalentProfile?> GetTalentProfileByIdAsync(Guid talentProfileId)
    {
        var nowUtc = DateTime.UtcNow;

        return await _context.TalentProfiles
            .AsNoTracking()
            .Include(profile => profile.User)
                .ThenInclude(user => user.JobPosts.Where(job =>
                    !job.IsDeleted &&
                    job.Status == JobStatus.Active &&
                    job.Visibility == JobVisibility.Visible &&
                    (!job.ExpiresAt.HasValue || job.ExpiresAt > nowUtc)))
                .ThenInclude(job => job.Category)
            .Include(profile => profile.User)
                .ThenInclude(user => user.JobPosts.Where(job =>
                    !job.IsDeleted &&
                    job.Status == JobStatus.Active &&
                    job.Visibility == JobVisibility.Visible &&
                    (!job.ExpiresAt.HasValue || job.ExpiresAt > nowUtc)))
                .ThenInclude(job => job.MediaItems.Where(item => !item.IsDeleted))
            .FirstOrDefaultAsync(profile => !profile.IsDeleted && profile.Id == talentProfileId);
    }

    public async Task<List<AppUser>> GetActiveUsersAsync()
    {
        var nowUtc = DateTime.UtcNow;

        return await _context.Users
            .AsNoTracking()
            .Include(user => user.TalentProfile)
            .Include(user => user.JobPosts.Where(job =>
                !job.IsDeleted &&
                (!job.ExpiresAt.HasValue || job.ExpiresAt > nowUtc)))
                .ThenInclude(job => job.Category)
            .Include(user => user.JobPosts.Where(job =>
                !job.IsDeleted &&
                (!job.ExpiresAt.HasValue || job.ExpiresAt > nowUtc)))
                .ThenInclude(job => job.MediaItems.Where(item => !item.IsDeleted))
            .Where(user => user.Status != UserStatus.Blocked)
            .OrderByDescending(user => user.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<PricingPackage>> GetActivePricingPackagesAsync()
    {
        return await _context.PricingPackages
            .AsNoTracking()
            .Include(packageItem => packageItem.Features.OrderBy(feature => feature.SortOrder))
            .Where(packageItem => !packageItem.IsDeleted)
            .OrderBy(packageItem => packageItem.Price)
            .ToListAsync();
    }

    public async Task<List<JobPost>> GetVisibleJobPostsAsync(int limit)
    {
        var safeLimit = Math.Clamp(limit, 1, 12);
        var nowUtc = DateTime.UtcNow;

        return await _context.JobPosts
            .Include(job => job.Category)
            .Include(job => job.MediaItems.Where(item => !item.IsDeleted))
            .Include(job => job.User)
                .ThenInclude(user => user.TalentProfile)
            .Where(job =>
                !job.IsDeleted &&
                job.Status == JobStatus.Active &&
                job.Visibility == JobVisibility.Visible &&
                (!job.ExpiresAt.HasValue || job.ExpiresAt > nowUtc) &&
                job.User.Status != UserStatus.Blocked)
            .OrderByDescending(job => job.UpdatedAt ?? job.CreatedAt)
            .Take(safeLimit)
            .ToListAsync();
    }

    public async Task<JobPost?> GetVisibleJobPostByIdAsync(Guid jobPostId)
    {
        var nowUtc = DateTime.UtcNow;

        return await _context.JobPosts
            .Include(job => job.Category)
            .Include(job => job.MediaItems.Where(item => !item.IsDeleted))
            .Include(job => job.User)
                .ThenInclude(user => user.TalentProfile)
            .Include(job => job.User)
                .ThenInclude(user => user.JobPosts.Where(ownerJob =>
                    !ownerJob.IsDeleted &&
                    ownerJob.Status == JobStatus.Active &&
                    ownerJob.Visibility == JobVisibility.Visible &&
                    (!ownerJob.ExpiresAt.HasValue || ownerJob.ExpiresAt > nowUtc)))
                .ThenInclude(ownerJob => ownerJob.Category)
            .Include(job => job.User)
                .ThenInclude(user => user.JobPosts.Where(ownerJob =>
                    !ownerJob.IsDeleted &&
                    ownerJob.Status == JobStatus.Active &&
                    ownerJob.Visibility == JobVisibility.Visible &&
                    (!ownerJob.ExpiresAt.HasValue || ownerJob.ExpiresAt > nowUtc)))
                .ThenInclude(ownerJob => ownerJob.MediaItems.Where(item => !item.IsDeleted))
            .FirstOrDefaultAsync(job =>
                !job.IsDeleted &&
                job.Id == jobPostId &&
                job.Status == JobStatus.Active &&
                job.Visibility == JobVisibility.Visible &&
                (!job.ExpiresAt.HasValue || job.ExpiresAt > nowUtc) &&
                job.User.Status != UserStatus.Blocked);
    }

    public async Task<int> CountActiveVisibleJobPostsByUserAsync(string userId, DateTime utcNow)
    {
        return await _context.JobPosts.CountAsync(job =>
            !job.IsDeleted &&
            job.UserId == userId &&
            job.Status == JobStatus.Active &&
            job.Visibility == JobVisibility.Visible &&
            (!job.ExpiresAt.HasValue || job.ExpiresAt > utcNow));
    }

    public async Task<List<JobPost>> GetJobPostsByUserIdAsync(string userId)
    {
        return await _context.JobPosts
            .AsNoTracking()
            .Include(job => job.Category)
            .Include(job => job.MediaItems.Where(item => !item.IsDeleted))
            .Include(job => job.User)
            .Where(job => !job.IsDeleted && job.UserId == userId)
            .OrderByDescending(job => job.UpdatedAt ?? job.CreatedAt)
            .ToListAsync();
    }

    public async Task<JobPost?> GetJobPostByIdForUserAsync(Guid jobPostId, string userId)
    {
        return await _context.JobPosts
            .Include(job => job.Category)
            .Include(job => job.MediaItems.Where(item => !item.IsDeleted))
            .Include(job => job.User)
            .FirstOrDefaultAsync(job => !job.IsDeleted && job.Id == jobPostId && job.UserId == userId);
    }

    public async Task<List<RefreshToken>> GetRefreshTokensByUserIdAsync(string userId)
    {
        return await _context.RefreshTokens
            .AsNoTracking()
            .Where(token => !token.IsDeleted && token.UserId == userId)
            .OrderByDescending(token => token.CreatedAt)
            .ToListAsync();
    }

    public async Task<RefreshToken?> GetRefreshTokenByIdForUserAsync(Guid refreshTokenId, string userId)
    {
        return await _context.RefreshTokens
            .FirstOrDefaultAsync(token => !token.IsDeleted && token.Id == refreshTokenId && token.UserId == userId);
    }

    public async Task<List<SavedTalentProfile>> GetSavedTalentProfilesByUserIdAsync(string userId)
    {
        return await _context.SavedTalentProfiles
            .AsNoTracking()
            .Include(saved => saved.TalentProfile)
                .ThenInclude(profile => profile.User)
            .Where(saved => !saved.IsDeleted && saved.UserId == userId)
            .OrderByDescending(saved => saved.CreatedAt)
            .ToListAsync();
    }

    public async Task<SavedTalentProfile?> GetSavedTalentProfileByIdAsync(Guid savedItemId, string userId)
    {
        return await _context.SavedTalentProfiles
            .Include(saved => saved.TalentProfile)
                .ThenInclude(profile => profile.User)
            .FirstOrDefaultAsync(saved => !saved.IsDeleted && saved.Id == savedItemId && saved.UserId == userId);
    }

    public async Task<SavedTalentProfile?> GetSavedTalentProfileByUserAndTalentAsync(string userId, Guid talentProfileId)
    {
        return await _context.SavedTalentProfiles
            .FirstOrDefaultAsync(saved => !saved.IsDeleted && saved.UserId == userId && saved.TalentProfileId == talentProfileId);
    }

    public async Task AddSavedTalentProfileAsync(SavedTalentProfile savedTalentProfile)
    {
        await _context.SavedTalentProfiles.AddAsync(savedTalentProfile);
    }

    public void RemoveSavedTalentProfile(SavedTalentProfile savedTalentProfile)
    {
        _context.SavedTalentProfiles.Remove(savedTalentProfile);
    }

    public async Task<List<WorkspaceNotification>> GetWorkspaceNotificationsByUserIdAsync(string userId)
    {
        return await _context.WorkspaceNotifications
            .AsNoTracking()
            .Where(notification => !notification.IsDeleted && notification.UserId == userId)
            .OrderByDescending(notification => notification.CreatedAt)
            .ToListAsync();
    }

    public async Task<WorkspaceNotification?> GetWorkspaceNotificationByIdAsync(Guid notificationId, string userId)
    {
        return await _context.WorkspaceNotifications
            .FirstOrDefaultAsync(notification => !notification.IsDeleted && notification.Id == notificationId && notification.UserId == userId);
    }

    public async Task AddWorkspaceNotificationAsync(WorkspaceNotification notification)
    {
        await _context.WorkspaceNotifications.AddAsync(notification);
    }

    public void UpdateWorkspaceNotification(WorkspaceNotification notification)
    {
        _context.WorkspaceNotifications.Update(notification);
    }

    public async Task<List<WorkspaceProposal>> GetWorkspaceProposalsByUserIdAsync(string userId)
    {
        return await _context.WorkspaceProposals
            .AsNoTracking()
            .Include(proposal => proposal.TalentProfile!)
                .ThenInclude(profile => profile.User)
            .Include(proposal => proposal.JobPost!)
                .ThenInclude(job => job.User)
            .Include(proposal => proposal.JobPost!)
                .ThenInclude(job => job.Category)
            .Where(proposal => !proposal.IsDeleted && proposal.UserId == userId)
            .OrderByDescending(proposal => proposal.CreatedAt)
            .ToListAsync();
    }

    public async Task<WorkspaceProposal?> GetWorkspaceProposalByIdAsync(Guid proposalId, string userId)
    {
        return await _context.WorkspaceProposals
            .Include(proposal => proposal.TalentProfile!)
                .ThenInclude(profile => profile.User)
            .Include(proposal => proposal.JobPost!)
                .ThenInclude(job => job.User)
            .FirstOrDefaultAsync(proposal => !proposal.IsDeleted && proposal.Id == proposalId && proposal.UserId == userId);
    }

    public async Task<WorkspaceProposal?> GetWorkspaceProposalByUserAndTalentAsync(string userId, Guid talentProfileId)
    {
        return await _context.WorkspaceProposals
            .FirstOrDefaultAsync(proposal =>
                !proposal.IsDeleted &&
                proposal.UserId == userId &&
                proposal.TalentProfileId == talentProfileId);
    }

    public async Task<WorkspaceProposal?> GetWorkspaceProposalByUserAndJobPostAsync(string userId, Guid jobPostId)
    {
        return await _context.WorkspaceProposals
            .FirstOrDefaultAsync(proposal =>
                !proposal.IsDeleted &&
                proposal.UserId == userId &&
                proposal.JobPostId == jobPostId);
    }

    public async Task AddWorkspaceProposalAsync(WorkspaceProposal proposal)
    {
        await _context.WorkspaceProposals.AddAsync(proposal);
    }

    public void UpdateWorkspaceProposal(WorkspaceProposal proposal)
    {
        _context.WorkspaceProposals.Update(proposal);
    }

    public async Task<List<WalletTransaction>> GetWalletTransactionsByUserIdAsync(string userId)
    {
        return await _context.WalletTransactions
            .AsNoTracking()
            .Where(transaction => !transaction.IsDeleted && transaction.UserId == userId)
            .OrderByDescending(transaction => transaction.CreatedAt)
            .ToListAsync();
    }

    public async Task AddWalletTransactionAsync(WalletTransaction transaction)
    {
        await _context.WalletTransactions.AddAsync(transaction);
    }

    public async Task<List<WorkspaceReview>> GetWorkspaceReviewsByUserIdAsync(string userId)
    {
        return await _context.WorkspaceReviews
            .AsNoTracking()
            .Where(review => !review.IsDeleted && review.UserId == userId)
            .OrderByDescending(review => review.CreatedAt)
            .ToListAsync();
    }

    public async Task<WorkspaceReview?> GetWorkspaceReviewByIdAsync(Guid reviewId, string userId)
    {
        return await _context.WorkspaceReviews
            .FirstOrDefaultAsync(review => !review.IsDeleted && review.Id == reviewId && review.UserId == userId);
    }

    public async Task AddWorkspaceReviewAsync(WorkspaceReview review)
    {
        await _context.WorkspaceReviews.AddAsync(review);
    }

    public void UpdateWorkspaceReview(WorkspaceReview review)
    {
        _context.WorkspaceReviews.Update(review);
    }

    public async Task<UserSecurityPreference?> GetUserSecurityPreferenceByUserIdAsync(string userId)
    {
        return await _context.UserSecurityPreferences
            .AsNoTracking()
            .FirstOrDefaultAsync(preference => !preference.IsDeleted && preference.UserId == userId);
    }

    public async Task<UserSecurityPreference?> GetUserSecurityPreferenceForUpdateAsync(string userId)
    {
        return await _context.UserSecurityPreferences
            .FirstOrDefaultAsync(preference => !preference.IsDeleted && preference.UserId == userId);
    }

    public async Task AddUserSecurityPreferenceAsync(UserSecurityPreference preference)
    {
        await _context.UserSecurityPreferences.AddAsync(preference);
    }

    public void UpdateUserSecurityPreference(UserSecurityPreference preference)
    {
        _context.UserSecurityPreferences.Update(preference);
    }

    public async Task<AppUser?> GetUserByIdAsync(string userId)
    {
        return await _context.Users
            .Include(user => user.TalentProfile)
            .FirstOrDefaultAsync(user => user.Id == userId);
    }

    public void UpdateRefreshToken(RefreshToken refreshToken)
    {
        _context.RefreshTokens.Update(refreshToken);
    }

    public void UpdateJobPost(JobPost jobPost)
    {
        _context.JobPosts.Update(jobPost);
    }
}
