using FluentValidation;
using UMS.DTOs;

namespace UMS.Validators;

public abstract class FeeRules<T> : AbstractValidator<T> where T : CreateFeeStructureDTO
{
    protected FeeRules()
    {
        RuleFor(x => x.SemesterId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Amount).GreaterThan(0m).PrecisionScale(18, 2, true);
        RuleFor(x => x.DueDate).NotEmpty();
    }
}
public class CreateFeeStructureValidator : FeeRules<CreateFeeStructureDTO> { }
public class UpdateFeeStructureValidator : FeeRules<UpdateFeeStructureDTO> { }

public class CreateFeePaymentValidator : AbstractValidator<CreateFeePaymentDTO>
{
    public CreateFeePaymentValidator()
    {
        RuleFor(x => x.StudentId).NotEmpty();
        RuleFor(x => x.FeeStructureId).GreaterThan(0);
        RuleFor(x => x.AmountPaid).GreaterThan(0m).PrecisionScale(18, 2, true);
        RuleFor(x => x.PaymentDate).NotEmpty().Must(d => d <= DateOnly.FromDateTime(DateTime.Today))
            .WithMessage("Payment date cannot be in the future.");
        RuleFor(x => x.PaymentMode).Must(m => m is "Cash" or "UPI" or "Card" or "Cheque" or "BankTransfer")
            .WithMessage("Select a valid payment mode.");
        RuleFor(x => x.ReferenceNo).MaximumLength(100);
        RuleFor(x => x.Remarks).MaximumLength(500);
    }
}
