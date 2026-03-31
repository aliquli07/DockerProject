using FreelanceAze_Backend.Domain.Common;

namespace FreelanceAze_Backend.Domain.Entities;

public class WorkspaceReview : BaseEntity
{
    public string UserId { get; set; } = null!;
    public AppUser User { get; set; } = null!;

    public string Author { get; set; } = null!;
    public string Project { get; set; } = null!;
    public string Role { get; set; } = "received";
    public int Rating { get; set; }
    public string Status { get; set; } = "visible";
    public string Comment { get; set; } = null!;
}
