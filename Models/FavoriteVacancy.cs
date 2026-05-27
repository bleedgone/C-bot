using System;

namespace ItJoBHUB.Models
{
    public class FavoriteVacancy
    {
        public int Id { get; set; }

        // Связь с пользователем (Соискателем)
        public string ApplicationUserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        // Связь с вакансией
        public int VacancyId { get; set; }
        public Vacancy? Vacancy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}