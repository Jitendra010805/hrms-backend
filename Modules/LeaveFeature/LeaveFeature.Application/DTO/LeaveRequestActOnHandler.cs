using HRMS.Core.Telemetry.Exceptions;
using HRMS.Shared.Application.Constants;
using HRMS.Shared.Application.DTOs;
using LeaveFeature.Application.Repository;
using LeaveFeature.Domain;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace LeaveFeature.Application.DTO
{
    // LV-03: As a manager, I want to review and act on pending leave requests so that
    // my team's time off is managed. Multi-level flows route to the next approver.
    public class ActOnLeaveRequestHandler : IRequestHandler<ActOnLeaveRequestRequest, BaseResponse<ActOnLeaveRequestResponse>>
    {
        private readonly ILeaveRequestRepository _leaveRequestRepository;
        private readonly ILeaveBalanceRepository _leaveBalanceRepository;

        public ActOnLeaveRequestHandler(
            ILeaveRequestRepository leaveRequestRepository,
            ILeaveBalanceRepository leaveBalanceRepository)
        {
            _leaveRequestRepository = leaveRequestRepository;
            _leaveBalanceRepository = leaveBalanceRepository;
        }

        public async Task<BaseResponse<ActOnLeaveRequestResponse>> Handle(ActOnLeaveRequestRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var payload = request.RequestParam;

            var existing = await _leaveRequestRepository.GetLeaveRequestWithTrackingAsync(payload.LeaveRequestId ?? string.Empty);

            if (existing == null)
                throw new NotFoundException(string.Format(Messaging.NotFound, nameof(LeaveRequest)));

            if (existing.Status != LeaveStatus.Pending)
                throw new BadRequestException("This leave request has already been finalized.");

            var step = existing.ApprovalFlow.FirstOrDefault(s => s.Level == payload.Level && s.Status == LeaveStatus.Pending);
            if (step == null)
                throw new BadRequestException($"No pending approval step found for level '{payload.Level}'.");

            step.ApproverUserId = payload.ApproverUserId;
            step.ApproverName = payload.ApproverName;
            step.Comments = payload.Comments;
            step.ActionedOn = DateTime.UtcNow;
            step.Status = payload.Approve ? LeaveStatus.Approved : LeaveStatus.Rejected;

            if (!payload.Approve)
            {
                // Any single rejection in the chain rejects the whole request
                existing.Status = LeaveStatus.Rejected;
                await ReleaseBalanceAsync(existing);
            }
            else if (existing.ApprovalFlow.All(s => s.Status == LeaveStatus.Approved))
            {
                // All levels approved -> request is fully approved
                existing.Status = LeaveStatus.Approved;
                await ConsumeBalanceAsync(existing);
            }
            // else: still pending, waiting on the next level

            await _leaveRequestRepository.UpdateLeaveRequestAsync(existing);

            return new BaseResponse<ActOnLeaveRequestResponse>
            {
                Data = new ActOnLeaveRequestResponse { LeaveRequestId = existing.Id, Status = existing.Status },
                StatusCode = StatusCodes.Status200OK,
                Message = string.Format(Messaging.Update, nameof(LeaveRequest)),
                Success = true
            };
        }

        // Final approval: move days from Pending to Used
        private async Task ConsumeBalanceAsync(LeaveRequest leaveRequest)
        {
            var balances = await _leaveBalanceRepository.GetBalancesForUserAsync(leaveRequest.UserId ?? string.Empty);
            var balance = balances.FirstOrDefault(b => b.LeaveType == leaveRequest.LeaveType);
            if (balance == null) return;

            balance.Pending -= leaveRequest.TotalDays;
            balance.Used += leaveRequest.TotalDays;
            await _leaveBalanceRepository.UpdateItemAsync(balance.Id, balance);
        }

        // Rejection: move days from Pending back to Available
        private async Task ReleaseBalanceAsync(LeaveRequest leaveRequest)
        {
            var balances = await _leaveBalanceRepository.GetBalancesForUserAsync(leaveRequest.UserId ?? string.Empty);
            var balance = balances.FirstOrDefault(b => b.LeaveType == leaveRequest.LeaveType);
            if (balance == null) return;

            balance.Pending -= leaveRequest.TotalDays;
            balance.Available += leaveRequest.TotalDays;
            await _leaveBalanceRepository.UpdateItemAsync(balance.Id, balance);
        }
    }
}
