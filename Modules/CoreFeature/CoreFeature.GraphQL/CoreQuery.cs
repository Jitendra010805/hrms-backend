using HRMS.Shared.Application.DTOs;
using HRMS.Shared.Application.GraphQL;
using HotChocolate;
using HotChocolate.Types;
using CoreFeature.Application.DTO;
using MediatR;

namespace CoreFeature.GraphQL
{
    [ExtendObjectType(typeof(Query))]
    public class CoreQuery
    {
        public CoreQuery()
        { }

        [GraphQLName("getOnboardingInfo")]
        public async Task<BaseResponse<GetOnboardingInfoResponse>> GetOnboardingInfoAsync(
            GetOnboardingInfoRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("getTeamMembers")]
        public async Task<BaseResponsePagination<GetTeamMembersResponse>> GetTeamMembersAsync(
            GetTeamMembersRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("getAttendanceLogs")]
        public async Task<BaseResponsePagination<GetAttendanceResponse>> GetAttendanceLogsAsync(
            GetAttendanceRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("getPayslips")]
        public async Task<BaseResponsePagination<GetPayslipsResponse>> GetPayslipsAsync(
            GetPayslipsRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("getUserDocuments")]
        public async Task<BaseResponsePagination<GetUserDocumentsResponse>> GetUserDocumentsAsync(
            GetUserDocumentsRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("getExpenses")]
        public async Task<BaseResponsePagination<GetExpensesResponse>> GetExpensesAsync(
            GetExpensesRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("getOKRGoals")]
        public async Task<BaseResponsePagination<GetOKRGoalsResponse>> GetOKRGoalsAsync(
            GetOKRGoalsRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("getPerformanceReviews")]
        public async Task<BaseResponsePagination<GetPerformanceReviewsResponse>> GetPerformanceReviewsAsync(
            GetPerformanceReviewsRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("getContributions")]
        public async Task<BaseResponsePagination<GetContributionsResponse>> GetContributionsAsync(
            GetContributionsRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("getTrainingModules")]
        public async Task<BaseResponsePagination<GetTrainingModulesResponse>> GetTrainingModulesAsync(
            GetTrainingModulesRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("getSocialRecognitions")]
        public async Task<BaseResponsePagination<GetSocialRecognitionsResponse>> GetSocialRecognitionsAsync(
            GetSocialRecognitionsRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("getJobPostings")]
        public async Task<BaseResponsePagination<GetJobPostingsResponse>> GetJobPostingsAsync(
            GetJobPostingsRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("getJobCandidates")]
        public async Task<BaseResponsePagination<GetJobCandidatesResponse>> GetJobCandidatesAsync(
            GetJobCandidatesRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("getAnalyticsMetrics")]
        public async Task<BaseResponse<GetAnalyticsMetricsResponse>> GetAnalyticsMetricsAsync(
            GetAnalyticsMetricsRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("askCopilot")]
        public async Task<BaseResponse<AskCopilotResponse>> AskCopilotAsync(
            AskCopilotRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("getAnnouncements")]
        public async Task<BaseResponsePagination<GetAnnouncementsResponse>> GetAnnouncementsAsync(
            GetAnnouncementsRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("getValueContributions")]
        public async Task<BaseResponsePagination<GetValueContributionsResponse>> GetValueContributionsAsync(
            GetValueContributionsRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }
    }
}
