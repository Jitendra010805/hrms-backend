using HRMS.Shared.Application.DTOs;
using HRMS.Shared.Application.GraphQL;
using HotChocolate;
using HotChocolate.Types;
using CoreFeature.Application.DTO;
using MediatR;

namespace CoreFeature.GraphQL
{
    [ExtendObjectType(typeof(Mutation))]
    public class CoreMutation
    {
        public CoreMutation()
        { }

        [GraphQLName("completeOnboardingTask")]
        public async Task<BaseResponse<CompleteOnboardingTaskResponse>> CompleteOnboardingTaskAsync(
            CompleteOnboardingTaskRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("completeOnboarding")]
        public async Task<BaseResponse<CompleteOnboardingResponse>> CompleteOnboardingAsync(
            CompleteOnboardingRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("createEmployee")]
        public async Task<BaseResponse<CreateEmployeeResponse>> CreateEmployeeAsync(
            CreateEmployeeRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("clockIn")]
        public async Task<BaseResponse<ClockInResponse>> ClockInAsync(
            ClockInRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("clockOut")]
        public async Task<BaseResponse<ClockOutResponse>> ClockOutAsync(
            ClockOutRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("resetTodayAttendance")]
        public async Task<BaseResponse<ResetTodayAttendanceResponse>> ResetTodayAttendanceAsync(
            ResetTodayAttendanceRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("createPayslip")]
        public async Task<BaseResponse<CreatePayslipResponse>> CreatePayslipAsync(
            CreatePayslipRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("uploadDocument")]
        public async Task<BaseResponse<UploadDocumentResponse>> UploadDocumentAsync(
            UploadDocumentRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("verifyDocument")]
        public async Task<BaseResponse<VerifyDocumentResponse>> VerifyDocumentAsync(
            VerifyDocumentRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("createExpense")]
        public async Task<BaseResponse<CreateExpenseResponse>> CreateExpenseAsync(
            CreateExpenseRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("approveExpense")]
        public async Task<BaseResponse<ApproveExpenseResponse>> ApproveExpenseAsync(
            ApproveExpenseRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("createOKRGoal")]
        public async Task<BaseResponse<CreateOKRGoalResponse>> CreateOKRGoalAsync(
            CreateOKRGoalRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("updateOKRGoal")]
        public async Task<BaseResponse<UpdateOKRGoalResponse>> UpdateOKRGoalAsync(
            UpdateOKRGoalRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("createPerformanceReview")]
        public async Task<BaseResponse<CreatePerformanceReviewResponse>> CreatePerformanceReviewAsync(
            CreatePerformanceReviewRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("updateTrainingProgress")]
        public async Task<BaseResponse<UpdateTrainingProgressResponse>> UpdateTrainingProgressAsync(
            UpdateTrainingProgressRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("createSocialRecognition")]
        public async Task<BaseResponse<CreateSocialRecognitionResponse>> CreateSocialRecognitionAsync(
            CreateSocialRecognitionRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("createJobPosting")]
        public async Task<BaseResponse<CreateJobPostingResponse>> CreateJobPostingAsync(
            CreateJobPostingRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("createJobCandidate")]
        public async Task<BaseResponse<CreateJobCandidateResponse>> CreateJobCandidateAsync(
            CreateJobCandidateRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("updateJobCandidateStage")]
        public async Task<BaseResponse<UpdateJobCandidateStageResponse>> UpdateJobCandidateStageAsync(
            UpdateJobCandidateStageRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("createAnnouncement")]
        public async Task<BaseResponse<CreateAnnouncementResponse>> CreateAnnouncementAsync(
            CreateAnnouncementRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("acknowledgeAnnouncement")]
        public async Task<BaseResponse<AcknowledgeAnnouncementResponse>> AcknowledgeAnnouncementAsync(
            AcknowledgeAnnouncementRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("createValueContribution")]
        public async Task<BaseResponse<CreateValueContributionResponse>> CreateValueContributionAsync(
            CreateValueContributionRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("claimContributionItem")]
        public async Task<BaseResponse<ClaimContributionItemResponse>> ClaimContributionItemAsync(
            ClaimContributionItemRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("actOnValueContribution")]
        public async Task<BaseResponse<ActOnValueContributionResponse>> ActOnValueContributionAsync(
            ActOnValueContributionRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }
    }
}
