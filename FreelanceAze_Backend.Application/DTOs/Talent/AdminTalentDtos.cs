namespace FreelanceAze_Backend.Application.DTOs.Talent;

public class AdminTalentFilterDto
{
    public string? Search { get; set; }
    public string? Status { get; set; }
    public string? Featured { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class AdminTalentDto
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Skill { get; set; } = string.Empty;
    public string? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public decimal Rating { get; set; }
    public string? ImageUrl { get; set; }
    public string Status { get; set; } = string.Empty;
    public bool Featured { get; set; }
    public string? Bio { get; set; }
}

public class CreateAdminTalentRequestDto
{
    public string Name { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Skill { get; set; } = string.Empty;
    public string? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public decimal Rating { get; set; }
    public string? ImageUrl { get; set; }
    public string Status { get; set; } = "active";
    public bool Featured { get; set; }
    public string? Bio { get; set; }
}

public class UpdateAdminTalentRequestDto : CreateAdminTalentRequestDto
{
}

public class ChangeAdminTalentStatusRequestDto
{
    public string Status { get; set; } = "active";
}

public class ChangeAdminTalentFeaturedRequestDto
{
    public bool Featured { get; set; }
}

public class UpdateAdminTalentAvatarRequestDto
{
    public string ImageUrl { get; set; } = string.Empty;
}
