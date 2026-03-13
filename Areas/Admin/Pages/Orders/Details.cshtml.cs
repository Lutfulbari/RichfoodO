using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Richfood.Models;
using Richfood.Repositories;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Richfood.Areas.Admin.Pages.Orders
{
    [Authorize(Roles = "Admin")]
    public class DetailsModel : PageModel
    {
        private readonly IUnitOfWork _uow;

        public DetailsModel(IUnitOfWork uow)
        {
            _uow = uow;
        }

        [BindProperty]
        public Order Order { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Order = await (_uow as dynamic).Context.Orders
                .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                .Include(o => o.ApplicationUser)
                .FirstOrDefaultAsync(o => o.Id == id);
            if (Order == null) return NotFound();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var ord = await (_uow as dynamic).Context.Orders.FindAsync(Order.Id);
            if (ord == null) return NotFound();
            ord.Status = Order.Status;
            await _uow.SaveAsync();
            return RedirectToPage("Index");
        }
    }
}
