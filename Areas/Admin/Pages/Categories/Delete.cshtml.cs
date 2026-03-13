using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Richfood.Models;
using Richfood.Repositories;
using System.Threading.Tasks;

namespace Richfood.Areas.Admin.Pages.Categories
{
    [Authorize(Roles = "Admin")]
    public class DeleteModel : PageModel
    {
        private readonly IUnitOfWork _uow;

        public DeleteModel(IUnitOfWork uow)
        {
            _uow = uow;
        }

        [BindProperty]
        public Category Category { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Category = await _uow.Categories.GetByIdAsync(id);
            if (Category == null) return NotFound();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var cat = await _uow.Categories.GetByIdAsync(Category.Id);
            if (cat != null)
            {
                _uow.Categories.Delete(cat);
                await _uow.SaveAsync();
            }
            return RedirectToPage("Index");
        }
    }
}
