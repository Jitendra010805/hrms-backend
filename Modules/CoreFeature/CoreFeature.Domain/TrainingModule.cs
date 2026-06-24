using HRMS.Core.Postgres.Common;

namespace CoreFeature.Domain
{
    public class TrainingModule : BaseEntity
    {
        public string? UserId { get; set; }
        public string? CourseName { get; set; }
        public string? Category { get; set; } // "Compliance", "Technical", "Leadership"
        public string? VideoUrl { get; set; }
        public double ProgressPercentage { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? CompletedOn { get; set; }
    }
}
