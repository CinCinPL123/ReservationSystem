using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ReservationSystem.Data;
using ReservationSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace ReservationSystem.Controllers
{
    public class ServiceObjectsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public ServiceObjectsController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (User.IsInRole("Provider"))
            {
                var myObjects = await _context.ServiceObjects.Where(s => s.ProviderId == user.Id).ToListAsync();
                return View(myObjects);
            }
            return View(await _context.ServiceObjects.Include(s => s.Provider).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var serviceObject = await _context.ServiceObjects
                .Include(s => s.Provider)
                .Include(s => s.ReservationItems)
                .ThenInclude(i => i.AvailabilitySlots)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (serviceObject == null) return NotFound();

            return View(serviceObject);
        }

        [Authorize(Roles = "Provider")]
        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Provider")]
        public async Task<IActionResult> Create([Bind("Id,Name,Address,Description,CategoryId,CancellationDeadlineHours")] ServiceObject serviceObject)
        {
            var user = await _userManager.GetUserAsync(User);
            serviceObject.ProviderId = user.Id;

            ModelState.Remove(nameof(serviceObject.Provider));
            ModelState.Remove(nameof(serviceObject.ProviderId));
            ModelState.Remove(nameof(serviceObject.ReservationItems));
            ModelState.Remove(nameof(serviceObject.Category));

            if (ModelState.IsValid)
            {
                _context.Add(serviceObject);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", serviceObject.CategoryId);
            return View(serviceObject);
        }

        [Authorize(Roles = "Provider")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var serviceObject = await _context.ServiceObjects.FindAsync(id);
            if (serviceObject == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (serviceObject.ProviderId != user.Id) return Forbid();

            return View(serviceObject);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Provider")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Address,Description,CategoryId,CancellationDeadlineHours")] ServiceObject serviceObject)
        {
            if (id != serviceObject.Id) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            var original = await _context.ServiceObjects.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            
            if (original == null || original.ProviderId != user.Id) return Forbid();

            serviceObject.ProviderId = user.Id;
            ModelState.Remove(nameof(serviceObject.Provider));
            ModelState.Remove(nameof(serviceObject.ProviderId));
            ModelState.Remove(nameof(serviceObject.ReservationItems));
            ModelState.Remove(nameof(serviceObject.Category));

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(serviceObject);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ServiceObjectExists(serviceObject.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", serviceObject.CategoryId);
            return View(serviceObject);
        }

        [Authorize(Roles = "Provider")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var serviceObject = await _context.ServiceObjects
                .Include(s => s.Provider)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (serviceObject == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (serviceObject.ProviderId != user.Id) return Forbid();

            return View(serviceObject);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Provider")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var serviceObject = await _context.ServiceObjects.FindAsync(id);
            var user = await _userManager.GetUserAsync(User);
            
            if (serviceObject != null && serviceObject.ProviderId == user.Id)
            {
                _context.ServiceObjects.Remove(serviceObject);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ServiceObjectExists(int id)
        {
            return _context.ServiceObjects.Any(e => e.Id == id);
        }
    }
}
