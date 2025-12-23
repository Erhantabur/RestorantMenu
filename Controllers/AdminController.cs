using Microsoft.AspNetCore.Mvc;

namespace RestorantMenu.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
