using HRMS.Core.Postgres.Common;
using HRMS.Shared.Application.DTOs;
using MediatR;

namespace CoreFeature.Application.DTO
{
    // ---------- OKR Queries & Mutations ----------
    public class GetOKRGoalsDto
    {
        public string? UserId { get; set; }
        public string? Quarter { get; set; }
    }

    public class GetOKRGoalsRequest : Request, IRequest<BaseResponsePagination<GetOKRGoalsResponse>>
    {
        public GetOKRGoalsDto? RequestParam { get; set; }
    }

    public class CreateOKRGoalDto
    {
        public string? UserId { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public double TargetValue { get; set; } = 100.0;
        public string? Quarter { get; set; }
    }

    public class CreateOKRGoalRequest : ExecutionRequest, IRequest<BaseResponse<CreateOKRGoalResponse>>
    {
        public CreateOKRGoalDto? RequestParam { get; set; }
    }

    public class UpdateOKRGoalDto
    {
        public string? GoalId { get; set; }
        public double CurrentValue { get; set; }
        public string? Status { get; set; } // "OnTrack", "AtRisk", "Behind", "Completed"
    }

    public class UpdateOKRGoalRequest : ExecutionRequest, IRequest<BaseResponse<UpdateOKRGoalResponse>>
    {
        public UpdateOKRGoalDto? RequestParam { get; set; }
    }

    // ---------- Performance Review Queries & Mutations ----------
    public class GetPerformanceReviewsDto
    {
        public string? UserId { get; set; }
        public string? ReviewPeriod { get; set; }
    }

    public class GetPerformanceReviewsRequest : Request, IRequest<BaseResponsePagination<GetPerformanceReviewsResponse>>
    {
        public GetPerformanceReviewsDto? RequestParam { get; set; }
    }

    public class CreatePerformanceReviewDto
    {
        public string? UserId { get; set; }
        public string? ReviewerId { get; set; }
        public string? ReviewPeriod { get; set; } // "Annual 2025", "Mid-Year 2026"
        public double SelfRating { get; set; }
        public double ManagerRating { get; set; }
        public string? Feedback { get; set; }
    }

    public class CreatePerformanceReviewRequest : ExecutionRequest, IRequest<BaseResponse<CreatePerformanceReviewResponse>>
    {
        public CreatePerformanceReviewDto? RequestParam { get; set; }
    }
}
