namespace FreelanceAze_Backend.Application.DTOs.Pricing;

public class AdminPricingFilterDto
{
    public string? Search { get; set; }
    public string? Status { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class AdminPricingDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? Badge { get; set; }
    public string Status { get; set; } = string.Empty;
    public List<string> Features { get; set; } = new();
}

public class CreateAdminPricingRequestDto
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? Badge { get; set; }
    public string Status { get; set; } = "active";
    public List<string> Features { get; set; } = new();
}

public class UpdateAdminPricingRequestDto : CreateAdminPricingRequestDto
{
}
