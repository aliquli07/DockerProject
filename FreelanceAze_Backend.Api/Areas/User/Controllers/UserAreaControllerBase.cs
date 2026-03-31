using System.Diagnostics.CodeAnalysis;
using System.Security.Claims;
using FreelanceAze_Backend.Application.Common.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceAze_Backend.Api.Areas.User.Controllers;

[Area("User")]
[ApiController]
[Authorize]
public abstract class UserAreaControllerBase : ControllerBase
{
    protected bool TryGetCurrentUserId([NotNullWhen(true)] out string? userId)
    {
        userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return !string.IsNullOrWhiteSpace(userId);
    }

    protected IActionResult UnauthorizedResponse()
    {
        return Unauthorized(ApiResponse<string>.Fail("Unauthorized"));
    }
}
