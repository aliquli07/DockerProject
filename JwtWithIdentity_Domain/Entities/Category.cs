using JwtWithIdentity_Domain.Common;
using JwtWithIdentity_Domain.Enums;

namespace JwtWithIdentity_Domain.Entities;

public class Category : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Slug { get; set; } = null!;
    public CategoryStatus Status { get; set; } = CategoryStatus.Active;

    public Guid? IconMediaId { get; set; }
    public AppMedia? IconMedia { get; set; }

    public ICollection<JobPost> JobPosts { get; set; } = new List<JobPost>();
}