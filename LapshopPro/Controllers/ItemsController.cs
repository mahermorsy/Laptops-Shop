using LapshopPro.BuinessLogic;
using LapshopPro.Models;
using Microsoft.AspNetCore.Mvc;

namespace LapshopPro.Controllers
{
    public class ItemsController : Controller
    {
   
        IItems ItemDatal;
        IItemImages TitemImages;
        public ItemsController(IItems Object, IItemImages itemImages) 
        {
            ItemDatal = Object;
            TitemImages = itemImages;
        }
        public IActionResult ItemList()
        {
            return View();

        }
        
        public IActionResult ItemDetails(int Itemid)
        {
            //if ((Permission & Delete ) != Delete) 
            //{
            // Console.WriteLine("You don't have permission to Delete items.");           
            //}

            VmItemDetails VMIT = new VmItemDetails();
            VMIT.VWItem = ItemDatal.FindByIDVwItem(Itemid);
            VMIT.ListItemImagaes = TitemImages.FindByItemID(Itemid);
            VMIT.ListRecommendedItems = ItemDatal.GetRecommendedItemList(Itemid).Take(20).ToList(); 
            
            return View(VMIT);
        }
    }
}
