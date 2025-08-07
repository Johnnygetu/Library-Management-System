using Microsoft.AspNetCore.Mvc;

namespace library_management_system.Controllers
{
    [Route("/")]
    public class RedirectController : Controller
    {
        [HttpGet("")]
        public IActionResult Index()
        {
            var user = HttpContext.User;

            if (user.Identity.IsAuthenticated)
            {
                if (user.IsInRole("Admin"))
                {
                    ViewBag.Role = "Admin";
                    return LocalRedirect("/admin");
                }
                else if (user.IsInRole("Librarian"))
                {
                    ViewBag.Role = "Librarian";
                    return LocalRedirect("/books");
                }
            }
            return LocalRedirect("/auth/login");
        }
        [HttpGet("accessdenied")]
        public IActionResult AccessDenied()
        {
            return View("AccessDenied");
        }
    }
}
