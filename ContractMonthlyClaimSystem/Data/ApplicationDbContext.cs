using Microsoft.EntityFrameworkCore;
using ContractMonthlyClaimSystem.Models;

namespace ContractMonthlyClaimSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Lecturer> Lecturers { get; set; }
        public DbSet<MonthlyClaim> MonthlyClaims { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<MonthlyClaim>()
                .HasOne(mc => mc.Lecturer)
                .WithMany()
                .HasForeignKey(mc => mc.LecturerId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed some initial data for testing
            modelBuilder.Entity<Lecturer>().HasData(
                new Lecturer
                {
                    Id = 1,
                    FirstName = "Test",
                    LastName = "Lecturer",
                    Email = "test.lecturer@university.com",
                    Department = "Computer Science",
                    DateCreated = new DateTime(2024, 1, 1)
                }
            );
        }
    }
}