using HRMS.Core.Postgres.Common;
using System;

namespace CoreFeature.Domain
{
    public class ValueContribution : BaseEntity
    {
        public string? UserId { get; set; }
        public string? FullName { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Category { get; set; } // "Innovation", "Process Improvement", "Cost Saving", "Revenue Generation", "Quality", "Customer Satisfaction", "Team Building", "Other"
        public string? Type { get; set; } // "self-initiated", "committed", "assigned"
        public int Points { get; set; }
        public int SuggestedPoints { get; set; }
        public string? ImpactLevel { get; set; } // "Low", "Medium", "High"
        public string? Evidence { get; set; }
        public string? Status { get; set; } // "ProposalPending", "ApprovedToStart", "InProgress", "UnderReview", "Completed", "Rejected"
        public string? ApproverComments { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime DateUpdated { get; set; }
    }
}
