namespace FreelanceAze_Backend.Application.DTOs.Job;

public class AdminJobFilterDto
{
    public string? Search { get; set; }
    public Guid? CategoryId { get; set; }
    public string? Status { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class AdminJobMediaDto
{
    public Guid Id { get; set; }
    public string Url { get; set; } = string.Empty;
    public string Type { get; set; } = "image";
    public bool IsPrimary { get; set; }
    public int SortOrder { get; set; }
}

public class AdminJobDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public decimal Budget { get; set; }
    public string OwnerId { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Visibility { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? CoverImageUrl { get; set; }
    public List<AdminJobMediaDto> Media { get; set; } = new();
    public List<string> Tags { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

public class UpdateAdminJobRequestDto
{
    public string Title { get; set; } = string.Empty;
    public Guid CategoryId { get; set; }
    public decimal Budget { get; set; }
    public string Status { get; set; } = "pending";
    public string Visibility { get; set; } = "visible";
    public string Description { get; set; } = string.Empty;
    public string? CoverImageUrl { get; set; }
    public List<UpdateAdminJobMediaItemDto> Media { get; set; } = new();
    public List<string> Tags { get; set; } = new();
}

public class UpdateAdminJobMediaItemDto
{
    public string? Id { get; set; }
    public string Url { get; set; } = string.Empty;
    public string Type { get; set; } = "image";
    public bool IsPrimary { get; set; }
    public int SortOrder { get; set; }
}

public class ChangeAdminJobStatusRequestDto
{
    public string Status { get; set; } = "pending";
}

public class ChangeAdminJobVisibilityRequestDto
{
    public string Visibility { get; set; } = "visible";
}

public class AddAdminJobMediaRequestDto
{
    public string Url { get; set; } = string.Empty;
    public string Type { get; set; } = "image";
    public bool IsPrimary { get; set; }
}

public class ReorderAdminJobMediaRequestDto
{
    public List<Guid> MediaIds { get; set; } = new();
}
