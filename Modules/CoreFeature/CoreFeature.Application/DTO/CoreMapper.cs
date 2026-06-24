using AutoMapper;
using CoreFeature.Domain;

namespace CoreFeature.Application.DTO
{
    public class OnboardingEmployeeMapper : Profile
    {
        public OnboardingEmployeeMapper()
        {
            CreateMap<OnboardingEmployee, GetOnboardingInfoResponse>();
            CreateMap<OnboardingTask, OnboardingTaskItem>();
            CreateMap<WelcomeMessage, WelcomeMessageItem>();
            CreateMap<RelocationSupport, RelocationSupportItem>();
            CreateMap<RelocationTicket, RelocationTicketItem>();
            CreateMap<TeamIntroduction, TeamIntroductionItem>();
        }
    }

    public class EmployeeMapper : Profile
    {
        public EmployeeMapper()
        {
            CreateMap<Employee, EmployeeItem>();
            CreateMap<CreateEmployeeDto, Employee>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid().ToString()))
                .ForMember(dest => dest.CreatedOn, opt => opt.MapFrom(_ => DateTime.UtcNow));
        }
    }

    public class AttendanceRecordMapper : Profile
    {
        public AttendanceRecordMapper()
        {
            CreateMap<AttendanceRecord, AttendanceRecordItem>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
        }
    }
}
