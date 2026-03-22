namespace JwtWithIdentity_Application.DTOs.Categories;

public class CreateCategoryDto
{
    public string Name { get; set; } = null!;
    public Guid? IconMediaId { get; set; }
}