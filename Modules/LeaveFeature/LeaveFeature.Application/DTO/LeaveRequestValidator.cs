using FluentValidation;
using HRMS.Shared.Application.Extensions;

namespace LeaveFeature.Application.DTO
{
    public class CreateLeaveRequestValidator : AbstractValidator<CreateLeaveRequestRequest>
    {
        public CreateLeaveRequestValidator()
        {
            this.ValidateRequiredRequestParam(
                x => x.RequestParam!,
                new CreateLeaveRequestPayloadValidator());
        }
    }

    internal class CreateLeaveRequestPayloadValidator : AbstractValidator<CreateLeaveRequestDto>
    {
        public CreateLeaveRequestPayloadValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("UserId is required.");

            RuleFor(x => x.StartDate)
                .NotEmpty().WithMessage("StartDate is required.");

            RuleFor(x => x.EndDate)
                .NotEmpty().WithMessage("EndDate is required.")
                .GreaterThanOrEqualTo(x => x.StartDate)
                .WithMessage("EndDate must be on or after StartDate.");

            RuleFor(x => x.TotalDays)
                .GreaterThan(0).WithMessage("TotalDays must be greater than zero.");

            RuleFor(x => x.Reason)
                .NotEmpty().WithMessage("Reason is required.");
        }
    }

    public class CancelLeaveRequestValidator : AbstractValidator<CancelLeaveRequestRequest>
    {
        public CancelLeaveRequestValidator()
        {
            this.ValidateRequiredRequestParam(
                x => x.RequestParam!,
                new LeaveRequestIdValidator<CancelLeaveRequestDto>());
        }
    }

    public class ActOnLeaveRequestValidator : AbstractValidator<ActOnLeaveRequestRequest>
    {
        public ActOnLeaveRequestValidator()
        {
            this.ValidateRequiredRequestParam(
                x => x.RequestParam!,
                new ActOnLeaveRequestPayloadValidator());
        }
    }

    internal class ActOnLeaveRequestPayloadValidator : AbstractValidator<ActOnLeaveRequestDto>
    {
        public ActOnLeaveRequestPayloadValidator()
        {
            RuleFor(x => x.LeaveRequestId)
                .NotEmpty().WithMessage("LeaveRequestId is required.");

            RuleFor(x => x.ApproverUserId)
                .NotEmpty().WithMessage("ApproverUserId is required.");

            RuleFor(x => x.Level)
                .NotEmpty().WithMessage("Approval Level is required.");
        }
    }

    internal class LeaveRequestIdValidator<TDto> : AbstractValidator<TDto>
        where TDto : ILeaveRequestIdDto
    {
        public LeaveRequestIdValidator()
        {
            RuleFor(x => x.LeaveRequestId)
                .NotEmpty().WithMessage("LeaveRequestId is required.");
        }
    }
}
