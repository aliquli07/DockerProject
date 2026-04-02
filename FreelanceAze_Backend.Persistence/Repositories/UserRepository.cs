using FreelanceAze_Backend.Application.Common.Constants;
using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Domain.Enums;
using FreelanceAze_Backend.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace FreelanceAze_Backend.Persistence.Repositories;

public class UserRepository(AppDbContext context) : RepositoryBase(context), IUserRepository
{
    public async Task<List<AppUser>> GetAllAsync(
        string? search = null,
        string? role = null,
        string? status = null,
        string? verificationStatus = null)
    {
        IQueryable<AppUser> query = Query<AppUser>(asNoTracking: true)
            .Include(user => user.TalentProfile)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normalizedSearch = search.Trim().ToLowerInvariant();

            query = query.Where(user =>
                ((user.Name + " " + user.Surname).Trim()).ToLower().Contains(normalizedSearch) ||
                (user.UserName ?? string.Empty).ToLower().Contains(normalizedSearch) ||
                (user.Email ?? string.Empty).ToLower().Contains(normalizedSearch) ||
                (user.Country ?? string.Empty).ToLower().Contains(normalizedSearch));
        }

        if (TryParseEnum<UserStatus>(status, out var parsedStatus))
            query = query.Where(user => user.Status == parsedStatus);

        if (TryParseEnum<UserVerificationStatus>(verificationStatus, out var parsedVerificationStatus))
            query = query.Where(user => user.VerificationStatus == parsedVerificationStatus);

        var users = await query
            .OrderByDescending(user => user.CreatedAt)
            .ToListAsync();

        if (!string.IsNullOrWhiteSpace(role) && !string.Equals(role, "all", StringComparison.OrdinalIgnoreCase))
        {
            var normalizedRequestedRole = RoleConstants.NormalizePrimaryRole(role);
            var rolesByUserId = await GetPrimaryRolesAsync(users.Select(user => user.Id));

            users = users
                .Where(user =>
                    rolesByUserId.TryGetValue(user.Id, out var primaryRole) &&
                    string.Equals(primaryRole, normalizedRequestedRole, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        return users;
    }

    public Task<AppUser?> GetByIdAsync(string id) =>
        Query<AppUser>(asNoTracking: true)
            .Include(user => user.TalentProfile)
            .FirstOrDefaultAsync(user => user.Id == id);

    public Task<AppUser?> GetByIdForUpdateAsync(string id) =>
        Query<AppUser>()
            .Include(user => user.TalentProfile)
            .FirstOrDefaultAsync(user => user.Id == id);

    public async Task<bool> ExistsByEmailAsync(string email, string? excludeUserId = null)
    {
        var normalizedEmail = email.Trim().ToUpperInvariant();

        return await Query<AppUser>().AnyAsync(user =>
            user.NormalizedEmail == normalizedEmail &&
            (excludeUserId == null || user.Id != excludeUserId));
    }

    public async Task<bool> ExistsByUserNameAsync(string userName, string? excludeUserId = null)
    {
        var normalizedUserName = userName.Trim().ToUpperInvariant();

        return await Query<AppUser>().AnyAsync(user =>
            user.NormalizedUserName == normalizedUserName &&
            (excludeUserId == null || user.Id != excludeUserId));
    }

    public async Task<Dictionary<string, string>> GetPrimaryRolesAsync(IEnumerable<string> userIds)
    {
        var normalizedIds = userIds
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Distinct()
            .ToList();

        if (normalizedIds.Count == 0)
            return new Dictionary<string, string>();

        var rolePairs = await (from userRole in Query<Microsoft.AspNetCore.Identity.IdentityUserRole<string>>(asNoTracking: true)
                               join role in Query<Microsoft.AspNetCore.Identity.IdentityRole>(asNoTracking: true)
                                   on userRole.RoleId equals role.Id
                               where normalizedIds.Contains(userRole.UserId)
                               select new
                               {
                                   userRole.UserId,
                                   RoleName = role.Name
                               })
            .ToListAsync();

        return rolePairs
            .GroupBy(item => item.UserId)
            .ToDictionary(
                group => group.Key,
                group => RoleConstants.NormalizePrimaryRole(group.Select(item => item.RoleName)));
    }

    public void Update(AppUser user) => UpdateEntity(user);

    public async Task DeleteAsync(AppUser user)
    {
        var userId = user.Id;
        var talentProfileId = user.TalentProfile?.Id;
        var jobPostIds = await Query<JobPost>()
            .Where(job => job.UserId == userId)
            .Select(job => job.Id)
            .ToListAsync();

        if (talentProfileId.HasValue)
        {
            await Set<SavedTalentProfile>()
                .Where(item => item.TalentProfileId == talentProfileId.Value)
                .ExecuteDeleteAsync();

            await Set<WorkspaceProposal>()
                .Where(item => item.TalentProfileId == talentProfileId.Value)
                .ExecuteDeleteAsync();
        }

        if (jobPostIds.Count > 0)
        {
            await Set<WorkspaceProposal>()
                .Where(item => item.JobPostId.HasValue && jobPostIds.Contains(item.JobPostId.Value))
                .ExecuteDeleteAsync();
        }

        await Set<WorkspaceProposal>()
            .Where(item => item.UserId == userId)
            .ExecuteDeleteAsync();

        await Set<SavedTalentProfile>()
            .Where(item => item.UserId == userId)
            .ExecuteDeleteAsync();

        var conversationIds = await ActiveQuery<Conversation>()
            .Where(conversation => conversation.UserOneId == userId || conversation.UserTwoId == userId)
            .Select(conversation => conversation.Id)
            .ToListAsync();

        if (conversationIds.Count > 0)
        {
            await Set<WorkspaceProposal>()
                .Where(item => conversationIds.Contains(item.ConversationId))
                .ExecuteDeleteAsync();

            await Set<Conversation>()
                .Where(conversation => conversationIds.Contains(conversation.Id))
                .ExecuteDeleteAsync();
        }

        RemoveEntity(user);
    }

    private static bool TryParseEnum<TEnum>(string? rawValue, out TEnum result)
        where TEnum : struct, Enum
    {
        if (string.IsNullOrWhiteSpace(rawValue) || string.Equals(rawValue, "all", StringComparison.OrdinalIgnoreCase))
        {
            result = default;
            return false;
        }

        return Enum.TryParse(rawValue, true, out result);
    }
}
