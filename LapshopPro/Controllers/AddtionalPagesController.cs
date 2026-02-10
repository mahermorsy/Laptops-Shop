using LapshopPro.BuinessLogic;
using Microsoft.AspNetCore.Mvc;

namespace LapshopPro.Controllers
{
    public class AddtionalPagesController : Controller
    {
        private readonly IAddtionalPages _IAddtionalPages;
        public AddtionalPagesController(IAddtionalPages IAddtionalPages)
        {
            _IAddtionalPages = IAddtionalPages;
        }   
        public IActionResult Index(int Pageid)
        {
            var Page = _IAddtionalPages.FindByID(Pageid);    
            return View(Page);
        }
    }
}
