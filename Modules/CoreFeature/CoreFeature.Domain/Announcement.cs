using HRMS.Core.Postgres.Common;
using System;

namespace CoreFeature.Domain
{
    public class Announcement : BaseEntity
    {
        public string? Title { get; set; }
        public string? Content { get; set; }
        public string? Category { get; set; } // "hr-update", "event", "policy", "celebration", "compliance", "general"
        public string? Priority { get; set; } // "low", "medium", "high", "critical"
        public string? VisibilityScope { get; set; } // "global", "department", "location"
        public string? TargetAudience { get; set; } // e.g. "Engineering", "Sales", "All"
        public DateTime? ExpiryDate { get; set; }
        public int Views { get; set; }
        public int Likes { get; set; }
        public string? AcknowledgedUserIds { get; set; } // Comma-separated list of user IDs e.g. "DEMO_USER_ID,EMP_001"
        public string? CreatedBy { get; set; }
    }
}
