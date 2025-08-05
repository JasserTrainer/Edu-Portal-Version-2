using Microsoft.AspNetCore.Mvc;

namespace EduPortal.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return RedirectToAction("Index", "Collages");
        }
    }
}
