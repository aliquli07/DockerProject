using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Domain.Common;
using FreelanceAze_Backend.Domain.Enums;

namespace FreelanceAze_Backend.Domain.Entities;

public class JobPost : BaseEntity
{
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;

    public decimal Budget { get; set; }
    public BudgetType BudgetType { get; set; } = BudgetType.Fixed;

    public JobStatus Status { get; set; } = JobStatus.Pending;
    public JobVisibility Visibility { get; set; } = JobVisibility.Visible;
    public DateTime? ExpiresAt { get; set; }

    public string? ProjectLength { get; set; }
    public string? CoverImageUrl { get; set; }

    public string UserId { get; set; } = null!;
    public AppUser User { get; set; } = null!;

    public Guid CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public ICollection<JobPostMedia> MediaItems { get; set; } = new List<JobPostMedia>();
}
