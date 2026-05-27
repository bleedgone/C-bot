using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ItJoBHUB.Data;
using ItJoBHUB.Models;

namespace ItJoBHUB.Controllers
{
    [Authorize]
    public class ApplicationController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ApplicationController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Соискатель отправляет отклик
        [HttpPost]
        [Authorize(Roles = "Seeker")]
        public async Task<IActionResult> Apply(int vacancyId, string coverLetter)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var existingRecord = await _context.ApplicationRecords
                .FirstOrDefaultAsync(a => a.VacancyId == vacancyId && a.ApplicationUserId == user.Id);

            if (existingRecord != null)
            {
                TempData["Error"] = "Вы уже откликались на эту вакансию ранее.";
                return RedirectToAction("Details", "Vacancy", new { id = vacancyId });
            }

            var application = new ApplicationRecord
            {
                VacancyId = vacancyId,
                ApplicationUserId = user.Id,
                CoverLetter = coverLetter,
                Status = ApplicationStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.ApplicationRecords.Add(application);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Ваш отклик успешно отправлен!";
            return RedirectToAction("Details", "Vacancy", new { id = vacancyId });
        }

        // Просмотр списка откликов на конкретную вакансию (только для Работодателя)
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> VacancyApplications(int vacancyId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            // Находим вакансию и проверяем, принадлежит ли она компании текущего работодателя
            var vacancy = await _context.Vacancies
                .FirstOrDefaultAsync(v => v.Id == vacancyId && v.CompanyId == user.CompanyId);

            if (vacancy == null) return Forbid();

            // Загружаем все отклики вместе с профилями кандидатов
            var applications = await _context.ApplicationRecords
                .Include(a => a.User)
                .Where(a => a.VacancyId == vacancyId)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            ViewBag.VacancyTitle = vacancy.Title;
            ViewBag.VacancyId = vacancy.Id;

            return View(applications);
        }

        // Обработка решения работодателя по отклику (Пригласить, Отказать, сохранить заметку)
        [HttpPost]
        [Authorize(Roles = "Employer")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReviewApplication(int applicationId, ApplicationStatus status, string? employerNotes)
        {
            var application = await _context.ApplicationRecords
                .Include(a => a.Vacancy)
                .FirstOrDefaultAsync(a => a.Id == applicationId);

            if (application == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (user == null || application.Vacancy?.CompanyId != user.CompanyId)
            {
                return Forbid();
            }

            // Обновляем данные отклика
            application.Status = status;
            application.EmployerNotes = employerNotes;
            application.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Статус отклика успешно обновлен.";
            return RedirectToAction(nameof(VacancyApplications), new { vacancyId = application.VacancyId });
        }
    }
}