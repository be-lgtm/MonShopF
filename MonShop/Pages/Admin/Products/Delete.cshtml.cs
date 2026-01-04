using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MonShop.Data;
using MonShop.Models;
using System.Threading.Tasks;

namespace MonShop.Pages.Admin.Products
{
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DeleteModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Product Product { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Product = await _context.Products.FindAsync(id);
            if (Product == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var entity = await _context.Products.FindAsync(Product.Id);
            if (entity == null)
                return NotFound();

            _context.Products.Remove(entity);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Produit supprimé avec succès.";
            return RedirectToPage("Index");
        }
    }
}
