using LapshopPro.BuinessLogic;
using LapshopPro.Models;
using Microsoft.EntityFrameworkCore;

namespace LapshopPro.BuinessLogic
{
    public interface ISlidrers
    {
        public List<TbSlider> GetAllSliders();
        public TbSlider? FindByID(int? id);
        public bool Save(TbSlider slider);
        public bool Delete(int sliderid);
    }

    public class ClsSliders : ISlidrers
{
        private readonly LapShopContext _context;

        // ✅ Constructor يستقبل Context من DI
        public ClsSliders(LapShopContext context)
        {
            _context = context;
        }

        public List<TbSlider> GetAllSliders()
        {
            try
            {
                var SlidersList = _context.TbSliders.Where(a =>
                    (a.CurrentState == 1)
                    &&
                    (!string.IsNullOrEmpty(a.ImageName))
                    )
                    .ToList();

                return SlidersList;
            }
            catch
            {
                return new List<TbSlider>();
            }
        }
        public TbSlider? FindByID(int? id) {
            try
            {
              return _context.TbSliders.FirstOrDefault(a => a.SliderId == id && a.CurrentState == 1);
            }
            catch (Exception)
            {
                return new TbSlider();
            }
        }

        public bool Save(TbSlider Slider)
        {
            try
            {
                if (Slider.SliderId == 0)
                {
                    Slider.CreatedDate = DateTime.Now;
                    Slider.UpdatedBy = "1";
                    Slider.CurrentState = 1;
                    _context.TbSliders.Add(Slider);
                }
                else
                {
                    Slider.UpdatedBy = "1";
                    Slider.UpdatedDate = DateTime.Now;
                    _context.Entry(Slider).State = EntityState.Modified;
                }

                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Delete(int SliderId)
        {
            try
            {
                TbSlider Slider = FindByID(SliderId);
                if (Slider == null)
                    return false;

                Slider.CurrentState = 0;
                _context.Entry(Slider).State = EntityState.Modified;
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