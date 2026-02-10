namespace LapshopPro.Models
{
    public class CartItems
    {
        public int ItemId { get; set; } 
        public string ImageName { get; set; }

        public string ItemName { get; set; }

        public decimal Price { get; set; }

        public int Quantiy { get; set; }
        public decimal Totalprice { get; set; } 

    }

}
