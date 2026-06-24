using HRMS.Core.Postgres.Common;
using HRMS.Shared.Application.DTOs;
using MediatR;

namespace CoreFeature.Application.DTO
{
    // ---------- Job Postings ----------
    public class GetJobPostingsDto
    {
        public string? Status { get; set; } // "Open", "Closed"
    }

    public class GetJobPostingsRequest : Request, IRequest<BaseResponsePagination<GetJobPostingsResponse>>
    {
        public GetJobPostingsDto? RequestParam { get; set; }
    }

    public class CreateJobPostingDto
    {
        public string? Title { get; set; }
        public string? Department { get; set; }
        public string? Location { get; set; }
        public string? Description { get; set; }
    }

    public class CreateJobPostingRequest : ExecutionRequest, IRequest<BaseResponse<CreateJobPostingResponse>>
    {
        public CreateJobPostingDto? RequestParam { get; set; }
    }

    // ---------- Candidates / Kanban ----------
    public class GetJobCandidatesDto
    {
        public string? JobPostingId { get; set; }
        public string? Stage { get; set; } // "Applied", "Screening", "Interview", "Offer", "Rejected"
    }

    public class GetJobCandidatesRequest : Request, IRequest<BaseResponsePagination<GetJobCandidatesResponse>>
    {
        public GetJobCandidatesDto? RequestParam { get; set; }
    }

    public class CreateJobCandidateDto
    {
        public string? JobPostingId { get; set; }
        public string? CandidateName { get; set; }
        public string? Email { get; set; }
        public string? ResumeUrl { get; set; }
    }

    public class CreateJobCandidateRequest : ExecutionRequest, IRequest<BaseResponse<CreateJobCandidateResponse>>
    {
        public CreateJobCandidateDto? RequestParam { get; set; }
    }

    public class UpdateJobCandidateStageDto
    {
        public string? CandidateId { get; set; }
        public string? Stage { get; set; } // "Applied", "Screening", "Interview", "Offer", "Rejected"
        public string? Feedback { get; set; }
    }

    public class UpdateJobCandidateStageRequest : ExecutionRequest, IRequest<BaseResponse<UpdateJobCandidateStageResponse>>
    {
        public UpdateJobCandidateStageDto? RequestParam { get; set; }
    }
}
