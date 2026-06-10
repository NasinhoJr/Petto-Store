using System.Text.RegularExpressions;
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
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public OrdersController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private DateTime AddBusinessDays(DateTime startDate, int businessDays)
        {
            var date = startDate;
            int addedDays = 0;

            while (addedDays < businessDays)
            {
                date = date.AddDays(1);

                if (date.DayOfWeek != DayOfWeek.Saturday &&
                    date.DayOfWeek != DayOfWeek.Sunday)
                {
                    addedDays++;
                }
            }

            return date;
        }

        // GET: Customer/Orders
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            var orders = await _context.Orders
                .Where(o => o.UserId == user.Id)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        // GET: Customer/Orders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || id <= 0)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == user.Id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        [HttpGet]
        public async Task<IActionResult> Checkout()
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

            if (!cartItems.Any())
            {
                TempData["Error"] = "Количката е празна.";
                return RedirectToAction("Index", "CartItems", new { area = "Customer" });
            }

            var order = new Order();

            ViewBag.StreetAddress = "";
            ViewBag.City = "";
            ViewBag.State = "";
            ViewBag.PostalCode = "";

            ViewBag.CartItems = cartItems;
            ViewBag.Total = cartItems.Sum(x => (x.Product?.Price ?? 0) * x.Quantity);

            return View(order);
        }

        // POST: Customer/Orders/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(Order orderInput, string streetAddress, string city, string state, string postalCode)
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

            if (!cartItems.Any())
            {
                TempData["Error"] = "Количката е празна.";
                return RedirectToAction("Index", "CartItems", new { area = "Customer" });
            }

            orderInput.FullName = orderInput.FullName?.Trim();
            orderInput.PhoneNumber = orderInput.PhoneNumber?.Trim();
            streetAddress = streetAddress?.Trim();
            city = city?.Trim();
            state = state?.Trim();
            postalCode = postalCode?.Trim();

            ModelState.Remove("UserId");
            ModelState.Remove("User");
            ModelState.Remove("OrderItems");
            ModelState.Remove("Status");
            ModelState.Remove("TotalAmount");
            ModelState.Remove("OrderDate");
            ModelState.Remove("DeliveryDate");
            ModelState.Remove("Address");

            // Full name validation
            if (string.IsNullOrWhiteSpace(orderInput.FullName))
            {
                ModelState.AddModelError("FullName", "Името и фамилията са задължителни.");
            }
            else
            {
                if (orderInput.FullName.Length < 3)
                {
                    ModelState.AddModelError("FullName", "Името и фамилията трябва да бъдат поне 3 символа.");
                }

                if (orderInput.FullName.Length > 100)
                {
                    ModelState.AddModelError("FullName", "Името и фамилията не могат да бъдат повече от 100 символа.");
                }
            }

            // Phone validation
            if (string.IsNullOrWhiteSpace(orderInput.PhoneNumber))
            {
                ModelState.AddModelError("PhoneNumber", "Телефонът е задължителен.");
            }
            else
            {
                if (orderInput.PhoneNumber.Length < 6)
                {
                    ModelState.AddModelError("PhoneNumber", "Телефонът е твърде кратък.");
                }

                if (orderInput.PhoneNumber.Length > 20)
                {
                    ModelState.AddModelError("PhoneNumber", "Телефонът е твърде дълъг.");
                }

                if (!Regex.IsMatch(orderInput.PhoneNumber, @"^[0-9+\s()-]+$"))
                {
                    ModelState.AddModelError("PhoneNumber", "Телефонът съдържа невалидни символи.");
                }
            }

            // Street address validation
            if (string.IsNullOrWhiteSpace(streetAddress))
            {
                ModelState.AddModelError("Address", "Адресът е задължителен.");
            }
            else
            {
                if (streetAddress.Length < 5)
                {
                    ModelState.AddModelError("Address", "Адресът трябва да бъде поне 5 символа.");
                }

                if (streetAddress.Length > 150)
                {
                    ModelState.AddModelError("Address", "Адресът не може да бъде повече от 150 символа.");
                }
            }

            // City validation
            if (string.IsNullOrWhiteSpace(city))
            {
                ModelState.AddModelError("City", "Градът е задължителен.");
            }
            else
            {
                if (city.Length < 2)
                {
                    ModelState.AddModelError("City", "Градът трябва да бъде поне 2 символа.");
                }

                if (city.Length > 80)
                {
                    ModelState.AddModelError("City", "Градът не може да бъде повече от 80 символа.");
                }
            }

            // State / region validation
            if (string.IsNullOrWhiteSpace(state))
            {
                ModelState.AddModelError("State", "Областта е задължителна.");
            }
            else
            {
                if (state.Length < 2)
                {
                    ModelState.AddModelError("State", "Областта трябва да бъде поне 2 символа.");
                }

                if (state.Length > 80)
                {
                    ModelState.AddModelError("State", "Областта не може да бъде повече от 80 символа.");
                }
            }

            // Postal code validation
            if (string.IsNullOrWhiteSpace(postalCode))
            {
                ModelState.AddModelError("PostalCode", "Пощенският код е задължителен.");
            }
            else
            {
                if (postalCode.Length < 3 || postalCode.Length > 10)
                {
                    ModelState.AddModelError("PostalCode", "Пощенският код трябва да бъде между 3 и 10 символа.");
                }

                if (!Regex.IsMatch(postalCode, @"^\d+$"))
                {
                    ModelState.AddModelError("PostalCode", "Пощенският код трябва да съдържа само цифри.");
                }
            }

            if (!ModelState.IsValid)
            {
                ViewBag.StreetAddress = streetAddress;
                ViewBag.City = city;
                ViewBag.State = state;
                ViewBag.PostalCode = postalCode;
                ViewBag.CartItems = cartItems;
                ViewBag.Total = cartItems.Sum(x => (x.Product?.Price ?? 0) * x.Quantity);
                return View(orderInput);
            }

            decimal totalAmount = 0;
            var orderDate = DateTime.Now;

            var fullAddress = $"{streetAddress}, {city}, {state}, {postalCode}";

            var order = new Order
            {
                UserId = user.Id,
                OrderDate = orderDate,
                DeliveryDate = AddBusinessDays(orderDate, 3),
                FullName = orderInput.FullName,
                PhoneNumber = orderInput.PhoneNumber,
                Address = fullAddress,
                Status = "Pending",
                OrderItems = new List<OrderItem>()
            };

            foreach (var item in cartItems)
            {
                if (item.Product == null || !item.ProductId.HasValue)
                {
                    continue;
                }

                if (item.Quantity <= 0)
                {
                    TempData["Error"] = $"Невалидно количество за продукта \"{item.Product.Name}\".";
                    return RedirectToAction("Index", "CartItems", new { area = "Customer" });
                }

                if (item.Quantity > item.Product.StockQuantity)
                {
                    TempData["Error"] = $"Няма достатъчна наличност за продукта \"{item.Product.Name}\".";
                    return RedirectToAction("Index", "CartItems", new { area = "Customer" });
                }

                if (item.Product.Price < 0)
                {
                    TempData["Error"] = $"Невалидна цена за продукта \"{item.Product.Name}\".";
                    return RedirectToAction("Index", "CartItems", new { area = "Customer" });
                }

                totalAmount += item.Product.Price * item.Quantity;

                order.OrderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId ?? 0,
                    Quantity = item.Quantity,
                    UnitPrice = item.Product.Price
                });

                item.Product.StockQuantity -= item.Quantity;

                if (item.Product.StockQuantity <= 0)
                {
                    item.Product.StockQuantity = 0;
                    item.Product.IsAvailable = false;
                }
            }

            if (!order.OrderItems.Any())
            {
                TempData["Error"] = "Поръчката не съдържа валидни продукти.";
                return RedirectToAction("Index", "CartItems", new { area = "Customer" });
            }

            if (totalAmount < 0)
            {
                TempData["Error"] = "Невалидна обща сума на поръчката.";
                return RedirectToAction("Index", "CartItems", new { area = "Customer" });
            }

            order.TotalAmount = totalAmount;

            _context.Orders.Add(order);
            _context.CartItems.RemoveRange(cartItems);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Поръчката беше направена успешно.";
            return RedirectToAction(nameof(Index));
        }
    }
}