using HRMS.Core.Postgres.Common;
using HRMS.Shared.Application.DTOs;
using MediatR;

namespace CoreFeature.Application.DTO
{
    // ---------- Contributions (Leaderboard) ----------
    public class GetContributionsDto
    {
        public string? UserId { get; set; }
    }

    public class GetContributionsRequest : Request, IRequest<BaseResponsePagination<GetContributionsResponse>>
    {
        public GetContributionsDto? RequestParam { get; set; }
    }

    // ---------- Training & Learning Module ----------
    public class GetTrainingModulesDto
    {
        public string? UserId { get; set; }
    }

    public class GetTrainingModulesRequest : Request, IRequest<BaseResponsePagination<GetTrainingModulesResponse>>
    {
        public GetTrainingModulesDto? RequestParam { get; set; }
    }

    public class UpdateTrainingProgressDto
    {
        public string? TrainingModuleId { get; set; }
        public double ProgressPercentage { get; set; }
    }

    public class UpdateTrainingProgressRequest : ExecutionRequest, IRequest<BaseResponse<UpdateTrainingProgressResponse>>
    {
        public UpdateTrainingProgressDto? RequestParam { get; set; }
    }

    // ---------- Social Recognition (Peer Kudos) ----------
    public class GetSocialRecognitionsDto
    {
        public string? UserId { get; set; }
    }

    public class GetSocialRecognitionsRequest : Request, IRequest<BaseResponsePagination<GetSocialRecognitionsResponse>>
    {
        public GetSocialRecognitionsDto? RequestParam { get; set; }
    }

    public class CreateSocialRecognitionDto
    {
        public string? SenderId { get; set; }
        public string? ReceiverId { get; set; }
        public string? Message { get; set; }
        public string? CoreValue { get; set; } // "Collaboration", "Innovation", "Integrity", "Excellence"
    }

    public class CreateSocialRecognitionRequest : ExecutionRequest, IRequest<BaseResponse<CreateSocialRecognitionResponse>>
    {
        public CreateSocialRecognitionDto? RequestParam { get; set; }
    }
}
