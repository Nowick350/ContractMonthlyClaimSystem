using ContractMonthlyClaimSystem.Data;
using ContractMonthlyClaimSystem.Models;
using ContractMonthlyClaimSystem.Models.Enums;

namespace ContractMonthlyClaimSystem.Services
{
    public class DemoDataService
    {
        private readonly ApplicationDbContext _context;

        public DemoDataService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task InitializeDemoDataAsync()
        {
            // Only create demo data if no lecturers exist
            if (!_context.Lecturers.Any())
            {
                var lecturers = new List<Lecturer>
                {
                    new Lecturer { FirstName = "John", LastName = "Smith", Email = "john.smith@university.com", Department = "Computer Science" },
                    new Lecturer { FirstName = "Sarah", LastName = "Johnson", Email = "sarah.johnson@university.com", Department = "Mathematics" },
                    new Lecturer { FirstName = "David", LastName = "Brown", Email = "david.brown@university.com", Department = "Physics" },
                    new Lecturer { FirstName = "Emily", LastName = "Wilson", Email = "emily.wilson@university.com", Department = "Engineering" }
                };

                await _context.Lecturers.AddRangeAsync(lecturers);
                await _context.SaveChangesAsync();

                // Create some sample claims
                var claims = new List<MonthlyClaim>
                {
                    new MonthlyClaim { LecturerId = 1, ClaimMonth = new DateTime(2024, 10, 1), HoursWorked = 120, HourlyRate = 250, TotalAmount = 30000, Status = ClaimStatus.Approved },
                    new MonthlyClaim { LecturerId = 2, ClaimMonth = new DateTime(2024, 10, 1), HoursWorked = 140, HourlyRate = 280, TotalAmount = 39200, Status = ClaimStatus.Approved },
                    new MonthlyClaim { LecturerId = 1, ClaimMonth = new DateTime(2024, 11, 1), HoursWorked = 110, HourlyRate = 260, TotalAmount = 28600, Status = ClaimStatus.Pending },
                    new MonthlyClaim { LecturerId = 3, ClaimMonth = new DateTime(2024, 11, 1), HoursWorked = 160, HourlyRate = 350, TotalAmount = 56000, Status = ClaimStatus.Pending },
                    new MonthlyClaim { LecturerId = 4, ClaimMonth = new DateTime(2024, 11, 1), HoursWorked = 90, HourlyRate = 220, TotalAmount = 19800, Status = ClaimStatus.Pending }
                };

                await _context.MonthlyClaims.AddRangeAsync(claims);
                await _context.SaveChangesAsync();
            }
        }
    }
}