using System;
using System.Collections.Generic;

namespace CoreFeature.Application.DTO
{
    public class AnnouncementItem
    {
        public string? Id { get; set; }
        public string? Title { get; set; }
        public string? Content { get; set; }
        public string? Category { get; set; }
        public string? Priority { get; set; }
        public string? VisibilityScope { get; set; }
        public string? TargetAudience { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int Views { get; set; }
        public int Likes { get; set; }
        public string? AcknowledgedUserIds { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
    }

    public class GetAnnouncementsResponse
    {
        public List<AnnouncementItem> Announcements { get; set; } = new();
    }

    public class CreateAnnouncementResponse
    {
        public string? AnnouncementId { get; set; }
        public bool Success { get; set; }
    }

    public class AcknowledgeAnnouncementResponse
    {
        public string? AnnouncementId { get; set; }
        public bool Success { get; set; }
    }
}
