using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Petto.Data;
using Petto.Models;

namespace Petto.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ApplicationUserController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public ApplicationUserController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        private void ValidateUserInput(ApplicationUser model, bool validatePassword = false, string? password = null)
        {
            model.Name = model.Name?.Trim();
            model.Email = model.Email?.Trim();
            model.UserName = model.UserName?.Trim();
            model.PhoneNumber = model.PhoneNumber?.Trim();
            model.StreetAddress = model.StreetAddress?.Trim();
            model.City = model.City?.Trim();
            model.State = model.State?.Trim();
            model.PostalCode = model.PostalCode?.Trim();

            // Name
            if (string.IsNullOrWhiteSpace(model.Name))
            {
                ModelState.AddModelError(nameof(model.Name), "Името е задължително.");
            }
            else
            {
                if (model.Name.Length < 2)
                    ModelState.AddModelError(nameof(model.Name), "Името трябва да бъде поне 2 символа.");

                if (model.Name.Length > 100)
                    ModelState.AddModelError(nameof(model.Name), "Името не може да бъде повече от 100 символа.");
            }

            // Username
            if (string.IsNullOrWhiteSpace(model.UserName))
            {
                ModelState.AddModelError(nameof(model.UserName), "Потребителското име е задължително.");
            }
            else
            {
                if (model.UserName.Length < 3)
                    ModelState.AddModelError(nameof(model.UserName), "Потребителското име трябва да бъде поне 3 символа.");

                if (model.UserName.Length > 50)
                    ModelState.AddModelError(nameof(model.UserName), "Потребителското име не може да бъде повече от 50 символа.");

                if (!Regex.IsMatch(model.UserName, @"^[a-zA-Z0-9._@+-]+$"))
                    ModelState.AddModelError(nameof(model.UserName), "Потребителското име съдържа невалидни символи.");
            }

            // Email
            if (string.IsNullOrWhiteSpace(model.Email))
            {
                ModelState.AddModelError(nameof(model.Email), "Имейлът е задължителен.");
            }
            else
            {
                if (model.Email.Length > 100)
                    ModelState.AddModelError(nameof(model.Email), "Имейлът не може да бъде повече от 100 символа.");

                if (!Regex.IsMatch(model.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    ModelState.AddModelError(nameof(model.Email), "Невалиден имейл адрес.");
            }

            // Phone
            if (string.IsNullOrWhiteSpace(model.PhoneNumber))
            {
                ModelState.AddModelError(nameof(model.PhoneNumber), "Телефонът е задължителен.");
            }
            else
            {
                if (model.PhoneNumber.Length < 6)
                    ModelState.AddModelError(nameof(model.PhoneNumber), "Телефонът е твърде кратък.");

                if (model.PhoneNumber.Length > 20)
                    ModelState.AddModelError(nameof(model.PhoneNumber), "Телефонът е твърде дълъг.");

                if (!Regex.IsMatch(model.PhoneNumber, @"^[0-9+\s()-]+$"))
                    ModelState.AddModelError(nameof(model.PhoneNumber), "Телефонът съдържа невалидни символи.");
            }

            // StreetAddress
            if (string.IsNullOrWhiteSpace(model.StreetAddress))
            {
                ModelState.AddModelError(nameof(model.StreetAddress), "Адресът е задължителен.");
            }
            else
            {
                if (model.StreetAddress.Length < 5)
                    ModelState.AddModelError(nameof(model.StreetAddress), "Адресът трябва да бъде поне 5 символа.");

                if (model.StreetAddress.Length > 150)
                    ModelState.AddModelError(nameof(model.StreetAddress), "Адресът не може да бъде повече от 150 символа.");
            }

            // City
            if (string.IsNullOrWhiteSpace(model.City))
            {
                ModelState.AddModelError(nameof(model.City), "Градът е задължителен.");
            }
            else
            {
                if (model.City.Length < 2)
                    ModelState.AddModelError(nameof(model.City), "Градът трябва да бъде поне 2 символа.");

                if (model.City.Length > 80)
                    ModelState.AddModelError(nameof(model.City), "Градът не може да бъде повече от 80 символа.");
            }

            // State
            if (string.IsNullOrWhiteSpace(model.State))
            {
                ModelState.AddModelError(nameof(model.State), "Областта е задължителна.");
            }
            else
            {
                if (model.State.Length < 2)
                    ModelState.AddModelError(nameof(model.State), "Областта трябва да бъде поне 2 символа.");

                if (model.State.Length > 80)
                    ModelState.AddModelError(nameof(model.State), "Областта не може да бъде повече от 80 символа.");
            }

            // PostalCode
            if (string.IsNullOrWhiteSpace(model.PostalCode))
            {
                ModelState.AddModelError(nameof(model.PostalCode), "Пощенският код е задължителен.");
            }
            else
            {
                if (model.PostalCode.Length < 3 || model.PostalCode.Length > 10)
                    ModelState.AddModelError(nameof(model.PostalCode), "Пощенският код трябва да бъде между 3 и 10 символа.");

                if (!Regex.IsMatch(model.PostalCode, @"^\d+$"))
                    ModelState.AddModelError(nameof(model.PostalCode), "Пощенският код трябва да съдържа само цифри.");
            }

            // Password
            if (validatePassword)
            {
                password = password?.Trim();

                if (string.IsNullOrWhiteSpace(password))
                {
                    ModelState.AddModelError("Password", "Паролата е задължителна.");
                }
            }
        }

        // GET: Admin/ApplicationUser
        public async Task<IActionResult> Index()
        {
            var currentUser = await _userManager.GetUserAsync(User);

            var users = await _userManager.Users
                .Where(u => currentUser == null || u.Id != currentUser.Id)
                .OrderBy(u => u.UserName)
                .ToListAsync();

            return View(users);
        }

        // GET: Admin/ApplicationUser/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            ViewData["Roles"] = await _userManager.GetRolesAsync(user);
            return View(user);
        }

        // GET: Admin/ApplicationUser/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/ApplicationUser/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ApplicationUser model, string password)
        {
            ValidateUserInput(model, validatePassword: true, password: password);

            if (!ModelState.IsValid)
                return View(model);

            if (await _userManager.FindByNameAsync(model.UserName) != null)
            {
                ModelState.AddModelError(nameof(model.UserName), "Това потребителско име вече съществува.");
                return View(model);
            }

            if (await _userManager.FindByEmailAsync(model.Email) != null)
            {
                ModelState.AddModelError(nameof(model.Email), "Този имейл вече съществува.");
                return View(model);
            }

            var user = new ApplicationUser
            {
                Name = model.Name,
                Email = model.Email,
                UserName = model.UserName,
                PhoneNumber = model.PhoneNumber,
                StreetAddress = model.StreetAddress,
                City = model.City,
                State = model.State,
                PostalCode = model.PostalCode,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                foreach (var err in result.Errors)
                    ModelState.AddModelError(string.Empty, err.Description);

                return View(model);
            }

            if (!await _roleManager.RoleExistsAsync("Customer"))
                await _roleManager.CreateAsync(new IdentityRole("Customer"));

            await _userManager.AddToRoleAsync(user, "Customer");

            TempData["Success"] = "Потребителят беше създаден успешно.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/ApplicationUser/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            return View(user);
        }

        // POST: Admin/ApplicationUser/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, ApplicationUser model)
        {
            if (string.IsNullOrWhiteSpace(id) || id != model.Id)
                return NotFound();

            ValidateUserInput(model);

            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            var existingByUsername = await _userManager.FindByNameAsync(model.UserName);
            if (existingByUsername != null && existingByUsername.Id != user.Id)
            {
                ModelState.AddModelError(nameof(model.UserName), "Това потребителско име вече съществува.");
                return View(model);
            }

            var existingByEmail = await _userManager.FindByEmailAsync(model.Email);
            if (existingByEmail != null && existingByEmail.Id != user.Id)
            {
                ModelState.AddModelError(nameof(model.Email), "Този имейл вече съществува.");
                return View(model);
            }

            user.Name = model.Name;
            user.Email = model.Email;
            user.UserName = model.UserName;
            user.PhoneNumber = model.PhoneNumber;
            user.StreetAddress = model.StreetAddress;
            user.City = model.City;
            user.State = model.State;
            user.PostalCode = model.PostalCode;

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                foreach (var err in result.Errors)
                    ModelState.AddModelError(string.Empty, err.Description);

                return View(model);
            }

            TempData["Success"] = "Потребителят беше редактиран успешно.";
            return RedirectToAction(nameof(Index));
        }

        // POST: Admin/ApplicationUser/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser != null && currentUser.Id == user.Id)
            {
                TempData["Error"] = "Не можеш да изтриеш собствения си акаунт.";
                return RedirectToAction(nameof(Index));
            }

            var result = await _userManager.DeleteAsync(user);

            if (!result.Succeeded)
            {
                TempData["Error"] = string.Join(" | ", result.Errors.Select(e => e.Description));
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "Потребителят беше изтрит успешно.";
            return RedirectToAction(nameof(Index));
        }
    }
}