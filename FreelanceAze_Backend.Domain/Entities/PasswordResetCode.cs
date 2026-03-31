using FreelanceAze_Backend.Domain.Common;

namespace FreelanceAze_Backend.Domain.Entities;

public class PasswordResetCode : BaseEntity
{
    public string UserId { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string ResetToken { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
    public bool IsUsed { get; set; }
    public DateTime? UsedAt { get; set; }

    public AppUser User { get; set; } = null!;
}
