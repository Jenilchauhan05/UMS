using FluentValidation;
using UMS.DTOs;

namespace UMS.Validators;

public class CreateServiceRequestValidator : AbstractValidator<CreateServiceRequestDTO>
{
    public CreateServiceRequestValidator()
    {
        RuleFor(x => x.RequestType).Must(t => t is "Bonafide Certificate" or "Transcript"
            or "ID Card Reissue" or "NOC" or "Other").WithMessage("Select a valid request type.");
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
    }
}

public class UpdateServiceRequestValidator : AbstractValidator<UpdateServiceRequestDTO>
{
    public UpdateServiceRequestValidator()
    {
        RuleFor(x => x.Status).Must(t => t is "Approved" or "Rejected" or "Completed")
            .WithMessage("Choose Approved, Rejected or Completed.");
    }
}
