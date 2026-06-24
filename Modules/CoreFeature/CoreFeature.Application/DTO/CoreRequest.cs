using HRMS.Core.Postgres.Common;
using HRMS.Shared.Application.DTOs;
using CoreFeature.Domain;
using MediatR;

namespace CoreFeature.Application.DTO
{
    // ---------- ON-01 / ON-04 / ON-05: Get Onboarding Info ----------
    public class GetOnboardingInfoDto
    {
        public string? UserId { get; set; }
    }

    public class GetOnboardingInfoRequest : Request, IRequest<BaseResponse<GetOnboardingInfoResponse>>
    {
        public GetOnboardingInfoDto? RequestParam { get; set; }
    }

    // ---------- ON-02: Complete onboarding task ----------
    public class CompleteOnboardingTaskDto
    {
        public string? UserId { get; set; }
        public string? TaskId { get; set; }
    }

    public class CompleteOnboardingTaskRequest : ExecutionRequest, IRequest<BaseResponse<CompleteOnboardingTaskResponse>>
    {
        public CompleteOnboardingTaskDto? RequestParam { get; set; }
    }

    // ---------- ON-06: Complete onboarding flow ----------
    public class CompleteOnboardingDto
    {
        public string? UserId { get; set; }
    }

    public class CompleteOnboardingRequest : ExecutionRequest, IRequest<BaseResponse<CompleteOnboardingResponse>>
    {
        public CompleteOnboardingDto? RequestParam { get; set; }
    }

    // ---------- TM-01: Get Team Members (direct reports) ----------
    public class GetTeamMembersDto
    {
        public string? ManagerUserId { get; set; }
    }

    public class GetTeamMembersRequest : Request, IRequest<BaseResponsePagination<GetTeamMembersResponse>>
    {
        public GetTeamMembersDto? RequestParam { get; set; }
    }

    // ---------- Setup helper: Create Employee ----------
    public class CreateEmployeeDto
    {
        public string? FullName { get; set; }
        public string? Designation { get; set; }
        public string? Department { get; set; }
        public string? EmploymentStatus { get; set; }
        public string? Email { get; set; }
        public string? ManagerUserId { get; set; }
        public string? ManagerName { get; set; }
        public string? Country { get; set; }
    }

    public class CreateEmployeeRequest : ExecutionRequest, IRequest<BaseResponse<CreateEmployeeResponse>>
    {
        public CreateEmployeeDto? RequestParam { get; set; }
    }

    // ---------- AT-01: Clock In ----------
    public class ClockInDto
    {
        public string? UserId { get; set; }
        public string? SelfieUrl { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? IpAddress { get; set; }
    }

    public class ClockInRequest : ExecutionRequest, IRequest<BaseResponse<ClockInResponse>>
    {
        public ClockInDto? RequestParam { get; set; }
    }

    // ---------- AT-02: Clock Out ----------
    public class ClockOutDto
    {
        public string? UserId { get; set; }
        public string? AttendanceId { get; set; }
    }

    public class ClockOutRequest : ExecutionRequest, IRequest<BaseResponse<ClockOutResponse>>
    {
        public ClockOutDto? RequestParam { get; set; }
    }

    // ---------- AT-03 / AT-05: Get Attendance Logs & Exceptions ----------
    public class GetAttendanceDto
    {
        public string? UserId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool? FetchExceptionsOnly { get; set; }
    }

    public class GetAttendanceRequest : Request, IRequest<BaseResponsePagination<GetAttendanceResponse>>
    {
        public GetAttendanceDto? RequestParam { get; set; }
    }

    // ---------- AT-06: Reset Today Attendance ----------
    public class ResetTodayAttendanceDto
    {
        public string? UserId { get; set; }
    }

    public class ResetTodayAttendanceRequest : ExecutionRequest, IRequest<BaseResponse<ResetTodayAttendanceResponse>>
    {
        public ResetTodayAttendanceDto? RequestParam { get; set; }
    }
}
