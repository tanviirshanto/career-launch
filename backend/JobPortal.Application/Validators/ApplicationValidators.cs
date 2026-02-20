using FluentValidation;
using JobPortal.Application.DTOs.Application;

namespace JobPortal.Application.Validators
{
    public class CreateApplicationDtoValidator : AbstractValidator<CreateApplicationDto>
    {
        public CreateApplicationDtoValidator()
        {
            RuleFor(x => x.CoverLetter).NotEmpty().MinimumLength(50);
        }
    }

    public class ApplyLegacyDtoValidator : AbstractValidator<ApplyLegacyDto>
    {
        public ApplyLegacyDtoValidator()
        {
            RuleFor(x => x.JobId).NotEmpty();
            RuleFor(x => x.CoverLetter).NotEmpty().MinimumLength(50);
        }
    }
}
