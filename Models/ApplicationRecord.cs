using System.ComponentModel.DataAnnotations;

namespace ItJoBHUB.Models
{
    public class ApplicationRecord
    {
        public int Id { get; set; }

        [Required]
        public int VacancyId { get; set; }
        public Vacancy? Vacancy { get; set; }

        [Required]
        public string ApplicationUserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        [Display(Name = "Сопроводительное письмо")]
        public string? CoverLetter { get; set; }

        [Display(Name = "Внутренний комментарий работодателя")]
        public string? EmployerNotes { get; set; }

        [Display(Name = "Статус")]
        public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}