using System;
using System.Collections.Generic;

namespace CoreFeature.Application.DTO
{
    public class ValueContributionItem
    {
        public string? Id { get; set; }
        public string? UserId { get; set; }
        public string? FullName { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Category { get; set; }
        public string? Type { get; set; }
        public int Points { get; set; }
        public int SuggestedPoints { get; set; }
        public string? ImpactLevel { get; set; }
        public string? Evidence { get; set; }
        public string? Status { get; set; }
        public string? ApproverComments { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime DateUpdated { get; set; }
    }

    public class GetValueContributionsResponse
    {
        public List<ValueContributionItem> ValueContributions { get; set; } = new();
    }

    public class CreateValueContributionResponse
    {
        public string? ContributionId { get; set; }
        public bool Success { get; set; }
    }

    public class ClaimContributionItemResponse
    {
        public string? ContributionId { get; set; }
        public bool Success { get; set; }
    }

    public class ActOnValueContributionResponse
    {
        public string? ContributionId { get; set; }
        public bool Success { get; set; }
    }
}
