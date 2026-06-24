using HRMS.Core.Postgres.Common;

namespace CoreFeature.Domain
{
    public class UserDocument : BaseEntity
    {
        public string? UserId { get; set; }
        public string? FullName { get; set; }
        public string? FileName { get; set; }
        public string? FileType { get; set; }
        public string? Category { get; set; } // "ID", "WorkAuth", "Tax", "Other"
        public string? FileUrl { get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ExpiryDate { get; set; }
        public string? Status { get; set; } = "Pending"; // "Pending", "Approved", "Rejected"
        public string? RejectionReason { get; set; }
        public string? VerifiedBy { get; set; }
        public DateTime? VerifiedAt { get; set; }
    }
}
