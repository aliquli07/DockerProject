using Microsoft.AspNetCore.Mvc;

namespace JwtWithIdentity_Api.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
