using Microsoft.AspNetCore.Mvc;

namespace JwtWithIdentity_Api.Controllers
{
    public class ToDoItemsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
