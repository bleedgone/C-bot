using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace ItJoBHUB.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? ExperienceDescription { get; set; }
        public string? SkillsDescription { get; set; }

        // Для работодателя
        public int? CompanyId { get; set; }
        public Company? Company { get; set; }

        // Для соискателя (отклики)
        public List<ApplicationRecord> Applications { get; set; } = new();

        // Для соискателя (избранное) - НАШЕ ОБНОВЛЕНИЕ
        public List<FavoriteVacancy> FavoriteVacancies { get; set; } = new();
    }
}