using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Talent;
using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Application.Interfaces.Services.Talent;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Domain.Enums;

namespace FreelanceAze_Backend.Application.Services.Talent;

public class TalentService : ITalentService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly ITalentRepository _talentRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public TalentService(
        ITalentRepository talentRepository,
        IUserRepository userRepository,
        ICategoryRepository categoryRepository,
        IUnitOfWork unitOfWork)
    {
        _talentRepository = talentRepository;
        _userRepository = userRepository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResultDto<AdminTalentDto>> GetAllAsync(AdminTalentFilterDto request)
    {
        var items = await _talentRepository.GetAllAsync(request.Search, request.Status, request.Featured);
        var categories = await _categoryRepository.GetAllAsync();
        var mappedItems = items.Select(item => Map(item, categories)).ToList();
        var page = request.Page <= 0 ? 1 : request.Page;
        var pageSize = request.PageSize <= 0 ? 10 : request.PageSize;

        return PagedResultDto<AdminTalentDto>.Create(
            mappedItems.Skip((page - 1) * pageSize).Take(pageSize),
            page,
            pageSize,
            mappedItems.Count);
    }

    public async Task<AdminTalentDto?> GetByIdAsync(Guid id)
    {
        var talent = await _talentRepository.GetByIdAsync(id);

        if (talent is null)
            return null;

        var categories = await _categoryRepository.GetAllAsync();
        return Map(talent, categories);
    }

    public async Task<AdminTalentDto> CreateAsync(CreateAdminTalentRequestDto request)
    {
        var (firstName, surname) = SplitName(request.Name);
        var generatedSuffix = Guid.NewGuid().ToString("N")[..8];
        var generatedUserName = BuildGeneratedIdentity(firstName, surname, generatedSuffix, false);
        var generatedEmail = BuildGeneratedIdentity(firstName, surname, generatedSuffix, true);

        var user = new AppUser
        {
            Name = firstName,
            Surname = surname,
            UserName = generatedUserName,
            NormalizedUserName = generatedUserName.ToUpperInvariant(),
            Email = generatedEmail,
            NormalizedEmail = generatedEmail.ToUpperInvariant(),
            Status = UserStatus.Pending,
            VerificationStatus = UserVerificationStatus.Unverified,
            AvatarUrl = Normalize(request.ImageUrl),
            Bio = Normalize(request.Bio)
        };

        var talent = new TalentProfile
        {
            User = user,
            UserId = user.Id,
            Title = request.Title.Trim(),
            MainSkill = ResolveSkill(request),
            Rating = request.Rating,
            ImageUrl = Normalize(request.ImageUrl),
            Bio = Normalize(request.Bio),
            IsFeatured = request.Featured,
            Status = ParseTalentStatus(request.Status)
        };

        await _talentRepository.AddAsync(talent);
        await _unitOfWork.CommitAsync();

        var categories = await _categoryRepository.GetAllAsync();
        return Map(talent, categories);
    }

    public async Task<AdminTalentDto> UpdateAsync(Guid id, UpdateAdminTalentRequestDto request)
    {
        var talent = await _talentRepository.GetByIdForUpdateAsync(id)
            ?? throw new KeyNotFoundException("Talent profile not found.");

        var (firstName, surname) = SplitName(request.Name);

        talent.User.Name = firstName;
        talent.User.Surname = surname;
        talent.User.AvatarUrl = Normalize(request.ImageUrl);
        talent.User.Bio = Normalize(request.Bio);
        talent.User.UpdatedAt = DateTime.UtcNow;

        talent.Title = request.Title.Trim();
        talent.MainSkill = ResolveSkill(request);
        talent.Rating = request.Rating;
        talent.ImageUrl = Normalize(request.ImageUrl);
        talent.Bio = Normalize(request.Bio);
        talent.IsFeatured = request.Featured;
        talent.Status = ParseTalentStatus(request.Status);

        _talentRepository.Update(talent);
        await _unitOfWork.CommitAsync();

        var categories = await _categoryRepository.GetAllAsync();
        return Map(talent, categories);
    }

    public async Task<AdminTalentDto> ChangeStatusAsync(Guid id, ChangeAdminTalentStatusRequestDto request)
    {
        var talent = await _talentRepository.GetByIdForUpdateAsync(id)
            ?? throw new KeyNotFoundException("Talent profile not found.");

        talent.Status = ParseTalentStatus(request.Status);
        _talentRepository.Update(talent);
        await _unitOfWork.CommitAsync();

        var categories = await _categoryRepository.GetAllAsync();
        return Map(talent, categories);
    }

    public async Task<AdminTalentDto> ChangeFeaturedAsync(Guid id, ChangeAdminTalentFeaturedRequestDto request)
    {
        var talent = await _talentRepository.GetByIdForUpdateAsync(id)
            ?? throw new KeyNotFoundException("Talent profile not found.");

        talent.IsFeatured = request.Featured;
        _talentRepository.Update(talent);
        await _unitOfWork.CommitAsync();

        var categories = await _categoryRepository.GetAllAsync();
        return Map(talent, categories);
    }

    public async Task<AdminTalentDto> UpdateAvatarAsync(Guid id, UpdateAdminTalentAvatarRequestDto request)
    {
        var talent = await _talentRepository.GetByIdForUpdateAsync(id)
            ?? throw new KeyNotFoundException("Talent profile not found.");

        talent.ImageUrl = Normalize(request.ImageUrl);
        talent.User.AvatarUrl = Normalize(request.ImageUrl);
        talent.User.UpdatedAt = DateTime.UtcNow;

        _talentRepository.Update(talent);
        await _unitOfWork.CommitAsync();

        var categories = await _categoryRepository.GetAllAsync();
        return Map(talent, categories);
    }

    public async Task DeleteAsync(Guid id)
    {
        var talent = await _talentRepository.GetByIdForUpdateAsync(id)
            ?? throw new KeyNotFoundException("Talent profile not found.");

        await _userRepository.DeleteAsync(talent.User);
        await _unitOfWork.CommitAsync();
    }

    private static AdminTalentDto Map(TalentProfile talent, IEnumerable<Category> categories)
    {
        var fullName = $"{talent.User.Name} {talent.User.Surname}".Trim();
        var matchedCategory = categories.FirstOrDefault(category =>
            string.Equals(category.Name, talent.MainSkill, StringComparison.OrdinalIgnoreCase) ||
            talent.Title.Contains(category.Name, StringComparison.OrdinalIgnoreCase));

        return new AdminTalentDto
        {
            Id = talent.Id,
            UserId = talent.UserId,
            Name = string.IsNullOrWhiteSpace(fullName) ? talent.User.UserName ?? "Member" : fullName,
            Title = talent.Title,
            Skill = talent.MainSkill,
            CategoryId = matchedCategory?.Id.ToString(),
            CategoryName = matchedCategory?.Name,
            Rating = talent.Rating,
            ImageUrl = talent.ImageUrl ?? talent.User.AvatarUrl,
            Status = talent.Status.ToString(),
            Featured = talent.IsFeatured,
            Bio = talent.Bio ?? talent.User.Bio
        };
    }

    private static TalentStatus ParseTalentStatus(string? rawStatus)
    {
        if (Enum.TryParse<TalentStatus>(rawStatus, true, out var status))
            return status;

        throw new InvalidOperationException("Talent status is invalid.");
    }

    private static string ResolveSkill(CreateAdminTalentRequestDto request)
    {
        if (!string.IsNullOrWhiteSpace(request.Skill))
            return request.Skill.Trim();

        if (!string.IsNullOrWhiteSpace(request.CategoryName))
            return request.CategoryName.Trim();

        return "General";
    }

    private static string BuildGeneratedIdentity(string firstName, string surname, string suffix, bool isEmail)
    {
        var baseValue = $"{firstName}.{surname}".Trim('.').ToLowerInvariant();
        var normalized = string.Concat(baseValue.Where(character => char.IsLetterOrDigit(character) || character == '.'));
        var safeValue = string.IsNullOrWhiteSpace(normalized) ? "member" : normalized;

        return isEmail
            ? $"{safeValue}.{suffix}@placeholder.freelanceaze.local"
            : $"{safeValue}_{suffix}";
    }

    private static (string FirstName, string Surname) SplitName(string fullName)
    {
        var parts = fullName
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .ToList();

        if (parts.Count == 0)
            return ("Member", string.Empty);

        if (parts.Count == 1)
            return (parts[0], string.Empty);

        return (parts[0], string.Join(' ', parts.Skip(1)));
    }

    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
