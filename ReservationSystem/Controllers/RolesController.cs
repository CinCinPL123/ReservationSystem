using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ReservationSystem.Models;
using System.Linq;
using System.Threading.Tasks;

namespace ReservationSystem.Controllers
{
    [Authorize]
    public class RolesController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public RolesController(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> BecomeAdmin()
        {
            if (!await _roleManager.RoleExistsAsync("Administrator"))
                await _roleManager.CreateAsync(new IdentityRole("Administrator"));
            if (!await _roleManager.RoleExistsAsync("Provider"))
                await _roleManager.CreateAsync(new IdentityRole("Provider"));

            var user = await _userManager.GetUserAsync(User);
            
            var admins = await _userManager.GetUsersInRoleAsync("Administrator");
            if (admins.Any())
            {
                 if (await _userManager.IsInRoleAsync(user, "Administrator"))
                 {
                     TempData["Message"] = "Już jesteś Administratorem.";
                 }
                 else
                 {
                     TempData["Error"] = "Administrator już istnieje w systemie.";
                 }
            }
            else
            {
                await _userManager.AddToRoleAsync(user, "Administrator");
                TempData["Message"] = "Zostałeś Administratorem. Wyloguj się i zaloguj ponownie, aby odświeżyć uprawnienia.";
            }
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> BecomeProvider()
        {
             if (!await _roleManager.RoleExistsAsync("Provider"))
                await _roleManager.CreateAsync(new IdentityRole("Provider"));

            var user = await _userManager.GetUserAsync(User);
            if (!await _userManager.IsInRoleAsync(user, "Provider"))
            {
                await _userManager.AddToRoleAsync(user, "Provider");
                TempData["Message"] = "Zostałeś Dostawcą. Wyloguj się i zaloguj ponownie, aby odświeżyć uprawnienia.";
            }
            else
            {
                 TempData["Message"] = "Już jesteś Dostawcą.";
            }
             return RedirectToAction("Index", "Home");
        }
        
        public async Task<IActionResult> RemoveRoles()
        {
            var user = await _userManager.GetUserAsync(User);
            var roles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, roles);
            TempData["Message"] = "Role usunięte. Jesteś zwykłym Użytkownikiem.";
            return RedirectToAction("Index", "Home");
        }
    }
}
