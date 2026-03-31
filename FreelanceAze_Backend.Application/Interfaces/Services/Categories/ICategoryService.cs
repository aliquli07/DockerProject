using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Categories;

namespace FreelanceAze_Backend.Application.Interfaces.Services.Categories;

public interface ICategoryService
{
    Task<PagedResultDto<CategoryListItemDto>> GetAllAsync(CategoryFilterDto request);
    Task<CategoryListItemDto?> GetByIdAsync(Guid id);
    Task<Guid> CreateAsync(CreateCategoryDto request);
    Task<CategoryListItemDto> UpdateAsync(Guid id, UpdateCategoryDto request);
    Task<CategoryListItemDto> ChangeStatusAsync(Guid id, ChangeCategoryStatusDto request);
    Task DeleteAsync(Guid id);
}
