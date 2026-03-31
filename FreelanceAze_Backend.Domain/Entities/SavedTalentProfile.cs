using FreelanceAze_Backend.Domain.Common;

namespace FreelanceAze_Backend.Domain.Entities;

public class SavedTalentProfile : BaseEntity
{
    public string UserId { get; set; } = null!;
    public AppUser User { get; set; } = null!;

    public Guid TalentProfileId { get; set; }
    public TalentProfile TalentProfile { get; set; } = null!;
}
