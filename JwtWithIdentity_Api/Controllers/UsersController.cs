using Microsoft.AspNetCore.Mvc;

namespace JwtWithIdentity_Api.Controllers
{
    public class UsersController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
