using HRMS.Core.Postgres.Common;

namespace CoreFeature.Domain
{
    public class JobCandidate : BaseEntity
    {
        public string? JobPostingId { get; set; }
        public string? CandidateName { get; set; }
        public string? Email { get; set; }
        public string? ResumeUrl { get; set; }
        public string? Stage { get; set; } = "Applied"; // "Applied", "Screening", "Interview", "Offer", "Rejected"
        public string? Feedback { get; set; }
    }
}
