using HRMS.Core.Postgres.Common;

namespace CoreFeature.Domain
{
    public class JobPosting : BaseEntity
    {
        public string? Title { get; set; }
        public string? Department { get; set; }
        public string? Location { get; set; } // "Remote", "San Francisco, CA", "Bengaluru, IN"
        public string? Description { get; set; }
        public string? Status { get; set; } = "Open"; // "Open", "Closed"
        public DateTime PostedDate { get; set; } = DateTime.UtcNow;
    }
}
