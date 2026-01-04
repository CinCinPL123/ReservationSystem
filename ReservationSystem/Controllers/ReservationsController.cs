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
    [Authorize]
    public class ReservationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public ReservationsController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Reservations
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (User.IsInRole("Provider"))
            {
                var providerReservations = _context.Reservations
                    .Include(r => r.AvailabilitySlot)
                    .ThenInclude(s => s.ReservationItem)
                    .ThenInclude(i => i.ServiceObject)
                    .Include(r => r.User)
                    .Where(r => r.AvailabilitySlot.ReservationItem.ServiceObject.ProviderId == user.Id);
                return View(await providerReservations.ToListAsync());
            }
            else
            {
                var myReservations = _context.Reservations
                    .Include(r => r.AvailabilitySlot)
                    .ThenInclude(s => s.ReservationItem)
                    .ThenInclude(i => i.ServiceObject)
                    .Where(r => r.UserId == user.Id);
                return View(await myReservations.ToListAsync());
            }
        }

        // GET: Reservations/Create?slotId=5
        public async Task<IActionResult> Create(int? slotId)
        {
             if (slotId == null) return NotFound();
             var slot = await _context.AvailabilitySlots
                 .Include(s => s.ReservationItem)
                 .ThenInclude(i => i.ServiceObject)
                 .FirstOrDefaultAsync(s => s.Id == slotId);
            
            if (slot == null) return NotFound();

            ViewData["SlotInfo"] = $"{slot.ReservationItem.ServiceObject.Name} - {slot.ReservationItem.Name} - {slot.StartTime}";
            ViewData["AvailabilitySlotId"] = slotId;
            return View();
        }

        // POST: Reservations/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AvailabilitySlotId,Quantity,DurationMinutes")] Reservation reservation)
        {
            var user = await _userManager.GetUserAsync(User);
            reservation.UserId = user.Id;
            reservation.Status = ReservationStatus.Pending;
            reservation.ReservationDate = DateTime.Now;

            ModelState.Remove(nameof(Reservation.UserId));
            ModelState.Remove(nameof(Reservation.User));
            ModelState.Remove(nameof(Reservation.Status));
            ModelState.Remove(nameof(Reservation.AvailabilitySlot));

            var slot = await _context.AvailabilitySlots
                 .Include(s => s.ReservationItem)
                 .Include(s => s.ReservationItem.ServiceObject)
                 .FirstOrDefaultAsync(s => s.Id == reservation.AvailabilitySlotId);
            
            if (slot == null) return NotFound();

             var currentReserved = await _context.Reservations
                 .Where(r => r.AvailabilitySlotId == slot.Id && 
                            (r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.Confirmed))
                 .SumAsync(r => r.Quantity);
            
            if (slot.MinDurationMinutes.HasValue && reservation.DurationMinutes < slot.MinDurationMinutes.Value)
            {
                ModelState.AddModelError("DurationMinutes", $"Minimalny czas to {slot.MinDurationMinutes} minut.");
            }

            if (slot.StartTime <= DateTime.Now)
            {
                 ModelState.AddModelError("", "Nie można rezerwować terminów z przeszłości.");
            }

            if (currentReserved + reservation.Quantity > slot.Capacity)
            {
                ModelState.AddModelError("", "Brak wystarczającej liczby wolnych miejsc.");
                ViewData["SlotInfo"] = $"{slot.ReservationItem.ServiceObject.Name} - {slot.ReservationItem.Name} - {slot.StartTime}";
                ViewData["AvailabilitySlotId"] = reservation.AvailabilitySlotId;
                return View(reservation);
            }

            if (ModelState.IsValid)
            {
                _context.Add(reservation);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["SlotInfo"] = $"{slot.ReservationItem.ServiceObject.Name} - {slot.ReservationItem.Name} - {slot.StartTime}";
            ViewData["AvailabilitySlotId"] = reservation.AvailabilitySlotId;
            return View(reservation);
        }

        // POST: Reservations/Cancel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var reservation = await _context.Reservations.Include(r => r.AvailabilitySlot).FirstOrDefaultAsync(r => r.Id == id);
            if (reservation == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            
            if (User.IsInRole("Provider"))
            {
                 var item = await _context.ReservationItems
                     .Include(i => i.ServiceObject)
                     .FirstOrDefaultAsync(i => i.Id == reservation.AvailabilitySlot.ReservationItemId);
                 if (item.ServiceObject.ProviderId != user.Id) return Forbid();
                 
                 reservation.Status = ReservationStatus.Cancelled;
            }
            else
            {
                if (reservation.UserId != user.Id) return Forbid();
                
                 var item = await _context.ReservationItems
                     .Include(i => i.ServiceObject)
                     .FirstOrDefaultAsync(i => i.Id == reservation.AvailabilitySlot.ReservationItemId);

                int deadline = item.ServiceObject.CancellationDeadlineHours;
                if (reservation.AvailabilitySlot.StartTime < DateTime.Now.AddHours(deadline))
                {
                     TempData["Error"] = $"Za późno na anulowanie. Wymagane {deadline}h wyprzedzenia.";
                     return RedirectToAction(nameof(Index));
                }
                reservation.Status = ReservationStatus.Cancelled;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // POST: Reservations/Confirm/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Provider")]
        public async Task<IActionResult> Confirm(int id)
        {
             var reservation = await _context.Reservations.Include(r => r.AvailabilitySlot).FirstOrDefaultAsync(r => r.Id == id);
            if (reservation == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            var item = await _context.ReservationItems
                     .Include(i => i.ServiceObject)
                     .FirstOrDefaultAsync(i => i.Id == reservation.AvailabilitySlot.ReservationItemId);
            if (item.ServiceObject.ProviderId != user.Id) return Forbid();

            reservation.Status = ReservationStatus.Confirmed;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
