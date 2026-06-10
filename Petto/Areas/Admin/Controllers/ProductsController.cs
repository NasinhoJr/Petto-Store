using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Petto.Data;
using Petto.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace Petto.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProductsController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .ToListAsync();

            return View(products);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return NotFound();

            return View(product);
        }

        public IActionResult Create()
        {
            LoadDropdowns();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (!ModelState.IsValid)
            {
                LoadDropdowns(product);
                return View(product);
            }

            // Качен файл има приоритет
            if (product.PictureFile != null)
            {
                var saved = await SavePictureAsync(product.PictureFile);
                if (saved != null)
                    product.Picture = saved;
                else
                {
                    ModelState.AddModelError("PictureFile", "Невалиден файлов формат. Позволени: jpg, jpeg, png, webp, bmp, gif, jfif.");
                    LoadDropdowns(product);
                    return View(product);
                }
            }
            // Ако няма файл, използвай URL
            else if (!string.IsNullOrWhiteSpace(product.PictureUrl))
            {
                product.Picture = product.PictureUrl;
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            LoadDropdowns(product);
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product, IFormFile? PictureFile, string? PictureUrl)
        {
            if (id != product.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                LoadDropdowns(product);
                return View(product);
            }

            var dbProduct = await _context.Products.FirstOrDefaultAsync(p => p.Id == product.Id);
            if (dbProduct == null) return NotFound();

            // Update normal fields
            dbProduct.Name = product.Name;
            dbProduct.Price = product.Price;
            dbProduct.StockQuantity = product.StockQuantity;
            dbProduct.Description = product.Description;
            dbProduct.IsAvailable = product.IsAvailable;
            dbProduct.CategoryId = product.CategoryId;

            // File uploaded -> save and replace
            if (PictureFile != null)
            {
                DeleteLocalPictureIfAny(dbProduct.Picture);

                var saved = await SavePictureAsync(PictureFile);
                if (saved != null)
                    dbProduct.Picture = saved;
                else
                {
                    ModelState.AddModelError("PictureFile", "Невалиден файлов формат. Позволени: jpg, jpeg, png, webp, bmp, gif, jfif.");
                    LoadDropdowns(product);
                    return View(product);
                }
            }
            // URL provided -> replace
            else if (!string.IsNullOrWhiteSpace(PictureUrl))
            {
                DeleteLocalPictureIfAny(dbProduct.Picture);
                dbProduct.Picture = PictureUrl;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return NotFound();

            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                DeleteLocalPictureIfAny(product.Picture);
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // ================= HELPERS =================
        private void LoadDropdowns(Product product = null)
        {
            ViewBag.CategoryId = new SelectList(_context.Categories, "Id", "Name", product?.CategoryId);
        }

        // ================= IMAGE HELPERS =================
        private async Task<string?> SavePictureAsync(IFormFile file)
        {
            if (file == null || file.Length == 0) return null;

            var uploads = Path.Combine(_env.WebRootPath, "images", "products");
            Directory.CreateDirectory(uploads);

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp", ".bmp", ".gif", ".jfif" };

            if (!allowed.Contains(ext)) return null;

            var fileName = $"{Guid.NewGuid()}{ext}";
            var path = Path.Combine(uploads, fileName);

            using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/images/products/{fileName}";
        }

        private void DeleteLocalPictureIfAny(string? pictureValue)
        {
            if (string.IsNullOrWhiteSpace(pictureValue)) return;
            if (pictureValue.StartsWith("http", StringComparison.OrdinalIgnoreCase)) return;

            var path = Path.Combine(_env.WebRootPath, "images", "products", Path.GetFileName(pictureValue));
            if (System.IO.File.Exists(path))
                System.IO.File.Delete(path);
        }
    }
}