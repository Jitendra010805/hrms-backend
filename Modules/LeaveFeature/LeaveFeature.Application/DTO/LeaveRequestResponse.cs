using HRMS.Shared.Application.DTOs;
using LeaveFeature.Domain;

namespace LeaveFeature.Application.DTO
{
    public class CreateLeaveRequestResponse
    {
        public string? LeaveRequestId { get; set; }
    }

    public class CancelLeaveRequestResponse
    {
        public string? LeaveRequestId { get; set; }
    }

    public class ActOnLeaveRequestResponse
    {
        public string? LeaveRequestId { get; set; }
        public LeaveStatus Status { get; set; }
    }

    public class LeaveApprovalStepItem
    {
        public string? ApproverUserId { get; set; }
        public string? ApproverName { get; set; }
        public string? Level { get; set; }
        public LeaveStatus Status { get; set; }
        public string? Comments { get; set; }
        public DateTime? ActionedOn { get; set; }
    }

    public class GetAllLeaveRequestsItem
    {
        public string? LeaveRequestId { get; set; }
        public string? UserId { get; set; }
        public UserBaseItem? UserContext { get; set; }
        public LeaveType LeaveType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public double TotalDays { get; set; }
        public string? Reason { get; set; }
        public LeaveStatus Status { get; set; }
        public List<LeaveApprovalStepItem>? ApprovalFlow { get; set; }
    }

    public class GetAllLeaveRequestsResponse
    {
        public List<GetAllLeaveRequestsItem>? LeaveRequests { get; set; }
    }

    public class LeaveBalanceItem
    {
        public LeaveType LeaveType { get; set; }
        public double Total { get; set; }
        public double Used { get; set; }
        public double Pending { get; set; }
        public double Available { get; set; }
        public double CarriedForward { get; set; }
        public double Encashed { get; set; }
    }

    public class GetLeaveBalancesResponse
    {
        public List<LeaveBalanceItem>? Balances { get; set; }
    }
}
