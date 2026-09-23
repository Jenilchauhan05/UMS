using FluentValidation;
using UMS.DTOs;

namespace UMS.Validators
{
    public class CreateSubjectDTOValidator : AbstractValidator<CreateSubjectDTO>
    {
        public CreateSubjectDTOValidator()
        {
            RuleFor(x => x.SemesterId)
                .NotEmpty()
                .WithMessage("SemesterId is required.");

            RuleFor(x => x.SubjectName)
                .NotEmpty()
                .WithMessage("Subject name is required.")
                .MaximumLength(100)
                .WithMessage("Subject name cannot exceed 100 characters.");

            RuleFor(x => x.SubjectCode)
                .NotEmpty()
                .WithMessage("Subject code is required.")
                .MaximumLength(20)
                .WithMessage("Subject code cannot exceed 20 characters.");

            RuleFor(x => x.Credits)
                .GreaterThan(0)
                .WithMessage("Credits must be greater than 0.");
        }
    }

    public class UpdateSubjectDTOValidator : AbstractValidator<UpdateSubjectDTO>
    {
        public UpdateSubjectDTOValidator()
        {
            RuleFor(x => x.SemesterId)
                .NotEmpty()
                .WithMessage("SemesterId is required.");

            RuleFor(x => x.SubjectName)
                .NotEmpty()
                .WithMessage("Subject name is required.")
                .MaximumLength(100)
                .WithMessage("Subject name cannot exceed 100 characters.");

            RuleFor(x => x.SubjectCode)
                .NotEmpty()
                .WithMessage("Subject code is required.")
                .MaximumLength(20)
                .WithMessage("Subject code cannot exceed 20 characters.");

            RuleFor(x => x.Credits)
                .GreaterThan(0)
                .WithMessage("Credits must be greater than 0.");
        }
    }
}
