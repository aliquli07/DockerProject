using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FreelanceAze_Backend.Domain.Entities;

public class RefreshToken : BaseEntity
{
    public string UserId { get; set; } = null!;
    public AppUser User { get; set; } = null!;

    public string Token { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }

    public DateTime? RevokedAt { get; set; }
    public bool IsRevoked { get; set; } = false;
}
