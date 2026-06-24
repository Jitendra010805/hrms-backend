using HRMS.Core.Postgres.Common;
using HRMS.Shared.Application.DTOs;
using MediatR;

namespace CoreFeature.Application.DTO
{
    public class GetAnalyticsMetricsDto
    {
        public string? UserId { get; set; }
    }

    public class GetAnalyticsMetricsRequest : Request, IRequest<BaseResponse<GetAnalyticsMetricsResponse>>
    {
        public GetAnalyticsMetricsDto? RequestParam { get; set; }
    }
}
