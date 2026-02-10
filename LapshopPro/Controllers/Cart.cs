using BusinessLayer;
using LapshopPro.BuinessLogic;
using LapshopPro.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Threading.Tasks;


namespace LapshopPro.Controllers
{
    public class CartController : Controller
    {
        ISalesInvoice _SalesInvoices;
        IItems itemsService;
        UserManager<ApplicationUsers> _userManager;
        public CartController(IItems itemsServ, UserManager<ApplicationUsers> userManager, ISalesInvoice SalesInvoices)
        { 
            itemsService= itemsServ;
            _userManager = userManager;
           _SalesInvoices = SalesInvoices;
        }
        /*public class ClsItems
{
    private readonly IHttpContextAccessor _httpContext;

    public ClsItems(IHttpContextAccessor httpContext)
    {
        _httpContext = httpContext;
    }

    public string GetCurrentUserId()
    {
        return _httpContext.HttpContext.User.Identity.Name;
    }
} */
        public IActionResult Cart()
        {
            //var cartJson = HttpContext.Session.GetString("Cart");
            var cartJson = HttpContext.Request.Cookies["Cart"];

            ShoppingCart cartDetails = string.IsNullOrEmpty(cartJson)
                ? new ShoppingCart()
                : JsonConvert.DeserializeObject<ShoppingCart>(cartJson);

            return View(cartDetails);
        }
        public IActionResult AddToCart(int Itemid)
        {
            var Item = itemsService.FindByID(Itemid);
            if (Item == null) {
                return NotFound("Item not found");
            }

            //string cartJson = HttpContext.Session.GetString("Cart");
            string cartJson = HttpContext.Request.Cookies["Cart"];
            ShoppingCart cartDetails ;

            cartDetails = (!string.IsNullOrEmpty(cartJson)) ?
                JsonConvert.DeserializeObject<ShoppingCart>(cartJson)
                : new ShoppingCart();

            //if (!string.IsNullOrEmpty(cartJson)){ cartDetails = JsonConvert.DeserializeObject<ShoppingCart>(cartJson);}
            //else
            //{ cartDetails = new ShoppingCart(); }

            var ExistsItem = cartDetails.CartItems.FirstOrDefault(a => a.ItemId == Itemid);
            if (ExistsItem != null)
            {
                ExistsItem.Quantiy++;
                ExistsItem.Totalprice = ExistsItem.Quantiy * ExistsItem.Price;
            }
            else
            {
              
                cartDetails.CartItems.Add(new CartItems
                {
                    ItemId = Item.ItemId,
                    ItemName = Item.ItemName,
                    ImageName = Item.ImageName,
                    Price = Item.SalesPrice, 
                    Quantiy = 1,
                    Totalprice = Item.SalesPrice * 1,

                });
            }

            cartDetails.CartTotalAmount = cartDetails.CartItems.Sum(a => a.Totalprice);
            HttpContext.Response.Cookies.Append("Cart", JsonConvert.SerializeObject(cartDetails));
            //HttpContext.Session.SetString("Cart",JsonConvert.SerializeObject(cartDetails));
            return RedirectToAction("Cart");
        }
        [Authorize] // When I ma Logged In Only I can Access this Action Method
        public async Task<IActionResult> OrderSucesses()
        {
            string GetString = HttpContext.Request.Cookies["Cart"];
            ShoppingCart cartDetails = string.IsNullOrEmpty(GetString) ? new ShoppingCart(): JsonConvert.DeserializeObject<ShoppingCart>(GetString);
            await SaveOrder(cartDetails);
            return View();
        }
        public IActionResult Myorders()
        {
            return View();
        }

        public async Task<IActionResult> SaveOrder(ShoppingCart CartInvoice)
        {
            List<TbSalesInvoiceItem> SalesInvoiceItems = new List<TbSalesInvoiceItem>();  
            
            foreach (var InvoiceItem in CartInvoice.CartItems) 
            {
                SalesInvoiceItems.Add( new TbSalesInvoiceItem
                {
                    ItemId= InvoiceItem.ItemId,
                    Qty= InvoiceItem.Quantiy,
                    InvoicePrice= InvoiceItem.Price,
                    Notes= "No Notes"
                });

            }
            var user = await _userManager.GetUserAsync(User);
            TbSalesInvoice salesInvoice = new TbSalesInvoice
            {
                InvoiceDate = DateTime.Now,
                CreatedBy = user.Id,
                CreatedDate = DateTime.Now,
                CustomerId = Guid.Parse(user.Id),
            };
            _SalesInvoices.Save(salesInvoice, SalesInvoiceItems, true, user.Id);
            //var ok  = _SalesInvoices.Save(salesInvoice, SalesInvoiceItems,true, user.Id);
            //return Content("Save Result = " + ok);
            return View();
        }
    }
}
