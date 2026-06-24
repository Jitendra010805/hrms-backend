using HRMS.Core.Postgres.Common;

namespace CoreFeature.Domain
{
    public class OKRGoal : BaseEntity
    {
        public string? UserId { get; set; }
        public string? FullName { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public double TargetValue { get; set; } = 100.0;
        public double CurrentValue { get; set; } = 0.0;
        public string? Quarter { get; set; } // "Q1 2026", "Q2 2026"
        public string? Status { get; set; } = "OnTrack"; // "OnTrack", "AtRisk", "Behind", "Completed"
    }
}
