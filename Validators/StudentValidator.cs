using FluentValidation;
using UMS.DTOs;

namespace UMS.Validators
{
    public class CreateStudentDTOValidator : StudentProfileValidator<CreateStudentDTO>
    {
        public CreateStudentDTOValidator()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0)
                .WithMessage("UserId must be greater than 0.");

            RuleFor(x => x.EnrollmentNumber)
                .GreaterThan(0)
                .WithMessage("EnrollmentNumber must be greater than 0.");

            RuleFor(x => x.StudentName)
                .NotEmpty()
                .WithMessage("Student name is required.")
                .MaximumLength(100)
                .WithMessage("Student name cannot exceed 100 characters.");

            RuleFor(x => x.Phone)
                .NotEmpty()
                .WithMessage("Phone number is required.")
                .Matches(@"^[0-9]{10}$")
                .WithMessage("Phone number must be exactly 10 digits.");

            RuleFor(x => x.Photo)
                .MaximumLength(500)
                .WithMessage("Photo URL/path cannot exceed 500 characters.")
                .When(x => !string.IsNullOrEmpty(x.Photo));
        }
    }

    public class UpdateStudentDTOValidator : StudentProfileValidator<UpdateStudentDTO>
    {
        public UpdateStudentDTOValidator()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0)
                .WithMessage("UserId must be greater than 0.");

            RuleFor(x => x.EnrollmentNumber)
                .GreaterThan(0)
                .WithMessage("EnrollmentNumber must be greater than 0.");

            RuleFor(x => x.StudentName)
                .NotEmpty()
                .WithMessage("Student name is required.")
                .MaximumLength(100)
                .WithMessage("Student name cannot exceed 100 characters.");

            RuleFor(x => x.Phone)
                .NotEmpty()
                .WithMessage("Phone number is required.")
                .Matches(@"^[0-9]{10}$")
                .WithMessage("Phone number must be exactly 10 digits.");

            RuleFor(x => x.Photo)
                .MaximumLength(500)
                .WithMessage("Photo URL/path cannot exceed 500 characters.")
                .When(x => !string.IsNullOrEmpty(x.Photo));
        }
    }
}
