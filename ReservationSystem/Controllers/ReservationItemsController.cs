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
    [Authorize(Roles = "Provider")]
    public class ReservationItemsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public ReservationItemsController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: ReservationItems
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var items = _context.ReservationItems.Include(r => r.ServiceObject)
                .Where(r => r.ServiceObject.ProviderId == user.Id);
            return View(await items.ToListAsync());
        }

        // GET: ReservationItems/Create
        public async Task<IActionResult> Create()
        {
            var user = await _userManager.GetUserAsync(User);
            ViewData["ServiceObjectId"] = new SelectList(_context.ServiceObjects.Where(s => s.ProviderId == user.Id), "Id", "Name");
            return View();
        }

        // POST: ReservationItems/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Description,ServiceObjectId")] ReservationItem reservationItem)
        {
            var user = await _userManager.GetUserAsync(User);
            var serviceObject = await _context.ServiceObjects.FindAsync(reservationItem.ServiceObjectId);
            if (serviceObject == null || serviceObject.ProviderId != user.Id)
            {
                ModelState.AddModelError("", "Invalid Service Object");
            }

            ModelState.Remove(nameof(ReservationItem.ServiceObject));
            ModelState.Remove(nameof(ReservationItem.AvailabilitySlots));

            if (ModelState.IsValid)
            {
                _context.Add(reservationItem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ServiceObjectId"] = new SelectList(_context.ServiceObjects.Where(s => s.ProviderId == user.Id), "Id", "Name", reservationItem.ServiceObjectId);
            return View(reservationItem);
        }

        // GET: ReservationItems/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var reservationItem = await _context.ReservationItems.Include(r => r.ServiceObject).FirstOrDefaultAsync(r => r.Id == id);
            if (reservationItem == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (reservationItem.ServiceObject.ProviderId != user.Id) return Forbid();

            ViewData["ServiceObjectId"] = new SelectList(_context.ServiceObjects.Where(s => s.ProviderId == user.Id), "Id", "Name", reservationItem.ServiceObjectId);
            return View(reservationItem);
        }

        // POST: ReservationItems/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,ServiceObjectId")] ReservationItem reservationItem)
        {
            if (id != reservationItem.Id) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            var serviceObject = await _context.ServiceObjects.FindAsync(reservationItem.ServiceObjectId);
            if (serviceObject == null || serviceObject.ProviderId != user.Id) return Forbid();

            ModelState.Remove(nameof(ReservationItem.ServiceObject));
            ModelState.Remove(nameof(ReservationItem.AvailabilitySlots));

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(reservationItem);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReservationItemExists(reservationItem.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ServiceObjectId"] = new SelectList(_context.ServiceObjects.Where(s => s.ProviderId == user.Id), "Id", "Name", reservationItem.ServiceObjectId);
            return View(reservationItem);
        }

        // GET: ReservationItems/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var reservationItem = await _context.ReservationItems
                .Include(r => r.ServiceObject)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (reservationItem == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (reservationItem.ServiceObject.ProviderId != user.Id) return Forbid();

            return View(reservationItem);
        }

        // POST: ReservationItems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reservationItem = await _context.ReservationItems.Include(r => r.ServiceObject).FirstOrDefaultAsync(r => r.Id == id);
             var user = await _userManager.GetUserAsync(User);
            if (reservationItem != null && reservationItem.ServiceObject.ProviderId == user.Id)
            {
                _context.ReservationItems.Remove(reservationItem);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ReservationItemExists(int id)
        {
            return _context.ReservationItems.Any(e => e.Id == id);
        }
    }
}
