using HRMS.Core.Postgres.Common;

namespace CoreFeature.Domain
{
    public enum AttendanceStatus
    {
        Present,
        Absent,
        Late,
        HalfDay,
        OnLeave
    }

    public class AttendanceRecord : BaseEntity
    {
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

        public string? ScheduledShift { get; set; } // "General Shift (9 AM - 6 PM)"
        public AttendanceStatus Status { get; set; } = AttendanceStatus.Present;
        public bool HasException { get; set; }
        public string? ExceptionReason { get; set; }
    }
}
