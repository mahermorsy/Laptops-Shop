using LapshopPro.Models;

namespace LapshopPro.BuinessLogic
{
    public interface ICategories
    {
        public List<TbCategory> GetAllCategory();
        public TbCategory? FindByID(int id);
        public bool Save(TbCategory category);
        public bool Delete(int categoryID);
    }

    public class ClsCategories : ICategories
    {
        private readonly LapShopContext _context;

        // ✅ Constructor يستقبل Context من DI
        public ClsCategories(LapShopContext context)
        {
            _context = context;
        }

        public List<TbCategory> GetAllCategory()
        {
            try
            {
                var listCategories = _context.TbCategories
                    .Where(a => a.CurrentState == 1)
                    .ToList();
                return listCategories;
            }
            catch (Exception ex)
            {
                // TODO: Log exception
                return new List<TbCategory>();
            }
        }

        public TbCategory? FindByID(int id)
        {
            try
            {
                return _context.TbCategories
                    .FirstOrDefault(c => c.CategoryId == id && c.CurrentState == 1);
            }
            catch (Exception ex)
            {
                // TODO: Log exception
                return null;
            }
        }

        public bool Save(TbCategory category)
        {
            try
            {
                if (category.CategoryId == 0)
                {
                    category.CreatedBy = "1";
                    category.CreatedDate = DateTime.Now;
                    _context.TbCategories.Add(category);
                }
                else
                {
                    category.CreatedBy = "5";
                    category.CreatedDate = DateTime.Now;
                    _context.Entry(category).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                }

                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                // TODO: Log exception
                return false;
            }
        }

        public bool Delete(int categoryID)
        {
            try
            {
                TbCategory? category = FindByID(categoryID);

                if (category == null)
                    return false;

                category.CurrentState = 0;
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                // TODO: Log exception
                return false;
            }
        }
    }
}