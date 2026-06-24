using FluentValidation;
using HRMS.Shared.Application.Extensions;

namespace CoreFeature.Application.DTO
{
    public class CreateEmployeeValidator : AbstractValidator<CreateEmployeeRequest>
    {
        public CreateEmployeeValidator()
        {
            this.ValidateRequiredRequestParam(
                x => x.RequestParam!,
                new CreateEmployeePayloadValidator());
        }
    }

    internal class CreateEmployeePayloadValidator : AbstractValidator<CreateEmployeeDto>
    {
        public CreateEmployeePayloadValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().WithMessage("FullName is required.");
            RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("A valid email is required.");
        }
    }
}
