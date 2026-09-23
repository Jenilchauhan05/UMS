using FluentValidation;
using UMS.DTOs;

namespace UMS.Validators
{
    public class CreateFacultyDTOValidator : AbstractValidator<CreateFacultyDTO>
    {
        public CreateFacultyDTOValidator()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0)
                .WithMessage("UserId must be greater than 0.");

            RuleFor(x => x.SemesterId)
                .NotEmpty()
                .WithMessage("SemesterId is required.");

            RuleFor(x => x.FacultyCode)
                .NotEmpty()
                .WithMessage("Faculty code is required.")
                .MaximumLength(20)
                .WithMessage("Faculty code cannot exceed 20 characters.");

            RuleFor(x => x.FacultyName)
                .NotEmpty()
                .WithMessage("Faculty name is required.")
                .MaximumLength(100)
                .WithMessage("Faculty name cannot exceed 100 characters.");

            RuleFor(x => x.Designation)
                .NotEmpty()
                .WithMessage("Designation is required.")
                .MaximumLength(100)
                .WithMessage("Designation cannot exceed 100 characters.");

            RuleFor(x => x.Experience)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Experience must be greater than or equal to 0.");

            RuleFor(x => x.OfficeNumber)
                .NotEmpty()
                .WithMessage("Office number is required.")
                .MaximumLength(50)
                .WithMessage("Office number cannot exceed 50 characters.");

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

    public class UpdateFacultyDTOValidator : AbstractValidator<UpdateFacultyDTO>
    {
        public UpdateFacultyDTOValidator()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0)
                .WithMessage("UserId must be greater than 0.");

            RuleFor(x => x.SemesterId)
                .NotEmpty()
                .WithMessage("SemesterId is required.");

            RuleFor(x => x.FacultyCode)
                .NotEmpty()
                .WithMessage("Faculty code is required.")
                .MaximumLength(20)
                .WithMessage("Faculty code cannot exceed 20 characters.");

            RuleFor(x => x.FacultyName)
                .NotEmpty()
                .WithMessage("Faculty name is required.")
                .MaximumLength(100)
                .WithMessage("Faculty name cannot exceed 100 characters.");

            RuleFor(x => x.Designation)
                .NotEmpty()
                .WithMessage("Designation is required.")
                .MaximumLength(100)
                .WithMessage("Designation cannot exceed 100 characters.");

            RuleFor(x => x.Experience)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Experience must be greater than or equal to 0.");

            RuleFor(x => x.OfficeNumber)
                .NotEmpty()
                .WithMessage("Office number is required.")
                .MaximumLength(50)
                .WithMessage("Office number cannot exceed 50 characters.");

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
