using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MonShop.Data;
using MonShop.Models;
using System.Threading.Tasks;

namespace MonShop.Pages.Admin.Products
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // ? C’est cette propriété qui manquait !
        [BindProperty]
        public Product Product { get; set; } = new Product();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Products.Add(Product);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Produit créé avec succès.";
            return RedirectToPage("Index");
        }
    }
}
