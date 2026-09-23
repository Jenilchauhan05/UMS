using FluentValidation;
using UMS.DTOs;

namespace UMS.Validators
{
    public class CreateCourseDTOValidator : AbstractValidator<CreateCourseDTO>
    {
        public CreateCourseDTOValidator()
        {
            RuleFor(x => x.DepartmentId)
                .NotEmpty()
                .WithMessage("DepartmentId is required.");

            RuleFor(x => x.CourseName)
                .NotEmpty()
                .WithMessage("Course name is required.")
                .MaximumLength(100)
                .WithMessage("Course name cannot exceed 100 characters.");

            RuleFor(x => x.CourseCode)
                .NotEmpty()
                .WithMessage("Course code is required.")
                .MaximumLength(20)
                .WithMessage("Course code cannot exceed 20 characters.");

            RuleFor(x => x.Duration)
                .GreaterThan(0)
                .WithMessage("Duration must be greater than 0.");

            RuleFor(x => x.Description)
                .MaximumLength(500)
                .WithMessage("Description cannot exceed 500 characters.")
                .When(x => !string.IsNullOrEmpty(x.Description));
        }
    }

    public class UpdateCourseDTOValidator : AbstractValidator<UpdateCourseDTO>
    {
        public UpdateCourseDTOValidator()
        {
            RuleFor(x => x.DepartmentId)
                .NotEmpty()
                .WithMessage("DepartmentId is required.");

            RuleFor(x => x.CourseName)
                .NotEmpty()
                .WithMessage("Course name is required.")
                .MaximumLength(100)
                .WithMessage("Course name cannot exceed 100 characters.");

            RuleFor(x => x.CourseCode)
                .NotEmpty()
                .WithMessage("Course code is required.")
                .MaximumLength(20)
                .WithMessage("Course code cannot exceed 20 characters.");

            RuleFor(x => x.Duration)
                .GreaterThan(0)
                .WithMessage("Duration must be greater than 0.");

            RuleFor(x => x.Description)
                .MaximumLength(500)
                .WithMessage("Description cannot exceed 500 characters.")
                .When(x => !string.IsNullOrEmpty(x.Description));
        }
    }
}
