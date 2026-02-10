using LapshopPro.Models;
using Microsoft.EntityFrameworkCore;

namespace LapshopPro.BuinessLogic
{
    public interface IItemImages
    {

        public List<TbItemImage>? FindByItemID(int ItemId);

    }

    public class ClsItemsImages : IItemImages
    {
        private readonly LapShopContext _context;

        // ✅ Constructor يستقبل Context من DI
        public ClsItemsImages(LapShopContext context)
        {
            _context = context;
        }

        public List<TbItemImage> FindByItemID(int ItemId)
        {
            try
            {
                return _context.TbItemImages.Where(a => a.ItemId == ItemId).ToList();
            }
            catch (Exception)
            {
                return new List<TbItemImage>();
            }
        }

    
      
    }
}