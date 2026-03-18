using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JwtWithIdentity_Application.DTOs.Auth;

public class LogoutRequestDto
{
    public string RefreshToken { get; set; } = null!;
}
