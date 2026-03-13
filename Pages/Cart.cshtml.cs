using Microsoft.AspNetCore.Mvc.RazorPages;
using Richfood.Services;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Richfood.Pages
{
    public class CartModel : PageModel
    {
        private readonly CartService _cart;

        public CartModel(CartService cart)
        {
            _cart = cart;
        }

        public void OnGet()
        {
        }

        public IActionResult OnGetItems()
        {
            var items = _cart.GetCart();
            return new JsonResult(items);
        }

        public IActionResult OnPostRemove(int productId)
        {
            _cart.RemoveFromCart(productId);
            return RedirectToPage();
        }
    }
}
