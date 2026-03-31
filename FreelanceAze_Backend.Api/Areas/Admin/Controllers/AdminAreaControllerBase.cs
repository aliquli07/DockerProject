using FreelanceAze_Backend.Application.Common.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceAze_Backend.Api.Areas.Admin.Controllers;

[Area("Admin")]
[ApiController]
[Authorize(Roles = RoleConstants.Admin)]
public abstract class AdminAreaControllerBase : ControllerBase
{
}
