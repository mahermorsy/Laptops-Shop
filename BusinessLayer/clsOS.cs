using Domains;
using LapshopPro.Models;
using Microsoft.EntityFrameworkCore;

namespace LapshopPro.BuinessLogic
{
    public interface IOS
    {
        public List<TbO> GetAllOS();
        public TbO? FindByID(int OSid);
        public bool Save(TbO OSObject);
        public bool Delete(int OSid);
    }

    public class clsOS : IOS
    {
        private readonly LapShopContext _context;

        // ✅ Constructor
        public clsOS(LapShopContext context)
        {
            _context = context;
        }

        public List<TbO> GetAllOS()
        {
            try
            {
                var ListOS = _context.TbOs
                    .Where(a => a.CurrentState == 1)
                    .ToList();
                return ListOS;
            }
            catch (Exception)
            {
                return new List<TbO>();
            }
        }

        public TbO? FindByID(int OSid)
        {
            try
            {
                return _context.TbOs.FirstOrDefault(c => c.OsId == OSid && c.CurrentState == 1);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public bool Save(TbO OSObject)
        {
            try
            {
                if (OSObject.OsId == 0)
                {
                    OSObject.CreatedBy = "5";
                    OSObject.CreatedDate = DateTime.Now;
                    OSObject.CurrentState = 1;
                    _context.TbOs.Add(OSObject);
                }
                else
                {
                    OSObject.UpdatedBy = "5";
                    OSObject.UpdatedDate = DateTime.Now;
                    _context.Entry(OSObject).State = EntityState.Modified;
                }

                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Delete(int OSid)
        {
            try
            {
                TbO OSobject = FindByID(OSid);
                if (OSobject == null)
                {
                    return false;
                }

                OSobject.CurrentState = 0;
                _context.Entry(OSobject).State = EntityState.Modified;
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