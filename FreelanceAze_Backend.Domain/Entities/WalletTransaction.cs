using FreelanceAze_Backend.Domain.Common;

namespace FreelanceAze_Backend.Domain.Entities;

public class WalletTransaction : BaseEntity
{
    public string UserId { get; set; } = null!;
    public AppUser User { get; set; } = null!;

    public string Type { get; set; } = "income";
    public string Title { get; set; } = null!;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public string Status { get; set; } = "completed";
    public string? Method { get; set; }
    public string? Reference { get; set; }
    public string? Provider { get; set; }
    public string? ProviderReference { get; set; }
    public string? MetadataJson { get; set; }
}
