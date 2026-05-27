using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ItJoBHUB.Data;
using ItJoBHUB.Models;

namespace ItJoBHUB.Controllers
{
    public class VacancyController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public VacancyController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Каталог всех вакансий с поддержкой поиска и фильтрации
        public async Task<IActionResult> Index(string searchQuery, string workFormat)
        {
            var query = _context.Vacancies
                .Include(v => v.Company)
                .Where(v => v.IsPublished)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchQuery))
            {
                query = query.Where(v => v.Title.Contains(searchQuery) || v.TechStack.Contains(searchQuery));
            }

            if (!string.IsNullOrEmpty(workFormat) && workFormat != "Все")
            {
                query = query.Where(v => v.WorkFormat == workFormat);
            }

            var vacancies = await query.OrderByDescending(v => v.CreatedAt).ToListAsync();

            // Собираем ID вакансий, которые текущий пользователь добавил в избранное
            var favoriteIds = new List<int>();
            if (User.Identity?.IsAuthenticated == true && User.IsInRole("Seeker"))
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    favoriteIds = await _context.FavoriteVacancies
                        .Where(f => f.ApplicationUserId == user.Id)
                        .Select(f => f.VacancyId)
                        .ToListAsync();
                }
            }

            ViewBag.FavoriteIds = favoriteIds;
            ViewBag.SearchQuery = searchQuery;
            ViewBag.WorkFormat = workFormat;

            return View(vacancies);
        }

        // Детальная страница вакансии
        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var vacancy = await _context.Vacancies
                .Include(v => v.Company)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (vacancy == null) return NotFound();

            return View(vacancy);
        }

        // Форма создания вакансии
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> Create()
        {
            var user = await _userManager.GetUserAsync(User);
            if (!user.CompanyId.HasValue) return RedirectToAction("Create", "Company");

            return View();
        }

        // Обработка отправленной формы вакансии
        [HttpPost]
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> Create(Vacancy vacancy)
        {
            var user = await _userManager.GetUserAsync(User);
            if (!user.CompanyId.HasValue) return RedirectToAction("Create", "Company");

            vacancy.CompanyId = user.CompanyId.Value;
            vacancy.CreatedAt = DateTime.UtcNow;
            vacancy.IsPublished = true;

            ModelState.Remove("Company");
            ModelState.Remove("Applications");

            if (ModelState.IsValid)
            {
                _context.Vacancies.Add(vacancy);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Cabinet");
            }

            return View(vacancy);
        }

        // Переключение статуса вакансии (Закрыть / Открыть заново)
        [HttpPost]
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> ToggleVisibility(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var vacancy = await _context.Vacancies
                .FirstOrDefaultAsync(v => v.Id == id && v.CompanyId == user.CompanyId);

            if (vacancy == null) return NotFound();

            vacancy.IsPublished = !vacancy.IsPublished;
            await _context.SaveChangesAsync();

            TempData["Success"] = vacancy.IsPublished
                ? $"Вакансия «{vacancy.Title}» снова открыта."
                : $"Вакансия «{vacancy.Title}» закрыта.";

            return RedirectToAction("Index", "Cabinet");
        }

        // ДОБАВЛЕНИЕ / УДАЛЕНИЕ ИЗ ИЗБРАННОГО (Только для соискателей)
        [HttpPost]
        [Authorize(Roles = "Seeker")]
        public async Task<IActionResult> ToggleFavorite(int id, string returnUrl)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var favorite = await _context.FavoriteVacancies
                .FirstOrDefaultAsync(f => f.VacancyId == id && f.ApplicationUserId == user.Id);

            if (favorite != null)
            {
                // Если уже в избранном — удаляем
                _context.FavoriteVacancies.Remove(favorite);
                TempData["Success"] = "Вакансия удалена из избранного.";
            }
            else
            {
                // Если нет — добавляем
                _context.FavoriteVacancies.Add(new FavoriteVacancy
                {
                    VacancyId = id,
                    ApplicationUserId = user.Id
                });
                TempData["Success"] = "Вакансия добавлена в избранное!";
            }

            await _context.SaveChangesAsync();

            // Возвращаем пользователя на ту же страницу, где он нажал кнопку
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}