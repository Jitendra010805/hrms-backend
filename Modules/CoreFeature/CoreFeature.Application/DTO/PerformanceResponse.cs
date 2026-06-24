namespace CoreFeature.Application.DTO
{
    public class OKRGoalItem
    {
        public string? Id { get; set; }
        public string? UserId { get; set; }
        public string? FullName { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public double TargetValue { get; set; }
        public double CurrentValue { get; set; }
        public string? Quarter { get; set; }
        public string? Status { get; set; }
    }

    public class GetOKRGoalsResponse
    {
        public List<OKRGoalItem> Goals { get; set; } = new();
    }

    public class CreateOKRGoalResponse
    {
        public string? GoalId { get; set; }
        public bool Success { get; set; }
    }

    public class UpdateOKRGoalResponse
    {
        public string? GoalId { get; set; }
        public bool Success { get; set; }
    }

    public class PerformanceReviewItem
    {
        public string? Id { get; set; }
        public string? UserId { get; set; }
        public string? EmployeeName { get; set; }
        public string? ReviewerId { get; set; }
        public string? ReviewerName { get; set; }
        public string? ReviewPeriod { get; set; }
        public double SelfRating { get; set; }
        public double ManagerRating { get; set; }
        public string? Feedback { get; set; }
        public DateTime SubmittedAt { get; set; }
    }

    public class GetPerformanceReviewsResponse
    {
        public List<PerformanceReviewItem> Reviews { get; set; } = new();
    }

    public class CreatePerformanceReviewResponse
    {
        public string? ReviewId { get; set; }
        public bool Success { get; set; }
    }
}
