namespace FreelanceAze_Backend.Application.DTOs.Categories;

public class CreateCategoryDto
{
    public string Name { get; set; } = null!;
    public string? Slug { get; set; }
    public string? IconUrl { get; set; }
    public Guid? IconMediaId { get; set; }
    public string? Status { get; set; }
}
