using FreelanceAze_Backend.Application.Common.Constants;
using FreelanceAze_Backend.Application.Common.ReferenceData;
using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Users;
using FreelanceAze_Backend.Application.Interfaces.Infrastructure;
using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Application.Interfaces.Services.Users;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Domain.Enums;

namespace FreelanceAze_Backend.Application.Services.Users;

public class UserService : IUserService
{
    private readonly IJobRepository _jobRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUserCredentialService _userCredentialService;
    private readonly IUnitOfWork _unitOfWork;

    public UserService(
        IUserRepository userRepository,
        IJobRepository jobRepository,
        IUserCredentialService userCredentialService,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _jobRepository = jobRepository;
        _userCredentialService = userCredentialService;
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResultDto<UserListItemDto>> GetAllAsync(AdminUserFilterDto request)
    {
        var users = await _userRepository.GetAllAsync(
            request.Search,
            request.Role,
            request.Status,
            request.VerificationStatus);

        var rolesByUserId = await _userRepository.GetPrimaryRolesAsync(users.Select(user => user.Id));
        var mappedUsers = users
            .Select(user => MapUser(user, rolesByUserId))
            .ToList();

        var page = request.Page <= 0 ? 1 : request.Page;
        var pageSize = request.PageSize <= 0 ? 10 : request.PageSize;

        return PagedResultDto<UserListItemDto>.Create(
            mappedUsers.Skip((page - 1) * pageSize).Take(pageSize),
            page,
            pageSize,
            mappedUsers.Count);
    }

    public async Task<AdminUserDetailDto?> GetByIdAsync(string id)
    {
        var user = await _userRepository.GetByIdAsync(id);

        if (user is null)
            return null;

        var rolesByUserId = await _userRepository.GetPrimaryRolesAsync(new[] { user.Id });
        var jobs = await _jobRepository.GetByOwnerIdAsync(user.Id);
        return MapUserDetail(user, rolesByUserId, jobs);
    }

    public async Task<UserListItemDto> UpdateAsync(string id, UpdateAdminUserRequestDto request)
    {
        var user = await _userRepository.GetByIdForUpdateAsync(id)
            ?? throw new KeyNotFoundException("User not found.");

        var fullName = Normalize(request.FullName) ?? throw new InvalidOperationException("Full name is required.");
        var email = Normalize(request.Email) ?? throw new InvalidOperationException("Email is required.");
        var userName = Normalize(request.UserName) ?? throw new InvalidOperationException("Username is required.");

        if (await _userRepository.ExistsByEmailAsync(email, user.Id))
            throw new InvalidOperationException("Email is already in use.");

        if (await _userRepository.ExistsByUserNameAsync(userName, user.Id))
            throw new InvalidOperationException("Username is already in use.");

        var (firstName, surname) = SplitName(fullName);

        user.Name = firstName;
        user.Surname = surname;
        user.Email = email;
        user.NormalizedEmail = email.ToUpperInvariant();
        user.UserName = userName;
        user.NormalizedUserName = userName.ToUpperInvariant();
        var country = Normalize(request.Country);

        user.PhoneNumber = CountryPhoneCatalog.NormalizePhoneNumber(country, request.Phone);
        user.Country = country;
        user.Bio = Normalize(request.Bio);
        user.AvatarUrl = Normalize(request.AvatarUrl);
        user.Status = ParseUserStatus(request.Status);
        user.UpdatedAt = DateTime.UtcNow;

        _userRepository.Update(user);
        await _unitOfWork.CommitAsync();

        var rolesByUserId = await _userRepository.GetPrimaryRolesAsync(new[] { user.Id });
        return MapUser(user, rolesByUserId);
    }

    public async Task<UserListItemDto> ChangeStatusAsync(string id, ChangeAdminUserStatusRequestDto request)
    {
        var user = await _userRepository.GetByIdForUpdateAsync(id)
            ?? throw new KeyNotFoundException("User not found.");

        user.Status = ParseUserStatus(request.Status);
        user.UpdatedAt = DateTime.UtcNow;

        _userRepository.Update(user);
        await _unitOfWork.CommitAsync();

        var rolesByUserId = await _userRepository.GetPrimaryRolesAsync(new[] { user.Id });
        return MapUser(user, rolesByUserId);
    }

    public async Task<UserListItemDto> UpdateAvatarAsync(string id, UpdateAdminUserAvatarRequestDto request)
    {
        var user = await _userRepository.GetByIdForUpdateAsync(id)
            ?? throw new KeyNotFoundException("User not found.");

        user.AvatarUrl = Normalize(request.AvatarUrl);
        user.UpdatedAt = DateTime.UtcNow;

        _userRepository.Update(user);
        await _unitOfWork.CommitAsync();

        var rolesByUserId = await _userRepository.GetPrimaryRolesAsync(new[] { user.Id });
        return MapUser(user, rolesByUserId);
    }

    public async Task UpdatePasswordAsync(string id, UpdateAdminUserPasswordRequestDto request)
    {
        var user = await _userRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("User not found.");

        await _userCredentialService.ResetPasswordAsync(user.Id, request.NewPassword);
    }

    public async Task DeleteAsync(string id)
    {
        var user = await _userRepository.GetByIdForUpdateAsync(id)
            ?? throw new KeyNotFoundException("User not found.");

        await _userRepository.DeleteAsync(user);
        await _unitOfWork.CommitAsync();
    }

    private static UserListItemDto MapUser(AppUser user, IReadOnlyDictionary<string, string> rolesByUserId)
    {
        var role = rolesByUserId.TryGetValue(user.Id, out var resolvedRole)
            ? resolvedRole
            : RoleConstants.Client;

        return new UserListItemDto
        {
            Id = user.Id,
            FullName = $"{user.Name} {user.Surname}".Trim(),
            UserName = user.UserName ?? string.Empty,
            Email = user.Email ?? string.Empty,
            Role = role,
            Country = user.Country,
            Phone = user.PhoneNumber,
            Bio = user.Bio,
            AvatarUrl = user.AvatarUrl,
            Status = user.Status.ToString(),
            IsVerified = user.VerificationStatus == UserVerificationStatus.Verified,
            VerificationStatus = user.VerificationStatus.ToString(),
            CreatedAt = user.CreatedAt
        };
    }

    private static AdminUserDetailDto MapUserDetail(
        AppUser user,
        IReadOnlyDictionary<string, string> rolesByUserId,
        IReadOnlyCollection<JobPost> jobs)
    {
        var summary = MapUser(user, rolesByUserId);
        var tasks = jobs
            .OrderByDescending(job => job.UpdatedAt ?? job.CreatedAt)
            .Select(MapTask)
            .ToList();

        return new AdminUserDetailDto
        {
            Id = summary.Id,
            FullName = summary.FullName,
            UserName = summary.UserName,
            Email = summary.Email,
            Role = summary.Role,
            Country = summary.Country,
            Phone = summary.Phone,
            Bio = summary.Bio,
            AvatarUrl = summary.AvatarUrl,
            Status = summary.Status,
            IsVerified = summary.IsVerified,
            VerificationStatus = summary.VerificationStatus,
            CreatedAt = summary.CreatedAt,
            UpdatedAt = user.UpdatedAt,
            HasAdminAccess = RoleConstants.IsAdmin(summary.Role),
            CanPostJobs = user.VerificationStatus == UserVerificationStatus.Verified,
            VerificationRequestedAt = user.VerificationRequestedAt,
            VerificationReviewedAt = user.VerificationReviewedAt,
            VerificationNote = user.VerificationNote,
            TaskStats = new AdminUserTaskStatsDto
            {
                Total = tasks.Count,
                Active = tasks.Count(task => task.Status.Equals(JobStatus.Active.ToString(), StringComparison.OrdinalIgnoreCase)),
                Pending = tasks.Count(task => task.Status.Equals(JobStatus.Pending.ToString(), StringComparison.OrdinalIgnoreCase)),
                Closed = tasks.Count(task => task.Status.Equals(JobStatus.Closed.ToString(), StringComparison.OrdinalIgnoreCase))
            },
            Tasks = tasks
        };
    }

    private static AdminUserTaskSummaryDto MapTask(JobPost job)
    {
        return new AdminUserTaskSummaryDto
        {
            Id = job.Id,
            Title = job.Title,
            Description = job.Description,
            CategoryName = job.Category?.Name ?? "General",
            Budget = job.Budget,
            Status = job.Status.ToString(),
            Visibility = job.Visibility.ToString(),
            CoverImageUrl = job.MediaItems
                .Where(media => !media.IsDeleted)
                .OrderBy(media => media.SortOrder)
                .FirstOrDefault(media => media.IsPrimary)?.FileUrl ?? job.CoverImageUrl,
            CreatedAt = job.CreatedAt,
            UpdatedAt = job.UpdatedAt
        };
    }

    private static UserStatus ParseUserStatus(string? rawStatus)
    {
        if (Enum.TryParse<UserStatus>(rawStatus, true, out var status))
            return status;

        throw new InvalidOperationException("User status is invalid.");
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
}
