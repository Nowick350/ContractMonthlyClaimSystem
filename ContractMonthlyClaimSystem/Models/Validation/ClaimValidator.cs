using FluentValidation;
using ContractMonthlyClaimSystem.Models;

namespace ContractMonthlyClaimSystem.Models.Validation
{
    public class ClaimValidator : AbstractValidator<MonthlyClaim>
    {
        public ClaimValidator()
        {
            RuleFor(x => x.HoursWorked)
                .GreaterThan(0).WithMessage("Hours worked must be greater than 0")
                .LessThanOrEqualTo(160).WithMessage("Cannot exceed 160 hours per month");

            RuleFor(x => x.HourlyRate)
                .GreaterThanOrEqualTo(50).WithMessage("Hourly rate must be at least R 50")
                .LessThanOrEqualTo(500).WithMessage("Hourly rate cannot exceed R 500");

            RuleFor(x => x.TotalAmount)
                .LessThanOrEqualTo(80000).WithMessage("Total amount cannot exceed R 80,000");
        }
    }
}