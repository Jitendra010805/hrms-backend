using HRMS.Core.Postgres.Common;

namespace CoreFeature.Domain
{
    public class SocialRecognition : BaseEntity
    {
        public string? SenderId { get; set; }
        public string? SenderName { get; set; }
        public string? ReceiverId { get; set; }
        public string? ReceiverName { get; set; }
        public string? Message { get; set; }
        public string? CoreValue { get; set; } // "Innovation", "Collaboration", "Integrity", "Excellence"
        public DateTime DateSent { get; set; } = DateTime.UtcNow;
    }
}
