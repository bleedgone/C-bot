using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ItJoBHUB.Data;
using ItJoBHUB.Models;

namespace ItJoBHUB.Controllers
{
    public class CompanyController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CompanyController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Публичный каталог всех компаний
        public async Task<IActionResult> Index()
        {
            var companies = await _context.Companies
                .Include(c => c.Vacancies)
                .ToListAsync();

            return View(companies);
        }

        // Страница отдельной компании с информацией и списком её вакансий
        public async Task<IActionResult> Details(int id)
        {
            var company = await _context.Companies
                .Include(c => c.Vacancies)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (company == null)
            {
                return NotFound();
            }

            ViewBag.ActiveVacancies = company.Vacancies
                .Where(v => v.IsPublished)
                .OrderByDescending(v => v.CreatedAt)
                .ToList();

            return View(company);
        }

        // GET: Форма создания компании (Только для Работодателя)
        [Authorize(Roles = "Employer")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Обработка создания компании
        [HttpPost]
        [Authorize(Roles = "Employer")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Company company)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            if (user.CompanyId.HasValue)
            {
                return RedirectToAction("Index", "Cabinet");
            }

            ModelState.Remove("Vacancies");

            if (ModelState.IsValid)
            {
                _context.Companies.Add(company);
                await _context.SaveChangesAsync();

                user.CompanyId = company.Id;
                await _userManager.UpdateAsync(user);

                TempData["Success"] = "Профиль вашей компании успешно зарегистрирован!";
                return RedirectToAction("Index", "Cabinet");
            }

            return View(company);
        }

        // GET: Форма редактирования профиля компании (НАШЕ ОБНОВЛЕНИЕ)
        [HttpGet]
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.CompanyId != id) return Challenge(); // Защита: нельзя править чужую компанию

            var company = await _context.Companies.FirstOrDefaultAsync(c => c.Id == id);
            if (company == null) return NotFound();

            return View(company);
        }

        // POST: Сохранение изменений профиля компании (НАШЕ ОБНОВЛЕНИЕ)
        [HttpPost]
        [Authorize(Roles = "Employer")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Company model)
        {
            if (id != model.Id) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.CompanyId != id) return Challenge();

            ModelState.Remove("Vacancies");

            if (ModelState.IsValid)
            {
                var company = await _context.Companies.FirstOrDefaultAsync(c => c.Id == id);
                if (company == null) return NotFound();

                // Обновляем текстовые поля
                company.Name = model.Name;
                company.Description = model.Description;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Профиль компании успешно обновлен!";
                return RedirectToAction("Index", "Cabinet");
            }

            return View(model);
        }
    }
}