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

        // Публичная страница: Список всех компаний (для шапки сайта)
        public async Task<IActionResult> Index()
        {
            return View(await _context.Companies.ToListAsync());
        }

        // Страница с формой создания компании (доступна только работодателям)
        [Authorize(Roles = "Employer")]
        public IActionResult Create()
        {
            return View();
        }

        // Обработка отправленной формы
        [HttpPost]
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> Create(Company company)
        {
            if (ModelState.IsValid)
            {
                // Сохраняем компанию в БД
                _context.Companies.Add(company);
                await _context.SaveChangesAsync();

                // Находим текущего пользователя и привязываем к нему ID созданной компании
                var user = await _userManager.GetUserAsync(User);
                user.CompanyId = company.Id;
                await _userManager.UpdateAsync(user);

                // Возвращаем обратно в личный кабинет
                return RedirectToAction("Index", "Cabinet");
            }
            return View(company);
        }
    }
}