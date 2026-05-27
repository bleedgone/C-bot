using System.ComponentModel.DataAnnotations;

namespace ItJoBHUB.Models
{
    public class Company
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Название компании")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Описание компании")]
        public string? Description { get; set; }

        public ICollection<Vacancy> Vacancies { get; set; } = new List<Vacancy>();
        public ICollection<ApplicationUser> Employers { get; set; } = new List<ApplicationUser>();
    }
}