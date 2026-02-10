using Domains;
using LapshopPro.BuinessLogic;
using LapshopPro.Models;
using LapshopPro.Utalities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using static System.Net.Mime.MediaTypeNames;


namespace LapshopPro.Areas.admin.Controllers
{
    [Authorize(Roles = "Admin")]
    [Area("admin")]
    public class CategoriesController : Controller
    {
        public CategoriesController(ICategories Icategories) {

            clsCategories = Icategories;
        }
        ICategories clsCategories;
        public IActionResult List()
        {
            return View(clsCategories.GetAllCategory());
        }

        public IActionResult Edit(int CategoryId)
        {
            var category = new TbCategory();
            if (CategoryId != 0)
            {   
                category = clsCategories.FindByID(CategoryId);
            }
     
            return View(category);
        }
         
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>Save(TbCategory CatObject,List<IFormFile> Files)
        {
            if (!ModelState.IsValid) 
            {
                return View("Edit");
            }
            CatObject.ImageName = await Utality.UploadImage(Files, "Categories");//UploadImage(Files);
            clsCategories.Save(CatObject);
            return RedirectToAction("List");
        }

        public IActionResult Delete(int CategoryId) 
        {

            clsCategories.Delete(CategoryId);
            return RedirectToAction("List");
        

        }

      
    }
}

