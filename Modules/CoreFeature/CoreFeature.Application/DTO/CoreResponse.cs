using HRMS.Shared.Application.DTOs;
using CoreFeature.Domain;

namespace CoreFeature.Application.DTO
{
    public class GetOnboardingInfoResponse
    {
        public string? UserId { get; set; }
        public string? FullName { get; set; }
        public string? ProfilePicture { get; set; }
        public string? Designation { get; set; }
        public string? Department { get; set; }
        public string? ManagerName { get; set; }
        public string? BuddyName { get; set; }
        public DateTime JoiningDate { get; set; }
        public double ProgressPercentage { get; set; }
        public string? Status { get; set; } // "InProgress", "Completed"

        public List<OnboardingTaskItem>? Tasks { get; set; }
        public List<WelcomeMessageItem>? WelcomeMessages { get; set; }
        public RelocationSupportItem? RelocationInfo { get; set; }
        public List<TeamIntroductionItem>? TeamIntroductions { get; set; }
    }

    public class OnboardingTaskItem
    {
        public string? Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Phase { get; set; } // "PreJoining", "Day1", etc.
        public string? Priority { get; set; }
        public DateTime? DueDate { get; set; }
        public string? Assignee { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? CompletedOn { get; set; }
    }

    public class WelcomeMessageItem
    {
        public string? SenderName { get; set; }
        public string? SenderRole { get; set; }
        public string? Message { get; set; }
        public string? VideoUrl { get; set; }
    }

    public class RelocationSupportItem
    {
        public string? VisaStatus { get; set; }
        public string? AccommodationDetails { get; set; }
        public string? TravelDetails { get; set; }
        public double AllowanceAmount { get; set; }
        public string? LocalBuddyName { get; set; }
        public string? LocalBuddyContact { get; set; }
        public List<RelocationTicketItem>? Tickets { get; set; }
    }

    public class RelocationTicketItem
    {
        public string? Id { get; set; }
        public string? Subject { get; set; }
        public string? Status { get; set; }
        public DateTime CreatedOn { get; set; }
    }

    public class TeamIntroductionItem
    {
        public string? Name { get; set; }
        public string? Role { get; set; }
        public string? Bio { get; set; }
        public string? Expertise { get; set; }
        public string? FunFact { get; set; }
    }

    public class CompleteOnboardingTaskResponse
    {
        public string? TaskId { get; set; }
        public bool IsCompleted { get; set; }
        public double NewProgressPercentage { get; set; }
    }

    public class CompleteOnboardingResponse
    {
        public string? UserId { get; set; }
        public string? Status { get; set; }
    }

    public class EmployeeItem
    {
        public string? Id { get; set; }
        public string? FullName { get; set; }
        public string? Designation { get; set; }
        public string? Department { get; set; }
        public string? EmploymentStatus { get; set; }
        public string? Email { get; set; }
        public string? ManagerUserId { get; set; }
        public string? ManagerName { get; set; }
        public string? Country { get; set; }
    }

    public class GetTeamMembersResponse
    {
        public List<EmployeeItem>? TeamMembers { get; set; }
    }

    public class CreateEmployeeResponse
    {
        public string? EmployeeId { get; set; }
        public string? FullName { get; set; }
    }

    // ---------- AT-01: Clock In ----------
    public class ClockInResponse
    {
        public string? AttendanceId { get; set; }
        public DateTime ClockInTime { get; set; }
        public bool Success { get; set; }
    }

    // ---------- AT-02: Clock Out ----------
    public class ClockOutResponse
    {
        public string? AttendanceId { get; set; }
        public DateTime ClockOutTime { get; set; }
        public double ProductiveHours { get; set; }
        public double OvertimeHours { get; set; }
    }

    // ---------- AT-03 / AT-05: Get Attendance Logs & Exceptions ----------
    public class AttendanceRecordItem
    {
        public string? Id { get; set; }
        public string? UserId { get; set; }
        public string? FullName { get; set; }
        public DateTime Date { get; set; }
        public DateTime? ClockInTime { get; set; }
        public DateTime? ClockOutTime { get; set; }
        public string? SelfieUrl { get; set; }
        public double? ClockInLatitude { get; set; }
        public double? ClockInLongitude { get; set; }
        public string? ClockInIpAddress { get; set; }
        public bool IsLocationVerified { get; set; }
        public bool IsIpValidated { get; set; }
        public double ProductiveHours { get; set; }
        public double BreakHours { get; set; }
        public double OvertimeHours { get; set; }
        public string? ScheduledShift { get; set; }
        public string? Status { get; set; }
        public bool HasException { get; set; }
        public string? ExceptionReason { get; set; }
    }

    public class GetAttendanceResponse
    {
        public List<AttendanceRecordItem>? Logs { get; set; }
    }

    public class ResetTodayAttendanceResponse
    {
        public bool Success { get; set; }
    }
}
