using AutoMapper;
using HRMS.Core.Telemetry.Exceptions;
using HRMS.Shared.Application.Constants;
using HRMS.Shared.Application.DTOs;
using LeaveFeature.Application.Repository;
using LeaveFeature.Domain;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace LeaveFeature.Application.DTO
{
    // LV-02: As an employee, I want to submit a leave request so that my time off is approved in advance.
    public class CreateLeaveRequestHandler : IRequestHandler<CreateLeaveRequestRequest, BaseResponse<CreateLeaveRequestResponse>>
    {
        private readonly IMapper _mapper;
        private readonly ILeaveRequestRepository _leaveRequestRepository;
        private readonly ILeaveBalanceRepository _leaveBalanceRepository;

        public CreateLeaveRequestHandler(
            IMapper mapper,
            ILeaveRequestRepository leaveRequestRepository,
            ILeaveBalanceRepository leaveBalanceRepository)
        {
            _mapper = mapper;
            _leaveRequestRepository = leaveRequestRepository;
            _leaveBalanceRepository = leaveBalanceRepository;
        }

        public async Task<BaseResponse<CreateLeaveRequestResponse>> Handle(CreateLeaveRequestRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var payload = request.RequestParam;

            // Balance check (spec LV-02: "Available balance is shown per leave type during selection")
            var balances = await _leaveBalanceRepository.GetBalancesForUserAsync(payload.UserId ?? string.Empty);
            var matchingBalance = balances.FirstOrDefault(b => b.LeaveType == payload.LeaveType);

            if (matchingBalance != null && payload.TotalDays > matchingBalance.Available)
            {
                throw new BadRequestException(
                    $"Insufficient leave balance. Available: {matchingBalance.Available}, Requested: {payload.TotalDays}");
            }

            var leaveRequest = _mapper.Map<LeaveRequest>(payload);

            // Default multi-level approval flow: Manager -> Reporting Manager -> HR (spec LV-03)
            leaveRequest.ApprovalFlow = new List<LeaveApprovalStep>
            {
                new LeaveApprovalStep { Level = "Manager", Status = LeaveStatus.Pending, ApproverName = "Michael Manager" },
                new LeaveApprovalStep { Level = "ReportingManager", Status = LeaveStatus.Pending, ApproverName = "Sarah Director" },
                new LeaveApprovalStep { Level = "HR", Status = LeaveStatus.Pending, ApproverName = "Emily Watson" }
            };

            leaveRequest = await _leaveRequestRepository.AddItemAsync(leaveRequest);

            // Move the requested days from "Available" into "Pending" on the balance record
            if (matchingBalance != null)
            {
                matchingBalance.Pending += payload.TotalDays;
                matchingBalance.Available -= payload.TotalDays;
                await _leaveBalanceRepository.UpdateItemAsync(matchingBalance.Id, matchingBalance);
            }

            var response = new BaseResponse<CreateLeaveRequestResponse>();
            if (leaveRequest != null)
            {
                response.Data = new CreateLeaveRequestResponse { LeaveRequestId = leaveRequest.Id };
                response.StatusCode = StatusCodes.Status200OK;
                response.Message = string.Format(Messaging.Insert, nameof(LeaveRequest));
                response.Success = true;
            }

            return response;
        }
    }

    // Lets an employee withdraw a request that hasn't been fully approved/rejected yet
    public class CancelLeaveRequestHandler : IRequestHandler<CancelLeaveRequestRequest, BaseResponse<CancelLeaveRequestResponse>>
    {
        private readonly ILeaveRequestRepository _leaveRequestRepository;
        private readonly ILeaveBalanceRepository _leaveBalanceRepository;

        public CancelLeaveRequestHandler(
            ILeaveRequestRepository leaveRequestRepository,
            ILeaveBalanceRepository leaveBalanceRepository)
        {
            _leaveRequestRepository = leaveRequestRepository;
            _leaveBalanceRepository = leaveBalanceRepository;
        }

        public async Task<BaseResponse<CancelLeaveRequestResponse>> Handle(CancelLeaveRequestRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var existing = await _leaveRequestRepository.GetLeaveRequestWithTrackingAsync(request.RequestParam.LeaveRequestId ?? string.Empty);

            if (existing == null)
                throw new NotFoundException(string.Format(Messaging.NotFound, nameof(LeaveRequest)));

            if (existing.Status != LeaveStatus.Pending)
                throw new BadRequestException("Only pending leave requests can be cancelled.");

            existing.Status = LeaveStatus.Cancelled;
            await _leaveRequestRepository.UpdateLeaveRequestAsync(existing);

            // Release the pending days back to available
            var balances = await _leaveBalanceRepository.GetBalancesForUserAsync(existing.UserId ?? string.Empty);
            var matchingBalance = balances.FirstOrDefault(b => b.LeaveType == existing.LeaveType);
            if (matchingBalance != null)
            {
                matchingBalance.Pending -= existing.TotalDays;
                matchingBalance.Available += existing.TotalDays;
                await _leaveBalanceRepository.UpdateItemAsync(matchingBalance.Id, matchingBalance);
            }

            return new BaseResponse<CancelLeaveRequestResponse>
            {
                Data = new CancelLeaveRequestResponse { LeaveRequestId = existing.Id },
                StatusCode = StatusCodes.Status200OK,
                Message = string.Format(Messaging.Update, nameof(LeaveRequest)),
                Success = true
            };
        }
    }
}
