using HRMS.Core.Postgres.Common;

namespace CoreFeature.Domain
{
    public class EmployeeContribution : BaseEntity
    {
        public string? UserId { get; set; }
        public string? FullName { get; set; }
        public int Points { get; set; }
        public string? Department { get; set; }
        public string? BadgeName { get; set; } // "Gold Collaborator", "Top Innovator", "Community Star"
    }
}
