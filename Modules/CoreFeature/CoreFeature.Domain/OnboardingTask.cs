using HRMS.Core.Postgres.Common;

namespace CoreFeature.Domain
{
    public enum TaskPhase
    {
        PreJoining,
        Day1,
        Week1,
        Week2,
        Month1
    }

    public enum TaskPriority
    {
        Low,
        Medium,
        High
    }

    public enum OnboardingStatus
    {
        InProgress,
        Completed
    }

    public class OnboardingTask
    {
        public string? Id { get; set; } = Guid.NewGuid().ToString();
        public string? Title { get; set; }
        public string? Description { get; set; }
        public TaskPhase Phase { get; set; }
        public TaskPriority Priority { get; set; }
        public DateTime? DueDate { get; set; }
        public string? Assignee { get; set; } // "Employee", "HR", "IT", "Manager"
        public bool IsCompleted { get; set; }
        public DateTime? CompletedOn { get; set; }
    }

    public class WelcomeMessage
    {
        public string? SenderName { get; set; }
        public string? SenderRole { get; set; }
        public string? Message { get; set; }
        public string? VideoUrl { get; set; }
    }

    public class RelocationSupport
    {
        public string? VisaStatus { get; set; }
        public string? AccommodationDetails { get; set; }
        public string? TravelDetails { get; set; }
        public double AllowanceAmount { get; set; }
        public string? LocalBuddyName { get; set; }
        public string? LocalBuddyContact { get; set; }
        public List<RelocationTicket> Tickets { get; set; } = new();
    }

    public class RelocationTicket
    {
        public string? Id { get; set; } = Guid.NewGuid().ToString();
        public string? Subject { get; set; }
        public string? Status { get; set; } // "Open", "InProgress", "Resolved"
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }

    public class TeamIntroduction
    {
        public string? Name { get; set; }
        public string? Role { get; set; }
        public string? Bio { get; set; }
        public string? Expertise { get; set; }
        public string? FunFact { get; set; }
    }

    public class OnboardingEmployee : BaseEntity
    {
        public string? UserId { get; set; }
        public string? FullName { get; set; }
        public string? Designation { get; set; }
        public string? Department { get; set; }
        public string? ManagerName { get; set; }
        public string? BuddyName { get; set; }
        public DateTime JoiningDate { get; set; }
        public double ProgressPercentage { get; set; }
        public OnboardingStatus Status { get; set; } = OnboardingStatus.InProgress;

        public List<OnboardingTask> Tasks { get; set; } = new();
        public List<WelcomeMessage> WelcomeMessages { get; set; } = new();
        public RelocationSupport RelocationInfo { get; set; } = new();
        public List<TeamIntroduction> TeamIntroductions { get; set; } = new();
    }
}
