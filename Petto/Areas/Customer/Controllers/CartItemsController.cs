using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Petto.Data;
using Petto.Models;

namespace Petto.Areas.Customer.Controllers
{
    [Area("Customer")]
    [Authorize]
    public class CartItemsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CartItemsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Customer/CartItems
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            var cartItems = await _context.CartItems
                .Include(c => c.Product)
                .Where(c => c.UserId == user.Id)
                .ToListAsync();

            return View(cartItems);
        }

        // POST: Customer/CartItems/AddToCart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == productId);

            if (product == null)
            {
                return NotFound();
            }

            if (!product.IsAvailable || product.StockQuantity <= 0)
            {
                TempData["Error"] = $"Продуктът \"{product.Name}\" не е наличен в момента.";
                return RedirectToAction("Details", "Products", new { area = "Customer", id = productId });
            }

            var existingCartItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.UserId == user.Id && c.ProductId == productId);

            if (existingCartItem != null)
            {
                if (existingCartItem.Quantity + quantity <= product.StockQuantity)
                {
                    existingCartItem.Quantity += quantity;
                }
                else
                {
                    TempData["Error"] = $"Не можеш да добавиш повече от наличното количество за \"{product.Name}\".";
                    return RedirectToAction("Details", "Products", new { area = "Customer", id = productId });
                }
            }
            else
            {
                if (quantity > product.StockQuantity)
                {
                    TempData["Error"] = $"Не можеш да добавиш повече от наличното количество за \"{product.Name}\".";
                    return RedirectToAction("Details", "Products", new { area = "Customer", id = productId });
                }

                var cartItem = new CartItem
                {
                    UserId = user.Id,
                    ProductId = productId,
                    Quantity = quantity
                };

                _context.CartItems.Add(cartItem);
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = $"Продуктът \"{product.Name}\" беше добавен в количката.";
            return RedirectToAction("Details", "Products", new { area = "Customer", id = productId });
        }

        // POST: Customer/CartItems/Increase
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Increase(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            var cartItem = await _context.CartItems
                .Include(c => c.Product)
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == user.Id);

            if (cartItem == null)
            {
                return NotFound();
            }

            if (cartItem.Product == null)
            {
                return NotFound();
            }

            if (cartItem.Quantity < cartItem.Product.StockQuantity)
            {
                cartItem.Quantity++;
                await _context.SaveChangesAsync();
            }
            else
            {
                TempData["Error"] = $"Няма достатъчна наличност за продукта \"{cartItem.Product.Name}\".";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Customer/CartItems/Decrease
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Decrease(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == user.Id);

            if (cartItem == null)
            {
                return NotFound();
            }

            if (cartItem.Quantity > 1)
            {
                cartItem.Quantity--;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Customer/CartItems/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == user.Id);

            if (cartItem != null)
            {
                _context.CartItems.Remove(cartItem);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}