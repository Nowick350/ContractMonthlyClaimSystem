using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ContractMonthlyClaimSystem.Data;
using ContractMonthlyClaimSystem.Models.Enums;

namespace ContractMonthlyClaimSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Get system statistics for dashboard
            var totalClaims = await _context.MonthlyClaims.CountAsync();
            var approvedClaims = await _context.MonthlyClaims.CountAsync(c => c.Status == ClaimStatus.Approved);
            var pendingClaims = await _context.MonthlyClaims.CountAsync(c => c.Status == ClaimStatus.Pending);
            var totalLecturers = await _context.Lecturers.CountAsync();
            var totalAmount = await _context.MonthlyClaims.Where(c => c.Status == ClaimStatus.Approved).SumAsync(c => c.TotalAmount);

            ViewBag.TotalClaims = totalClaims;
            ViewBag.ApprovedClaims = approvedClaims;
            ViewBag.PendingClaims = pendingClaims;
            ViewBag.TotalLecturers = totalLecturers;
            ViewBag.TotalAmount = totalAmount;

            return View();
        }

        public IActionResult Features()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }
    }
}