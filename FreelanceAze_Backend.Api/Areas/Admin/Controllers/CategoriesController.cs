using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Categories;
using FreelanceAze_Backend.Application.Interfaces.Services.Categories;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceAze_Backend.Api.Areas.Admin.Controllers;

[Route("api/admin/categories")]
public class CategoriesController : AdminAreaControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    [AuditTrail("Admin / Kateqoriyalar", "kateqoriya siyahisinin açilmasi", "Kateqoriya siyahisi açildi.", FailureMessage = "Kateqoriya siyahisini açmaq mümkün olmadi.", IncludeRequestData = false)]
    public async Task<IActionResult> GetAll([FromQuery] CategoryFilterDto request)
    {
        var result = await _categoryService.GetAllAsync(request);
        return Ok(ApiResponse<PagedResultDto<CategoryListItemDto>>.Succeed(result));
    }

    [HttpGet("{id:guid}")]
    [AuditTrail("Admin / Kateqoriyalar", "kateqoriya detalinin açilmasi", "Kateqoriya detali açildi.", FailureMessage = "Kateqoriya detalini açmaq mümkün olmadi.", IncludeRequestData = false)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _categoryService.GetByIdAsync(id);

        if (result is null)
            return NotFound(ApiResponse<string>.Fail("Category not found."));

        return Ok(ApiResponse<CategoryListItemDto>.Succeed(result));
    }

    [HttpPost]
    [AuditTrail("Admin / Kateqoriyalar", "kateqoriya yaradilmasi", "Yeni kateqoriya yaradildi.", FailureMessage = "Kateqoriya yaratmaq mümkün olmadi.")]
    public async Task<IActionResult> Create([FromBody] CreateCategoryDto request)
    {
        var id = await _categoryService.CreateAsync(request);
        return Ok(ApiResponse<Guid>.Succeed(id, "Category created successfully."));
    }

    [HttpPut("{id:guid}")]
    [AuditTrail("Admin / Kateqoriyalar", "kateqoriya yenil?nm?si", "Kateqoriya yenil?ndi.", FailureMessage = "Kateqoriyani yenil?m?k mümkün olmadi.")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCategoryDto request)
    {
        var result = await _categoryService.UpdateAsync(id, request);
        return Ok(ApiResponse<CategoryListItemDto>.Succeed(result));
    }

    [HttpPatch("{id:guid}/status")]
    [AuditTrail("Admin / Kateqoriyalar", "kateqoriya statusunun d?yisdirilm?si", "Kateqoriya statusu d?yisdirildi.", FailureMessage = "Kateqoriya statusunu d?yisdirm?k mümkün olmadi.")]
    public async Task<IActionResult> ChangeStatus(Guid id, [FromBody] ChangeCategoryStatusDto request)
    {
        var result = await _categoryService.ChangeStatusAsync(id, request);
        return Ok(ApiResponse<CategoryListItemDto>.Succeed(result));
    }

    [HttpDelete("{id:guid}")]
    [AuditTrail("Admin / Kateqoriyalar", "kateqoriyanin silinm?si", "Kateqoriya silindi.", FailureMessage = "Kateqoriyani silm?k mümkün olmadi.", IncludeRequestData = false)]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _categoryService.DeleteAsync(id);
        return Ok(ApiResponse<string>.Succeed("Category deleted successfully."));
    }
}
