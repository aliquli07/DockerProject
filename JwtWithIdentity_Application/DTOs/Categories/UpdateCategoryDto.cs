using JwtWithIdentity_Domain.Enums;

namespace JwtWithIdentity_Application.DTOs.Categories;

public class UpdateCategoryDto
{
    public string Name { get; set; } = null!;
    public Guid? IconMediaId { get; set; }
    public CategoryStatus Status { get; set; }
}