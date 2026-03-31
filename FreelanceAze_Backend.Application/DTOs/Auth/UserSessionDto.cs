using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FreelanceAze_Backend.Application.DTOs.Auth;

public class UserSessionDto
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Surname { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string UserName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? AvatarUrl { get; set; }
    public string? Country { get; set; }
    public string Status { get; set; } = null!;
    public bool IsVerified { get; set; }
    public string VerificationStatus { get; set; } = null!;
    public IList<string> Roles { get; set; } = new List<string>();
}
