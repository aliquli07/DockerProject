using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtWithIdentity_Api.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/admin/dashboard")]
public class DashboardController : ControllerBase
{
    [HttpGet]
    public IActionResult GetOverview()
    {
        return Ok(new
        {
            totalUsers = 0,
            totalFreelancers = 0,
            totalJobs = 0,
            activeCategories = 0
        });
    }
}