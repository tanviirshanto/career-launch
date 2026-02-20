using FluentValidation;
using JobPortal.Application.DTOs.Job;

namespace JobPortal.Application.Validators
{
    public class CreateJobDtoValidator : AbstractValidator<CreateJobDto>
    {
        public CreateJobDtoValidator()
        {
            RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Type).NotEmpty();
            RuleFor(x => x.Location).NotEmpty();
            RuleFor(x => x.SalaryMin).GreaterThanOrEqualTo(0);
            RuleFor(x => x.SalaryMax).GreaterThanOrEqualTo(x => x.SalaryMin);
            RuleFor(x => x.Description).NotEmpty().MinimumLength(20);
            RuleFor(x => x.Skills).NotEmpty();
        }
    }

    public class UpdateJobDtoValidator : AbstractValidator<UpdateJobDto>
    {
        public UpdateJobDtoValidator()
        {
            RuleFor(x => x.Title).MaximumLength(200);
            RuleFor(x => x.SalaryMax).GreaterThanOrEqualTo(x => x.SalaryMin ?? 0);
        }
    }
}
