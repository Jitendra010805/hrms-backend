using HRMS.Shared.Application.DTOs;
using HRMS.Shared.Application.GraphQL;
using HotChocolate;
using HotChocolate.Types;
using LeaveFeature.Application.DTO;
using MediatR;

namespace LeaveFeature.GraphQL
{
    [ExtendObjectType(typeof(Query))]
    public class LeaveQuery
    {
        public LeaveQuery()
        { }

        // LV-01 / LV-04: list my requests, or (for a manager/HR) the team's pending requests
        [GraphQLName("getAllLeaveRequests")]
        public async Task<BaseResponsePagination<GetAllLeaveRequestsResponse>> GetAllLeaveRequestsAsync(
            GetAllLeaveRequestsRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        // LV-01: view leave balances for the current user
        [GraphQLName("getLeaveBalances")]
        public async Task<BaseResponse<GetLeaveBalancesResponse>> GetLeaveBalancesAsync(
            GetLeaveBalancesRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }
    }
}
