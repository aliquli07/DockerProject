using FreelanceAze_Backend.Application.DTOs.Profile;

namespace FreelanceAze_Backend.Application.Interfaces.Services.Profile;

public interface IProfileService
{
    Task<CurrentUserProfileDto> GetCurrentUserProfileAsync(string userId);
    Task<CurrentUserProfileDto> UpdateCurrentUserProfileAsync(string userId, UpdateCurrentUserProfileRequestDto request);
    Task<ProfileSummaryDto> GetSummaryAsync(string userId);
    Task<List<ProfileTaskItemDto>> GetTasksAsync(string userId);
    Task<List<ProfileListingItemDto>> GetListingsAsync(string userId);
    Task<ProfileListingItemDto> UpdateListingStatusAsync(string userId, Guid listingId, string status);
    Task<List<ProfileProposalItemDto>> GetProposalsAsync(string userId);
    Task<ProfileProposalItemDto> UpdateProposalStatusAsync(string userId, Guid proposalId, string status);
    Task<List<ProfileReviewItemDto>> GetReviewsAsync(string userId);
    Task<List<ProfileSavedItemDto>> GetSavedItemsAsync(string userId);
    Task RemoveSavedItemAsync(string userId, Guid savedItemId);
    Task<List<ProfileNotificationItemDto>> GetNotificationsAsync(string userId);
    Task<ProfileNotificationItemDto> MarkNotificationReadAsync(string userId, Guid notificationId);
    Task<List<ProfileMessageItemDto>> GetMessagesAsync(string userId);
    Task<ProfileMessageItemDto> MarkMessageReadAsync(string userId, Guid messageId);
}
