using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Categories;
using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Application.Interfaces.Services.Categories;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Domain.Enums;

namespace FreelanceAze_Backend.Application.Services.Categories;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAppMediaRepository _appMediaRepository;

    public CategoryService(
        ICategoryRepository categoryRepository,
        IUnitOfWork unitOfWork,
        IAppMediaRepository appMediaRepository)
    {
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
        _appMediaRepository = appMediaRepository;
    }

    public async Task<PagedResultDto<CategoryListItemDto>> GetAllAsync(CategoryFilterDto request)
    {
        var query = _categoryRepository.GetQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var normalizedSearch = request.Search.Trim().ToLowerInvariant();
            query = query.Where(category =>
                category.Name.ToLower().Contains(normalizedSearch) ||
                category.Slug.ToLower().Contains(normalizedSearch));
        }

        if (TryParseStatus(request.Status, out var status))
            query = query.Where(category => category.Status == status);

        var categories = query
            .OrderByDescending(category => category.CreatedAt)
            .ToList();

        var mappedItems = categories.Select(Map).ToList();
        var page = request.Page <= 0 ? 1 : request.Page;
        var pageSize = request.PageSize <= 0 ? 10 : request.PageSize;

        return PagedResultDto<CategoryListItemDto>.Create(
            mappedItems.Skip((page - 1) * pageSize).Take(pageSize),
            page,
            pageSize,
            mappedItems.Count);
    }

    public async Task<CategoryListItemDto?> GetByIdAsync(Guid id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        return category is null ? null : Map(category);
    }

    public async Task<Guid> CreateAsync(CreateCategoryDto request)
    {
        var name = Normalize(request.Name) ?? throw new InvalidOperationException("Category name is required.");

        if (await _categoryRepository.ExistsByNameAsync(name))
            throw new InvalidOperationException("Category already exists.");

        var iconMediaId = await ResolveMediaIdAsync(request.IconMediaId, request.IconUrl);

        var category = new Category
        {
            Name = name,
            Slug = BuildSlug(request.Slug, name),
            Status = TryParseStatus(request.Status, out var status) ? status : CategoryStatus.Active,
            IconMediaId = iconMediaId
        };

        await _categoryRepository.AddAsync(category);
        await _unitOfWork.CommitAsync();

        return category.Id;
    }

    public async Task<CategoryListItemDto> UpdateAsync(Guid id, UpdateCategoryDto request)
    {
        var category = await _categoryRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Category not found.");

        var name = Normalize(request.Name) ?? throw new InvalidOperationException("Category name is required.");

        if (await _categoryRepository.ExistsByNameAsync(name, id))
            throw new InvalidOperationException("Category already exists.");

        category.Name = name;
        category.Slug = BuildSlug(request.Slug, name);
        category.Status = request.Status;
        category.IconMediaId = await ResolveMediaIdAsync(request.IconMediaId, request.IconUrl);

        _categoryRepository.Update(category);
        await _unitOfWork.CommitAsync();

        return Map(category);
    }

    public async Task<CategoryListItemDto> ChangeStatusAsync(Guid id, ChangeCategoryStatusDto request)
    {
        var category = await _categoryRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Category not found.");

        category.Status = request.Status;

        _categoryRepository.Update(category);
        await _unitOfWork.CommitAsync();

        return Map(category);
    }

    public async Task DeleteAsync(Guid id)
    {
        var category = await _categoryRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Category not found.");

        _categoryRepository.SoftDelete(category);
        await _unitOfWork.CommitAsync();
    }

    private async Task<Guid?> ResolveMediaIdAsync(Guid? iconMediaId, string? iconUrl)
    {
        if (iconMediaId.HasValue)
        {
            var exists = await _appMediaRepository.ExistsAsync(iconMediaId.Value);
            if (!exists)
                throw new InvalidOperationException("Selected image was not found.");

            return iconMediaId.Value;
        }

        if (TryParseMediaId(iconUrl, out var resolvedMediaId))
        {
            var exists = await _appMediaRepository.ExistsAsync(resolvedMediaId);
            if (!exists)
                throw new InvalidOperationException("Selected image was not found.");

            return resolvedMediaId;
        }

        return null;
    }

    private static CategoryListItemDto Map(Category category)
    {
        return new CategoryListItemDto
        {
            Id = category.Id,
            Name = category.Name,
            Slug = category.Slug,
            Status = category.Status.ToString(),
            IconUrl = category.IconMediaId.HasValue ? $"/api/media/{category.IconMediaId.Value}" : null,
            CreatedAt = category.CreatedAt,
            UpdatedAt = category.UpdatedAt
        };
    }

    private static bool TryParseStatus(string? rawStatus, out CategoryStatus status)
    {
        if (string.IsNullOrWhiteSpace(rawStatus) || string.Equals(rawStatus, "all", StringComparison.OrdinalIgnoreCase))
        {
            status = default;
            return false;
        }

        return Enum.TryParse(rawStatus, true, out status);
    }

    private static bool TryParseMediaId(string? iconUrl, out Guid mediaId)
    {
        mediaId = Guid.Empty;

        if (string.IsNullOrWhiteSpace(iconUrl))
            return false;

        var value = iconUrl.Trim();

        if (Guid.TryParse(value, out mediaId))
            return true;

        var lastSegment = value.Split('/', StringSplitOptions.RemoveEmptyEntries).LastOrDefault();
        return lastSegment is not null && Guid.TryParse(lastSegment, out mediaId);
    }

    private static string BuildSlug(string? slug, string name)
    {
        var rawValue = Normalize(slug) ?? name;

        return rawValue
            .ToLowerInvariant()
            .Replace(" ", "-");
    }

    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
