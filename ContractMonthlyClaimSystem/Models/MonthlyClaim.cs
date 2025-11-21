using System.ComponentModel.DataAnnotations.Schema;
using ContractMonthlyClaimSystem.Models.Enums;

namespace ContractMonthlyClaimSystem.Models
{
    public class MonthlyClaim
    {
        public int Id { get; set; }
        public int LecturerId { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime ClaimMonth { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal HoursWorked { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal HourlyRate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime SubmissionDate { get; set; } = DateTime.Now;

        public ClaimStatus Status { get; set; } = ClaimStatus.Pending;

        // Navigation property
        public virtual Lecturer? Lecturer { get; set; }
    }
}