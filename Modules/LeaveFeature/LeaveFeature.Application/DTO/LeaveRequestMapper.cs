using AutoMapper;
using LeaveFeature.Domain;

namespace LeaveFeature.Application.DTO
{
    public class CreateLeaveRequestMapper : Profile
    {
        public CreateLeaveRequestMapper()
        {
            CreateMap<CreateLeaveRequestDto, LeaveRequest>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid().ToString()))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(_ => LeaveStatus.Pending))
                .ForMember(dest => dest.CreatedOn, opt => opt.MapFrom(_ => DateTime.UtcNow));
        }
    }

    public class LeaveApprovalStepMapper : Profile
    {
        public LeaveApprovalStepMapper()
        {
            CreateMap<LeaveApprovalStep, LeaveApprovalStepItem>();
        }
    }

    public sealed class GetAllLeaveRequestsMapper : Profile
    {
        public GetAllLeaveRequestsMapper()
        {
            CreateMap<LeaveRequest, GetAllLeaveRequestsItem>()
                .ForMember(dest => dest.LeaveRequestId, opt => opt.MapFrom(src => src.Id));
        }
    }

    public sealed class LeaveBalanceMapper : Profile
    {
        public LeaveBalanceMapper()
        {
            CreateMap<LeaveBalance, LeaveBalanceItem>();
        }
    }
}
