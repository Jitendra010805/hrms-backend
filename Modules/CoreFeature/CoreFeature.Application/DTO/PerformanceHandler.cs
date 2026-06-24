using HRMS.Core.Telemetry.Exceptions;
using HRMS.Shared.Application.Constants;
using HRMS.Shared.Application.DTOs;
using CoreFeature.Application.Repository;
using CoreFeature.Domain;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace CoreFeature.Application.DTO
{
    // ---------- Get OKR Goals Handler ----------
    public class GetOKRGoalsHandler : IRequestHandler<GetOKRGoalsRequest, BaseResponsePagination<GetOKRGoalsResponse>>
    {
        private readonly IOKRGoalRepository _okrRepository;
        private readonly IEmployeeRepository _employeeRepository;

        public GetOKRGoalsHandler(IOKRGoalRepository okrRepository, IEmployeeRepository employeeRepository)
        {
            _okrRepository = okrRepository;
            _employeeRepository = employeeRepository;
        }

        public async Task<BaseResponsePagination<GetOKRGoalsResponse>> Handle(GetOKRGoalsRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var param = request.RequestParam;
            var userId = param.UserId ?? "DEMO_USER_ID";
            var quarter = param.Quarter ?? "Q2 2026";

            var result = await _okrRepository.GetOKRGoalsWithCountAsync(request);

            // Auto-seed default OKRs if empty for this user
            if (result.count == 0 && !string.IsNullOrEmpty(param.UserId))
            {
                var employees = await _employeeRepository.GetTeamMembersWithCountAsync(new GetTeamMembersRequest());
                var emp = employees.result.FirstOrDefault(e => e.Id == userId);
                var fullName = emp?.FullName ?? "Alex New Joiner";

                var defaultGoals = new List<OKRGoal>
                {
                    new OKRGoal
                    {
                        UserId = userId,
                        FullName = fullName,
                        Title = "Implement modular monolith core structures",
                        Description = "Successfully refactor current directories into isolated clean features with zero circular dependencies.",
                        TargetValue = 100,
                        CurrentValue = 85,
                        Quarter = quarter,
                        Status = "OnTrack",
                        CreatedOn = DateTime.UtcNow.AddDays(-20)
                    },
                    new OKRGoal
                    {
                        UserId = userId,
                        FullName = fullName,
                        Title = "Optimize database indexes & telemetry",
                        Description = "Reduce average GraphQL response query delays by 20% by indexing key fields (UserId, Date).",
                        TargetValue = 100,
                        CurrentValue = 50,
                        Quarter = quarter,
                        Status = "OnTrack",
                        CreatedOn = DateTime.UtcNow.AddDays(-15)
                    },
                    new OKRGoal
                    {
                        UserId = userId,
                        FullName = fullName,
                        Title = "Write comprehensive unit tests",
                        Description = "Build and run automated test suites ensuring core components achieve >80% code coverage.",
                        TargetValue = 80,
                        CurrentValue = 30,
                        Quarter = quarter,
                        Status = "Behind",
                        CreatedOn = DateTime.UtcNow.AddDays(-10)
                    }
                };

                foreach (var goal in defaultGoals)
                {
                    await _okrRepository.AddItemAsync(goal);
                }

                result = await _okrRepository.GetOKRGoalsWithCountAsync(request);
            }

            var items = result.result.Select(x => new OKRGoalItem
            {
                Id = x.Id,
                UserId = x.UserId,
                FullName = x.FullName,
                Title = x.Title,
                Description = x.Description,
                TargetValue = x.TargetValue,
                CurrentValue = x.CurrentValue,
                Quarter = x.Quarter,
                Status = x.Status
            }).ToList();

            var response = new BaseResponsePagination<GetOKRGoalsResponse>
            {
                Data = new GetOKRGoalsResponse { Goals = items },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            if (request.PageCriteria != null && request.PageCriteria.EnablePage)
            {
                response.Meta = new Meta
                {
                    Skip = request.PageCriteria.Skip,
                    Take = request.PageCriteria.PageSize,
                    TotalCount = result.count
                };
            }
            else
            {
                response.Meta = new Meta
                {
                    TotalCount = result.count
                };
            }

            return response;
        }
    }

    // ---------- Create OKR Goal Handler ----------
    public class CreateOKRGoalHandler : IRequestHandler<CreateOKRGoalRequest, BaseResponse<CreateOKRGoalResponse>>
    {
        private readonly IOKRGoalRepository _okrRepository;
        private readonly IEmployeeRepository _employeeRepository;

        public CreateOKRGoalHandler(IOKRGoalRepository okrRepository, IEmployeeRepository employeeRepository)
        {
            _okrRepository = okrRepository;
            _employeeRepository = employeeRepository;
        }

        public async Task<BaseResponse<CreateOKRGoalResponse>> Handle(CreateOKRGoalRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var dto = request.RequestParam;
            var userId = dto.UserId ?? "DEMO_USER_ID";

            var employees = await _employeeRepository.GetTeamMembersWithCountAsync(new GetTeamMembersRequest());
            var emp = employees.result.FirstOrDefault(e => e.Id == userId);
            var fullName = emp?.FullName ?? "Alex New Joiner";

            var goal = new OKRGoal
            {
                UserId = userId,
                FullName = fullName,
                Title = dto.Title ?? "New OKR Objective",
                Description = dto.Description ?? "",
                TargetValue = dto.TargetValue,
                CurrentValue = 0,
                Quarter = dto.Quarter ?? "Q2 2026",
                Status = "OnTrack",
                CreatedOn = DateTime.UtcNow
            };

            goal = await _okrRepository.AddItemAsync(goal);

            return new BaseResponse<CreateOKRGoalResponse>
            {
                Data = new CreateOKRGoalResponse { GoalId = goal.Id, Success = true },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };
        }
    }

    // ---------- Update OKR Goal Handler ----------
    public class UpdateOKRGoalHandler : IRequestHandler<UpdateOKRGoalRequest, BaseResponse<UpdateOKRGoalResponse>>
    {
        private readonly IOKRGoalRepository _okrRepository;

        public UpdateOKRGoalHandler(IOKRGoalRepository okrRepository)
        {
            _okrRepository = okrRepository;
        }

        public async Task<BaseResponse<UpdateOKRGoalResponse>> Handle(UpdateOKRGoalRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var dto = request.RequestParam;
            if (string.IsNullOrEmpty(dto.GoalId))
                throw new BadRequestException("Goal ID is required.");

            // Fetch the goal
            var all = await _okrRepository.GetOKRGoalsWithCountAsync(new GetOKRGoalsRequest
            {
                RequestParam = new GetOKRGoalsDto()
            });
            var goal = all.result.FirstOrDefault(g => g.Id == dto.GoalId);

            if (goal == null)
                throw new NotFoundException($"OKRGoal with ID '{dto.GoalId}' not found.");

            goal.CurrentValue = dto.CurrentValue;
            
            // Auto calculate status if complete
            if (goal.CurrentValue >= goal.TargetValue)
            {
                goal.Status = "Completed";
            }
            else if (!string.IsNullOrEmpty(dto.Status))
            {
                goal.Status = dto.Status;
            }

            await _okrRepository.UpdateItemAsync(goal.Id, goal);

            return new BaseResponse<UpdateOKRGoalResponse>
            {
                Data = new UpdateOKRGoalResponse { GoalId = goal.Id, Success = true },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };
        }
    }

    // ---------- Get Performance Reviews Handler ----------
    public class GetPerformanceReviewsHandler : IRequestHandler<GetPerformanceReviewsRequest, BaseResponsePagination<GetPerformanceReviewsResponse>>
    {
        private readonly IPerformanceReviewRepository _reviewRepository;
        private readonly IEmployeeRepository _employeeRepository;

        public GetPerformanceReviewsHandler(IPerformanceReviewRepository reviewRepository, IEmployeeRepository employeeRepository)
        {
            _reviewRepository = reviewRepository;
            _employeeRepository = employeeRepository;
        }

        public async Task<BaseResponsePagination<GetPerformanceReviewsResponse>> Handle(GetPerformanceReviewsRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var param = request.RequestParam;
            var userId = param.UserId ?? "DEMO_USER_ID";
            var period = param.ReviewPeriod ?? "Annual 2025";

            var result = await _reviewRepository.GetPerformanceReviewsWithCountAsync(request);

            // Auto-seed one review if empty
            if (result.count == 0 && !string.IsNullOrEmpty(param.UserId))
            {
                var employees = await _employeeRepository.GetTeamMembersWithCountAsync(new GetTeamMembersRequest());
                var emp = employees.result.FirstOrDefault(e => e.Id == userId);
                var fullName = emp?.FullName ?? "Alex New Joiner";
                var managerName = emp?.ManagerName ?? "Michael Manager";

                var review = new PerformanceReview
                {
                    UserId = userId,
                    EmployeeName = fullName,
                    ReviewerId = emp?.ManagerUserId ?? "MGR_001",
                    ReviewerName = managerName,
                    ReviewPeriod = period,
                    SelfRating = 4.2,
                    ManagerRating = 4.5,
                    Feedback = "Alex has shown exceptional growth this year. He spearheaded our modular monolith refactor with great quality, followed clean architecture principles, and worked very well in collaborating with the UX design and infrastructure teams.",
                    SubmittedAt = DateTime.UtcNow.AddMonths(-3),
                    CreatedOn = DateTime.UtcNow.AddMonths(-3)
                };

                await _reviewRepository.AddItemAsync(review);
                result = await _reviewRepository.GetPerformanceReviewsWithCountAsync(request);
            }

            var items = result.result.Select(x => new PerformanceReviewItem
            {
                Id = x.Id,
                UserId = x.UserId,
                EmployeeName = x.EmployeeName,
                ReviewerId = x.ReviewerId,
                ReviewerName = x.ReviewerName,
                ReviewPeriod = x.ReviewPeriod,
                SelfRating = x.SelfRating,
                ManagerRating = x.ManagerRating,
                Feedback = x.Feedback,
                SubmittedAt = x.SubmittedAt
            }).ToList();

            var response = new BaseResponsePagination<GetPerformanceReviewsResponse>
            {
                Data = new GetPerformanceReviewsResponse { Reviews = items },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            if (request.PageCriteria != null && request.PageCriteria.EnablePage)
            {
                response.Meta = new Meta
                {
                    Skip = request.PageCriteria.Skip,
                    Take = request.PageCriteria.PageSize,
                    TotalCount = result.count
                };
            }
            else
            {
                response.Meta = new Meta
                {
                    TotalCount = result.count
                };
            }

            return response;
        }
    }

    // ---------- Create Performance Review Handler ----------
    public class CreatePerformanceReviewHandler : IRequestHandler<CreatePerformanceReviewRequest, BaseResponse<CreatePerformanceReviewResponse>>
    {
        private readonly IPerformanceReviewRepository _reviewRepository;
        private readonly IEmployeeRepository _employeeRepository;

        public CreatePerformanceReviewHandler(IPerformanceReviewRepository reviewRepository, IEmployeeRepository employeeRepository)
        {
            _reviewRepository = reviewRepository;
            _employeeRepository = employeeRepository;
        }

        public async Task<BaseResponse<CreatePerformanceReviewResponse>> Handle(CreatePerformanceReviewRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var dto = request.RequestParam;
            var userId = dto.UserId ?? "DEMO_USER_ID";
            var reviewerId = dto.ReviewerId ?? "MGR_001";

            var employees = await _employeeRepository.GetTeamMembersWithCountAsync(new GetTeamMembersRequest());
            var emp = employees.result.FirstOrDefault(e => e.Id == userId);
            var empName = emp?.FullName ?? "Alex New Joiner";
            
            var rev = employees.result.FirstOrDefault(e => e.Id == reviewerId);
            var reviewerName = rev?.FullName ?? "Michael Manager";

            var review = new PerformanceReview
            {
                UserId = userId,
                EmployeeName = empName,
                ReviewerId = reviewerId,
                ReviewerName = reviewerName,
                ReviewPeriod = dto.ReviewPeriod ?? "Annual 2025",
                SelfRating = dto.SelfRating,
                ManagerRating = dto.ManagerRating,
                Feedback = dto.Feedback ?? "",
                SubmittedAt = DateTime.UtcNow,
                CreatedOn = DateTime.UtcNow
            };

            review = await _reviewRepository.AddItemAsync(review);

            return new BaseResponse<CreatePerformanceReviewResponse>
            {
                Data = new CreatePerformanceReviewResponse { ReviewId = review.Id, Success = true },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };
        }
    }
}
