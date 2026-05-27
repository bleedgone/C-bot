using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ItJoBHUB.Models;

namespace ItJoBHUB.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Company> Companies { get; set; }
        public DbSet<Vacancy> Vacancies { get; set; }
        public DbSet<ApplicationRecord> ApplicationRecords { get; set; }

        // Новая таблица избранного
        public DbSet<FavoriteVacancy> FavoriteVacancies { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Настройка связей многие-ко-многим для Избранного
            builder.Entity<FavoriteVacancy>()
                .HasOne(f => f.User)
                .WithMany(u => u.FavoriteVacancies)
                .HasForeignKey(f => f.ApplicationUserId);

            builder.Entity<FavoriteVacancy>()
                .HasOne(f => f.Vacancy)
                .WithMany(v => v.Favorites)
                .HasForeignKey(f => f.VacancyId);
        }
    }
}