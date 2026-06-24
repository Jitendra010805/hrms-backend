using HRMS.Core.Telemetry.Exceptions;
using HRMS.Shared.Application.Constants;
using HRMS.Shared.Application.DTOs;
using CoreFeature.Application.Repository;
using CoreFeature.Domain;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace CoreFeature.Application.DTO
{
    // ---------- Get Contributions (Leaderboard) Handler ----------
    public class GetContributionsHandler : IRequestHandler<GetContributionsRequest, BaseResponsePagination<GetContributionsResponse>>
    {
        private readonly IEmployeeContributionRepository _contributionRepository;
        private readonly IEmployeeRepository _employeeRepository;

        public GetContributionsHandler(IEmployeeContributionRepository contributionRepository, IEmployeeRepository employeeRepository)
        {
            _contributionRepository = contributionRepository;
            _employeeRepository = employeeRepository;
        }

        public async Task<BaseResponsePagination<GetContributionsResponse>> Handle(GetContributionsRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var result = await _contributionRepository.GetContributionsWithCountAsync(request);

            // Auto-seed leaderboard if empty
            if (result.count == 0)
            {
                var employees = await _employeeRepository.GetTeamMembersWithCountAsync(new GetTeamMembersRequest());
                var seedList = new List<EmployeeContribution>();

                foreach (var emp in employees.result)
                {
                    int pts = emp.Id == "DEMO_USER_ID" ? 140 :
                              emp.Id == "EMP_001" ? 450 :
                              emp.Id == "MGR_001" ? 380 :
                              emp.Id == "HR_001" ? 290 : 120;

                    string badge = pts >= 400 ? "Top Innovator" :
                                   pts >= 300 ? "Gold Collaborator" : "Community Star";

                    var contribution = new EmployeeContribution
                    {
                        UserId = emp.Id,
                        FullName = emp.FullName,
                        Points = pts,
                        Department = emp.Department,
                        BadgeName = badge,
                        CreatedOn = DateTime.UtcNow
                    };
                    await _contributionRepository.AddItemAsync(contribution);
                }

                result = await _contributionRepository.GetContributionsWithCountAsync(request);
            }

            var items = result.result
                .Select(x => new ContributionItem
                {
                    Id = x.Id,
                    UserId = x.UserId,
                    FullName = x.FullName,
                    Points = x.Points,
                    Department = x.Department,
                    BadgeName = x.BadgeName
                })
                .OrderByDescending(x => x.Points)
                .ToList();

            var response = new BaseResponsePagination<GetContributionsResponse>
            {
                Data = new GetContributionsResponse { Leaderboard = items },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            response.Meta = new Meta { TotalCount = result.count };
            return response;
        }
    }

    // ---------- Get Training Modules Handler ----------
    public class GetTrainingModulesHandler : IRequestHandler<GetTrainingModulesRequest, BaseResponsePagination<GetTrainingModulesResponse>>
    {
        private readonly ITrainingModuleRepository _trainingRepository;

        public GetTrainingModulesHandler(ITrainingModuleRepository trainingRepository)
        {
            _trainingRepository = trainingRepository;
        }

        public async Task<BaseResponsePagination<GetTrainingModulesResponse>> Handle(GetTrainingModulesRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var param = request.RequestParam;
            var userId = param.UserId ?? "DEMO_USER_ID";

            var result = await _trainingRepository.GetTrainingModulesWithCountAsync(request);

            // Auto-seed courses if empty
            if (result.count == 0)
            {
                var seedCourses = new List<TrainingModule>
                {
                    new TrainingModule
                    {
                        UserId = userId,
                        CourseName = "Information Security & Compliance Basics",
                        Category = "Compliance",
                        VideoUrl = "https://www.w3schools.com/html/mov_bbb.mp4",
                        ProgressPercentage = 0,
                        IsCompleted = false,
                        CreatedOn = DateTime.UtcNow
                    },
                    new TrainingModule
                    {
                        UserId = userId,
                        CourseName = "Next.js Core Architecture Refactoring",
                        Category = "Technical",
                        VideoUrl = "https://www.w3schools.com/html/movie.mp4",
                        ProgressPercentage = 80,
                        IsCompleted = false,
                        CreatedOn = DateTime.UtcNow
                    },
                    new TrainingModule
                    {
                        UserId = userId,
                        CourseName = "Strategic Leadership & Agile Management",
                        Category = "Leadership",
                        VideoUrl = "https://www.w3schools.com/html/mov_bbb.mp4",
                        ProgressPercentage = 100,
                        IsCompleted = true,
                        CompletedOn = DateTime.UtcNow.AddDays(-5),
                        CreatedOn = DateTime.UtcNow
                    }
                };

                foreach (var course in seedCourses)
                {
                    await _trainingRepository.AddItemAsync(course);
                }

                result = await _trainingRepository.GetTrainingModulesWithCountAsync(request);
            }

            var items = result.result.Select(x => new TrainingItem
            {
                Id = x.Id,
                UserId = x.UserId,
                CourseName = x.CourseName,
                Category = x.Category,
                VideoUrl = x.VideoUrl,
                ProgressPercentage = x.ProgressPercentage,
                IsCompleted = x.IsCompleted,
                CompletedOn = x.CompletedOn
            }).ToList();

            var response = new BaseResponsePagination<GetTrainingModulesResponse>
            {
                Data = new GetTrainingModulesResponse { Modules = items },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            response.Meta = new Meta { TotalCount = result.count };
            return response;
        }
    }

    // ---------- Update Training Progress Handler ----------
    public class UpdateTrainingProgressHandler : IRequestHandler<UpdateTrainingProgressRequest, BaseResponse<UpdateTrainingProgressResponse>>
    {
        private readonly ITrainingModuleRepository _trainingRepository;
        private readonly IEmployeeContributionRepository _contributionRepository;

        public UpdateTrainingProgressHandler(ITrainingModuleRepository trainingRepository, IEmployeeContributionRepository contributionRepository)
        {
            _trainingRepository = trainingRepository;
            _contributionRepository = contributionRepository;
        }

        public async Task<BaseResponse<UpdateTrainingProgressResponse>> Handle(UpdateTrainingProgressRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var dto = request.RequestParam;
            if (string.IsNullOrEmpty(dto.TrainingModuleId))
                throw new BadRequestException("Training Module ID is required.");

            // Fetch course
            var all = await _trainingRepository.GetTrainingModulesWithCountAsync(new GetTrainingModulesRequest
            {
                RequestParam = new GetTrainingModulesDto()
            });
            var course = all.result.FirstOrDefault(c => c.Id == dto.TrainingModuleId);

            if (course == null)
                throw new NotFoundException($"TrainingModule with ID '{dto.TrainingModuleId}' not found.");

            bool previouslyCompleted = course.IsCompleted;
            course.ProgressPercentage = Math.Min(100.0, dto.ProgressPercentage);

            if (course.ProgressPercentage >= 100.0 && !previouslyCompleted)
            {
                course.IsCompleted = true;
                course.CompletedOn = DateTime.UtcNow;

                // Award 50 points to user contribution entry
                var allContribs = await _contributionRepository.GetContributionsWithCountAsync(new GetContributionsRequest
                {
                    RequestParam = new GetContributionsDto()
                });
                var contrib = allContribs.result.FirstOrDefault(x => x.UserId == course.UserId);
                if (contrib != null)
                {
                    contrib.Points += 50;
                    if (contrib.Points >= 400) contrib.BadgeName = "Top Innovator";
                    else if (contrib.Points >= 300) contrib.BadgeName = "Gold Collaborator";
                    await _contributionRepository.UpdateItemAsync(contrib.Id, contrib);
                }
            }

            await _trainingRepository.UpdateItemAsync(course.Id, course);

            return new BaseResponse<UpdateTrainingProgressResponse>
            {
                Data = new UpdateTrainingProgressResponse
                {
                    TrainingModuleId = course.Id,
                    ProgressPercentage = course.ProgressPercentage,
                    IsCompleted = course.IsCompleted,
                    Success = true
                },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };
        }
    }

    // ---------- Get Social Kudos Feed Handler ----------
    public class GetSocialRecognitionsHandler : IRequestHandler<GetSocialRecognitionsRequest, BaseResponsePagination<GetSocialRecognitionsResponse>>
    {
        private readonly ISocialRecognitionRepository _socialRepository;
        private readonly IEmployeeRepository _employeeRepository;

        public GetSocialRecognitionsHandler(ISocialRecognitionRepository socialRepository, IEmployeeRepository employeeRepository)
        {
            _socialRepository = socialRepository;
            _employeeRepository = employeeRepository;
        }

        public async Task<BaseResponsePagination<GetSocialRecognitionsResponse>> Handle(GetSocialRecognitionsRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var result = await _socialRepository.GetSocialRecognitionsWithCountAsync(request);

            // Auto-seed default kudos if empty
            if (result.count == 0)
            {
                var seedKudos = new List<SocialRecognition>
                {
                    new SocialRecognition
                    {
                        SenderId = "MGR_001",
                        SenderName = "Michael Manager",
                        ReceiverId = "DEMO_USER_ID",
                        ReceiverName = "Alex New Joiner",
                        Message = "Incredible work pushing the onboarding pages live on day one! Your speed and dedication to clean CSS layouts is fantastic.",
                        CoreValue = "Excellence",
                        DateSent = DateTime.UtcNow.AddDays(-2),
                        CreatedOn = DateTime.UtcNow.AddDays(-2)
                    },
                    new SocialRecognition
                    {
                        SenderId = "EMP_001",
                        SenderName = "Sarah Employee",
                        ReceiverId = "HR_001",
                        ReceiverName = "HR Specialist",
                        Message = "Big thanks for helping out during my relocation support query. The check-in details were extremely clear!",
                        CoreValue = "Collaboration",
                        DateSent = DateTime.UtcNow.AddDays(-5),
                        CreatedOn = DateTime.UtcNow.AddDays(-5)
                    }
                };

                foreach (var kudos in seedKudos)
                {
                    await _socialRepository.AddItemAsync(kudos);
                }

                result = await _socialRepository.GetSocialRecognitionsWithCountAsync(request);
            }

            var items = result.result.Select(x => new RecognitionItem
            {
                Id = x.Id,
                SenderId = x.SenderId,
                SenderName = x.SenderName,
                ReceiverId = x.ReceiverId,
                ReceiverName = x.ReceiverName,
                Message = x.Message,
                CoreValue = x.CoreValue,
                DateSent = x.DateSent
            }).ToList();

            var response = new BaseResponsePagination<GetSocialRecognitionsResponse>
            {
                Data = new GetSocialRecognitionsResponse { Feed = items },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            response.Meta = new Meta { TotalCount = result.count };
            return response;
        }
    }

    // ---------- Create Social Kudos Handler ----------
    public class CreateSocialRecognitionHandler : IRequestHandler<CreateSocialRecognitionRequest, BaseResponse<CreateSocialRecognitionResponse>>
    {
        private readonly ISocialRecognitionRepository _socialRepository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IEmployeeContributionRepository _contributionRepository;

        public CreateSocialRecognitionHandler(
            ISocialRecognitionRepository socialRepository,
            IEmployeeRepository employeeRepository,
            IEmployeeContributionRepository contributionRepository)
        {
            _socialRepository = socialRepository;
            _employeeRepository = employeeRepository;
            _contributionRepository = contributionRepository;
        }

        public async Task<BaseResponse<CreateSocialRecognitionResponse>> Handle(CreateSocialRecognitionRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var dto = request.RequestParam;
            var senderId = dto.SenderId ?? "DEMO_USER_ID";
            var receiverId = dto.ReceiverId;

            if (string.IsNullOrEmpty(receiverId))
                throw new BadRequestException("Receiver Employee is required.");

            var employees = await _employeeRepository.GetTeamMembersWithCountAsync(new GetTeamMembersRequest());
            var sender = employees.result.FirstOrDefault(e => e.Id == senderId);
            var receiver = employees.result.FirstOrDefault(e => e.Id == receiverId);

            var senderName = sender?.FullName ?? "Alex New Joiner";
            var receiverName = receiver?.FullName ?? "Teammate";

            var kudos = new SocialRecognition
            {
                SenderId = senderId,
                SenderName = senderName,
                ReceiverId = receiverId,
                ReceiverName = receiverName,
                Message = dto.Message ?? "",
                CoreValue = dto.CoreValue ?? "Collaboration",
                DateSent = DateTime.UtcNow,
                CreatedOn = DateTime.UtcNow
            };

            kudos = await _socialRepository.AddItemAsync(kudos);

            // Award 15 points to receiver contribution entry
            var allContribs = await _contributionRepository.GetContributionsWithCountAsync(new GetContributionsRequest
            {
                RequestParam = new GetContributionsDto()
            });
            var receiverContrib = allContribs.result.FirstOrDefault(x => x.UserId == receiverId);
            if (receiverContrib != null)
            {
                receiverContrib.Points += 15;
                if (receiverContrib.Points >= 400) receiverContrib.BadgeName = "Top Innovator";
                else if (receiverContrib.Points >= 300) receiverContrib.BadgeName = "Gold Collaborator";
                await _contributionRepository.UpdateItemAsync(receiverContrib.Id, receiverContrib);
            }

            return new BaseResponse<CreateSocialRecognitionResponse>
            {
                Data = new CreateSocialRecognitionResponse { RecognitionId = kudos.Id, Success = true },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };
        }
    }
}
