using JwtWithIdentity_Domain.Entities;
using JwtWithIdentity_Domain.Common;
using JwtWithIdentity_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JwtWithIdentity_Domain.Entities;

public class TalentProfile : BaseEntity
{
    public string UserId { get; set; } = null!;
    public AppUser User { get; set; } = null!;

    public string Title { get; set; } = null!;
    public string MainSkill { get; set; } = null!;
    public decimal Rating { get; set; } = 0;

    public string? ImageUrl { get; set; }
    public string? Bio { get; set; }

    public bool IsFeatured { get; set; } = false;
    public TalentStatus Status { get; set; } = TalentStatus.Active;
}
