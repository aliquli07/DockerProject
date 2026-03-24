using JwtWithIdentity_Application.Common.Constants;
using JwtWithIdentity_Application.DTOs.Profile;
using JwtWithIdentity_Application.Interfaces.Repositories;
using JwtWithIdentity_Application.Interfaces.Services.Profile;
using JwtWithIdentity_Domain.Entities;
using JwtWithIdentity_Domain.Enums;

namespace JwtWithIdentity_Application.Services.Profile;

public class ProfileService : IProfileService
{
    private readonly IProfileRepository _profileRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ProfileService(IProfileRepository profileRepository, IUnitOfWork unitOfWork)
    {
        _profileRepository = profileRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CurrentUserProfileDto> GetCurrentUserProfileAsync(string userId)
    {
        var user = await _profileRepository.GetByIdAsync(userId);
        if (user is null)
            throw new KeyNotFoundException("User not found.");

        var roles = await _profileRepository.GetRoleNamesAsync(userId);
        return MapProfile(user, roles);
    }

    public async Task<CurrentUserProfileDto> UpdateCurrentUserProfileAsync(string userId, UpdateCurrentUserProfileRequestDto request)
    {
        var user = await _profileRepository.GetForUpdateAsync(userId);
        if (user is null)
            throw new KeyNotFoundException("User not found.");

        ApplyProfileUpdates(user, request);

        _profileRepository.Update(user);
        await _unitOfWork.CommitAsync();

        var roles = await _profileRepository.GetRoleNamesAsync(userId);
        return MapProfile(user, roles, request.HourlyRate, request.Availability);
    }

    public async Task<ProfileSummaryDto> GetSummaryAsync(string userId)
    {
        var user = await _profileRepository.GetByIdAsync(userId);
        if (user is null)
            throw new KeyNotFoundException("User not found.");

        var rating = user.TalentProfile?.Rating ?? 0;

        return new ProfileSummaryDto
        {
            MonthlyEarnings = "$0",
            TasksCompleted = 0,
            ResponseRate = user.Status == UserStatus.Active ? "100%" : "0%",
            Rating = rating.ToString("0.0"),
            ReviewsCount = 0,
            Earnings = "$0",
            AvailableBalance = "$0",
            ActiveTasks = 0,
            PendingRequests = 0,
            SavedItems = 0,
            UnreadMessages = 0,
            CompletionRate = user.Status == UserStatus.Active ? "100%" : "0%",
            ResponseTime = "N/A"
        };
    }

    private static void ApplyProfileUpdates(AppUser user, UpdateCurrentUserProfileRequestDto request)
    {
        var normalizedFullName = Normalize(request.FullName);
        if (normalizedFullName is not null)
        {
            var (firstName, surname) = SplitName(normalizedFullName);
            user.Name = firstName;
            user.Surname = surname;
        }

        user.Country = Normalize(request.Location);
        user.Bio = Normalize(request.Bio);
        user.AvatarUrl = Normalize(request.AvatarUrl);

        var hasTalentInput =
            !string.IsNullOrWhiteSpace(request.Profession) ||
            !string.IsNullOrWhiteSpace(request.Headline) ||
            request.Skills is { Count: > 0 } ||
            !string.IsNullOrWhiteSpace(request.Bio) ||
            !string.IsNullOrWhiteSpace(request.AvatarUrl);

        if (hasTalentInput && user.TalentProfile is null)
        {
            user.TalentProfile = new TalentProfile
            {
                UserId = user.Id,
                Title = FirstNonEmpty(request.Profession, request.Headline, "Member")!,
                MainSkill = NormalizeSkills(request.Skills).FirstOrDefault() ?? "General",
                Bio = Normalize(request.Bio),
                ImageUrl = Normalize(request.AvatarUrl),
                Status = TalentStatus.Active
            };
        }

        if (user.TalentProfile is not null)
        {
            user.TalentProfile.Title = FirstNonEmpty(
                request.Profession,
                request.Headline,
                user.TalentProfile.Title,
                "Member")!;

            user.TalentProfile.MainSkill = FirstNonEmpty(
                NormalizeSkills(request.Skills).FirstOrDefault(),
                user.TalentProfile.MainSkill,
                "General")!;

            user.TalentProfile.Bio = Normalize(request.Bio);
            user.TalentProfile.ImageUrl = Normalize(request.AvatarUrl);
        }

        user.UpdatedAt = DateTime.UtcNow;
    }

    private static CurrentUserProfileDto MapProfile(
        AppUser user,
        List<string> roles,
        string? hourlyRateOverride = null,
        string? availabilityOverride = null)
    {
        var fullName = $"{user.Name} {user.Surname}".Trim();
        var primaryRole = roles.Any(role => role.Equals(RoleConstants.Admin, StringComparison.OrdinalIgnoreCase))
            ? RoleConstants.Admin
            : RoleConstants.Member;
        var title = FirstNonEmpty(user.TalentProfile?.Title, primaryRole, "Member")!;
        var skills = NormalizeSkills(user.TalentProfile?.MainSkill);

        return new CurrentUserProfileDto
        {
            Id = user.Id,
            FirstName = FirstNonEmpty(user.Name, fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault(), "User")!,
            FullName = FirstNonEmpty(fullName, user.UserName, user.Email, "Account")!,
            Email = user.Email ?? string.Empty,
            Profession = title,
            Headline = title,
            Location = FirstNonEmpty(user.Country, "Location not specified")!,
            MemberSince = user.CreatedAt.ToString("yyyy"),
            Badge = ResolveBadge(user, roles),
            Bio = FirstNonEmpty(user.Bio, user.TalentProfile?.Bio, string.Empty)!,
            Availability = FirstNonEmpty(availabilityOverride, ResolveAvailability(user), "Available")!,
            HourlyRate = Normalize(hourlyRateOverride) ?? string.Empty,
            AvatarInitials = BuildInitials(fullName),
            AvatarUrl = FirstNonEmpty(user.AvatarUrl, user.TalentProfile?.ImageUrl, string.Empty)!,
            CompletionRate = user.Status == UserStatus.Active ? 100 : 0,
            ResponseTime = "N/A",
            IsVerified = user.VerificationStatus == UserVerificationStatus.Verified,
            CanPostJobs = user.VerificationStatus == UserVerificationStatus.Verified,
            VerificationStatus = user.VerificationStatus.ToString(),
            VerificationNote = user.VerificationNote,
            Skills = skills
        };
    }

    private static string ResolveBadge(AppUser user, IEnumerable<string> roles)
    {
        if (roles.Any(role => role.Equals(RoleConstants.Admin, StringComparison.OrdinalIgnoreCase)))
            return "Platform Admin";

        if (user.VerificationStatus == UserVerificationStatus.Verified)
            return "Verified Member";

        if (user.VerificationStatus == UserVerificationStatus.Pending)
            return "Verification Pending";

        if (user.VerificationStatus == UserVerificationStatus.Rejected)
            return "Verification Rejected";

        return "Member";
    }

    private static string ResolveAvailability(AppUser user)
    {
        if (user.Status == UserStatus.Blocked)
            return "Blocked";

        if (user.Status == UserStatus.Pending)
            return "Pending";

        if (user.TalentProfile?.Status == TalentStatus.Inactive)
            return "Unavailable";

        if (user.VerificationStatus == UserVerificationStatus.Pending)
            return "Verification pending";

        return "Available";
    }

    private static List<string> NormalizeSkills(IEnumerable<string>? skills)
    {
        return skills?
            .Select(Normalize)
            .Where(skill => !string.IsNullOrWhiteSpace(skill))
            .Select(skill => skill!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList()
            ?? new List<string>();
    }

    private static List<string> NormalizeSkills(string? rawSkills)
    {
        return string.IsNullOrWhiteSpace(rawSkills)
            ? new List<string>()
            : rawSkills
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(skill => skill.Trim())
                .Where(skill => !string.IsNullOrWhiteSpace(skill))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
    }

    private static string BuildInitials(string fullName)
    {
        var parts = fullName
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Take(2)
            .Select(part => char.ToUpperInvariant(part[0]).ToString())
            .ToList();

        return parts.Count == 0 ? "AC" : string.Concat(parts);
    }

    private static (string FirstName, string Surname) SplitName(string fullName)
    {
        var parts = fullName
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .ToList();

        if (parts.Count == 0)
            return ("User", string.Empty);

        if (parts.Count == 1)
            return (parts[0], string.Empty);

        return (parts[0], string.Join(' ', parts.Skip(1)));
    }

    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static string? FirstNonEmpty(params string?[] values)
    {
        return values.FirstOrDefault(value => !string.IsNullOrWhiteSpace(value))?.Trim();
    }
}
