using FluentValidation;
using UMS.DTOs;

namespace UMS.Validators
{
    public class CreateAttendenceDTOValidator : AbstractValidator<CreateAttendenceDTO>
    {
        public CreateAttendenceDTOValidator()
        {
            RuleFor(x => x.EnrollmentId)
                .GreaterThan(0)
                .WithMessage("EnrollmentId must be greater than 0.");

            RuleFor(x => x.SubjectId)
                .NotEmpty()
                .WithMessage("SubjectId is required.");

            RuleFor(x => x.PresentLectures)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Present lectures must be greater than or equal to 0.");

            RuleFor(x => x.TotalLectures)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Total lectures must be greater than or equal to 0.");

            RuleFor(x => x)
                .Must(x => x.PresentLectures <= x.TotalLectures)
                .WithMessage("Present lectures cannot exceed total lectures.");
        }
    }

    public class UpdateAttendenceDTOValidator : AbstractValidator<UpdateAttendenceDTO>
    {
        public UpdateAttendenceDTOValidator()
        {
            RuleFor(x => x.EnrollmentId)
                .GreaterThan(0)
                .WithMessage("EnrollmentId must be greater than 0.");

            RuleFor(x => x.SubjectId)
                .NotEmpty()
                .WithMessage("SubjectId is required.");

            RuleFor(x => x.PresentLectures)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Present lectures must be greater than or equal to 0.");

            RuleFor(x => x.TotalLectures)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Total lectures must be greater than or equal to 0.");

            RuleFor(x => x)
                .Must(x => x.PresentLectures <= x.TotalLectures)
                .WithMessage("Present lectures cannot exceed total lectures.");
        }
    }
}
