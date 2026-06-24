using HRMS.Core.Postgres.Common;

namespace CoreFeature.Domain
{
    public class PerformanceReview : BaseEntity
    {
        public string? UserId { get; set; }
        public string? EmployeeName { get; set; }
        public string? ReviewerId { get; set; }
        public string? ReviewerName { get; set; }
        public string? ReviewPeriod { get; set; } // "Annual 2025", "Mid-Year 2026"
        public double SelfRating { get; set; }
        public double ManagerRating { get; set; }
        public string? Feedback { get; set; }
        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    }
}
