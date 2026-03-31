using FreelanceAze_Backend.Domain.Common;

namespace FreelanceAze_Backend.Domain.Entities;

public class WalletTransaction : BaseEntity
{
    public string UserId { get; set; } = null!;
    public AppUser User { get; set; } = null!;

    public string Type { get; set; } = "income";
    public string Title { get; set; } = null!;
    public decimal Amount { get; set; }
    public string Status { get; set; } = "completed";
    public string? Method { get; set; }
}
