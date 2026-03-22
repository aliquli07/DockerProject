using JwtWithIdentity_Application.DTOs.Categories;
using JwtWithIdentity_Application.Interfaces.Repositories;
using JwtWithIdentity_Application.Interfaces.Services.Categories;
using JwtWithIdentity_Domain.Entities;
using JwtWithIdentity_Domain.Enums;

namespace JwtWithIdentity_Application.Services.Categories;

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

    public async Task<List<CategoryListItemDto>> GetAllAsync()
    {
        var categories = await _categoryRepository.GetAllAsync();

        return categories
            .OrderByDescending(x => x.CreatedAt)
            .Select(Map)
            .ToList();
    }

    public async Task<CategoryListItemDto?> GetByIdAsync(Guid id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        return category is null ? null : Map(category);
    }

    public async Task<Guid> CreateAsync(CreateCategoryDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new InvalidOperationException("Category name is required.");

        var name = request.Name.Trim();

        if (await _categoryRepository.ExistsByNameAsync(name))
            throw new InvalidOperationException("Category already exists.");

        if (request.IconMediaId.HasValue)
        {
            var exists = await _appMediaRepository.ExistsAsync(request.IconMediaId.Value);
            if (!exists)
                throw new InvalidOperationException("Selected image was not found.");
        }

        var category = new Category
        {
            Name = name,
            Slug = GenerateSlug(name),
            Status = CategoryStatus.Active,
            IconMediaId = request.IconMediaId
        };

        await _categoryRepository.AddAsync(category);
        await _unitOfWork.CommitAsync();

        return category.Id;
    }

    public async Task UpdateAsync(Guid id, UpdateCategoryDto request)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category is null)
            throw new KeyNotFoundException("Category not found.");

        if (string.IsNullOrWhiteSpace(request.Name))
            throw new InvalidOperationException("Category name is required.");

        var name = request.Name.Trim();

        if (await _categoryRepository.ExistsByNameAsync(name, id))
            throw new InvalidOperationException("Category already exists.");

        if (request.IconMediaId.HasValue)
        {
            var exists = await _appMediaRepository.ExistsAsync(request.IconMediaId.Value);
            if (!exists)
                throw new InvalidOperationException("Selected image was not found.");
        }

        category.Name = name;
        category.Slug = GenerateSlug(name);
        category.Status = request.Status;
        category.IconMediaId = request.IconMediaId;

        _categoryRepository.Update(category);
        await _unitOfWork.CommitAsync();
    }

    public async Task ChangeStatusAsync(Guid id, ChangeCategoryStatusDto request)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category is null)
            throw new KeyNotFoundException("Category not found.");

        category.Status = request.Status;

        _categoryRepository.Update(category);
        await _unitOfWork.CommitAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category is null)
            throw new KeyNotFoundException("Category not found.");

        _categoryRepository.SoftDelete(category);
        await _unitOfWork.CommitAsync();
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

    private static string GenerateSlug(string text)
    {
        return text.Trim().ToLowerInvariant().Replace(" ", "-");
    }
}