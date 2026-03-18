using JwtWithIdentity_Domain.Common;
using JwtWithIdentity_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JwtWithIdentity_Domain.Entities;

public class Category : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Slug { get; set; } = null!;
    public CategoryStatus Status { get; set; } = CategoryStatus.Active;
    public string? IconUrl { get; set; }

    public ICollection<JobPost> JobPosts { get; set; } = new List<JobPost>();
}
