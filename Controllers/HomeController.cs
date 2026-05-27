using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ItJoBHUB.Data;
using ItJoBHUB.Models;
using System.Diagnostics;

namespace ItJoBHUB.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var popularVacancies = await _context.Vacancies
                .Include(v => v.Company)
                .Where(v => v.IsPublished)
                .OrderByDescending(v => v.CreatedAt)
                .Take(6)
                .ToListAsync();

            ViewBag.TotalVacancies = await _context.Vacancies.CountAsync(v => v.IsPublished);
            ViewBag.TotalCompanies = await _context.Companies.CountAsync();
            ViewBag.TotalUsers = await _context.Users.CountAsync();

            return View(popularVacancies);
        }

        public async Task<IActionResult> Search(string query, string region, string tag)
        {
            var vacancies = _context.Vacancies.Include(v => v.Company).Where(v => v.IsPublished).AsQueryable();

            if (!string.IsNullOrEmpty(query))
            {
                vacancies = vacancies.Where(v => v.Title.Contains(query) || v.Requirements.Contains(query));
            }
            if (!string.IsNullOrEmpty(region))
            {
                // Предполагается, что в Company или Vacancy есть поле City/Region. Для примера ищем в формате работы
                vacancies = vacancies.Where(v => v.WorkFormat.Contains(region));
            }
            if (!string.IsNullOrEmpty(tag))
            {
                vacancies = vacancies.Where(v => v.TechStack.Contains(tag));
            }

            return View("SearchResults", await vacancies.ToListAsync());
        }
    }
}