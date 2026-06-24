using HRMS.Core.Postgres.Common;
using HRMS.Shared.Application.DTOs;
using LeaveFeature.Domain;
using MediatR;

namespace LeaveFeature.Application.DTO
{
    public interface ILeaveRequestIdDto
    {
        string? LeaveRequestId { get; set; }
    }

    // ---------- LV-02: Submit a leave request ----------
    public class CreateLeaveRequestDto
    {
        public string? UserId { get; set; }
        public LeaveType LeaveType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public double TotalDays { get; set; }
        public string? Reason { get; set; }
    }

    public class CreateLeaveRequestRequest : ExecutionRequest, IRequest<BaseResponse<CreateLeaveRequestResponse>>
    {
        public CreateLeaveRequestDto? RequestParam { get; set; }
    }

    // ---------- LV-04 / general: cancel a pending request ----------
    public class CancelLeaveRequestDto : ILeaveRequestIdDto
    {
        public string? LeaveRequestId { get; set; }
    }

    public class CancelLeaveRequestRequest : ExecutionRequest, IRequest<BaseResponse<CancelLeaveRequestResponse>>
    {
        public CancelLeaveRequestDto? RequestParam { get; set; }
    }

    // ---------- LV-03: Manager/HR approve or reject ----------
    public class ActOnLeaveRequestDto : ILeaveRequestIdDto
    {
        public string? LeaveRequestId { get; set; }
        public string? ApproverUserId { get; set; }
        public string? ApproverName { get; set; }
        public string? Level { get; set; } // "Manager" | "ReportingManager" | "HR"
        public bool Approve { get; set; }
        public string? Comments { get; set; }
    }

    public class ActOnLeaveRequestRequest : ExecutionRequest, IRequest<BaseResponse<ActOnLeaveRequestResponse>>
    {
        public ActOnLeaveRequestDto? RequestParam { get; set; }
    }

    // ---------- LV-01 / LV-04: List leave requests (mine, or team's pending) ----------
    public class GetAllLeaveRequestsDto
    {
        public string? LeaveRequestId { get; set; }
        public string? UserId { get; set; }
        public LeaveStatus? Status { get; set; }
    }

    public class GetAllLeaveRequestsRequest : Request, IRequest<BaseResponsePagination<GetAllLeaveRequestsResponse>>
    {
        public GetAllLeaveRequestsDto? RequestParam { get; set; }
    }

    // ---------- LV-01: Get leave balances for a user ----------
    public class GetLeaveBalancesDto
    {
        public string? UserId { get; set; }
    }

    public class GetLeaveBalancesRequest : Request, IRequest<BaseResponse<GetLeaveBalancesResponse>>
    {
        public GetLeaveBalancesDto? RequestParam { get; set; }
    }
}
