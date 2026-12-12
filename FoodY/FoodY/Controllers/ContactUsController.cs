using FoodY.Data;
using FoodY.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodY.Controllers
{
    public class ContactUsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContactUsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Contact
        public async Task<IActionResult> Index()
        {
            var contactus = await _context.ContactUs
                .ToListAsync();
            return View(contactus);
        }

        // GET: /Contact/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Contact/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Contact contact)
        {
            if (ModelState.IsValid)
            {
                _context.ContactUs.Add(contact);
                await _context.SaveChangesAsync();
                TempData["ContactSaved"] = $"Thanks, {contact.Name}! Your message has been received — our team will get back to you within 24 hours.";
                return RedirectToAction(nameof(Create));
            }

            return View(contact);
        }

        // GET: /Contact/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            var contact = await _context.ContactUs.FindAsync(id);
            if (contact == null)
            {
                return NotFound();
            }

            return View(contact);
        }

        // POST: /Contact/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Contact contact)
        {
            if (id != contact.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.ContactUs.Update(contact);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ContactUsExists(contact.Id))
                    {
                        return NotFound();
                    }
                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(contact);
        }

        // GET: /Contact/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            var contact = await _context.ContactUs
                .FirstOrDefaultAsync(c => c.Id == id);
            if (contact == null)
            {
                return NotFound();
            }

            return View(contact);
        }

        // POST: /Contact/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var contact = await _context.ContactUs.FindAsync(id);
            if (contact != null)
            {
                _context.ContactUs.Remove(contact);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ContactUsExists(int id)
        {
            return _context.ContactUs.Any(c => c.Id == id);
        }
    }
}
