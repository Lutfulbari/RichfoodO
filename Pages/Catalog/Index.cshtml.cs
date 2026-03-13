using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Richfood.Models;
using Richfood.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Richfood.Pages.Catalog
{
    public class IndexModel : PageModel
    {
        private readonly IUnitOfWork _uow;

        public IndexModel(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public IEnumerable<Product> Products { get; set; }
        public SelectList Categories { get; set; }

        public int? CategoryId { get; set; }

        public async Task OnGetAsync(int? categoryId)
        {
            CategoryId = categoryId;
            var products = await _uow.Products.GetAllAsync();
            var categories = await _uow.Categories.GetAllAsync();

            if (categoryId.HasValue)
            {
                Products = products.Where(p => p.CategoryId == categoryId.Value).ToList();
            }
            else
            {
                Products = products;
            }

            Categories = new SelectList(categories, "Id", "Name", categoryId);
        }
    }
}
