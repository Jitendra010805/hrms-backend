using HRMS.Core.Postgres.Common;
using HRMS.Shared.Domain.Entity;

namespace LeaveFeature.Domain
{
    // Mirrors the leave types listed in the spec (Section 4.3, Key Capabilities)
    public enum LeaveType
    {
        Casual,
        Sick,
        Personal,
        Maternity,
        Paternity,
        LeaveWithoutPay,
        CompOff
    }

    // Status lifecycle from the spec: pending, approved, rejected, cancelled
    public enum LeaveStatus
    {
        Pending,
        Approved,
        Rejected,
        Cancelled
    }

    // One step in the multi-level approval flow (manager -> reporting manager -> HR)
    public class LeaveApprovalStep
    {
        public string? ApproverUserId { get; set; }
        public string? ApproverName { get; set; }
        public string? Level { get; set; } // "Manager", "ReportingManager", "HR"
        public LeaveStatus Status { get; set; } = LeaveStatus.Pending;
        public string? Comments { get; set; }
        public DateTime? ActionedOn { get; set; }
    }

    // The core entity: one row = one leave request submitted by an employee.
    // BaseEntity gives us Id, CreatedOn, CreatedByUserId, ModifiedOn, etc. for free.
    public class LeaveRequest : BaseEntity
    {
        public string? UserId { get; set; }
        public UserBase? UserContext { get; set; }
        public LeaveType LeaveType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public double TotalDays { get; set; }
        public string? Reason { get; set; }
        public LeaveStatus Status { get; set; } = LeaveStatus.Pending;
        public List<LeaveApprovalStep> ApprovalFlow { get; set; } = new();
    }

    // One row per employee per leave type, tracking the balance (spec: LV-01)
    public class LeaveBalance : BaseEntity
    {
        public string? UserId { get; set; }
        public LeaveType LeaveType { get; set; }
        public double Total { get; set; }
        public double Used { get; set; }
        public double Pending { get; set; }
        public double Available { get; set; }
        public double CarriedForward { get; set; }
        public double Encashed { get; set; }
    }
}
