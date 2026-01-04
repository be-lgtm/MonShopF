using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MonShop.Data;
using MonShop.Models;
using MonShop.Helpers;  // ?? AJOUTEZ CETTE LIGNE

namespace MonShop.Pages.Shop
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Product> Products { get; set; } = new List<Product>();

        public async Task OnGetAsync()
        {
            Products = await _context.Products.ToListAsync();
        }

        public async Task<IActionResult> OnPostAddToCartAsync(int productId)
        {
            var product = await _context.Products.FindAsync(productId);

            if (product == null || product.Stock <= 0)
            {
                return RedirectToPage();
            }

            // ? Utiliser le helper pour obtenir un SessionId persistant
            string sessionId = SessionHelper.GetOrCreateSessionId(HttpContext);

            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.SessionId == sessionId && c.ProductId == productId);

            if (cartItem != null)
            {
                cartItem.Quantity++;
            }
            else
            {
                _context.CartItems.Add(new CartItem
                {
                    SessionId = sessionId,
                    ProductId = productId,
                    Quantity = 1
                });
            }

            product.Stock--;
            await _context.SaveChangesAsync();

            return RedirectToPage("/Cart/Index");
        }
    }
}