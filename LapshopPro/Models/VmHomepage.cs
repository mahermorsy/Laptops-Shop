using Domains;

namespace LapshopPro.Models
{
    //ViewModel Aggregator
    public class VmHomepage
    {
        public VmHomepage() {
            LstAllItems = new List<VwItem>() ;
            LstNewItems = new List<VwItem>() ;
            LstRecommendedItems = new List<VwItem>() ;
            LstCategories = new List<TbCategory>() ;
            LstFreeDelivery = new List<VwItem>() ;  
        }
        public List<VwItem> LstAllItems { get; set; }
        public List<VwItem> LstNewItems { get; set; }
        public List<VwItem> LstRecommendedItems { get; set; }
        public List<VwItem> LstFreeDelivery { get; set; }
        public List<TbCategory> LstCategories { get; set; }
        public List<TbSlider> LstSliders { get; set; }
        public tbSettings Settings { get; set; }  

    }
}

