    using BusinessLayer;
using LapshopPro.BuinessLogic;
using LapshopPro.Models;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;

namespace LapshopPro.Controllers
{

    public class HomeController : Controller
    {

        IItems Object;
        ISlidrers _Sliders;
        ICategories _Categories;
        private readonly LapShopContext _context;
        public HomeController(LapShopContext context, IItems items, ISlidrers sliders, ICategories categories)
        {
            _context = context;
            Object = items;
            _Sliders = sliders;
            _Categories = categories;
        }

        //public IActionResult Index(){

        //    var Categories = _context.TbCategories.
        //    Where(S => S.CategoryName.Contains("A") && S.CreatedDate == DateTime.Now) //S.CreatedDate.Year<2025
        //    .OrderByDescending(a => a.CategoryId).
        //     /*ThenBy(a => a.CreatedDate).*/Select(s => new TbCategory()
        //     {
        //         CategoryName = s.CategoryName,
        //         CategoryId = s.CategoryId,
        //     })
        //     .ToList(); //select * from TbCategories

        //    /*  Class To Join Data Retrival
        //      public class ItemsCategries
        //  {
        //      public int Id { get; set; }
        //      public string ItemName { get; set; }
        //      public string CategoryName { get; set; }
        //  }
        //  var SumListItems = CTX.TbItems.Sum(S => S.SalesPrice);
        //       ViewBag.ListItems = CTX.TbItems.Sum(S => S.SalesPrice); //Sum Sales Price For All Items. 

        //       ViewBag.QueryList = (from Ite in CTX.TbItems
        //                            join Categ in CTX.TbCategories
        //                            on Ite.CategoryId equals Categ.CategoryId
        //                            where Ite.SalesPrice > 200 && Ite.PurchasePrice < 10
        //                            select new ItemsCategries()
        //                            {
        //                                Id = Ite.CategoryId,
        //                                ItemName = Ite.ItemName,
        //                                CategoryName = Categ.CategoryName,

        //                            }).OrderBy(s => s.Id).ToList();

        //       ViewBag.QueryThirdWay = CTX.TbItems.FromSqlRaw("select * from TbItems");
        //       ViewBag.QueryFourthWay = CTX.Database.ExecuteSqlRaw(""); //This Function Takes Parameters might use Storedprocedure */

        //    VmHomepage ViewHPage = new VmHomepage();
        //    ViewHPage.LstNewItems = Object.GetListItemList(null, null).Skip(0).Take(30).ToList();
        //    ViewHPage.LstAllItems = Object.GetListItemList(null,null).Skip(30).Take(030).ToList();
        //    ViewHPage.LstRecommendedItems = Object.GetListItemList(null, null).Skip(50).Take(7).ToList();
        //    ViewHPage.LstCategories = _context.TbCategories.ToList();
        //    ViewHPage.LstFreeDelivery = Object.GetListItemList(null,null).Skip(57).Take(10).ToList();

        //    return View(ViewHPage);
        //    } 
        //}
        public IActionResult Index()
        {
            // 1. اسحب الداتا كلها مرة واحدة في متغير واحد
            var allItems = Object.GetListItemList(null, null).ToList();

            VmHomepage ViewHPage = new VmHomepage();

            // 2. قطع من المتغير اللي في الرامات (سرعة خيالية مقارنة بالداتا بيز)
            ViewHPage.LstNewItems = allItems.Skip(0).Take(30).ToList();
            ViewHPage.LstAllItems = allItems.Skip(30).Take(30).ToList();
            ViewHPage.LstRecommendedItems = allItems.Skip(60).Take(7).ToList();
            ViewHPage.LstFreeDelivery = allItems.Skip(67).Take(10).ToList();
            ViewHPage.LstSliders = _Sliders.GetAllSliders();
            ViewHPage.LstCategories = _Categories.GetAllCategory().Take(4).ToList();

            return View(ViewHPage);
        }
    }
}
