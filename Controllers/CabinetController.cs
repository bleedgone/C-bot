using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ItJoBHUB.Data;
using ItJoBHUB.Models;

namespace ItJoBHUB.Controllers
{
    [Authorize]
    public class CabinetController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public CabinetController(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context,
            SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _context = context;
            _signInManager = signInManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var roles = await _userManager.GetRolesAsync(user);

            if (roles.Count == 0)
            {
                return View("ChooseRole");
            }

            // Дашборд Работодателя
            if (roles.Contains("Employer"))
            {
                var employer = await _context.Users
                    .Include(u => u.Company)
                        .ThenInclude(c => c.Vacancies)
                    .FirstOrDefaultAsync(u => u.Id == user.Id);

                return View("EmployerDashboard", employer);
            }

            // Дашборд Соискателя (с подгрузкой Избранного)
            if (roles.Contains("Seeker"))
            {
                var seeker = await _context.Users
                    .Include(u => u.Applications)
                        .ThenInclude(a => a.Vacancy)
                            .ThenInclude(v => v.Company)
                    .Include(u => u.FavoriteVacancies) // Подгружаем закладки
                        .ThenInclude(f => f.Vacancy)
                            .ThenInclude(v => v.Company)
                    .FirstOrDefaultAsync(u => u.Id == user.Id);

                return View("SeekerDashboard", seeker);
            }

            return NotFound("Ошибка определения роли.");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetRole(string roleName)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var roles = await _userManager.GetRolesAsync(user);

            if (roles.Count == 0 && (roleName == "Seeker" || roleName == "Employer"))
            {
                await _userManager.AddToRoleAsync(user, roleName);
                await _signInManager.RefreshSignInAsync(user);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(ApplicationUser model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.ExperienceDescription = model.ExperienceDescription;
            user.SkillsDescription = model.SkillsDescription;

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                TempData["Success"] = "Ваш профиль успешно обновлен!";
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(user);
        }
    }
}