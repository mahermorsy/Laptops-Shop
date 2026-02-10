using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LapshopPro.Areas.admin.Controllers
{
    [Authorize(Roles = "Admin")]
    [Area("admin")]

    public class HomeController : Controller
    {

        public IActionResult Index()
        {
            return View();
        }
    }
}
