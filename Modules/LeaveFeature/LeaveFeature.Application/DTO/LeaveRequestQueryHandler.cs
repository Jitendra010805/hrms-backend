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
    // LV-01 / LV-04: view leave requests (own requests, or a manager's pending approval queue)
    public sealed class GetAllLeaveRequestsHandler : IRequestHandler<GetAllLeaveRequestsRequest, BaseResponsePagination<GetAllLeaveRequestsResponse>>
    {
        private readonly IMapper _mapper;
        private readonly ILeaveRequestRepository _leaveRequestRepository;

        public GetAllLeaveRequestsHandler(IMapper mapper, ILeaveRequestRepository leaveRequestRepository)
        {
            _mapper = mapper;
            _leaveRequestRepository = leaveRequestRepository;
        }

        public async Task<BaseResponsePagination<GetAllLeaveRequestsResponse>> Handle(GetAllLeaveRequestsRequest request, CancellationToken cancellationToken)
        {
            if (request == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var response = new BaseResponsePagination<GetAllLeaveRequestsResponse>();
            (var leaveRequests, int count) = await _leaveRequestRepository.GetAllLeaveRequestsWithCountAsync(request);

            if (leaveRequests != null && leaveRequests.Any())
            {
                var data = _mapper.Map<IReadOnlyList<LeaveRequest>, IReadOnlyList<GetAllLeaveRequestsItem>>(leaveRequests.ToList());
                response.Data = new GetAllLeaveRequestsResponse { LeaveRequests = data.ToList() };

                if (request.PageCriteria != null && request.PageCriteria.EnablePage)
                {
                    response.Meta = new Meta
                    {
                        Skip = request.PageCriteria.Skip,
                        Take = request.PageCriteria.PageSize,
                        TotalCount = count
                    };
                }
            }

            response.Success = true;
            response.StatusCode = StatusCodes.Status200OK;
            return response;
        }
    }

    // LV-01: As an employee, I want to view my leave balances so that I know how much time I can take.
    public sealed class GetLeaveBalancesHandler : IRequestHandler<GetLeaveBalancesRequest, BaseResponse<GetLeaveBalancesResponse>>
    {
        private readonly IMapper _mapper;
        private readonly ILeaveBalanceRepository _leaveBalanceRepository;

        public GetLeaveBalancesHandler(IMapper mapper, ILeaveBalanceRepository leaveBalanceRepository)
        {
            _mapper = mapper;
            _leaveBalanceRepository = leaveBalanceRepository;
        }

        public async Task<BaseResponse<GetLeaveBalancesResponse>> Handle(GetLeaveBalancesRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam?.UserId == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var balances = await _leaveBalanceRepository.GetBalancesForUserAsync(request.RequestParam.UserId);
            var data = _mapper.Map<IReadOnlyList<LeaveBalance>, IReadOnlyList<LeaveBalanceItem>>(balances.ToList());

            return new BaseResponse<GetLeaveBalancesResponse>
            {
                Data = new GetLeaveBalancesResponse { Balances = data.ToList() },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };
        }
    }
}
