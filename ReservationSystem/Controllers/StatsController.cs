using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReservationSystem.Data;
using ReservationSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace ReservationSystem.Controllers
{
    [Authorize(Roles = "Provider")]
    public class StatsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public StatsController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            
            var mySlots = await _context.AvailabilitySlots
                .Include(s => s.ReservationItem)
                .ThenInclude(i => i.ServiceObject)
                .Include(s => s.ReservationItem)
                .Where(s => s.ReservationItem.ServiceObject.ProviderId == user.Id)
                .ToListAsync();

            var myReservations = await _context.Reservations
                .Include(r => r.AvailabilitySlot)
                .ThenInclude(s => s.ReservationItem)
                .ThenInclude(i => i.ServiceObject)
                .Where(r => r.AvailabilitySlot.ReservationItem.ServiceObject.ProviderId == user.Id)
                .ToListAsync();

            int total = myReservations.Count();
            int cancelled = myReservations.Count(r => r.Status == ReservationStatus.Cancelled);
            double cancelRate = total == 0 ? 0 : (double)cancelled / total * 100;

            var occupancyByHour = mySlots
                .GroupBy(s => s.StartTime.Hour)
                .Select(g => new 
                {
                    Hour = g.Key,
                    TotalCapacity = g.Sum(s => s.Capacity),
                    Reserved = myReservations
                        .Where(r => r.Status != ReservationStatus.Cancelled && g.Any(slot => slot.Id == r.AvailabilitySlotId))
                        .Sum(r => r.Quantity)
                })
                .Select(x => new 
                {
                    Hour = x.Hour,
                    Occupancy = x.TotalCapacity == 0 ? 0 : (double)x.Reserved / x.TotalCapacity * 100
                })
                .OrderByDescending(x => x.Occupancy)
                .ToList();

            var reservationsPerObject = await _context.Reservations
                .Include(r => r.AvailabilitySlot)
                .ThenInclude(s => s.ReservationItem)
                .ThenInclude(i => i.ServiceObject)
                .Where(r => r.AvailabilitySlot.ReservationItem.ServiceObject.ProviderId == user.Id)
                .GroupBy(r => r.AvailabilitySlot.ReservationItem.ServiceObject.Name)
                .Select(g => new ReservationSystem.DTOs.ReservationStatsDto
                {
                    ServiceObjectName = g.Key,
                    PendingCount = g.Count(r => r.Status == ReservationStatus.Pending),
                    ConfirmedCount = g.Count(r => r.Status == ReservationStatus.Confirmed),
                    CancelledCount = g.Count(r => r.Status == ReservationStatus.Cancelled),
                    TotalCount = g.Count()
                })
                .ToListAsync();

            ViewData["CancelRate"] = cancelRate;
            ViewData["Occupancy"] = occupancyByHour; 
            ViewData["ReservationsPerObject"] = reservationsPerObject;

            return View();
        }
    }
}
