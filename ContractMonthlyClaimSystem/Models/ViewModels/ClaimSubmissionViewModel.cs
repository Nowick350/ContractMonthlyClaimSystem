using System.ComponentModel.DataAnnotations;

namespace ContractMonthlyClaimSystem.Models.ViewModels
{
    public class ClaimSubmissionViewModel
    {
        [Required]
        [Display(Name = "Claim Month")]
        public DateTime ClaimMonth { get; set; } = DateTime.Now;

        [Required]
        [Range(1, 160, ErrorMessage = "Hours must be between 1 and 160")]
        [Display(Name = "Hours Worked")]
        public decimal HoursWorked { get; set; }

        [Required]
        [Range(50, 500, ErrorMessage = "Hourly rate must be between 50 and 500")]
        [Display(Name = "Hourly Rate")]
        public decimal HourlyRate { get; set; }

        [Display(Name = "Total Amount")]
        public decimal TotalAmount { get; set; }
    }
}