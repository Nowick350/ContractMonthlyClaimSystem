using ContractMonthlyClaimSystem.Data;
using ContractMonthlyClaimSystem.Models;
using ContractMonthlyClaimSystem.Models.Enums;
using ContractMonthlyClaimSystem.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContractMonthlyClaimSystem.Controllers
{
    public class LecturerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LecturerController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Show the claim form
        public IActionResult SubmitClaim()
        {
            var model = new ClaimSubmissionViewModel
            {
                ClaimMonth = DateTime.Now
            };
            return View(model);
        }

        // Handle form submission and SAVE to database
        [HttpPost]
        public async Task<IActionResult> SubmitClaim(ClaimSubmissionViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Create a new claim from the view model
                    var claim = new MonthlyClaim
                    {
                        LecturerId = 1, // Using our test lecturer for now
                        ClaimMonth = model.ClaimMonth,
                        HoursWorked = model.HoursWorked,
                        HourlyRate = model.HourlyRate,
                        TotalAmount = model.HoursWorked * model.HourlyRate,
                        SubmissionDate = DateTime.Now,
                        Status = ClaimStatus.Pending
                    };

                    // Save to database
                    _context.MonthlyClaims.Add(claim);
                    await _context.SaveChangesAsync();

                    ViewBag.SuccessMessage = $"Claim submitted successfully! Total Amount: R {claim.TotalAmount:0.00}. Claim Reference: #{claim.Id}";

                    // Clear the form
                    model = new ClaimSubmissionViewModel
                    {
                        ClaimMonth = DateTime.Now
                    };
                }
                catch (Exception)
                {
                    ViewBag.ErrorMessage = "Error saving claim. Please try again.";
                }
            }

            return View(model);
        }

        // Show actual claims from database
        public async Task<IActionResult> MyClaims()
        {
            // Get claims from database for our test lecturer
            var claims = await _context.MonthlyClaims
                .Where(c => c.LecturerId == 1) // Test lecturer
                .OrderByDescending(c => c.SubmissionDate)
                .ToListAsync();

            return View(claims);
        }
    }
}