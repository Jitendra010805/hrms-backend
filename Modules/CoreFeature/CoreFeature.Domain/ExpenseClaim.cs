using HRMS.Core.Postgres.Common;

namespace CoreFeature.Domain
{
    public class ExpenseClaim : BaseEntity
    {
        public string? UserId { get; set; }
        public string? FullName { get; set; }
        public string? Title { get; set; }
        public double Amount { get; set; }
        public string? Category { get; set; } // "Travel", "Meals", "Equipment", "Other"
        public DateTime ClaimDate { get; set; } = DateTime.UtcNow;
        public string? ReceiptUrl { get; set; }
        public bool IsMileageClaim { get; set; }
        public double? MileageDistance { get; set; } // in miles / km
        public string? Status { get; set; } = "Pending"; // "Pending", "Approved", "Rejected"
        public string? RejectionReason { get; set; }
        public string? ApprovedBy { get; set; }
        public DateTime? ApprovedAt { get; set; }
    }
}
