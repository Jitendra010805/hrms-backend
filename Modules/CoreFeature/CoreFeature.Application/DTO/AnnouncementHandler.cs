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
    public class GetAnnouncementsHandler : IRequestHandler<GetAnnouncementsRequest, BaseResponsePagination<GetAnnouncementsResponse>>
    {
        private readonly IAnnouncementRepository _announcementRepository;

        public GetAnnouncementsHandler(IAnnouncementRepository announcementRepository)
        {
            _announcementRepository = announcementRepository;
        }

        public async Task<BaseResponsePagination<GetAnnouncementsResponse>> Handle(GetAnnouncementsRequest request, CancellationToken cancellationToken)
        {
            if (request == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var result = await _announcementRepository.GetAnnouncementsWithCountAsync(request);

            // Auto-seed mock announcements if empty
            if (result.count == 0)
            {
                var seedAnnouncements = new List<Announcement>
                {
                    new Announcement
                    {
                        Title = "Welcome to WorkFlow HRMS!",
                        Content = "We are thrilled to launch our new enterprise HR portal. Explore the onboarding portal, log attendance, review your leave balances, and try out the embedded HR Copilot in the bottom right!",
                        Category = "general",
                        Priority = "medium",
                        VisibilityScope = "global",
                        TargetAudience = "All",
                        Views = 45,
                        Likes = 12,
                        AcknowledgedUserIds = "",
                        CreatedBy = "HR Specialist",
                        CreatedOn = DateTime.UtcNow.AddDays(-5)
                    },
                    new Announcement
                    {
                        Title = "Mandatory Q3 InfoSec Training",
                        Content = "All employees are required to complete the 'Information Security & Compliance Basics' learning course in the Engagement Hub. Please ensure you finish this by the end of the month.",
                        Category = "compliance",
                        Priority = "critical",
                        VisibilityScope = "global",
                        TargetAudience = "All",
                        Views = 82,
                        Likes = 4,
                        AcknowledgedUserIds = "",
                        CreatedBy = "Admin",
                        CreatedOn = DateTime.UtcNow.AddDays(-2)
                    },
                    new Announcement
                    {
                        Title = "Announcing annual Hackathon 2026",
                        Content = "Get your teams together and prepare your submissions! This year's focus is on AI and developer tools. Registration is open until July 15 in the Events portal.",
                        Category = "event",
                        Priority = "high",
                        VisibilityScope = "global",
                        TargetAudience = "All",
                        Views = 59,
                        Likes = 28,
                        AcknowledgedUserIds = "",
                        CreatedBy = "CEO Office",
                        CreatedOn = DateTime.UtcNow.AddDays(-1)
                    }
                };

                foreach (var ann in seedAnnouncements)
                {
                    await _announcementRepository.AddItemAsync(ann);
                }

                result = await _announcementRepository.GetAnnouncementsWithCountAsync(request);
            }

            var items = result.result.Select(x => new AnnouncementItem
            {
                Id = x.Id,
                Title = x.Title,
                Content = x.Content,
                Category = x.Category,
                Priority = x.Priority,
                VisibilityScope = x.VisibilityScope,
                TargetAudience = x.TargetAudience,
                ExpiryDate = x.ExpiryDate,
                Views = x.Views,
                Likes = x.Likes,
                AcknowledgedUserIds = x.AcknowledgedUserIds,
                CreatedBy = x.CreatedBy,
                CreatedOn = x.CreatedOn
            })
            .OrderByDescending(x => x.CreatedOn)
            .ToList();

            var response = new BaseResponsePagination<GetAnnouncementsResponse>
            {
                Data = new GetAnnouncementsResponse { Announcements = items },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            response.Meta = new Meta { TotalCount = result.count };
            return response;
        }
    }

    public class CreateAnnouncementHandler : IRequestHandler<CreateAnnouncementRequest, BaseResponse<CreateAnnouncementResponse>>
    {
        private readonly IAnnouncementRepository _announcementRepository;

        public CreateAnnouncementHandler(IAnnouncementRepository announcementRepository)
        {
            _announcementRepository = announcementRepository;
        }

        public async Task<BaseResponse<CreateAnnouncementResponse>> Handle(CreateAnnouncementRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var dto = request.RequestParam;
            var ann = new Announcement
            {
                Title = dto.Title,
                Content = dto.Content,
                Category = dto.Category ?? "general",
                Priority = dto.Priority ?? "medium",
                VisibilityScope = dto.VisibilityScope ?? "global",
                TargetAudience = dto.TargetAudience ?? "All",
                ExpiryDate = dto.ExpiryDate,
                Views = 0,
                Likes = 0,
                AcknowledgedUserIds = "",
                CreatedBy = dto.CreatedBy ?? "HR Specialist",
                CreatedOn = DateTime.UtcNow
            };

            ann = await _announcementRepository.AddItemAsync(ann);

            return new BaseResponse<CreateAnnouncementResponse>
            {
                Data = new CreateAnnouncementResponse { AnnouncementId = ann.Id, Success = true },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };
        }
    }

    public class AcknowledgeAnnouncementHandler : IRequestHandler<AcknowledgeAnnouncementRequest, BaseResponse<AcknowledgeAnnouncementResponse>>
    {
        private readonly IAnnouncementRepository _announcementRepository;

        public AcknowledgeAnnouncementHandler(IAnnouncementRepository announcementRepository)
        {
            _announcementRepository = announcementRepository;
        }

        public async Task<BaseResponse<AcknowledgeAnnouncementResponse>> Handle(AcknowledgeAnnouncementRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var dto = request.RequestParam;
            if (string.IsNullOrEmpty(dto.AnnouncementId))
                throw new BadRequestException("Announcement ID is required.");
            if (string.IsNullOrEmpty(dto.UserId))
                throw new BadRequestException("User ID is required.");

            // Get announcement
            var all = await _announcementRepository.GetAnnouncementsWithCountAsync(new GetAnnouncementsRequest());
            var ann = all.result.FirstOrDefault(x => x.Id == dto.AnnouncementId);

            if (ann == null)
                throw new NotFoundException($"Announcement with ID '{dto.AnnouncementId}' not found.");

            var currentAcks = string.IsNullOrEmpty(ann.AcknowledgedUserIds) 
                ? new List<string>() 
                : ann.AcknowledgedUserIds.Split(',').Select(id => id.Trim()).ToList();

            if (!currentAcks.Contains(dto.UserId))
            {
                currentAcks.Add(dto.UserId);
                ann.AcknowledgedUserIds = string.Join(",", currentAcks);
                await _announcementRepository.UpdateItemAsync(ann.Id, ann);
            }

            return new BaseResponse<AcknowledgeAnnouncementResponse>
            {
                Data = new AcknowledgeAnnouncementResponse { AnnouncementId = ann.Id, Success = true },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };
        }
    }
}
