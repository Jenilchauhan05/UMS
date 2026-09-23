using FluentValidation;
using UMS.DTOs;

namespace UMS.Validators
{
    public class CreateEnrollmentDTOValidator : AbstractValidator<CreateEnrollmentDTO>
    {
        public CreateEnrollmentDTOValidator()
        {
            RuleFor(x => x.StudentId)
                .NotEmpty()
                .WithMessage("StudentId is required.");

            RuleFor(x => x.SemesterId)
                .NotEmpty()
                .WithMessage("SemesterId is required.");

            RuleFor(x => x.AcademicYear)
                .NotEmpty()
                .WithMessage("Academic year is required.")
                .Matches(@"^\d{4}(-\d{2,4})?$")
                .WithMessage("Academic year must be in format YYYY or YYYY-YY (e.g. '2026' or '2026-27').");

            RuleFor(x => x.Division)
                .NotEmpty()
                .WithMessage("Division is required.")
                .MaximumLength(5)
                .WithMessage("Division cannot exceed 5 characters.");

            RuleFor(x => x.RollNo)
                .GreaterThan(0)
                .WithMessage("Roll number must be greater than 0.");
        }
    }

    public class UpdateEnrollmentDTOValidator : AbstractValidator<UpdateEnrollmentDTO>
    {
        public UpdateEnrollmentDTOValidator()
        {
            RuleFor(x => x.StudentId)
                .NotEmpty()
                .WithMessage("StudentId is required.");

            RuleFor(x => x.SemesterId)
                .NotEmpty()
                .WithMessage("SemesterId is required.");

            RuleFor(x => x.AcademicYear)
                .NotEmpty()
                .WithMessage("Academic year is required.")
                .Matches(@"^\d{4}(-\d{2,4})?$")
                .WithMessage("Academic year must be in format YYYY or YYYY-YY (e.g. '2026' or '2026-27').");

            RuleFor(x => x.Division)
                .NotEmpty()
                .WithMessage("Division is required.")
                .MaximumLength(5)
                .WithMessage("Division cannot exceed 5 characters.");

            RuleFor(x => x.RollNo)
                .GreaterThan(0)
                .WithMessage("Roll number must be greater than 0.");
        }
    }
}
