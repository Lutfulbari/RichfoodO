using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Richfood.Models;
using Richfood.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Richfood.Areas.Admin.Pages.Orders
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly IUnitOfWork _uow;

        public IndexModel(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public IEnumerable<Order> Orders { get; set; }

        public async Task OnGet()
        {
            // eager load user
            Orders = await (_uow as dynamic).Context.Orders.Include(o => o.ApplicationUser).ToListAsync();
        }
    }
}
