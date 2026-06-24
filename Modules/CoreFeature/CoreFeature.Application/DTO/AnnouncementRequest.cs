using HRMS.Core.Postgres.Common;
using HRMS.Shared.Application.DTOs;
using MediatR;
using System;

namespace CoreFeature.Application.DTO
{
    public class GetAnnouncementsDto
    {
        public string? Category { get; set; }
    }

    public class GetAnnouncementsRequest : Request, IRequest<BaseResponsePagination<GetAnnouncementsResponse>>
    {
        public GetAnnouncementsDto? RequestParam { get; set; }
    }

    public class CreateAnnouncementDto
    {
        public string? Title { get; set; }
        public string? Content { get; set; }
        public string? Category { get; set; } // "hr-update", "event", "policy", "celebration", "compliance", "general"
        public string? Priority { get; set; } // "low", "medium", "high", "critical"
        public string? VisibilityScope { get; set; } // "global", "department", "location"
        public string? TargetAudience { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? CreatedBy { get; set; }
    }

    public class CreateAnnouncementRequest : ExecutionRequest, IRequest<BaseResponse<CreateAnnouncementResponse>>
    {
        public CreateAnnouncementDto? RequestParam { get; set; }
    }

    public class AcknowledgeAnnouncementDto
    {
        public string? AnnouncementId { get; set; }
        public string? UserId { get; set; }
    }

    public class AcknowledgeAnnouncementRequest : ExecutionRequest, IRequest<BaseResponse<AcknowledgeAnnouncementResponse>>
    {
        public AcknowledgeAnnouncementDto? RequestParam { get; set; }
    }
}
