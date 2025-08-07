using Microsoft.AspNetCore.Mvc;

namespace library_management_system.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
