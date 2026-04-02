using FreelanceAze_Backend.Domain.Entities;

namespace FreelanceAze_Backend.Application.Interfaces.Repositories;

public interface ISavedTalentRepository
{
    Task<List<SavedTalentProfile>> GetSavedTalentProfilesByUserIdAsync(string userId);
    Task<SavedTalentProfile?> GetSavedTalentProfileByIdAsync(Guid savedItemId, string userId);
    Task<SavedTalentProfile?> GetSavedTalentProfileByUserAndTalentAsync(string userId, Guid talentProfileId);
    Task AddSavedTalentProfileAsync(SavedTalentProfile savedTalentProfile);
    void RemoveSavedTalentProfile(SavedTalentProfile savedTalentProfile);
}
