using Domains;
using LapshopPro.BuinessLogic;
using LapshopPro.Models;
using Microsoft.EntityFrameworkCore;

namespace LapshopPro.BuinessLogic
{
    public interface ISettings
    {
        public tbSettings GetAllSettings();

        public bool Save(tbSettings slider);
       
    }

    public class ClsSettings : ISettings
    {
        private readonly LapShopContext _context;

        // ✅ Constructor يستقبل Context من DI
        public ClsSettings(LapShopContext context)
        {
            _context = context;
        }

        public tbSettings GetAllSettings()
        {
            try
            {
                var SettinsList = _context.TbSettings.FirstOrDefault();

                return SettinsList;
            }
            catch
            {
                return new tbSettings();
            }
        }

        public bool Save(tbSettings Settigs)
        {
            try
            {               
                _context.Entry(Settigs).State = EntityState.Modified;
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