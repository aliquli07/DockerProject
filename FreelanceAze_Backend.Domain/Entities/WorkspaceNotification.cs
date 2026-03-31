using FreelanceAze_Backend.Domain.Common;

namespace FreelanceAze_Backend.Domain.Entities;

public class WorkspaceNotification : BaseEntity
{
    public string UserId { get; set; } = null!;
    public AppUser User { get; set; } = null!;

    public string Type { get; set; } = "general";
    public string Title { get; set; } = null!;
    public string Message { get; set; } = null!;
    public bool IsRead { get; set; }
    public string? ActionUrl { get; set; }
}
