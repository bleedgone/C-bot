using System;
using System.Collections.Generic;

namespace ItJoBHUB.Models
{
    public class Vacancy
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string WorkFormat { get; set; } = string.Empty; // Удаленка, Офис, Гибрид
        public string? Salary { get; set; }
        public string TechStack { get; set; } = string.Empty;
        public string Requirements { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsPublished { get; set; } = true;

        public int CompanyId { get; set; }
        public Company? Company { get; set; }

        public List<ApplicationRecord> Applications { get; set; } = new();

        // Список добавлений в избранное - НАШЕ ОБНОВЛЕНИЕ
        public List<FavoriteVacancy> Favorites { get; set; } = new();
    }
}