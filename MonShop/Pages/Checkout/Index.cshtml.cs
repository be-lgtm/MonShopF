using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MonShop.Data;
using MonShop.Models;
using MonShop.Helpers;
using System.ComponentModel.DataAnnotations;

namespace MonShop.Pages.Checkout
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        [Required(ErrorMessage = "Le nom est obligatoire")]
        public string CustomerName { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "L'email est obligatoire")]
        [EmailAddress(ErrorMessage = "Email invalide")]
        public string CustomerEmail { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Le téléphone est obligatoire")]
        public string CustomerPhone { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "L'adresse est obligatoire")]
        public string ShippingAddress { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "La ville est obligatoire")]
        public string ShippingCity { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Le code postal est obligatoire")]
        public string ShippingZipCode { get; set; }

        public IList<CartItem> CartItems { get; set; } = new List<CartItem>();
        public decimal Total { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            string sessionId = SessionHelper.GetOrCreateSessionId(HttpContext);

            CartItems = await _context.CartItems
                .Include(c => c.Product)
                .Where(c => c.SessionId == sessionId)
                .ToListAsync();

            if (CartItems.Count == 0)
            {
                return RedirectToPage("/Cart/Index");
            }

            Total = CartItems.Sum(c => c.Product.Price * c.Quantity);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                string sessionId = SessionHelper.GetOrCreateSessionId(HttpContext);
                CartItems = await _context.CartItems
                    .Include(c => c.Product)
                    .Where(c => c.SessionId == sessionId)
                    .ToListAsync();
                Total = CartItems.Sum(c => c.Product.Price * c.Quantity);
                return Page();
            }

            string sid = SessionHelper.GetOrCreateSessionId(HttpContext);
            var cartItems = await _context.CartItems
                .Include(c => c.Product)
                .Where(c => c.SessionId == sid)
                .ToListAsync();

            if (cartItems.Count == 0)
            {
                return RedirectToPage("/Cart/Index");
            }

            // Créer la commande
            var order = new Order
            {
                OrderNumber = $"CMD-{DateTime.Now:yyyyMMddHHmmss}",
                CustomerName = CustomerName,
                CustomerEmail = CustomerEmail,
                CustomerPhone = CustomerPhone,
                ShippingAddress = ShippingAddress,
                ShippingCity = ShippingCity,
                ShippingZipCode = ShippingZipCode,
                TotalAmount = cartItems.Sum(c => c.Product.Price * c.Quantity),
                Status = "Confirmée",
                OrderDate = DateTime.Now
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Créer les items de commande
            foreach (var item in cartItems)
            {
                _context.OrderItems.Add(new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Product.Price
                });
            }

            // Vider le panier
            _context.CartItems.RemoveRange(cartItems);
            await _context.SaveChangesAsync();

            // Rediriger vers la page de confirmation
            return RedirectToPage("/Checkout/Confirmation", new { orderId = order.Id });
        }
    }
}