namespace LapshopPro.Models
{
    public class ShoppingCart
    {
        public ShoppingCart() { CartItems = new List<CartItems>(); }       
        public List<CartItems> CartItems { get; set; }  
        public decimal CartTotalAmount { get; set; }

        public string Promocode { get; set; }
    }
}
