using JwtWithIdentity_Application.DTOs.Categories;

namespace JwtWithIdentity_Application.Interfaces.Services.Categories;

public interface ICategoryService
{
    Task<List<CategoryListItemDto>> GetAllAsync();
    Task<CategoryListItemDto?> GetByIdAsync(Guid id);
    Task<Guid> CreateAsync(CreateCategoryDto request);
    Task UpdateAsync(Guid id, UpdateCategoryDto request);
    Task ChangeStatusAsync(Guid id, ChangeCategoryStatusDto request);
    Task DeleteAsync(Guid id);
}