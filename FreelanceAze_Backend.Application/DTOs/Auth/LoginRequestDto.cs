using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FreelanceAze_Backend.Application.DTOs.Auth;
public class LoginRequestDto
{
    public string EmailOrUserName { get; set; } = null!;
    public string Password { get; set; } = null!;
    public bool RememberMe { get; set; } = false;
}
