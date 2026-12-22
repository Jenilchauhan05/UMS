using FluentValidation;
using UMS.DTOs;

namespace UMS.Validators;

public abstract class ContactValidator<T> : AbstractValidator<T> where T : StudentContactDTO
{
    protected ContactValidator()
    {
        RuleFor(x => x.Address).MaximumLength(300);
        RuleFor(x => x.BloodGroup).MaximumLength(10);
        RuleFor(x => x.FatherName).MaximumLength(100);
        RuleFor(x => x.MotherName).MaximumLength(100);
        RuleFor(x => x.FatherPhone).Matches(@"^[0-9]{10}\z")
            .WithMessage("Father's phone must contain 10 digits.").When(x => !string.IsNullOrEmpty(x.FatherPhone));
        RuleFor(x => x.MotherPhone).Matches(@"^[0-9]{10}\z")
            .WithMessage("Mother's phone must contain 10 digits.").When(x => !string.IsNullOrEmpty(x.MotherPhone));
    }
}

public abstract class StudentProfileValidator<T> : ContactValidator<T> where T : StudentProfileFieldsDTO
{
    protected StudentProfileValidator()
    {
        RuleFor(x => x.Gender).MaximumLength(30);
        RuleFor(x => x.DateOfBirth).Must(d => !d.HasValue ||
            (d.Value.Date < DateTime.Today && d.Value.Date >= DateTime.Today.AddYears(-100)))
            .WithMessage("Date of birth must be before today and within the last 100 years.");
        RuleFor(x => x.Status).Must(s => s is null or "On Roll" or "Passed Out" or "Detained" or "Dropped")
            .WithMessage("Choose On Roll, Passed Out, Detained or Dropped.");
    }
}

public sealed class UpdateMyProfileDTOValidator : ContactValidator<UpdateMyProfileDTO>
{
    public UpdateMyProfileDTOValidator()
    {
        RuleFor(x => x.Phone).NotEmpty().Matches(@"^[0-9]{10}\z")
            .WithMessage("Phone must contain 10 digits.").When(x => x.Provided.Contains(nameof(x.Phone)));
    }
}
