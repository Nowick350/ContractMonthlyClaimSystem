using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ContractMonthlyClaimSystem.Models;
using ContractMonthlyClaimSystem.Data;
using ContractMonthlyClaimSystem.Models.Enums;

namespace ContractMonthlyClaimSystem.Controllers
{
    public class HRController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HRController(ApplicationDbContext context)
        {
            _context = context;
        }

        // HR Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var currentMonth = DateTime.Now.Month;
            var currentYear = DateTime.Now.Year;

            var monthlyStats = await _context.MonthlyClaims
                .Where(c => c.SubmissionDate.Month == currentMonth && c.SubmissionDate.Year == currentYear)
                .ToListAsync();

            var approvedClaims = await _context.MonthlyClaims
                .Include(c => c.Lecturer)
                .Where(c => c.Status == ClaimStatus.Approved)
                .OrderByDescending(c => c.SubmissionDate)
                .ToListAsync();

            ViewBag.TotalApprovedAmount = approvedClaims.Sum(c => c.TotalAmount);
            ViewBag.TotalApprovedClaims = approvedClaims.Count;
            ViewBag.TotalLecturers = await _context.Lecturers.CountAsync();
            ViewBag.ThisMonthAmount = monthlyStats.Sum(c => c.TotalAmount);

            return View(approvedClaims);
        }

        // Generate Monthly Report
        public async Task<IActionResult> GenerateReport(int? month, int? year)
        {
            var reportMonth = month ?? DateTime.Now.Month;
            var reportYear = year ?? DateTime.Now.Year;

#pragma warning disable CS8602 // Dereference of a possibly null reference.
            var claims = await _context.MonthlyClaims
                .Include(c => c.Lecturer)
                .Where(c => c.ClaimMonth.Month == reportMonth &&
                           c.ClaimMonth.Year == reportYear &&
                           c.Status == ClaimStatus.Approved)
                .OrderBy(c => c.Lecturer.LastName)
                .ToListAsync();
#pragma warning restore CS8602 // Dereference of a possibly null reference.

            ViewBag.ReportMonth = new DateTime(reportYear, reportMonth, 1).ToString("MMMM yyyy");
            ViewBag.TotalAmount = claims.Sum(c => c.TotalAmount);
            ViewBag.TotalClaims = claims.Count;

            return View(claims);
        }

        // Process Payments (Mark as paid)
        [HttpPost]
        public async Task<IActionResult> ProcessPayments(int[] claimIds)
        {
            if (claimIds != null && claimIds.Length > 0)
            {
                // In a real system, this would integrate with payment processing
                // For now, we'll just update a flag or send a notification

                TempData["SuccessMessage"] = $"Payment processing initiated for {claimIds.Length} claims. Payments will be processed within 24 hours.";
            }
            else
            {
                TempData["ErrorMessage"] = "No claims selected for payment processing.";
            }

            return RedirectToAction("Dashboard");
        }

        // Manage Lecturers
        public async Task<IActionResult> ManageLecturers()
        {
            var lecturers = await _context.Lecturers
                .OrderBy(l => l.LastName)
                .ToListAsync();

            return View(lecturers);
        }

        // Lecturer Details
        public async Task<IActionResult> LecturerDetails(int id)
        {
            var lecturer = await _context.Lecturers.FindAsync(id);
            if (lecturer == null)
            {
                return NotFound();
            }

            var claims = await _context.MonthlyClaims
                .Where(c => c.LecturerId == id)
                .OrderByDescending(c => c.SubmissionDate)
                .ToListAsync();

            ViewBag.TotalClaims = claims.Count;
            ViewBag.TotalAmount = claims.Sum(c => c.TotalAmount);

            return View(lecturer);
        }
    }
}