using FreelanceAze_Backend.Domain.Common;
using FreelanceAze_Backend.Domain.Enums;

namespace FreelanceAze_Backend.Domain.Entities;

public class VerificationTicket : BaseEntity
{
    public string UserId { get; set; } = null!;
    public AppUser User { get; set; } = null!;

    public string Subject { get; set; } = null!;
    public string Message { get; set; } = null!;
    public string? PortfolioUrl { get; set; }

    public VerificationTicketStatus Status { get; set; } = VerificationTicketStatus.Pending;
    public string? AdminNote { get; set; }
    public DateTime? ReviewedAt { get; set; }
}
