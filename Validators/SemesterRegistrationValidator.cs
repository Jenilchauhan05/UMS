using FluentValidation;
using UMS.DTOs;

namespace UMS.Validators;

public class CreateSemesterRegistrationValidator : AbstractValidator<CreateSemesterRegistrationDTO>
{
    public CreateSemesterRegistrationValidator()
    {
        RuleFor(x => x.SemesterId).NotEmpty();
        RuleFor(x => x.AcademicYear).NotEmpty().Matches(@"^[0-9]{4}(-[0-9]{2}([0-9]{2})?)?\z")
            .WithMessage("Enter an academic year such as 2026, 2026-27 or 2026-2027.");
    }
}

public class UpdateSemesterRegistrationValidator : AbstractValidator<UpdateSemesterRegistrationDTO>
{
    public UpdateSemesterRegistrationValidator()
    {
        RuleFor(x => x.Status).Must(s => s is "Approved" or "Rejected")
            .WithMessage("Choose Approved or Rejected.");
        RuleFor(x => x.Division).NotEmpty().MaximumLength(5).When(x => x.Status == "Approved");
        RuleFor(x => x.Remarks).MaximumLength(1000);
        RuleFor(x => x.Remarks).NotEmpty().When(x => x.Status == "Rejected")
            .WithMessage("Enter the reason for rejection.");
    }
}
