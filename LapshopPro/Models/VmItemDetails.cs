namespace LapshopPro.Models
{
    public class VmItemDetails
    {
        public VmItemDetails() {

            VWItem = new VwItem();
            ListItemImagaes =  new List<TbItemImage>(); 
        } 
        
        public VwItem VWItem { get; set; }    
        public List<TbItemImage> ListItemImagaes { get; set; }   
        public List<VwItem> ListRecommendedItems { get; set; }
    }
}
