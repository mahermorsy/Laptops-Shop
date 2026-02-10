using LapshopPro.Models;
using Microsoft.EntityFrameworkCore;

namespace LapshopPro.BuinessLogic
{
    public interface IItemsTypes
    {
        public List<TbItemType> GetItemsTypeList();
        public TbItemType? FindByID(int? id);
        public bool Save(TbItemType item);
        public bool Delete(int itemid);
    }

    public class ClsItemsTypes : IItemsTypes
    {
        private readonly LapShopContext _context;

        // ✅ Constructor
        public ClsItemsTypes(LapShopContext context)
        {
            _context = context;
        }

        public List<TbItemType> GetItemsTypeList()
        {
            try
            {
                var ItemsTypeList = _context.TbItemTypes
                    .Where(a => a.CurrentState == 1)
                    .ToList();
                return ItemsTypeList;
            }
            catch
            {
                return new List<TbItemType>();
            }
        }

        public TbItemType? FindByID(int? id)
        {
            try
            {
                return _context.TbItemTypes
                    .FirstOrDefault(c => c.ItemTypeId == id && c.CurrentState == 1);
            }
            catch
            {
                return null;
            }
        }

        public bool Save(TbItemType item)
        {
            try
            {
                if (item.ItemTypeId == 0)
                {
                    item.CurrentState = 1;
                    _context.TbItemTypes.Add(item);
                }
                else
                {
                    _context.Entry(item).State = EntityState.Modified;
                }

                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Delete(int itemid)
        {
            try
            {
                TbItemType item = FindByID(itemid);
                if (item == null)
                    return false;

                item.CurrentState = 0;
                _context.Entry(item).State = EntityState.Modified;
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}