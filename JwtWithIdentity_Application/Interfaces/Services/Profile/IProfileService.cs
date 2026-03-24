using JwtWithIdentity_Application.DTOs.Profile;

namespace JwtWithIdentity_Application.Interfaces.Services.Profile;

public interface IProfileService
{
    Task<CurrentUserProfileDto> GetCurrentUserProfileAsync(string userId);
    Task<CurrentUserProfileDto> UpdateCurrentUserProfileAsync(string userId, UpdateCurrentUserProfileRequestDto request);
    Task<ProfileSummaryDto> GetSummaryAsync(string userId);
}
