using HRMS.Core.Postgres.Common;

namespace CoreFeature.Domain
{
    public class Employee : BaseEntity
    {
        public string? FullName { get; set; }
        public string? Designation { get; set; }
        public string? Department { get; set; }
        public string? EmploymentStatus { get; set; } // Active, Terminated, OnLeave, Onboarding
        public string? Email { get; set; }
        public string? ManagerUserId { get; set; }
        public string? ManagerName { get; set; }
        public string? Country { get; set; } // "US" or "IN"
    }
}
