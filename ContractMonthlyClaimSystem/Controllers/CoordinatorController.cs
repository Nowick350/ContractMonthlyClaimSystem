using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ContractMonthlyClaimSystem.Models;
using ContractMonthlyClaimSystem.Data;
using ContractMonthlyClaimSystem.Models.Enums;
using ContractMonthlyClaimSystem.Services;

namespace ContractMonthlyClaimSystem.Controllers
{
    public class CoordinatorController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly AutoApprovalService _approvalService;

        public CoordinatorController(ApplicationDbContext context)
        {
            _context = context;
            _approvalService = new AutoApprovalService();
        }

        // Dashboard for Coordinator - shows pending claims
        public async Task<IActionResult> Dashboard()
        {
            var pendingClaims = await _context.MonthlyClaims
                .Include(c => c.Lecturer)
                .Where(c => c.Status == ClaimStatus.Pending)
                .OrderBy(c => c.SubmissionDate)
                .ToListAsync();

            // Check for auto-approvable claims
            var autoApprovedCount = 0;
            foreach (var claim in pendingClaims.ToList())
            {
                var approvalResult = _approvalService.CheckAutoApproval(claim);
                if (approvalResult.IsAutoApproved)
                {
                    claim.Status = ClaimStatus.Approved;
                    autoApprovedCount++;
                    pendingClaims.Remove(claim);
                }
            }

            if (autoApprovedCount > 0)
            {
                await _context.SaveChangesAsync();
                TempData["AutoApprovedMessage"] = $"{autoApprovedCount} claims were automatically approved!";
            }

            ViewBag.TotalPending = pendingClaims.Count;
            ViewBag.TotalAmount = pendingClaims.Sum(c => c.TotalAmount);
            ViewBag.AutoApprovedCount = autoApprovedCount;

            return View(pendingClaims);
        }

        // Enhanced Approve a claim with validation
        [HttpPost]
        public async Task<IActionResult> ApproveClaim(int id)
        {
            var claim = await _context.MonthlyClaims
                .Include(c => c.Lecturer)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (claim != null)
            {
                // Check if claim requires special approval
                var approvalCheck = _approvalService.CheckAutoApproval(claim);

                if (approvalCheck.RequiresManagerApproval)
                {
                    TempData["ErrorMessage"] = $"Claim #{id} requires manager approval due to high amount (R {claim.TotalAmount:0.00})";
                }
                else
                {
                    claim.Status = ClaimStatus.Approved;
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"Claim #{id} from {claim.Lecturer?.FirstName} approved successfully! Amount: R {claim.TotalAmount:0.00}";
                }
            }
            return RedirectToAction("Dashboard");
        }

        // Enhanced Reject a claim
        [HttpPost]
        public async Task<IActionResult> RejectClaim(int id, string reason)
        {
            var claim = await _context.MonthlyClaims
                .Include(c => c.Lecturer)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (claim != null)
            {
                claim.Status = ClaimStatus.Rejected;
                await _context.SaveChangesAsync();

                var message = $"Claim #{id} rejected";
                if (!string.IsNullOrEmpty(reason))
                {
                    message += $". Reason: {reason}";
                }
                TempData["SuccessMessage"] = message;
            }
            return RedirectToAction("Dashboard");
        }

        // Smart bulk approval - only approves valid claims
        [HttpPost]
        public async Task<IActionResult> BulkApprove(int[] claimIds)
        {
            if (claimIds != null && claimIds.Length > 0)
            {
                var claims = await _context.MonthlyClaims
                    .Include(c => c.Lecturer)
                    .Where(c => claimIds.Contains(c.Id))
                    .ToListAsync();

                var approvedCount = 0;
                var requiresReviewCount = 0;

                foreach (var claim in claims)
                {
                    var approvalCheck = _approvalService.CheckAutoApproval(claim);
                    if (!approvalCheck.RequiresManagerApproval)
                    {
                        claim.Status = ClaimStatus.Approved;
                        approvedCount++;
                    }
                    else
                    {
                        requiresReviewCount++;
                    }
                }

                await _context.SaveChangesAsync();

                var message = $"Bulk processing completed: ";
                if (approvedCount > 0)
                {
                    message += $"{approvedCount} claims approved. ";
                }
                if (requiresReviewCount > 0)
                {
                    message += $"{requiresReviewCount} claims require manager review.";
                }
                TempData["SuccessMessage"] = message;
            }
            return RedirectToAction("Dashboard");
        }

        // View all claims with enhanced filtering
        public async Task<IActionResult> AllClaims(string status = "All")
        {
            var query = _context.MonthlyClaims
                .Include(c => c.Lecturer)
                .AsQueryable();

            if (status != "All")
            {
                var statusEnum = Enum.Parse<ClaimStatus>(status);
                query = query.Where(c => c.Status == statusEnum);
            }

            var allClaims = await query
                .OrderByDescending(c => c.SubmissionDate)
                .ToListAsync();

            ViewBag.SelectedStatus = status;
            ViewBag.TotalAmount = allClaims.Sum(c => c.TotalAmount);
            ViewBag.ApprovedAmount = allClaims.Where(c => c.Status == ClaimStatus.Approved).Sum(c => c.TotalAmount);

            return View(allClaims);
        }
    }
}