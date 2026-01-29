using Microsoft.AspNetCore.Mvc;

namespace Pos.Api.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
