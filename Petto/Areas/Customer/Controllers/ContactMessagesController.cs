using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Petto.Data;
using Petto.Models;

namespace Petto.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class ContactMessagesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContactMessagesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(new ContactMessage());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Send(ContactMessage contactMessage)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", contactMessage);
            }

            contactMessage.SentAt = DateTime.Now;
            _context.ContactMessages.Add(contactMessage);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Съобщението беше изпратено успешно.";
            return RedirectToAction("Index");
        }
    }
}