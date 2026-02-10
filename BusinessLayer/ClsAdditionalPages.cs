using Domains;
using LapshopPro.Models;
using Microsoft.EntityFrameworkCore;

namespace LapshopPro.BuinessLogic
{
    public interface IAddtionalPages
    {
        public List<TbAdditionalPages> GetAllItems();
        public TbAdditionalPages? FindByID(int? PageId);
        public bool Save(TbAdditionalPages PageData);
        public bool Delete(int PageId);
    }
    public class ClsAdditionalPages : IAddtionalPages
    {
        private readonly LapShopContext _context;
        // ✅ Constructor يستقبل Context من DI
        public ClsAdditionalPages(LapShopContext context)
        {
            _context = context;
        }
        public List<TbAdditionalPages> GetAllItems()
        {
            try
            {
                var AdditionalPages = _context.TbAdditionalPages.Where(a =>a.CurrentState == 1 ).ToList();
                return AdditionalPages;
            }
            catch (Exception)
            {
                return new List<TbAdditionalPages>();
            }
        }
        public TbAdditionalPages? FindByID(int? PageId)
        {
            try
            {
                return _context.TbAdditionalPages.FirstOrDefault(c => c.AdditionalPageId == PageId &&
                c.CurrentState==1);
            }
            catch (Exception)
            {
                return null;
            }
        }
        public bool Save(TbAdditionalPages PageData)
        {
            try
            {
                if (PageData.AdditionalPageId == 0)
                {
                    PageData.CreatedDate = DateTime.Now;
                    PageData.UpdatedBy = "1";
                    PageData.CurrentState = 1;  
                    _context.TbAdditionalPages.Add(PageData);
                }
                else
                {
                    PageData.UpdatedBy = "1";
                    PageData.UpdatedDate = DateTime.Now;
                    _context.Entry(PageData).State = EntityState.Modified;
                }

                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool Delete(int PageId)
        {
            try
            {
                TbAdditionalPages item = FindByID(PageId);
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