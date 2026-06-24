using HRMS.Core.Postgres.Common;
using HRMS.Shared.Application.DTOs;
using MediatR;
using System;

namespace CoreFeature.Application.DTO
{
    public class GetValueContributionsDto
    {
        public string? UserId { get; set; }
        public string? Status { get; set; }
    }

    public class GetValueContributionsRequest : Request, IRequest<BaseResponsePagination<GetValueContributionsResponse>>
    {
        public GetValueContributionsDto? RequestParam { get; set; }
    }

    public class CreateValueContributionDto
    {
        public string? UserId { get; set; }
        public string? FullName { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Category { get; set; } // e.g. "Innovation", "Process Improvement"
        public string? Type { get; set; } // "self-initiated"
        public int SuggestedPoints { get; set; }
        public string? ImpactLevel { get; set; } // "Low", "Medium", "High"
        public string? Evidence { get; set; }
    }

    public class CreateValueContributionRequest : ExecutionRequest, IRequest<BaseResponse<CreateValueContributionResponse>>
    {
        public CreateValueContributionDto? RequestParam { get; set; }
    }

    public class ClaimContributionItemDto
    {
        public string? UserId { get; set; }
        public string? FullName { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Category { get; set; }
        public int SuggestedPoints { get; set; }
    }

    public class ClaimContributionItemRequest : ExecutionRequest, IRequest<BaseResponse<ClaimContributionItemResponse>>
    {
        public ClaimContributionItemDto? RequestParam { get; set; }
    }

    public class ActOnValueContributionDto
    {
        public string? ContributionId { get; set; }
        public string? Status { get; set; } // "Completed", "Rejected"
        public int Points { get; set; } // Final points (can be custom adjusted)
        public string? ApproverComments { get; set; }
    }

    public class ActOnValueContributionRequest : ExecutionRequest, IRequest<BaseResponse<ActOnValueContributionResponse>>
    {
        public ActOnValueContributionDto? RequestParam { get; set; }
    }
}
