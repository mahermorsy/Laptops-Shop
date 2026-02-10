using LapshopPro.Models;
using Microsoft.EntityFrameworkCore;

namespace LapshopPro.BuinessLogic
{
    public interface IItems
    {
        public List<VwItem> GetListItemList(int? Categoryid, int? ItemTypeid);
        public List<VwItem> GetRecommendedItemList(int Itemid);
        public List<TbItem> GetAllItems();
        public TbItem? FindByID(int? id);
        public VwItem? FindByIDVwItem(int? id);
        public bool Save(TbItem item);
        public bool Delete(int itemid);
    }

    public class ClsItems : IItems
    {
        private readonly LapShopContext _context;

        // ✅ Constructor يستقبل Context من DI
        public ClsItems(LapShopContext context)
        {
            _context = context;
        }

        public List<VwItem> GetListItemList(int? Categoryid, int? ItemTypeid)
        {
            try
            {
                var ItemsList = _context.VwItems.Where(a =>
                    (a.CategoryId == Categoryid || Categoryid == null || Categoryid == 0)
                    &&
                    (a.ItemTypeId == ItemTypeid || ItemTypeid == null || ItemTypeid == 0)
                    &&
                    (a.CurrentState == 1)
                    &&
                    (!string.IsNullOrEmpty(a.ImageName))
                    )
                    .OrderByDescending(a => a.CreatedDate)
                    .ToList();

                return ItemsList;
            }
            catch
            {
                return new List<VwItem>();
            }
        }
        public List<VwItem> GetRecommendedItemList(int Itemid)
        {
            try
            {
                var Item = FindByID(Itemid);
                var ItemsList = _context.VwItems.Where(a =>
                    (a.SalesPrice <= Item.SalesPrice + 50 && a.SalesPrice >= Item.SalesPrice - 50)
                    &&(a.CurrentState == 1))
                    .OrderByDescending(a => a.CreatedDate)
                    .ToList();

                return ItemsList;
            }
            catch
            {
                return new List<VwItem>();
            }
        }
        public VwItem? FindByIDVwItem(int? id) {
            try
            {
              return _context.VwItems.FirstOrDefault(a => a.ItemId == id && a.CurrentState == 1);
            }
            catch (Exception)
            {
                return new VwItem();
            }
        }
        public List<TbItem> GetAllItems()
        {
            try
            {
                var ListItems = _context.TbItems.ToList();
                return ListItems;
            }
            catch (Exception)
            {
                return new List<TbItem>();
            }
        }

        public TbItem? FindByID(int? id)
        {
            try
            {
                return _context.TbItems.FirstOrDefault(c => c.ItemId == id && c.CurrentState == 1);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public bool Save(TbItem item)
        {
            try
            {
                if (item.ItemId == 0)
                {
                    item.CreatedDate = DateTime.Now;
                    item.UpdatedBy = "1";
                    item.CurrentState = 1;
                    _context.TbItems.Add(item);
                }
                else
                {
                    item.UpdatedBy = "1";
                    item.UpdatedDate = DateTime.Now;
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
                TbItem item = FindByID(itemid);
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