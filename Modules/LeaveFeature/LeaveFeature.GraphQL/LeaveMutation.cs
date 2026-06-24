using HRMS.Shared.Application.DTOs;
using HRMS.Shared.Application.GraphQL;
using HotChocolate;
using HotChocolate.Types;
using LeaveFeature.Application.DTO;
using MediatR;

namespace LeaveFeature.GraphQL
{
    [ExtendObjectType(typeof(Mutation))]
    public class LeaveMutation
    {
        public LeaveMutation()
        { }

        // LV-02: submit a new leave request
        [GraphQLName("createLeaveRequest")]
        public async Task<BaseResponse<CreateLeaveRequestResponse>> CreateLeaveRequestAsync(
            CreateLeaveRequestRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        // Withdraw a still-pending request
        [GraphQLName("cancelLeaveRequest")]
        public async Task<BaseResponse<CancelLeaveRequestResponse>> CancelLeaveRequestAsync(
            CancelLeaveRequestRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        // LV-03: a manager/reporting-manager/HR approves or rejects their step
        [GraphQLName("actOnLeaveRequest")]
        public async Task<BaseResponse<ActOnLeaveRequestResponse>> ActOnLeaveRequestAsync(
            ActOnLeaveRequestRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }
    }
}
