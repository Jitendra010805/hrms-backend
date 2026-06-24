namespace CoreFeature.Application.DTO
{
    // ---------- Contributions ----------
    public class ContributionItem
    {
        public string? Id { get; set; }
        public string? UserId { get; set; }
        public string? FullName { get; set; }
        public int Points { get; set; }
        public string? Department { get; set; }
        public string? BadgeName { get; set; }
    }

    public class GetContributionsResponse
    {
        public List<ContributionItem> Leaderboard { get; set; } = new();
    }

    // ---------- Training ----------
    public class TrainingItem
    {
        public string? Id { get; set; }
        public string? UserId { get; set; }
        public string? CourseName { get; set; }
        public string? Category { get; set; }
        public string? VideoUrl { get; set; }
        public double ProgressPercentage { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? CompletedOn { get; set; }
    }

    public class GetTrainingModulesResponse
    {
        public List<TrainingItem> Modules { get; set; } = new();
    }

    public class UpdateTrainingProgressResponse
    {
        public string? TrainingModuleId { get; set; }
        public double ProgressPercentage { get; set; }
        public bool IsCompleted { get; set; }
        public bool Success { get; set; }
    }

    // ---------- Recognition ----------
    public class RecognitionItem
    {
        public string? Id { get; set; }
        public string? SenderId { get; set; }
        public string? SenderName { get; set; }
        public string? ReceiverId { get; set; }
        public string? ReceiverName { get; set; }
        public string? Message { get; set; }
        public string? CoreValue { get; set; }
        public DateTime DateSent { get; set; }
    }

    public class GetSocialRecognitionsResponse
    {
        public List<RecognitionItem> Feed { get; set; } = new();
    }

    public class CreateSocialRecognitionResponse
    {
        public string? RecognitionId { get; set; }
        public bool Success { get; set; }
    }
}
