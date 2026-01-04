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
    public class AvailabilitySlotsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public AvailabilitySlotsController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: AvailabilitySlots
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var slots = _context.AvailabilitySlots
                .Include(a => a.ReservationItem)
                .ThenInclude(r => r.ServiceObject)
                .Where(a => a.ReservationItem.ServiceObject.ProviderId == user.Id);
            return View(await slots.ToListAsync());
        }

        // GET: AvailabilitySlots/Create
        public async Task<IActionResult> Create()
        {
            var user = await _userManager.GetUserAsync(User);
            // Select Items owned by provider
            var myItems = _context.ReservationItems
                .Include(r => r.ServiceObject)
                .Where(r => r.ServiceObject.ProviderId == user.Id);
            
            ViewData["ReservationItemId"] = new SelectList(myItems, "Id", "Name");
            return View();
        }

        // POST: AvailabilitySlots/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,StartTime,Capacity,MinDurationMinutes,ReservationItemId")] AvailabilitySlot availabilitySlot)
        {
            var user = await _userManager.GetUserAsync(User);
            var item = await _context.ReservationItems.Include(r => r.ServiceObject).FirstOrDefaultAsync(r => r.Id == availabilitySlot.ReservationItemId);
            
            if (item == null || item.ServiceObject.ProviderId != user.Id)
            {
                 ModelState.AddModelError("", "Invalid Reservation Item");
            }

            ModelState.Remove(nameof(AvailabilitySlot.ReservationItem));

            if (ModelState.IsValid)
            {
                _context.Add(availabilitySlot);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
             var myItems = _context.ReservationItems
                .Include(r => r.ServiceObject)
                .Where(r => r.ServiceObject.ProviderId == user.Id);
            ViewData["ReservationItemId"] = new SelectList(myItems, "Id", "Name", availabilitySlot.ReservationItemId);
            return View(availabilitySlot);
        }

        // GET: AvailabilitySlots/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var availabilitySlot = await _context.AvailabilitySlots
                .Include(a => a.ReservationItem)
                .ThenInclude(r => r.ServiceObject)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (availabilitySlot == null) return NotFound();
            var user = await _userManager.GetUserAsync(User);
            if (availabilitySlot.ReservationItem.ServiceObject.ProviderId != user.Id) return Forbid();

            var myItems = _context.ReservationItems
                .Include(r => r.ServiceObject)
                .Where(r => r.ServiceObject.ProviderId == user.Id);
            ViewData["ReservationItemId"] = new SelectList(myItems, "Id", "Name", availabilitySlot.ReservationItemId);
            return View(availabilitySlot);
        }

        // POST: AvailabilitySlots/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,StartTime,Capacity,MinDurationMinutes,ReservationItemId")] AvailabilitySlot availabilitySlot)
        {
            if (id != availabilitySlot.Id) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            var item = await _context.ReservationItems.Include(r => r.ServiceObject).FirstOrDefaultAsync(r => r.Id == availabilitySlot.ReservationItemId);
            if (item == null || item.ServiceObject.ProviderId != user.Id) return Forbid();

            ModelState.Remove(nameof(AvailabilitySlot.ReservationItem));

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(availabilitySlot);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AvailabilitySlotExists(availabilitySlot.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
             var myItems = _context.ReservationItems
                .Include(r => r.ServiceObject)
                .Where(r => r.ServiceObject.ProviderId == user.Id);
            ViewData["ReservationItemId"] = new SelectList(myItems, "Id", "Name", availabilitySlot.ReservationItemId);
            return View(availabilitySlot);
        }

        // GET: AvailabilitySlots/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var availabilitySlot = await _context.AvailabilitySlots
                .Include(a => a.ReservationItem)
                .ThenInclude(r => r.ServiceObject)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (availabilitySlot == null) return NotFound();
            var user = await _userManager.GetUserAsync(User);
            if (availabilitySlot.ReservationItem.ServiceObject.ProviderId != user.Id) return Forbid();

            return View(availabilitySlot);
        }

        // POST: AvailabilitySlots/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var availabilitySlot = await _context.AvailabilitySlots.FindAsync(id);
             // Need to check permission again or Assume Get check was enough (but Post should verify)
             if (availabilitySlot != null) {
                  var item = await _context.ReservationItems.Include(r => r.ServiceObject).FirstOrDefaultAsync(r => r.Id == availabilitySlot.ReservationItemId);
                  var user = await _userManager.GetUserAsync(User);
                  if (item != null && item.ServiceObject.ProviderId == user.Id) {
                        _context.AvailabilitySlots.Remove(availabilitySlot);
                        await _context.SaveChangesAsync();
                  }
             }
            return RedirectToAction(nameof(Index));
        }

        private bool AvailabilitySlotExists(int id)
        {
            return _context.AvailabilitySlots.Any(e => e.Id == id);
        }
    }
}
