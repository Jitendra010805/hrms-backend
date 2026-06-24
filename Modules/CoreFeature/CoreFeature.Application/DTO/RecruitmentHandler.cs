using HRMS.Core.Telemetry.Exceptions;
using HRMS.Shared.Application.Constants;
using HRMS.Shared.Application.DTOs;
using CoreFeature.Application.Repository;
using CoreFeature.Domain;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace CoreFeature.Application.DTO
{
    // ---------- Get Job Postings Handler ----------
    public class GetJobPostingsHandler : IRequestHandler<GetJobPostingsRequest, BaseResponsePagination<GetJobPostingsResponse>>
    {
        private readonly IJobPostingRepository _postingRepository;

        public GetJobPostingsHandler(IJobPostingRepository postingRepository)
        {
            _postingRepository = postingRepository;
        }

        public async Task<BaseResponsePagination<GetJobPostingsResponse>> Handle(GetJobPostingsRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var result = await _postingRepository.GetJobPostingsWithCountAsync(request);

            // Auto-seed job openings if empty
            if (result.count == 0)
            {
                var defaultPostings = new List<JobPosting>
                {
                    new JobPosting
                    {
                        Title = "Senior Software Engineer (Full Stack)",
                        Department = "Engineering",
                        Location = "Remote (US / Canada)",
                        Description = "We are looking for a Senior Full Stack Engineer experienced in .NET core modular monoliths, GraphQL schemas, and React frameworks to help scale our people operations suite.",
                        Status = "Open",
                        PostedDate = DateTime.UtcNow.AddDays(-10),
                        CreatedOn = DateTime.UtcNow.AddDays(-10)
                    },
                    new JobPosting
                    {
                        Title = "Product UI/UX Designer",
                        Department = "Product Design",
                        Location = "San Francisco, CA (Hybrid)",
                        Description = "Seeking an experienced product designer to lead our mobile-first responsive redesigns. Figma expert with a passion for micro-animations and clean layouts.",
                        Status = "Open",
                        PostedDate = DateTime.UtcNow.AddDays(-4),
                        CreatedOn = DateTime.UtcNow.AddDays(-4)
                    }
                };

                foreach (var job in defaultPostings)
                {
                    await _postingRepository.AddItemAsync(job);
                }

                result = await _postingRepository.GetJobPostingsWithCountAsync(request);
            }

            var items = result.result.Select(x => new JobPostingItem
            {
                Id = x.Id,
                Title = x.Title,
                Department = x.Department,
                Location = x.Location,
                Description = x.Description,
                Status = x.Status,
                PostedDate = x.PostedDate
            }).ToList();

            var response = new BaseResponsePagination<GetJobPostingsResponse>
            {
                Data = new GetJobPostingsResponse { Jobs = items },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            response.Meta = new Meta { TotalCount = result.count };
            return response;
        }
    }

    // ---------- Create Job Posting Handler ----------
    public class CreateJobPostingHandler : IRequestHandler<CreateJobPostingRequest, BaseResponse<CreateJobPostingResponse>>
    {
        private readonly IJobPostingRepository _postingRepository;

        public CreateJobPostingHandler(IJobPostingRepository postingRepository)
        {
            _postingRepository = postingRepository;
        }

        public async Task<BaseResponse<CreateJobPostingResponse>> Handle(CreateJobPostingRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var dto = request.RequestParam;
            var job = new JobPosting
            {
                Title = dto.Title ?? "New Job Opening",
                Department = dto.Department ?? "Unassigned",
                Location = dto.Location ?? "Remote",
                Description = dto.Description ?? "",
                Status = "Open",
                PostedDate = DateTime.UtcNow,
                CreatedOn = DateTime.UtcNow
            };

            job = await _postingRepository.AddItemAsync(job);

            return new BaseResponse<CreateJobPostingResponse>
            {
                Data = new CreateJobPostingResponse { JobPostingId = job.Id, Success = true },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };
        }
    }

    // ---------- Get Job Candidates Handler ----------
    public class GetJobCandidatesHandler : IRequestHandler<GetJobCandidatesRequest, BaseResponsePagination<GetJobCandidatesResponse>>
    {
        private readonly IJobCandidateRepository _candidateRepository;
        private readonly IJobPostingRepository _postingRepository;

        public GetJobCandidatesHandler(IJobCandidateRepository candidateRepository, IJobPostingRepository postingRepository)
        {
            _candidateRepository = candidateRepository;
            _postingRepository = postingRepository;
        }

        public async Task<BaseResponsePagination<GetJobCandidatesResponse>> Handle(GetJobCandidatesRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var result = await _candidateRepository.GetJobCandidatesWithCountAsync(request);

            // Auto-seed candidates if empty
            if (result.count == 0)
            {
                var postings = await _postingRepository.GetJobPostingsWithCountAsync(new GetJobPostingsRequest
                {
                    RequestParam = new GetJobPostingsDto()
                });

                var job = postings.result.FirstOrDefault();
                if (job != null)
                {
                    var defaultCandidates = new List<JobCandidate>
                    {
                        new JobCandidate
                        {
                            JobPostingId = job.Id,
                            CandidateName = "Jonathan Applicant",
                            Email = "jonathan.app@gmail.com",
                            ResumeUrl = "https://example.com/resumes/jonathan.pdf",
                            Stage = "Applied",
                            CreatedOn = DateTime.UtcNow.AddDays(-5)
                        },
                        new JobCandidate
                        {
                            JobPostingId = job.Id,
                            CandidateName = "Alice Martinez",
                            Email = "alice.martinez@outlook.com",
                            ResumeUrl = "https://example.com/resumes/alice.pdf",
                            Stage = "Screening",
                            CreatedOn = DateTime.UtcNow.AddDays(-4)
                        },
                        new JobCandidate
                        {
                            JobPostingId = job.Id,
                            CandidateName = "Emily Rogers",
                            Email = "emily.rogers@tech.io",
                            ResumeUrl = "https://example.com/resumes/emily.pdf",
                            Stage = "Interview",
                            CreatedOn = DateTime.UtcNow.AddDays(-3)
                        },
                        new JobCandidate
                        {
                            JobPostingId = job.Id,
                            CandidateName = "David Chen",
                            Email = "david.chen@gmail.com",
                            ResumeUrl = "https://example.com/resumes/david.pdf",
                            Stage = "Offer",
                            CreatedOn = DateTime.UtcNow.AddDays(-2)
                        }
                    };

                    foreach (var cand in defaultCandidates)
                    {
                        await _candidateRepository.AddItemAsync(cand);
                    }

                    result = await _candidateRepository.GetJobCandidatesWithCountAsync(request);
                }
            }

            var items = result.result.Select(x => new JobCandidateItem
            {
                Id = x.Id,
                JobPostingId = x.JobPostingId,
                CandidateName = x.CandidateName,
                Email = x.Email,
                ResumeUrl = x.ResumeUrl,
                Stage = x.Stage,
                Feedback = x.Feedback
            }).ToList();

            var response = new BaseResponsePagination<GetJobCandidatesResponse>
            {
                Data = new GetJobCandidatesResponse { Candidates = items },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            response.Meta = new Meta { TotalCount = result.count };
            return response;
        }
    }

    // ---------- Create Job Candidate Handler ----------
    public class CreateJobCandidateHandler : IRequestHandler<CreateJobCandidateRequest, BaseResponse<CreateJobCandidateResponse>>
    {
        private readonly IJobCandidateRepository _candidateRepository;

        public CreateJobCandidateHandler(IJobCandidateRepository candidateRepository)
        {
            _candidateRepository = candidateRepository;
        }

        public async Task<BaseResponse<CreateJobCandidateResponse>> Handle(CreateJobCandidateRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var dto = request.RequestParam;
            var candidate = new JobCandidate
            {
                JobPostingId = dto.JobPostingId,
                CandidateName = dto.CandidateName ?? "Candidate Name",
                Email = dto.Email ?? "",
                ResumeUrl = dto.ResumeUrl ?? "https://example.com/resume.pdf",
                Stage = "Applied",
                CreatedOn = DateTime.UtcNow
            };

            candidate = await _candidateRepository.AddItemAsync(candidate);

            return new BaseResponse<CreateJobCandidateResponse>
            {
                Data = new CreateJobCandidateResponse { CandidateId = candidate.Id, Success = true },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };
        }
    }

    // ---------- Update Job Candidate Stage Handler ----------
    public class UpdateJobCandidateStageHandler : IRequestHandler<UpdateJobCandidateStageRequest, BaseResponse<UpdateJobCandidateStageResponse>>
    {
        private readonly IJobCandidateRepository _candidateRepository;

        public UpdateJobCandidateStageHandler(IJobCandidateRepository candidateRepository)
        {
            _candidateRepository = candidateRepository;
        }

        public async Task<BaseResponse<UpdateJobCandidateStageResponse>> Handle(UpdateJobCandidateStageRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var dto = request.RequestParam;
            if (string.IsNullOrEmpty(dto.CandidateId))
                throw new BadRequestException("Candidate ID is required.");

            // Fetch candidate
            var all = await _candidateRepository.GetJobCandidatesWithCountAsync(new GetJobCandidatesRequest
            {
                RequestParam = new GetJobCandidatesDto()
            });
            var candidate = all.result.FirstOrDefault(x => x.Id == dto.CandidateId);

            if (candidate == null)
                throw new NotFoundException($"JobCandidate with ID '{dto.CandidateId}' not found.");

            candidate.Stage = dto.Stage ?? "Applied";
            if (!string.IsNullOrEmpty(dto.Feedback))
            {
                candidate.Feedback = dto.Feedback;
            }

            await _candidateRepository.UpdateItemAsync(candidate.Id, candidate);

            return new BaseResponse<UpdateJobCandidateStageResponse>
            {
                Data = new UpdateJobCandidateStageResponse
                {
                    CandidateId = candidate.Id,
                    Stage = candidate.Stage,
                    Success = true
                },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };
        }
    }
}
