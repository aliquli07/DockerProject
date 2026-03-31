using FreelanceAze_Backend.Domain.Common;

namespace FreelanceAze_Backend.Domain.Entities;

public class UserSecurityPreference : BaseEntity
{
    public string UserId { get; set; } = null!;
    public AppUser User { get; set; } = null!;

    public bool TwoFactorEnabled { get; set; }
    public bool LoginAlerts { get; set; } = true;
    public bool SessionLock { get; set; }
}
