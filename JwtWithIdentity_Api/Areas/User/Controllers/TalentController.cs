using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtWithIdentity_Api.Areas.User.Controllers
{
    [Area("User")]
    [Authorize]
    [ApiController]
    [Route("api/user/[controller]")]
    public class TalentController : Controller
    {
       
       
    }
}
