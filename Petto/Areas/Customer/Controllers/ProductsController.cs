using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Petto.Data;

namespace Petto.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Customer/Products
        public async Task<IActionResult> Index(
            string search,
            int? categoryId,
            decimal? minPrice,
            decimal? maxPrice,
            string stock,
            string sort)
        {
            // Нормализиране на текстовите стойности
            search = search?.Trim();
            stock = stock?.Trim().ToLower();
            sort = sort?.Trim().ToLower();

            // Ограничение за твърде дълго търсене
            if (!string.IsNullOrEmpty(search) && search.Length > 100)
            {
                search = search.Substring(0, 100);
            }

            // Невалидни отрицателни стойности
            if (categoryId.HasValue && categoryId.Value <= 0)
            {
                categoryId = null;
            }

            if (minPrice.HasValue && minPrice.Value < 0)
            {
                minPrice = 0;
            }

            if (maxPrice.HasValue && maxPrice.Value < 0)
            {
                maxPrice = 0;
            }

            // Ако maxPrice е по-малка от minPrice, разменяме ги
            if (minPrice.HasValue && maxPrice.HasValue && minPrice.Value > maxPrice.Value)
            {
                var temp = minPrice;
                minPrice = maxPrice;
                maxPrice = temp;
            }

            // Ограничение за нереално големи стойности
            if (minPrice.HasValue && minPrice.Value > 1000000)
            {
                minPrice = 1000000;
            }

            if (maxPrice.HasValue && maxPrice.Value > 1000000)
            {
                maxPrice = 1000000;
            }

            // Позволени стойности за stock
            var allowedStockValues = new[] { "in", "low", "out" };
            if (!string.IsNullOrEmpty(stock) && !allowedStockValues.Contains(stock))
            {
                stock = null;
            }

            // Позволени стойности за sort
            var allowedSortValues = new[]
            {
                "price_asc",
                "price_desc",
                "name_asc",
                "name_desc",
                "stock_desc",
                "stock_asc"
            };

            if (!string.IsNullOrEmpty(sort) && !allowedSortValues.Contains(sort))
            {
                sort = null;
            }

            // Проверка дали категорията съществува
            if (categoryId.HasValue)
            {
                var categoryExists = await _context.Categories.AnyAsync(c => c.Id == categoryId.Value);
                if (!categoryExists)
                {
                    categoryId = null;
                }
            }

            var query = _context.Products
                .Include(p => p.Category)
                .AsQueryable();

            // Търсене
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p => p.Name.Contains(search));
            }

            // Филтър по категория
            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            // Филтър по минимална цена
            if (minPrice.HasValue)
            {
                query = query.Where(p => p.Price >= minPrice.Value);
            }

            // Филтър по максимална цена
            if (maxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= maxPrice.Value);
            }

            // Филтър по наличност
            if (stock == "in")
            {
                query = query.Where(p => p.StockQuantity > 5);
            }
            else if (stock == "low")
            {
                query = query.Where(p => p.StockQuantity > 0 && p.StockQuantity <= 5);
            }
            else if (stock == "out")
            {
                query = query.Where(p => p.StockQuantity == 0);
            }

            // Сортиране
            query = sort switch
            {
                "price_asc" => query.OrderBy(p => p.Price),
                "price_desc" => query.OrderByDescending(p => p.Price),
                "name_asc" => query.OrderBy(p => p.Name),
                "name_desc" => query.OrderByDescending(p => p.Name),
                "stock_desc" => query.OrderByDescending(p => p.StockQuantity),
                "stock_asc" => query.OrderBy(p => p.StockQuantity),
                _ => query.OrderByDescending(p => p.Id)
            };

            ViewBag.Categories = await _context.Categories
                .OrderBy(c => c.Name)
                .ToListAsync();

            ViewBag.Search = search;
            ViewBag.CategoryId = categoryId;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;
            ViewBag.Stock = stock;
            ViewBag.Sort = sort;

            var products = await query.ToListAsync();
            return View(products);
        }

        // GET: Customer/Products/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (!id.HasValue || id.Value <= 0)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.Id == id.Value);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
    }
}