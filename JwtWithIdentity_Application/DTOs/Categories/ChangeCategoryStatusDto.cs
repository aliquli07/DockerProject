using JwtWithIdentity_Domain.Enums;

namespace JwtWithIdentity_Application.DTOs.Categories;

public class ChangeCategoryStatusDto
{
    public CategoryStatus Status { get; set; }
}