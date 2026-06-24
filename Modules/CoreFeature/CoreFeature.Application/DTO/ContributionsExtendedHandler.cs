using HRMS.Core.Telemetry.Exceptions;
using HRMS.Shared.Application.Constants;
using HRMS.Shared.Application.DTOs;
using CoreFeature.Application.Repository;
using CoreFeature.Domain;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CoreFeature.Application.DTO
{
    public class GetValueContributionsHandler : IRequestHandler<GetValueContributionsRequest, BaseResponsePagination<GetValueContributionsResponse>>
    {
        private readonly IValueContributionRepository _valueContributionRepository;

        public GetValueContributionsHandler(IValueContributionRepository valueContributionRepository)
        {
            _valueContributionRepository = valueContributionRepository;
        }

        public async Task<BaseResponsePagination<GetValueContributionsResponse>> Handle(GetValueContributionsRequest request, CancellationToken cancellationToken)
        {
            if (request == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var result = await _valueContributionRepository.GetValueContributionsWithCountAsync(request);

            // Auto-seed if empty
            if (result.count == 0)
            {
                var seedList = new List<ValueContribution>
                {
                    new ValueContribution
                    {
                        UserId = "DEMO_USER_ID",
                        FullName = "Alex New Joiner",
                        Title = "Optimize Postgres DB Queries",
                        Description = "Refined index structures on the Attendance log queries, reducing response times by 35%.",
                        Category = "Innovation",
                        Type = "self-initiated",
                        Points = 80,
                        SuggestedPoints = 80,
                        ImpactLevel = "High",
                        Evidence = "GitHub PR #42",
                        Status = "Completed",
                        ApproverComments = "Fantastic database optimization work!",
                        DateCreated = DateTime.UtcNow.AddDays(-10),
                        DateUpdated = DateTime.UtcNow.AddDays(-8),
                        CreatedOn = DateTime.UtcNow.AddDays(-10)
                    },
                    new ValueContribution
                    {
                        UserId = "DEMO_USER_ID",
                        FullName = "Alex New Joiner",
                        Title = "Conduct Next.js code walkthrough",
                        Description = "Share Next.js App Router best practices with junior developers in engineering team.",
                        Category = "Team Building",
                        Type = "committed",
                        Points = 0,
                        SuggestedPoints = 50,
                        ImpactLevel = "Medium",
                        Evidence = "Shared calendar invite",
                        Status = "InProgress",
                        ApproverComments = "",
                        DateCreated = DateTime.UtcNow.AddDays(-4),
                        DateUpdated = DateTime.UtcNow.AddDays(-4),
                        CreatedOn = DateTime.UtcNow.AddDays(-4)
                    },
                    new ValueContribution
                    {
                        UserId = "DEMO_USER_ID",
                        FullName = "Alex New Joiner",
                        Title = "Redesign Expense Receipts Storage Flow",
                        Description = "Proposing to move receipt image storage from local directories to Azure Blob Storage.",
                        Category = "Process Improvement",
                        Type = "self-initiated",
                        Points = 0,
                        SuggestedPoints = 60,
                        ImpactLevel = "Medium",
                        Evidence = "Architecture document v1",
                        Status = "ProposalPending",
                        ApproverComments = "",
                        DateCreated = DateTime.UtcNow.AddDays(-1),
                        DateUpdated = DateTime.UtcNow.AddDays(-1),
                        CreatedOn = DateTime.UtcNow.AddDays(-1)
                    }
                };

                foreach (var item in seedList)
                {
                    await _valueContributionRepository.AddItemAsync(item);
                }

                result = await _valueContributionRepository.GetValueContributionsWithCountAsync(request);
            }

            var items = result.result.Select(x => new ValueContributionItem
            {
                Id = x.Id,
                UserId = x.UserId,
                FullName = x.FullName,
                Title = x.Title,
                Description = x.Description,
                Category = x.Category,
                Type = x.Type,
                Points = x.Points,
                SuggestedPoints = x.SuggestedPoints,
                ImpactLevel = x.ImpactLevel,
                Evidence = x.Evidence,
                Status = x.Status,
                ApproverComments = x.ApproverComments,
                DateCreated = x.DateCreated,
                DateUpdated = x.DateUpdated
            })
            .OrderByDescending(x => x.DateCreated)
            .ToList();

            var response = new BaseResponsePagination<GetValueContributionsResponse>
            {
                Data = new GetValueContributionsResponse { ValueContributions = items },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            response.Meta = new Meta { TotalCount = result.count };
            return response;
        }
    }

    public class CreateValueContributionHandler : IRequestHandler<CreateValueContributionRequest, BaseResponse<CreateValueContributionResponse>>
    {
        private readonly IValueContributionRepository _valueContributionRepository;

        public CreateValueContributionHandler(IValueContributionRepository valueContributionRepository)
        {
            _valueContributionRepository = valueContributionRepository;
        }

        public async Task<BaseResponse<CreateValueContributionResponse>> Handle(CreateValueContributionRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var dto = request.RequestParam;
            var contribution = new ValueContribution
            {
                UserId = dto.UserId ?? "DEMO_USER_ID",
                FullName = dto.FullName ?? "Alex New Joiner",
                Title = dto.Title,
                Description = dto.Description,
                Category = dto.Category ?? "Other",
                Type = dto.Type ?? "self-initiated",
                Points = 0,
                SuggestedPoints = dto.SuggestedPoints,
                ImpactLevel = dto.ImpactLevel ?? "Medium",
                Evidence = dto.Evidence,
                Status = "ProposalPending",
                ApproverComments = "",
                DateCreated = DateTime.UtcNow,
                DateUpdated = DateTime.UtcNow,
                CreatedOn = DateTime.UtcNow
            };

            contribution = await _valueContributionRepository.AddItemAsync(contribution);

            return new BaseResponse<CreateValueContributionResponse>
            {
                Data = new CreateValueContributionResponse { ContributionId = contribution.Id, Success = true },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };
        }
    }

    public class ClaimContributionItemHandler : IRequestHandler<ClaimContributionItemRequest, BaseResponse<ClaimContributionItemResponse>>
    {
        private readonly IValueContributionRepository _valueContributionRepository;

        public ClaimContributionItemHandler(IValueContributionRepository valueContributionRepository)
        {
            _valueContributionRepository = valueContributionRepository;
        }

        public async Task<BaseResponse<ClaimContributionItemResponse>> Handle(ClaimContributionItemRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var dto = request.RequestParam;
            var contribution = new ValueContribution
            {
                UserId = dto.UserId ?? "DEMO_USER_ID",
                FullName = dto.FullName ?? "Alex New Joiner",
                Title = dto.Title,
                Description = dto.Description,
                Category = dto.Category ?? "Other",
                Type = "committed",
                Points = 0,
                SuggestedPoints = dto.SuggestedPoints,
                ImpactLevel = "Medium",
                Evidence = "",
                Status = "InProgress",
                ApproverComments = "",
                DateCreated = DateTime.UtcNow,
                DateUpdated = DateTime.UtcNow,
                CreatedOn = DateTime.UtcNow
            };

            contribution = await _valueContributionRepository.AddItemAsync(contribution);

            return new BaseResponse<ClaimContributionItemResponse>
            {
                Data = new ClaimContributionItemResponse { ContributionId = contribution.Id, Success = true },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };
        }
    }

    public class ActOnValueContributionHandler : IRequestHandler<ActOnValueContributionRequest, BaseResponse<ActOnValueContributionResponse>>
    {
        private readonly IValueContributionRepository _valueContributionRepository;
        private readonly IEmployeeContributionRepository _contributionRepository;

        public ActOnValueContributionHandler(
            IValueContributionRepository valueContributionRepository,
            IEmployeeContributionRepository contributionRepository)
        {
            _valueContributionRepository = valueContributionRepository;
            _contributionRepository = contributionRepository;
        }

        public async Task<BaseResponse<ActOnValueContributionResponse>> Handle(ActOnValueContributionRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var dto = request.RequestParam;
            if (string.IsNullOrEmpty(dto.ContributionId))
                throw new BadRequestException("Contribution ID is required.");

            // Fetch contribution
            var all = await _valueContributionRepository.GetValueContributionsWithCountAsync(new GetValueContributionsRequest());
            var contrib = all.result.FirstOrDefault(x => x.Id == dto.ContributionId);

            if (contrib == null)
                throw new NotFoundException($"ValueContribution with ID '{dto.ContributionId}' not found.");

            contrib.Status = dto.Status ?? "Completed";
            contrib.ApproverComments = dto.ApproverComments ?? "";
            contrib.DateUpdated = DateTime.UtcNow;

            if (contrib.Status == "Completed")
            {
                contrib.Points = dto.Points > 0 ? dto.Points : contrib.SuggestedPoints;

                // Award points to the user's leaderboard record (EmployeeContribution)
                var allLeaderboard = await _contributionRepository.GetContributionsWithCountAsync(new GetContributionsRequest());
                var leaderboardItem = allLeaderboard.result.FirstOrDefault(x => x.UserId == contrib.UserId);
                if (leaderboardItem != null)
                {
                    leaderboardItem.Points += contrib.Points;
                    if (leaderboardItem.Points >= 400) leaderboardItem.BadgeName = "Top Innovator";
                    else if (leaderboardItem.Points >= 300) leaderboardItem.BadgeName = "Gold Collaborator";
                    await _contributionRepository.UpdateItemAsync(leaderboardItem.Id, leaderboardItem);
                }
            }

            await _valueContributionRepository.UpdateItemAsync(contrib.Id, contrib);

            return new BaseResponse<ActOnValueContributionResponse>
            {
                Data = new ActOnValueContributionResponse { ContributionId = contrib.Id, Success = true },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };
        }
    }
}
