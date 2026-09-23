using FluentValidation;
using UMS.DTOs;

namespace UMS.Validators
{
    public class CreateSemesterDTOValidator : AbstractValidator<CreateSemesterDTO>
    {
        public CreateSemesterDTOValidator()
        {
            RuleFor(x => x.CourseId)
                .NotEmpty()
                .WithMessage("CourseId is required.");

            RuleFor(x => x.SemesterName)
                .NotEmpty()
                .WithMessage("Semester name is required.")
                .MaximumLength(100)
                .WithMessage("Semester name cannot exceed 100 characters.");

            RuleFor(x => x.SemesterNumber)
                .GreaterThan(0)
                .WithMessage("Semester number must be greater than 0.");
        }
    }

    public class UpdateSemesterDTOValidator : AbstractValidator<UpdateSemesterDTO>
    {
        public UpdateSemesterDTOValidator()
        {
            RuleFor(x => x.CourseId)
                .NotEmpty()
                .WithMessage("CourseId is required.");

            RuleFor(x => x.SemesterName)
                .NotEmpty()
                .WithMessage("Semester name is required.")
                .MaximumLength(100)
                .WithMessage("Semester name cannot exceed 100 characters.");

            RuleFor(x => x.SemesterNumber)
                .GreaterThan(0)
                .WithMessage("Semester number must be greater than 0.");
        }
    }
}
