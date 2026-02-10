using LapshopPro.BuinessLogic;
using LapshopPro.Models;
using LapshopPro.Utalities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace LapshopPro.Areas.admin.Controllers
{
    [Authorize(Roles = "Admin,Data entry")] // When I am Logged In Only I can Access this Action Method
    [Area("admin")]
    public class ItemsController : Controller
    {
        private readonly IItems _clsItems;
        private readonly ICategories _clsCategories;
        private readonly IItemsTypes _clsItemsTypes;
        private readonly IOS _clsOS;

        public ItemsController(IItems items, ICategories categories, IItemsTypes itemsTypes, IOS os)
        {
            _clsItems = items;
            _clsCategories = categories;
            _clsItemsTypes = itemsTypes;
            _clsOS = os;
        }

        [AllowAnonymous] ///* Allow anonymous access to this action */  
        public IActionResult List()
        {
            ViewBag.Categories = _clsCategories.GetAllCategory();
            ViewBag.ItemsTypelist = _clsItemsTypes.GetItemsTypeList();
            ViewBag.SelectedCategoryId = 0;
            ViewBag.SelectedItemTypeId = 0;

            return View(_clsItems.GetListItemList(null, null));
        }

        public IActionResult Search(int? ID, int? id)
        {
            ViewBag.Categories = _clsCategories.GetAllCategory() ?? new List<TbCategory>();
            ViewBag.ItemsTypelist = _clsItemsTypes.GetItemsTypeList() ?? new List<TbItemType>();
            ViewBag.SelectedCategoryId = ID ?? 0;
            ViewBag.SelectedItemTypeId = id ?? 0;

            return View("List", _clsItems.GetListItemList(ID, id));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(TbItem itemData, List<IFormFile> Files)
        {
            ViewBag.Categories = _clsCategories.GetAllCategory();
            ViewBag.ItemType = _clsItemsTypes.GetItemsTypeList();
            ViewBag.OsList = _clsOS.GetAllOS();

            if (!ModelState.IsValid)
            {
                return View("Edit", itemData);
            }

            if (Files != null && Files.Count > 0 && Files[0].Length > 0)
            {
                itemData.ImageName = await Utality.UploadImage(Files, "Items");
            }

            _clsItems.Save(itemData);
            return RedirectToAction(nameof(List));
        }

        public IActionResult Edit(int? Itemid)
        {
            ViewBag.Categories = _clsCategories.GetAllCategory();
            ViewBag.ItemType = _clsItemsTypes.GetItemsTypeList();
            ViewBag.OsList = _clsOS.GetAllOS();

            var tbItem = new TbItem();
            if (Itemid != null)
            {
                tbItem = _clsItems.FindByID(Convert.ToInt32(Itemid));
            }

            return View(tbItem);
        }

        public IActionResult Delete(int Itemid)
        {
            _clsItems.Delete(Itemid);
            return RedirectToAction(nameof(List));
        }
    }
}