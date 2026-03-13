using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Richfood.Models;
using Richfood.Repositories;
using System.Threading.Tasks;
using Richfood.Services;

namespace Richfood.Pages.Product
{
    public class DetailsModel : PageModel
    {
        private readonly IUnitOfWork _uow;
        private readonly CartService _cart;

        public DetailsModel(IUnitOfWork uow)
        {
            _uow = uow;
            _cart = null!; // populated by DI in second ctor
        }

        public DetailsModel(IUnitOfWork uow, CartService cart)
        {
            _uow = uow;
            _cart = cart;
        }

        public Product Product { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Product = await _uow.Products.GetByIdAsync(id);
            if (Product == null) return NotFound();
            return Page();
        }

        public async Task<IActionResult> OnPostAddToCartAsync(int productId, int quantity = 1)
        {
            var prod = await _uow.Products.GetByIdAsync(productId);
            if (prod == null) return NotFound();
            _cart.AddToCart(prod, quantity);
            return RedirectToPage("/Cart");
        }
    }
}
