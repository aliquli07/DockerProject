using JwtWithIdentity_Application.Common.Responses;
using JwtWithIdentity_Application.DTOs.Categories;
using JwtWithIdentity_Application.Interfaces.Services.Categories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtWithIdentity_Api.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/admin/categories")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _categoryService.GetAllAsync();
        return Ok(ApiResponse<List<CategoryListItemDto>>.Succeed(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _categoryService.GetByIdAsync(id);

        if (result is null)
            return NotFound(ApiResponse<string>.Fail("Category not found."));

        return Ok(ApiResponse<CategoryListItemDto>.Succeed(result));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCategoryDto request)
    {
        var id = await _categoryService.CreateAsync(request);
        return Ok(ApiResponse<Guid>.Succeed(id, "Category created successfully."));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCategoryDto request)
    {
        await _categoryService.UpdateAsync(id, request);
        return Ok(ApiResponse<string>.Succeed("Category updated successfully."));
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> ChangeStatus(Guid id, [FromBody] ChangeCategoryStatusDto request)
    {
        await _categoryService.ChangeStatusAsync(id, request);
        return Ok(ApiResponse<string>.Succeed("Category status updated successfully."));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _categoryService.DeleteAsync(id);
        return Ok(ApiResponse<string>.Succeed("Category deleted successfully."));
    }
}