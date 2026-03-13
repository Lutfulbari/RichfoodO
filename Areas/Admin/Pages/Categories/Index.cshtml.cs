using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Richfood.Models;
using Richfood.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Richfood.Areas.Admin.Pages.Categories
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly IUnitOfWork _uow;

        public IndexModel(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public IEnumerable<Category> Categories { get; set; }

        public async Task OnGet()
        {
            Categories = await _uow.Categories.GetAllAsync();
        }
    }
}
