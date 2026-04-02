using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace FreelanceAze_Backend.Persistence.Repositories;

public class SavedTalentRepository : ISavedTalentRepository
{
    private readonly AppDbContext _context;

    public SavedTalentRepository(AppDbContext context)
    {
        _context = context;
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
}
