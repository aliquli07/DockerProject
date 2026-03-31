using FreelanceAze_Backend.Domain.Enums;

namespace FreelanceAze_Backend.Application.DTOs.Categories;

public class UpdateCategoryDto
{
    public string Name { get; set; } = null!;
    public string? Slug { get; set; }
    public string? IconUrl { get; set; }
    public Guid? IconMediaId { get; set; }
    public CategoryStatus Status { get; set; }
}
