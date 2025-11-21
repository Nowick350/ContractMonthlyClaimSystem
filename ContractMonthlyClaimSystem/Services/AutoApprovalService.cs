using ContractMonthlyClaimSystem.Models;
using ContractMonthlyClaimSystem.Models.Enums;

namespace ContractMonthlyClaimSystem.Services
{
    public class AutoApprovalService
    {
        public ApprovalResult CheckAutoApproval(MonthlyClaim claim)
        {
            var result = new ApprovalResult();

            // Automated approval rules
            if (claim.HoursWorked <= 120 &&
                claim.HourlyRate <= 300 &&
                claim.TotalAmount <= 36000)
            {
                result.IsAutoApproved = true;
                result.Status = ClaimStatus.Approved;
                result.Notes = "Automatically approved: Within standard limits";
            }
            else if (claim.TotalAmount > 50000)
            {
                result.RequiresManagerApproval = true;
                result.Status = ClaimStatus.RequiresReview;
                result.Notes = "Requires manager approval: High amount";
            }
            else
            {
                result.Status = ClaimStatus.Pending;
                result.Notes = "Pending coordinator review";
            }

            return result;
        }
    }

    public class ApprovalResult
    {
        public bool IsAutoApproved { get; set; }
        public bool RequiresManagerApproval { get; set; }
        public ClaimStatus Status { get; set; }
        public string Notes { get; set; } = string.Empty;
    }
}